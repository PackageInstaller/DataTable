using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleEnemyGroupBattleWaveComponent : IDungeonComponent, IClass
{
	private bool m_WaveMode;

	private bool m_IsFirstEnemyGroupSync = true;

	private bool? m_LastAppliedWaveMode;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.MultipleEnemyGroupBattleWave;
	}

	public void Init(IDungeonComponentData data)
	{
		m_WaveMode = CheckMultiBattleWave();
		if (m_WaveMode)
		{
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldEnemyGroupStateChange, OnWorldEnemyGroupStateChange);
			EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleStateChanged);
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
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldEnemyGroupStateChange, OnWorldEnemyGroupStateChange);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChanged);
		ChangeBattleWaveMode(waveMode: false);
		m_LastAppliedWaveMode = null;
		m_WaveMode = false;
		m_IsFirstEnemyGroupSync = true;
	}

	private bool CheckMultiBattleWave()
	{
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(AzurWorld.Instance.CurWorldId);
		if (worldMapsByCityId == null)
		{
			return false;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		int num = 0;
		bool flag = false;
		foreach (int item in worldMapsByCityId)
		{
			TDWorldmap data = TDWorldmapTable.GetData(item, curWorldId);
			if (data == null)
			{
				continue;
			}
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (data2 != null && (data2.objectType == 50 || data2.objectType == 53 || data2.objectType == 51))
			{
				num++;
				EnemyGroupUnit enemyGroup = WorldHelper.GetEnemyGroup(FightObjType.FOMonster, item);
				if (enemyGroup != null && enemyGroup.WorldID == AzurWorld.Instance.CurWorldId)
				{
					m_IsFirstEnemyGroupSync = false;
					flag |= enemyGroup.CurrentEnemyState == EWorldEnemyState.Battle;
				}
			}
		}
		if (num <= 1)
		{
			return false;
		}
		if (flag)
		{
			ChangeBattleWaveMode(waveMode: true);
		}
		return true;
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

	private void TryApplyInitialBattleWaveMode(int objId)
	{
		if (!m_IsFirstEnemyGroupSync || !m_WaveMode)
		{
			return;
		}
		EnemyGroupUnit enemyGroup = WorldHelper.GetEnemyGroup(FightObjType.FOMonster, objId);
		if (enemyGroup != null && enemyGroup.WorldID == AzurWorld.Instance.CurWorldId)
		{
			m_IsFirstEnemyGroupSync = false;
			if (enemyGroup.CurrentEnemyState == EWorldEnemyState.Battle)
			{
				ChangeBattleWaveMode(m_WaveMode);
			}
		}
	}

	private void OnServerDataSync(EWorldObjectEvent _, VarList args)
	{
		if (!m_WaveMode)
		{
			return;
		}
		int num = args.GetInt(0);
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(num);
		if (serverData == null)
		{
			return;
		}
		if (!serverData.complete)
		{
			TryApplyInitialBattleWaveMode(num);
			return;
		}
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(AzurWorld.Instance.CurWorldId);
		if (worldMapsByCityId == null)
		{
			return;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		foreach (int item in worldMapsByCityId)
		{
			if (item == num)
			{
				continue;
			}
			TDWorldmap data = TDWorldmapTable.GetData(item, curWorldId);
			if (data == null)
			{
				continue;
			}
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (data2 != null && (data2.objectType == 50 || data2.objectType == 53 || data2.objectType == 51))
			{
				ObjectServerData serverData2 = AzurWorld.service.map.GetServerData(item);
				if (serverData2 == null || !serverData2.complete)
				{
					return;
				}
			}
		}
		m_WaveMode = false;
		ChangeBattleWaveMode(m_WaveMode);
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
