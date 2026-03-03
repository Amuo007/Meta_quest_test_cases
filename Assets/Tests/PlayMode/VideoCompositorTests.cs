using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Unity.WebRTC;

/// <summary>
/// PlayMode tests for VideoCompositor.
///
/// VideoCompositor depends on PassthroughManager (Meta XR) and Unity WebRTC,
/// neither of which can fully operate in a CI environment without hardware.
/// These tests verify the component's own state machine — IsReady flag,
/// event subscription behaviour, and safe teardown — without needing a
/// real camera or peer connection.
///
/// Tests that require a live RenderTexture or VideoStreamTrack are marked
/// [Ignore] for CI and should be run on-device.
/// </summary>
[TestFixture]
public class VideoCompositorTests
{
    private GameObject _go;
    private VideoCompositor _compositor;

    // We need a PassthroughManager on the same GO so the serialized ref isn't null
    private PassthroughManager _passthroughManager;

    [SetUp]
    public void SetUp()
    {
        _go = new GameObject("VideoCompositor");

        _passthroughManager = _go.AddComponent<PassthroughManager>();
        _compositor         = _go.AddComponent<VideoCompositor>();

        // Manually wire the dependency that would normally be set in the Inspector
        // We use reflection here to avoid making the field public just for tests
        var field = typeof(VideoCompositor)
            .GetField("passthroughManager",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        field?.SetValue(_compositor, _passthroughManager);
    }

    [TearDown]
    public void TearDown()
    {
        Object.Destroy(_go);
    }

    // -------------------------------------------------------------------------
    // Initial state
    // -------------------------------------------------------------------------

    [Test]
    public void IsReady_IsFalseBeforeStart()
    {
        Assert.IsFalse(_compositor.IsReady,
            "VideoCompositor.IsReady must be false before StartCompositor() is called");
    }

    [Test]
    public void Track_IsNullBeforeStart()
    {
        Assert.IsNull(_compositor.Track,
            "VideoCompositor.Track must be null before the compositor pipeline is set up");
    }

    // -------------------------------------------------------------------------
    // StartCompositor() when PassthroughManager is not ready
    // -------------------------------------------------------------------------

    [UnityTest]
    public IEnumerator StartCompositor_SubscribesToPassthroughEvent_WhenNotReady()
    {
        // PassthroughManager.IsReady == false (no camera assigned)
        // → VideoCompositor should subscribe to OnPassthroughReady and not crash

        Assert.DoesNotThrow(() => _compositor.StartCompositor());

        yield return new WaitForSeconds(0.2f);

        // Still not ready because passthrough never became ready
        Assert.IsFalse(_compositor.IsReady,
            "IsReady should still be false when passthrough is not ready");
    }

    [UnityTest]
    public IEnumerator StartCompositor_CalledTwice_DoesNotThrow()
    {
        // Defensive: calling StartCompositor twice should be handled gracefully
        Assert.DoesNotThrow(() =>
        {
            _compositor.StartCompositor();
            _compositor.StartCompositor();
        });

        yield return new WaitForSeconds(0.2f);

        Assert.IsFalse(_compositor.IsReady);
    }

    // -------------------------------------------------------------------------
    // OnTrackReady event
    // -------------------------------------------------------------------------

    [Test]
    public void OnTrackReady_CanSubscribeAndUnsubscribeWithoutError()
    {
        // Verify the event contract is stable even if no track is ever created
        bool fired = false;
        System.Action<VideoStreamTrack> handler = _ => fired = true;

        Assert.DoesNotThrow(() =>
        {
            _compositor.OnTrackReady += handler;
            _compositor.OnTrackReady -= handler;
        });

        Assert.IsFalse(fired, "Handler should not fire just from subscribe/unsubscribe");
    }

    // -------------------------------------------------------------------------
    // OnDestroy — safe teardown
    // -------------------------------------------------------------------------

    [UnityTest]
    public IEnumerator Destroy_BeforeStart_DoesNotThrow()
    {
        // Destroy the GO before ever calling StartCompositor()
        // → internal fields (_videoTrack, _webRtcRenderTexture) are all null
        // → OnDestroy must handle nulls gracefully

        Assert.DoesNotThrow(() => Object.Destroy(_go));

        yield return null; // let Unity process the destroy

        // If we get here without exception, the test passes
        _go = null; // prevent TearDown from double-destroying
        Assert.Pass("OnDestroy handled null state without throwing");
    }

    [UnityTest]
    public IEnumerator Destroy_AfterStartCompositor_DoesNotThrow()
    {
        _compositor.StartCompositor();
        yield return new WaitForSeconds(0.1f);

        Assert.DoesNotThrow(() => Object.Destroy(_go));
        yield return null;

        _go = null;
        Assert.Pass("OnDestroy handled mid-init teardown without throwing");
    }

    // -------------------------------------------------------------------------
    // Hardware-only tests (skipped in CI)
    // -------------------------------------------------------------------------

    [Test]
    [Ignore("Requires Meta Quest hardware with camera access and WebRTC runtime")]
    public void IsReady_TrueAfterTrackCreated()
    {
        Assert.Inconclusive("Run on device");
    }

    [Test]
    [Ignore("Requires Meta Quest hardware with camera access and WebRTC runtime")]
    public void Track_NotNull_AfterCompositorReady()
    {
        Assert.Inconclusive("Run on device");
    }
}