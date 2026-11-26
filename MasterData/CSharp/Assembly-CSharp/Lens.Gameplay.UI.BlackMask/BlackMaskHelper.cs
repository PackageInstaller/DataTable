using System;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;

namespace Lens.Gameplay.UI.BlackMask;

public class BlackMaskHelper
{
	public static BlackMaskTiming FromTask(float fadeIn, float stay, float fadeOut)
	{
		return BlackMaskTiming.FromSegments(fadeIn, stay, fadeOut);
	}

	public static BlackMaskTiming FromStoryCoverMs(float coverdTimeMs)
	{
		float num = coverdTimeMs / 1000f / 2f;
		return BlackMaskTiming.FromSegments(num, num, num);
	}

	public static BlackMaskTiming FromStoryExplicitMs(float fadeInMs, float stayMs, float fadeOutMs)
	{
		return BlackMaskTiming.FromSegments(fadeInMs / 1000f, stayMs / 1000f, fadeOutMs / 1000f);
	}

	public static int GetDefaultPriority(EBlackMaskSource source)
	{
		switch (source)
		{
		case EBlackMaskSource.Reconnect:
		case EBlackMaskSource.System:
			return 1000;
		case EBlackMaskSource.SceneChange:
		case EBlackMaskSource.Transfer:
		case EBlackMaskSource.DungeonEnemyPreload:
			return 1000;
		case EBlackMaskSource.StoryStart:
		case EBlackMaskSource.StoryEnd:
			return 1000;
		case EBlackMaskSource.TaskBlack:
		case EBlackMaskSource.TaskNarration:
		case EBlackMaskSource.TaskBlackDialog:
			return 1000;
		case EBlackMaskSource.DDialog:
		case EBlackMaskSource.NpcDialogScene:
			return 1000;
		case EBlackMaskSource.Blueprint:
		case EBlackMaskSource.Playable:
			return 1000;
		case EBlackMaskSource.WorldAdapter:
			return 1000;
		default:
			return 1000;
		}
	}

	public static EBlackMaskColor FromIsWhite(bool isWhite)
	{
		if (!isWhite)
		{
			return EBlackMaskColor.Black;
		}
		return EBlackMaskColor.White;
	}

	public static BlackMaskRequest CreateDefault(bool isWhite = false, float fadeInTime = 0f, float fadeOutTime = 0f, float stayTime = 0f, bool blockInput = false, bool isContinuous = false, bool isSkipFadeIn = false, bool autoClose = false, bool closeKiboLoading = false, Action<bool> onFadeIn = null, Action<bool> onClosed = null, EBlackMaskCursorPolicy cursorPolicy = EBlackMaskCursorPolicy.Inherit)
	{
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.Unified,
			Source = EBlackMaskSource.Other,
			Color = FromIsWhite(isWhite),
			Timing = FromTask(fadeInTime, stayTime, fadeOutTime),
			BlockInput = blockInput,
			IsContinuous = isContinuous,
			IsSkipFadeIn = isSkipFadeIn,
			AutoClose = autoClose,
			CloseKiboLoading = closeKiboLoading,
			CursorPolicy = cursorPolicy,
			OnFadeIn = onFadeIn,
			OnClosed = onClosed
		};
	}

	public static BlackMaskRequest CreateDefaultClose()
	{
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.Unified,
			Source = EBlackMaskSource.Other,
			CloseOnly = true
		};
	}

	public static BlackMaskRequest CreatePlayable(bool isWhite = false, float fadeInTime = 0f, float fadeOutTime = 0f, float stayTime = 0f, bool blockInput = false, bool isContinuous = false, bool isSkipFadeIn = false, bool autoClose = false, bool closeKiboLoading = true, Action<bool> onFadeIn = null, Action<bool> onClosed = null, EBlackMaskCursorPolicy cursorPolicy = EBlackMaskCursorPolicy.Inherit, float timeoutSeconds = 0f)
	{
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.Unified,
			Source = EBlackMaskSource.Playable,
			TimeoutSeconds = ((timeoutSeconds > 0f && !float.IsInfinity(timeoutSeconds)) ? timeoutSeconds : 0f),
			Color = FromIsWhite(isWhite),
			Timing = FromTask(fadeInTime, stayTime, fadeOutTime),
			BlockInput = blockInput,
			IsContinuous = isContinuous,
			IsSkipFadeIn = isSkipFadeIn,
			AutoClose = autoClose,
			CloseKiboLoading = closeKiboLoading,
			CursorPolicy = cursorPolicy,
			OnFadeIn = onFadeIn,
			OnClosed = onClosed
		};
	}

	public static BlackMaskRequest CreateTaskBlack(bool isWhite = false, float fadeInTime = 0f, float fadeOutTime = 0f, float stayTime = 0f, bool isContinuous = false, bool isSkipFadeIn = false, bool autoClose = false, bool closeKiboLoading = false, Action<bool> onFadeIn = null)
	{
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.Unified,
			Source = EBlackMaskSource.TaskBlack,
			Color = FromIsWhite(isWhite),
			Timing = FromTask(fadeInTime, stayTime, fadeOutTime),
			BlockInput = true,
			IsContinuous = isContinuous,
			IsSkipFadeIn = isSkipFadeIn,
			AutoClose = autoClose,
			OnFadeIn = onFadeIn,
			CloseKiboLoading = closeKiboLoading
		};
	}

	public static BlackMaskRequest CreateTaskBlackClose()
	{
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.Unified,
			Source = EBlackMaskSource.TaskBlack,
			CloseOnly = true
		};
	}

	public static BlackMaskRequest CreateNarration(PageStoryCommonTextData textData)
	{
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.Narration,
			Source = EBlackMaskSource.TaskNarration,
			TextData = textData
		};
	}

	public static BlackMaskRequest CreateDungeonEnemyPreloadMask(bool isWhite)
	{
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.Unified,
			Source = EBlackMaskSource.DungeonEnemyPreload,
			Color = FromIsWhite(isWhite),
			Timing = BlackMaskTiming.Zero,
			BlockWorldTime = false,
			IsSkipFadeIn = true,
			IsContinuous = true,
			IsCompleteClose = true,
			CloseKiboLoading = true,
			CursorPolicy = EBlackMaskCursorPolicy.Show
		};
	}

	public static BlackMaskRequest CreateStoryStart(long storyId, float coverdTimeMs, bool isWhite, bool isBlockTime, bool isSkipFadeIn, bool isContinuous, Action<bool> onFadeIn = null)
	{
		BlackMaskTiming timing = FromStoryCoverMs(coverdTimeMs);
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.Unified,
			Source = EBlackMaskSource.StoryStart,
			Color = FromIsWhite(isWhite),
			Timing = timing,
			BlockWorldTime = isBlockTime,
			IsSkipFadeIn = isSkipFadeIn,
			IsContinuous = isContinuous,
			IsCompleteClose = true,
			SkipFadeInCallbackDelaySeconds = (isSkipFadeIn ? timing.FadeInSeconds : 0f),
			LoadCompleteDelaySeconds = timing.TotalSeconds * 2f / 3f,
			OnFadeIn = onFadeIn,
			CloseKiboLoading = true,
			CursorPolicy = EBlackMaskCursorPolicy.Show
		};
	}

	public static BlackMaskRequest CreateStoryEnd(long storyId, float endCoverMs, bool isWhite, bool isBlockTime, bool isContinuous, Action<bool> onFadeIn = null, Action<bool> onLoadComplete = null)
	{
		BlackMaskTiming timing = FromStoryCoverMs(endCoverMs);
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.Unified,
			Source = EBlackMaskSource.StoryEnd,
			Color = FromIsWhite(isWhite),
			Timing = timing,
			BlockWorldTime = isBlockTime,
			PauseAIWhenNoTimeLock = !isBlockTime,
			IsContinuous = isContinuous,
			IsCompleteClose = true,
			LoadCompleteDelaySeconds = timing.TotalSeconds * 2f / 3f,
			OnFadeIn = onFadeIn,
			OnLoadComplete = onLoadComplete,
			CloseKiboLoading = true,
			CursorPolicy = EBlackMaskCursorPolicy.Show
		};
	}

	public static BlackMaskRequest CreateWorldAdapterPro(float fadeIn, float stay, float fadeOut, bool forbidInput = true, bool pauseTime = true, bool completeClose = true, ELuaBlackMaskType type = ELuaBlackMaskType.FadeIn)
	{
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.LuaPageMask,
			Source = EBlackMaskSource.WorldAdapter,
			Timing = FromTask(fadeIn, stay, fadeOut),
			BlockInput = forbidInput,
			BlockWorldTime = pauseTime,
			AutoClose = true,
			IsCompleteClose = completeClose,
			LuaMaskType = type
		};
	}

	public static BlackMaskRequest CreateNpcDialog(float fadeIn, float stay, float fadeOut, bool isCompleteClose = true, bool isNewStory = false, bool isDDialog = false, bool isChangeColor = false, bool isPageMaskElapse = true, bool isContinuous = false, Action<bool> onFadeIn = null, Action<bool> onClosed = null)
	{
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.LuaPageMask,
			Source = EBlackMaskSource.NpcDialogScene,
			Timing = FromTask(fadeIn, stay, fadeOut),
			IsCompleteClose = isCompleteClose,
			IsNewStory = isNewStory,
			IsDDialog = isDDialog,
			IsChangeColor = isChangeColor,
			IsPageMaskElapse = isPageMaskElapse,
			IsContinuous = isContinuous,
			OnFadeIn = (bool success) =>
			{
				onFadeIn?.Invoke(success);
			},
			OnClosed = (bool success) =>
			{
				onClosed?.Invoke(success);
			}
		};
	}

	public static BlackMaskRequest CreateBlueprint(string graphName, int nodeId, float fadeIn, float stay, float fadeOut, bool pauseTime)
	{
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.LuaPageMask,
			Source = EBlackMaskSource.Blueprint,
			Timing = FromTask(fadeIn, stay, fadeOut),
			BlockWorldTime = pauseTime
		};
	}

	public static BlackMaskRequest CreateLoadingMask(ELoadingMaskMode mode, bool isWhite, float fadeIn, float stay, float fadeOut, bool isContinuous = false, Action<bool> onFadeIn = null)
	{
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.Unified,
			Source = EBlackMaskSource.Transfer,
			LoadingMode = mode,
			Color = FromIsWhite(isWhite),
			Timing = FromTask(fadeIn, stay, fadeOut),
			IsContinuous = isContinuous,
			BlockInput = true,
			OnFadeIn = onFadeIn
		};
	}

	public static ETransferPresentationRoute ResolveTransferPresentation(ETranslateLoadingType showType, ETransferPresentationContext context, float fadeIn, float fadeOut, bool isContinuous, out BlackMaskRequest request)
	{
		request = null;
		if (showType == ETranslateLoadingType.NearNoBlack || showType == ETranslateLoadingType.BlackScreenTransfer)
		{
			return ETransferPresentationRoute.None;
		}
		switch (context)
		{
		case ETransferPresentationContext.KiboDuel:
			return ETransferPresentationRoute.LegacyLoading;
		case ETransferPresentationContext.Near:
			request = CreateNearTransfer(fadeIn, fadeOut, isContinuous);
			return ETransferPresentationRoute.BlackMask;
		default:
			switch (showType)
			{
			case ETranslateLoadingType.UIBlack:
				request = CreateLoadingMask(ELoadingMaskMode.BlackShow, isWhite: false, fadeIn, 0f, fadeOut, isContinuous);
				return ETransferPresentationRoute.BlackMask;
			case ETranslateLoadingType.UIWhiteshow:
				request = CreateLoadingMask(ELoadingMaskMode.WhiteShow, isWhite: true, fadeIn, 0f, fadeOut, isContinuous);
				return ETransferPresentationRoute.BlackMask;
			default:
				return ETransferPresentationRoute.LegacyLoading;
			}
		}
	}

	public static BlackMaskRequest CreateNearTransfer(float fadeIn, float fadeOut, bool isContinuous = false)
	{
		return CreateLoadingMask(ELoadingMaskMode.SaveFormation, isWhite: false, fadeIn, 0f, fadeOut, isContinuous);
	}

	public static BlackMaskRequest CreateTransferClose()
	{
		return new BlackMaskRequest
		{
			SlotType = EBlackMaskSlotType.Unified,
			Source = EBlackMaskSource.Transfer,
			CloseOnly = true
		};
	}
}
