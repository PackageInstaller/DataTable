using Azur.Gameplay.Core;
using Lens.Gameplay.UI.BlackMask;

namespace Lens.Gameplay.Story;

public class StoryStartMaskProcess : StoryProcess
{
	private BlackMaskHandle m_MaskHandle;

	public override void OnReset()
	{
		base.OnReset();
		m_MaskHandle = null;
	}

	protected override void OnStart(VarList args = null)
	{
		float num = ((controller.playParam.storyCfg != null) ? ((float)controller.playParam.storyCfg.coverdTime) : 0f);
		if (num <= 0f)
		{
			if (!TryCaptureActiveMask(EBlackMaskSource.StoryEnd))
			{
				TryCaptureActiveMask(EBlackMaskSource.StoryStart);
			}
			m_MaskHandle?.Close("coverdTime<=0");
			state = EStoryProcessState.Ready;
			state = EStoryProcessState.Complete;
		}
		else if (TryCaptureActiveMask(EBlackMaskSource.StoryStart))
		{
			state = EStoryProcessState.Ready;
		}
		else if (TryCaptureActiveMask(EBlackMaskSource.StoryEnd))
		{
			state = EStoryProcessState.Ready;
		}
		else
		{
			bool isSkipFadeIn = controller.playParam.param != null && !controller.playParam.param.isStartMaskFadeIn;
			BlackMaskRequest request = BlackMaskHelper.CreateStoryStart(controller.playParam.storyId, num, controller.playParam.storyCfg != null && controller.playParam.storyCfg.inBlack > 0, isBlockTime: true, isSkipFadeIn, isContinuous: false, OnFadeInCallback);
			StoryMaskEventConfigAsset.DispatchMaskEvent(controller.dataConfig, StoryMaskEventConfigAsset.EStoryTiming.StoryStart, StoryMaskEventConfigAsset.EMaskPhase.FadeInStart);
			m_MaskHandle = BlackMaskManager.Instance.Play(request);
		}
	}

	private bool TryCaptureActiveMask(EBlackMaskSource source)
	{
		m_MaskHandle = BlackMaskManager.Instance.GetActiveHandle(source);
		return m_MaskHandle != null;
	}

	private void OnFadeInCallback(bool isSuccess)
	{
		if (controller != null && state != EStoryProcessState.None && !isComplete)
		{
			if (!isSuccess)
			{
				state = EStoryProcessState.Ready;
				return;
			}
			StoryMaskEventConfigAsset.DispatchMaskEvent(controller.dataConfig, StoryMaskEventConfigAsset.EStoryTiming.StoryStart, StoryMaskEventConfigAsset.EMaskPhase.FadeInComplete);
			state = EStoryProcessState.Ready;
		}
	}

	public void FadeOut()
	{
		if (state == EStoryProcessState.Ready)
		{
			StoryMaskEventConfigAsset.DispatchMaskEvent(controller.dataConfig, StoryMaskEventConfigAsset.EStoryTiming.StoryStart, StoryMaskEventConfigAsset.EMaskPhase.FadeOutStart);
			m_MaskHandle?.Close("StoryStart FadeOut");
		}
		state = EStoryProcessState.Complete;
	}
}
