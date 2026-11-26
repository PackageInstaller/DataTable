using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;

namespace Lens.Gameplay.DormProcess;

public class DormProcessEndMaskProcess : DormProcessProcess
{
	private const int CallbackType_Interrupt = 3;

	private bool m_IsContinuous;

	private float m_CloseRemainTime;

	private const float CloseMaskWaitTime = 5f;

	private float m_Timeout;

	private const float TimeoutDuration = 3f;

	private bool m_IsDoPause;

	public override bool waitComplete => true;

	public override void OnReset()
	{
		base.OnReset();
		m_IsContinuous = false;
		m_CloseRemainTime = 0f;
		m_Timeout = 0f;
		DoUnPauseWhenPageMaskClose();
		m_IsDoPause = false;
	}

	protected override void OnStart(VarList args = null)
	{
		if (controller.isForceDispose)
		{
			UIManager.Close("pageMask");
			state = EDormProcessProcessState.Ready;
			state = EDormProcessProcessState.Complete;
			return;
		}
		m_IsContinuous = false;
		int num = 0;
		if (m_IsContinuous && num <= 0)
		{
			num = 1000;
		}
		if (num > 0)
		{
			bool flag = !m_IsContinuous;
			WorldAdapter.StoryOpenPageMask(new StoryPageMaskParam
			{
				coverdTime = (float)num / 1000f,
				fadeOut = true,
				fadeIn = true,
				isNewStory = true,
				isCompleteClose = true,
				isChangeColor = false,
				fadeInCallBack = OnFadeInCallback,
				loadCompleteCallBack = OnLoadCompleteCallBack,
				isPageMaskElapse = flag
			}, killAll: true);
			if (!flag)
			{
				DoPauseWhenPageMaskOpen();
			}
		}
		else
		{
			state = EDormProcessProcessState.Ready;
			state = EDormProcessProcessState.Complete;
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (state == EDormProcessProcessState.Start)
		{
			m_Timeout += deltaTime;
			if (m_Timeout > 3f && !UIManager.IsPageShowed("pageMask"))
			{
				state = EDormProcessProcessState.Ready;
				state = EDormProcessProcessState.Complete;
				DoUnPauseWhenPageMaskClose();
				return;
			}
		}
		if (state == EDormProcessProcessState.Ready && m_IsContinuous && m_CloseRemainTime > 0f)
		{
			m_CloseRemainTime -= deltaTime;
			if (m_CloseRemainTime <= 0f)
			{
				m_CloseRemainTime = 0f;
				WorldAdapter.StoryFadeOutPageMask();
				state = EDormProcessProcessState.Complete;
				DoUnPauseWhenPageMaskClose();
			}
		}
	}

	private void OnFadeInCallback(int reason)
	{
		if (controller != null && state != EDormProcessProcessState.None && !isComplete && !TryHandleInterrupt(reason))
		{
			state = EDormProcessProcessState.Ready;
		}
	}

	private void OnLoadCompleteCallBack(int reason)
	{
		if (controller != null && state != EDormProcessProcessState.None && !isComplete && !TryHandleInterrupt(reason))
		{
			if (state != EDormProcessProcessState.Ready)
			{
				state = EDormProcessProcessState.Ready;
			}
			if (m_IsContinuous)
			{
				m_CloseRemainTime = 5f;
				return;
			}
			WorldAdapter.StoryFadeOutPageMask();
			state = EDormProcessProcessState.Complete;
			DoUnPauseWhenPageMaskClose();
		}
	}

	private bool TryHandleInterrupt(int reason)
	{
		if (reason != 3)
		{
			return false;
		}
		if (state != EDormProcessProcessState.Ready)
		{
			state = EDormProcessProcessState.Ready;
		}
		state = EDormProcessProcessState.Complete;
		DoUnPauseWhenPageMaskClose();
		return true;
	}

	public void FadeOutContinuous()
	{
		if (state == EDormProcessProcessState.Ready && m_IsContinuous)
		{
			WorldAdapter.StoryFadeOutPageMask();
			state = EDormProcessProcessState.Complete;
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
