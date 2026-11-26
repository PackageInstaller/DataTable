using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI.BlackMask;

public sealed class BlackMaskRequest
{
	public EBlackMaskSlotType SlotType;

	public EBlackMaskSource Source;

	public EBlackMaskColor Color;

	public BlackMaskTiming Timing;

	public bool IsSkipFadeIn;

	public bool IsCompleteClose = true;

	public bool CloseKiboLoading;

	public int? Priority;

	public bool IsContinuous;

	public bool BlockInput;

	public bool BlockWorldTime;

	public bool PauseAIWhenNoTimeLock;

	public EBlackMaskCursorPolicy CursorPolicy;

	public bool AutoClose;

	public bool CloseOnly;

	public bool ForceNewHandle;

	public float SkipFadeInCallbackDelaySeconds;

	public float LoadCompleteDelaySeconds;

	public float TimeoutSeconds;

	public bool IsNewStory;

	public bool IsDDialog;

	public bool IsChangeColor;

	public bool IsPageMaskElapse;

	public PageStoryCommonTextData TextData;

	public ELoadingMaskMode LoadingMode;

	public ELuaBlackMaskType LuaMaskType;

	public Action<bool> OnFadeIn;

	public Action<bool> OnLoadComplete;

	public Action<bool> OnClosed;

	public Action<EBlackMaskResult> OnCompleted;
}
