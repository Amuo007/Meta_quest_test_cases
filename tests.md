## IceCandidateParserTests (10)

1. **ValidCandidate_ParsesSuccessfully** — normal candidate string parses correctly  
2. **ValidCandidate_WithNonZeroMLineIndex** — candidate with video line index parses correctly  
3. **MissingCandidateKey_ReturnsFalse** — no `candidate` key → returns false, no crash  
4. **NullCandidateValue_ReturnsFalse** — `candidate` key exists but value is null → false  
5. **EmptyCandidateString_ReturnsFalse** — empty string is WebRTC's "done" signal → false  
6. **WhitespaceCandidateString** — spaces aren't empty, parser accepts it → true  
7. **MissingSdpMid_DefaultsToZeroString** — missing `sdpMid` defaults to `"0"`  
8. **MissingSdpMLineIndex_DefaultsToZero** — missing `sdpMLineIndex` defaults to `0`  
9. **MalformedJson_ReturnsFalseWithoutThrowing** — broken JSON is caught, logs error, returns false  
10. **EmptyJsonObject_ReturnsFalse** — `{}` has no candidate → false  

---

## SignalingMessageTests (12)

1. **MessageWithoutDataKey_IsIgnored** — no `data` field → silently dropped  
2. **MessageWithoutTypeField_IsIgnored** — no `type` inside data → dropped  
3. **EmptyJsonMessage_IsIgnoredWithoutThrowing** — `{}` doesn't crash  
4. **MessageForDifferentRoom_IsIgnored** — wrong room ID → ignored  
5. **MessageForCorrectRoom_IsNotIgnored** — correct room → processed  
6. **MessageWithNoRoomField_IsNotFilteredOut** — system messages with no room pass through  
7. **CallAccepted_TypeIsRecognized** — `"call-accepted"` type identified correctly  
8. **CallDeclined_TypeIsRecognized** — `"call-declined"` type identified correctly  
9. **AnswerMessage_ExtractsSdpCorrectly** — SDP string survives JSON round-trip unchanged  
10. **IceCandidate_TypeIsRecognized** — `"ice-candidate"` recognized, carries candidate field  
11. **UnknownType_ParsesWithoutError** — future unknown types don't crash the parser  
12. **AnswerMessage_MissingSdp_DoesNotThrow** — answer with no SDP key doesn't throw  

---

## PlayMode — 13 tests

### PassthroughManagerTests (4)

1. **IsReady_IsFalseOnAwake** — `IsReady` is false before anything starts  
2. **StartPassthrough_WithNoCamera_TimesOutWithoutCrash** — no camera assigned, coroutine errors as expected, `IsReady` stays false  
3. **OnPassthroughReady_NotFired_BeforeTimeout** — event never fires when no camera present  
4. **IsReady_TrueAfterCameraStreams** — ⏭️ skipped, needs real Quest hardware  

### VideoCompositorTests (9)

1. **IsReady_IsFalseBeforeStart** — `IsReady` false before `StartCompositor` called  
2. **Track_IsNullBeforeStart** — `VideoStreamTrack` is null before pipeline starts  
3. **OnTrackReady_CanSubscribeAndUnsubscribeWithoutError** — event subscribe/unsubscribe doesn't crash  
4. **StartCompositor_SubscribesToPassthroughEvent_WhenNotReady** — calling `StartCompositor` triggers the chain, expected error acknowledged  
5. **StartCompositor_CalledTwice_DoesNotThrow** — calling it twice handled gracefully  
6. **Destroy_BeforeStart_DoesNotThrow** — destroying GameObject before start doesn't crash  
7. **Destroy_AfterStartCompositor_DoesNotThrow** — destroying mid-init doesn't crash  
8. **IsReady_TrueAfterTrackCreated** — ⏭️ skipped, needs real Quest hardware  
9. **Track_NotNull_AfterCompositorReady** — ⏭️ skipped, needs real Quest hardware  
