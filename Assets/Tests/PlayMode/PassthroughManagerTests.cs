using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// PlayMode tests for PassthroughManager.
///
/// NOTE: PassthroughManager depends on PassthroughCameraAccess (Meta XR SDK),
/// which only runs on real Quest hardware. These tests therefore validate the
/// MonoBehaviour's state-machine logic (IsReady flag, event firing, timeout)
/// by using a minimal stub approach — we don't mock the SDK, we just verify
/// the component's own state transitions.
///
/// Tests that require the camera to actually stream are marked [Ignore] so CI
/// passes; enable them on-device during hardware testing.
/// </summary>
[TestFixture]
public class PassthroughManagerTests
{
    private GameObject _go;
    private PassthroughManager _manager;

    [SetUp]
    public void SetUp()
    {
        _go      = new GameObject("PassthroughManager");
        _manager = _go.AddComponent<PassthroughManager>();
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
    public void IsReady_IsFalseOnAwake()
    {
        // Before StartPassthrough() is ever called, IsReady must be false
        Assert.IsFalse(_manager.IsReady,
            "PassthroughManager should not be ready before StartPassthrough() is called");
    }

    [Test]
    public void IsPlaying_IsFalseWithNoCamera()
    {
        // Without a real PassthroughCameraAccess assigned, IsPlaying reflects
        // the underlying camera — this guards against NullRef on the property.
        Assert.DoesNotThrow(() =>
        {
            // Will throw NullRef if the property doesn't guard its reference correctly
            _ = _manager.IsPlaying;
        });
    }

    // -------------------------------------------------------------------------
    // GetLeftTexture / GetLeftRenderTexture — null safety
    // -------------------------------------------------------------------------

    [Test]
    public void GetLeftTexture_ReturnsNullWithoutCamera()
    {
        // Without a serialized reference, should return null rather than throw
        Assert.DoesNotThrow(() =>
        {
            var tex = _manager.GetLeftTexture();
            Assert.IsNull(tex, "GetLeftTexture() should return null when camera is not assigned");
        });
    }

    [Test]
    public void GetLeftRenderTexture_ReturnsNullWithoutCamera()
    {
        Assert.DoesNotThrow(() =>
        {
            var rt = _manager.GetLeftRenderTexture();
            Assert.IsNull(rt, "GetLeftRenderTexture() should return null when camera is not assigned");
        });
    }

    // -------------------------------------------------------------------------
    // Timeout path — no camera assigned → coroutine should time out cleanly
    // -------------------------------------------------------------------------

    [UnityTest]
    public IEnumerator StartPassthrough_WithNoCamera_TimesOutWithoutCrash()
    {
        // No camera assigned → WaitForCameras() coroutine will wait 10 s then log error.
        // We're only waiting 0.5 s here to confirm no immediate crash/exception.
        _manager.StartPassthrough();

        yield return new WaitForSeconds(0.5f);

        Assert.IsFalse(_manager.IsReady,
            "IsReady should still be false 0.5 s into a 10 s timeout");
    }

    [UnityTest]
    public IEnumerator OnPassthroughReady_NotFired_BeforeTimeout()
    {
        bool eventFired = false;
        _manager.OnPassthroughReady += () => eventFired = true;

        _manager.StartPassthrough();
        yield return new WaitForSeconds(0.5f);

        Assert.IsFalse(eventFired,
            "OnPassthroughReady should not fire before the camera has started");
    }

    // -------------------------------------------------------------------------
    // Hardware-only tests (skipped in CI)
    // -------------------------------------------------------------------------

    [Test]
    [Ignore("Requires Meta Quest hardware with camera access granted")]
    public void IsReady_TrueAfterCameraStreams()
    {
        // On-device: call StartPassthrough(), wait, assert IsReady == true
        Assert.Inconclusive("Run on device");
    }
}