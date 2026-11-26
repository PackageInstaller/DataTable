using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.Dungeon;

public class DungeonEnemyGroupBattleWaveComponent : IDungeonComponent, IClass
{
	private bool m_WaveMode;

	private bool? m_LastAppliedWaveMode;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.EnemyGroupBattleWave;
	}

	public void Init(IDungeonComponentData data)
	{
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldEnemyGroupStateChange, OnWorldEnemyGroupStateChange);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldEnemyGroupStateChange, OnWorldEnemyGroupStateChange);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChanged);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleStateChanged);
	}

	public void SetWaveMode(bool waveMode)
	{
		if (m_WaveMode != waveMode)
		{
			m_LastAppliedWaveMode = null;
		}
		m_WaveMode = waveMode;
		if (!m_WaveMode)
		{
			ChangeBattleWaveMode(m_WaveMode);
		}
	}

	public void Execute(IDungeonComponentData data)
	{
	}

	public void Refresh(IDungeonComponentData data)
	{
	}

	public void Update(float deltaTime)
	{
	}

	public void Stop()
	{
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldEnemyGroupStateChange, OnWorldEnemyGroupStateChange);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChanged);
		ChangeBattleWaveMode(waveMode: false);
		m_LastAppliedWaveMode = null;
		m_WaveMode = false;
	}

	private void ChangeBattleWaveMode(bool waveMode)
	{
		if (BattleManager.battleNormalCenter == null || (m_LastAppliedWaveMode.HasValue && m_LastAppliedWaveMode.Value == waveMode))
		{
			return;
		}
		if (waveMode)
		{
			if (BattleManager.battleNormalCenter.dependentMonsterEnd)
			{
				BattleManager.battleNormalCenter.SetDependentMonster(dependentMonsterEnd: false);
			}
		}
		else if (!BattleManager.battleNormalCenter.dependentMonsterEnd)
		{
			BattleManager.battleNormalCenter.SetDependentMonster(dependentMonsterEnd: true);
		}
		m_LastAppliedWaveMode = waveMode;
	}

	private void OnWorldEnemyGroupStateChange(EWorldObjectEvent _, VarList args)
	{
		int objId = args.GetInt(0);
		EWorldEnemyState eWorldEnemyState = (EWorldEnemyState)args.GetInt(1);
		EnemyGroupUnit enemyGroup = WorldHelper.GetEnemyGroup((FightObjType)args.GetInt(3), objId);
		if (enemyGroup == null || enemyGroup.WorldID != AzurWorld.Instance.CurWorldId)
		{
			return;
		}
		switch (eWorldEnemyState)
		{
		case EWorldEnemyState.EnteringBattle:
			ChangeBattleWaveMode(m_WaveMode);
			break;
		case EWorldEnemyState.LeavingBattle:
			if (((enemyGroup.BattleContext != null) ? enemyGroup.BattleContext.LeaveBattleReason : ELeaveBattleReason.Normal) == ELeaveBattleReason.MonsterLosePatience)
			{
				ChangeBattleWaveMode(waveMode: false);
			}
			break;
		}
	}

	private void OnBattleStateChanged(EBattleEvents battleEvent, VarList args)
	{
		if (battleEvent == EBattleEvents.BattleStateChange && args != null && args.GetInt(3) == 0 && args.GetInt(1) == 3)
		{
			ChangeBattleWaveMode(waveMode: false);
		}
	}
}
