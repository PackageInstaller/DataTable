using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.BlackMask;

public sealed class BlackMaskSpec
{
	public EBlackMaskSlotType SlotType { get; }

	public EBlackMaskSource Source { get; }

	public EBlackMaskColor Color { get; }

	public BlackMaskTiming Timing { get; }

	public int Priority { get; }

	public bool IsContinuous { get; }

	public bool IsSkipFadeIn { get; }

	public bool IsCompleteClose { get; }

	public bool CloseKiboLoading { get; }

	public bool BlockInput { get; }

	public bool BlockWorldTime { get; }

	public bool PauseAIWhenNoTimeLock { get; }

	public EBlackMaskCursorPolicy CursorPolicy { get; }

	public bool AutoClose { get; }

	public float SkipFadeInCallbackDelaySeconds { get; }

	public float LoadCompleteDelaySeconds { get; }

	public float TimeoutSeconds { get; }

	public bool IsNewStory { get; }

	public bool IsDDialog { get; }

	public bool IsChangeColor { get; }

	public bool IsPageMaskElapse { get; }

	internal PageStoryCommonTextData TextData { get; }

	public ELoadingMaskMode LoadingMode { get; }

	public ELuaBlackMaskType LuaMaskType { get; }

	public Action<bool> OnFadeIn { get; }

	public Action<bool> OnLoadComplete { get; }

	public Action<bool> OnClosed { get; }

	public Action<EBlackMaskResult> OnCompleted { get; }

	private BlackMaskSpec(BlackMaskRequest request, int priority)
	{
		SlotType = request.SlotType;
		Source = request.Source;
		Color = request.Color;
		Timing = BlackMaskTiming.FromSegments(request.Timing.FadeInSeconds, request.Timing.StaySeconds, request.Timing.FadeOutSeconds);
		Priority = priority;
		IsContinuous = request.IsContinuous;
		IsSkipFadeIn = request.IsSkipFadeIn;
		IsCompleteClose = request.IsCompleteClose;
		CloseKiboLoading = request.CloseKiboLoading;
		BlockInput = request.BlockInput;
		BlockWorldTime = request.BlockWorldTime;
		PauseAIWhenNoTimeLock = request.PauseAIWhenNoTimeLock;
		CursorPolicy = request.CursorPolicy;
		AutoClose = request.AutoClose;
		SkipFadeInCallbackDelaySeconds = Mathf.Max(0f, request.SkipFadeInCallbackDelaySeconds);
		LoadCompleteDelaySeconds = Mathf.Max(0f, request.LoadCompleteDelaySeconds);
		TimeoutSeconds = Mathf.Max(0f, request.TimeoutSeconds);
		IsNewStory = request.IsNewStory;
		IsDDialog = request.IsDDialog;
		IsChangeColor = request.IsChangeColor;
		IsPageMaskElapse = request.IsPageMaskElapse;
		TextData = CloneTextData(request.TextData);
		LoadingMode = request.LoadingMode;
		LuaMaskType = request.LuaMaskType;
		OnFadeIn = request.OnFadeIn;
		OnLoadComplete = request.OnLoadComplete;
		OnClosed = request.OnClosed;
		OnCompleted = request.OnCompleted;
	}

	internal static BlackMaskSpec Create(BlackMaskRequest request, int priority)
	{
		return new BlackMaskSpec(request, priority);
	}

	private static PageStoryCommonTextData CloneTextData(PageStoryCommonTextData source)
	{
		if (source == null)
		{
			return null;
		}
		PageStoryCommonTextData pageStoryCommonTextData = new PageStoryCommonTextData
		{
			showType = source.showType,
			fadeInTime = source.fadeInTime,
			fadeOutTime = source.fadeOutTime,
			clickNext = source.clickNext,
			writerInterval = source.writerInterval,
			showSkip = source.showSkip,
			enableInput = source.enableInput,
			onClosed = source.onClosed
		};
		int num = source.messages?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			PageStoryCommonTextDataMessage pageStoryCommonTextDataMessage = source.messages.get_Item(i);
			if (pageStoryCommonTextDataMessage == null)
			{
				pageStoryCommonTextData.messages.Add(null);
				continue;
			}
			pageStoryCommonTextData.messages.Add(new PageStoryCommonTextDataMessage
			{
				speaker = pageStoryCommonTextDataMessage.speaker,
				content = pageStoryCommonTextDataMessage.content,
				duration = pageStoryCommonTextDataMessage.duration
			});
		}
		return pageStoryCommonTextData;
	}
}
