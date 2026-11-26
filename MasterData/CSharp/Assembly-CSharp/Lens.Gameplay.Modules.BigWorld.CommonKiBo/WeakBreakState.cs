using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Common;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class WeakBreakState : BaseState
{
	private MyFloat m_weakTime;

	private MyFloat m_weakEndTime;

	private bool m_startRecovery;

	private float m_clipLenghth;

	public override void OnUpdate()
	{
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		if (time >= m_clipLenghth)
		{
			return true;
		}
		return false;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.WeakBreak);
		base.Leave(toStateId);
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	protected override void EnterBreakPose()
	{
		m_clipLenghth = 0f;
		ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.WeakBreak);
	}

	protected override void EnterDefaultPose()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.inWeakState && !m_entity.GetEntity<AliveEntity>().data.controlProperty.inLittleWeakState)
		{
			EnterBreakPose();
			return;
		}
		if (m_data.skillSyncInfo.skillState != ESkillStateType.None)
		{
			using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
			skillStopTransmitArgs.stopNormalAttack = true;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		}
		m_entity.GetEntity<AliveEntity>().state.SetPose(EFsmPoseType.Break);
		string stateName = "Break_Start";
		switch (m_data.controlProperty.currentMoveType)
		{
		case ControlProperty.EMoveType.Ground:
			stateName = "Break_Start";
			break;
		case ControlProperty.EMoveType.Air:
			stateName = "Break_Start_Air";
			break;
		case ControlProperty.EMoveType.WaterSurface:
			stateName = "Break_Start_Water";
			break;
		}
		m_data.animator.Play(stateName);
		m_clipLenghth = m_data.animator.GetStateLength(stateName) ?? 1f;
		(EntityManager.ControllingEntity?.entity)?.Transmit(ETransmitType.WeakBreak, null);
		m_startRecovery = false;
		ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.WeakBreak);
		WeakBreakSlow();
		SoundPlay();
	}

	private void SoundPlay()
	{
		if (m_entity.GetEntity<AliveEntity>().data.entityType != EEntityType.Monster)
		{
			return;
		}
		TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(m_entity.GetEntity<AliveEntity>().data.configId);
		if (!(data == null))
		{
			if (data.enemyType == 1)
			{
				MediaPackUtility.CustomMediaPackPlay(m_entity, EMediaPackBattleEvent.BossBreak);
			}
			else
			{
				MediaPackUtility.CustomMediaPackPlay(m_entity, EMediaPackBattleEvent.EliteMonsterBreak);
			}
		}
	}

	private void WeakBreakSlow()
	{
		if (m_entity.GetEntity<AliveEntity>() is MonsterEntity monsterEntity && !AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			if (monsterEntity.data.monsterType == EMonsterType.BOSS)
			{
				TimeScaleManager.SetGlobalTimeScaleCurve(BattleConfigManager.Data.breakBossSlowCurve, (float)BattleConfigManager.Data.breakBossSlowTime * 0.001f, TimeScalePriority.Break, ECampTypeFilter.ALL, EEntityTypeFilter.Alive, 0f, syncCameraTimeScale: true);
			}
			else
			{
				TimeScaleManager.SetGlobalTimeScaleCurve(BattleConfigManager.Data.breakEliteSlowCurve, (float)BattleConfigManager.Data.breakEliteSlowTime * 0.001f, TimeScalePriority.Break, ECampTypeFilter.ALL, EEntityTypeFilter.Alive, 0f, syncCameraTimeScale: true);
			}
		}
	}
}
