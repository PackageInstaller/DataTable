using System;
using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.BlackMask;

namespace Lens.Gameplay.Story;

public class StoryEndMaskProcess : StoryProcess
{
	private bool m_IsContinuous;

	private BlackMaskHandle m_MaskHandle;

	private float m_CloseRemainTime;

	private const float CloseMaskWaitTime = 5f;

	private float m_Timeout;

	private const float TimeoutDuration = 3f;

	private bool m_IsDoPause;

	private StoryDataConfigAsset m_DataConfig;

	public override bool waitComplete => true;

	public override void OnReset()
	{
		base.OnReset();
		m_IsContinuous = false;
		m_MaskHandle = null;
		m_CloseRemainTime = 0f;
		m_Timeout = 0f;
		DoUnPauseWhenPageMaskClose();
		m_IsDoPause = false;
	}

	protected override void OnStart(VarList args = null)
	{
		if (controller.isForceDispose)
		{
			m_MaskHandle = BlackMaskManager.Instance.GetActiveHandle(EBlackMaskSource.StoryEnd);
			m_MaskHandle?.Close("NotifyDestroyComplete");
			state = EStoryProcessState.Ready;
			state = EStoryProcessState.Complete;
			return;
		}
		m_IsContinuous = controller.playParam.isContinuous;
		m_DataConfig = controller.dataConfig;
		float num = ((controller.playParam.storyCfg != null) ? ((float)controller.playParam.storyCfg.endCover) : 0f);
		if (m_IsContinuous && num <= 0f)
		{
			num = 1000f;
		}
		if (num <= 0f)
		{
			state = EStoryProcessState.Ready;
			state = EStoryProcessState.Complete;
			return;
		}
		bool isBlockTime = true;
		if (controller.playParam.param != null && !controller.playParam.param.isPageMaskElapse)
		{
			isBlockTime = false;
		}
		else if (m_IsContinuous)
		{
			isBlockTime = false;
		}
		BlackMaskRequest request = BlackMaskHelper.CreateStoryEnd(controller.playParam.storyId, num, controller.playParam.storyCfg != null && controller.playParam.storyCfg.outBlack > 0, isBlockTime, m_IsContinuous, OnFadeInCallback, OnLoadCompleteCallBack);
		StoryMaskEventConfigAsset.DispatchMaskEvent(m_DataConfig, StoryMaskEventConfigAsset.EStoryTiming.StoryEnd, StoryMaskEventConfigAsset.EMaskPhase.FadeInStart);
		m_MaskHandle = BlackMaskManager.Instance.Play(request);
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (state == EStoryProcessState.Start)
		{
			m_Timeout += deltaTime;
			bool flag = m_MaskHandle == null || m_MaskHandle.State == EBlackMaskState.Closed || m_MaskHandle.State == EBlackMaskState.Cancelled;
			if ((m_Timeout > 3f) & flag)
			{
				state = EStoryProcessState.Ready;
				state = EStoryProcessState.Complete;
				DoUnPauseWhenPageMaskClose();
				return;
			}
		}
		if (state == EStoryProcessState.Ready && m_IsContinuous && m_CloseRemainTime > 0f)
		{
			m_CloseRemainTime -= deltaTime;
			if (m_CloseRemainTime <= 0f)
			{
				m_CloseRemainTime = 0f;
				m_MaskHandle?.Close("ContinuousCloseTimeout");
				state = EStoryProcessState.Complete;
				DoUnPauseWhenPageMaskClose();
			}
		}
	}

	private void OnFadeInCallback(bool isSuccess)
	{
		if (controller != null && state != EStoryProcessState.None && !isComplete && !TryHandleInterrupt(isSuccess))
		{
			StoryMaskEventConfigAsset.DispatchMaskEvent(m_DataConfig, StoryMaskEventConfigAsset.EStoryTiming.StoryEnd, StoryMaskEventConfigAsset.EMaskPhase.FadeInComplete);
			state = EStoryProcessState.Ready;
		}
	}

	private void OnLoadCompleteCallBack(bool isSuccess)
	{
		if (controller != null && state != EStoryProcessState.None && !isComplete && !TryHandleInterrupt(isSuccess))
		{
			if (state != EStoryProcessState.Ready)
			{
				state = EStoryProcessState.Ready;
			}
			if (m_IsContinuous)
			{
				m_CloseRemainTime = 5f;
			}
		}
	}

	public void NotifyDestroyComplete()
	{
		if (!m_IsContinuous && state == EStoryProcessState.Ready)
		{
			StoryMaskEventConfigAsset.DispatchMaskEvent(m_DataConfig, StoryMaskEventConfigAsset.EStoryTiming.StoryEnd, StoryMaskEventConfigAsset.EMaskPhase.FadeOutStart);
			BlackMaskHandle maskHandle = m_MaskHandle;
			if (maskHandle != null)
			{
				Action<bool> onClosed = OnFadeOutComplete;
				maskHandle.Close("NotifyDestroyComplete", null, onClosed);
			}
			state = EStoryProcessState.Complete;
			DoUnPauseWhenPageMaskClose();
		}
	}

	private void OnFadeOutComplete(bool isSuccess)
	{
		StoryMaskEventConfigAsset.DispatchMaskEvent(m_DataConfig, StoryMaskEventConfigAsset.EStoryTiming.StoryEnd, StoryMaskEventConfigAsset.EMaskPhase.FadeOutComplete);
		m_DataConfig = null;
	}

	private bool TryHandleInterrupt(bool isSuccess)
	{
		if (isSuccess)
		{
			return false;
		}
		if (state != EStoryProcessState.Ready)
		{
			state = EStoryProcessState.Ready;
		}
		state = EStoryProcessState.Complete;
		DoUnPauseWhenPageMaskClose();
		return true;
	}

	public void FadeOutContinuous()
	{
		if (state == EStoryProcessState.Ready && m_IsContinuous)
		{
			StoryMaskEventConfigAsset.DispatchMaskEvent(controller.dataConfig, StoryMaskEventConfigAsset.EStoryTiming.StoryEnd, StoryMaskEventConfigAsset.EMaskPhase.FadeOutStart);
			m_MaskHandle?.Close("FadeOutContinuous");
			state = EStoryProcessState.Complete;
			DoUnPauseWhenPageMaskClose();
		}
	}

	private void DoPauseWhenPageMaskOpen()
	{
		if (m_IsDoPause)
		{
			return;
		}
		m_IsDoPause = true;
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			AliveEntity entity = allEntity.GetEntity<AliveEntity>();
			if (entity.IsValid() && entity.data.aliveState == EEntityAliveState.Alive)
			{
				entity.PauseAI();
			}
		}
	}

	private void DoUnPauseWhenPageMaskClose()
	{
		if (!m_IsDoPause)
		{
			return;
		}
		m_IsDoPause = false;
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			AliveEntity entity = allEntity.GetEntity<AliveEntity>();
			if (entity.IsValid() && entity.data.aliveState == EEntityAliveState.Alive)
			{
				entity.ResumeAI();
			}
		}
	}
}
