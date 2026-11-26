using System.Collections.Generic;

namespace Azur.Gameplay.KiboDuelArena;

public class FsmComponent : BaseComponent
{
	private Dictionary<EKiboDuelStageType, IKiboDuelStage> m_Stages;

	private IKiboDuelStage m_CurrentStage;

	public EKiboDuelStageType CurrentStageType => m_CurrentStage?.StageType ?? EKiboDuelStageType.None;

	protected override void OnCreate()
	{
		m_Stages = new Dictionary<EKiboDuelStageType, IKiboDuelStage>
		{
			{
				EKiboDuelStageType.Init,
				new InitStage()
			},
			{
				EKiboDuelStageType.Start,
				new StartStage()
			},
			{
				EKiboDuelStageType.FirstKiboPick,
				new FirstKiboPickStage()
			},
			{
				EKiboDuelStageType.Battle,
				new BattleStage()
			},
			{
				EKiboDuelStageType.Settle,
				new SettleStage()
			},
			{
				EKiboDuelStageType.Story,
				new StoryStage()
			},
			{
				EKiboDuelStageType.Exit,
				new ExitStage()
			}
		};
		TransitionToStage(EKiboDuelStageType.Init);
		IsPreLoadEnd = true;
	}

	protected override void OnDispose()
	{
		if (m_CurrentStage != null && m_CurrentStage.IsRunning)
		{
			m_CurrentStage.OnExit();
		}
		m_Stages?.Clear();
		m_Stages = null;
		m_CurrentStage = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_CurrentStage != null)
		{
			m_CurrentStage.OnUpdate(deltaTime);
		}
	}

	public void TransitionToStage(EKiboDuelStageType stageType)
	{
		if ((m_CurrentStage == null || m_CurrentStage.StageType != stageType) && m_Stages.TryGetValue(stageType, out var value))
		{
			if (m_CurrentStage != null && m_CurrentStage.IsRunning)
			{
				m_CurrentStage.OnExit();
			}
			m_CurrentStage = value;
			m_Data.currentStage = value.StageType;
			m_CurrentStage.OnEnter();
		}
	}

	public void TransitionToNextStage()
	{
		if (m_CurrentStage != null)
		{
			EKiboDuelStageType nextStageType = GetNextStageType(m_CurrentStage.StageType);
			if (nextStageType != m_CurrentStage.StageType)
			{
				TransitionToStage(nextStageType);
			}
		}
	}

	public EKiboDuelStageType GetNextStageType(EKiboDuelStageType currentStage)
	{
		return currentStage switch
		{
			EKiboDuelStageType.Init => EKiboDuelStageType.Start, 
			EKiboDuelStageType.Start => EKiboDuelStageType.FirstKiboPick, 
			EKiboDuelStageType.FirstKiboPick => EKiboDuelStageType.Battle, 
			EKiboDuelStageType.Battle => EKiboDuelStageType.Settle, 
			_ => currentStage, 
		};
	}

	public IKiboDuelStage GetCurrentStage()
	{
		return m_CurrentStage;
	}

	public IKiboDuelStage GetStage(EKiboDuelStageType stageType)
	{
		m_Stages.TryGetValue(stageType, out var value);
		return value;
	}
}
