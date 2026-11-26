using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupLosePatienceState : EnemyGroupBaseState
{
	private bool m_HasEnemyGroupEnteredLosePatience;

	private const float LOSE_PATIENCE_FORCE_LEAVE_TIME = 45f;

	private float m_EnterTime;

	protected override void OnEnter()
	{
		m_EnterTime = TimeManager.globalTime;
		StartLosePatienceState();
		base.OnEnter();
	}

	protected override void OnLeave(bool force)
	{
		EndLosePatienceState();
		base.OnLeave(force);
	}

	public override bool CanLeave()
	{
		if (TimeManager.globalTime - m_EnterTime > 45f)
		{
			return true;
		}
		return CheckLosePatienceEnd();
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_HasEnemyGroupEnteredLosePatience)
		{
			AzurWorld.EnemyGroupMgr.OnEnemyGroupExitLosePatienceState();
			m_HasEnemyGroupEnteredLosePatience = false;
		}
	}

	private void StartLosePatienceState()
	{
		AzurWorld.EnemyGroupMgr.OnEnemyGroupEnterLosePatienceState();
		m_HasEnemyGroupEnteredLosePatience = true;
		for (int i = 0; i < BelongGroup.MaxEnemyCount; i++)
		{
			BelongGroup.GetEnemyUnitByEnemyIndex(i).StartLosePatienceBack();
		}
	}

	private void EndLosePatienceState()
	{
		BattleContext.LeaveBattleReason = ELeaveBattleReason.Normal;
		for (int i = 0; i < BelongGroup.MaxEnemyCount; i++)
		{
			BelongGroup.GetEnemyUnitByEnemyIndex(i).EndLoasePatienceBack();
		}
		if (!BelongGroup.HasMonsterType(EMonsterType.BOSS))
		{
			for (int j = 0; j < BelongGroup.MaxEnemyCount; j++)
			{
				EnemyUnit enemyUnitByEnemyIndex = BelongGroup.GetEnemyUnitByEnemyIndex(j);
				if (enemyUnitByEnemyIndex.monsterEntity != null && enemyUnitByEnemyIndex.monsterEntity.entity != null && enemyUnitByEnemyIndex.monsterEntity.entity is MonsterEntity monsterEntity)
				{
					monsterEntity.ResetMonsterState();
				}
			}
			WorldHelper.WorldEnemyReset(BelongGroup);
		}
		m_HasEnemyGroupEnteredLosePatience = false;
		AzurWorld.EnemyGroupMgr.OnEnemyGroupExitLosePatienceState();
	}

	private bool CheckLosePatienceEnd()
	{
		if (BelongGroup.IsObjectControled)
		{
			for (int i = 0; i < BelongGroup.GetMostVisibleEnemyCount(); i++)
			{
				EnemyUnit enemyUnitByEnemyIndex = BelongGroup.GetEnemyUnitByEnemyIndex(i);
				if (enemyUnitByEnemyIndex.EntityID != 0)
				{
					EntityHandle entity = EntityManager.GetEntity(enemyUnitByEnemyIndex.EntityID);
					if (entity != null && entity.entity != null && entity.entity is MonsterEntity monsterEntity && monsterEntity.data.gameplayTagContainer.HasTag("Monster.LosePatience"))
					{
						return false;
					}
				}
			}
			return true;
		}
		return false;
	}
}
