using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Azur.Gameplay.Abyss;

public class AbyssLevelUnit : AzurUnit
{
	private AbyssTargetComponent m_TargetComponent;

	public AbyssLevelData abyssLevelData;

	protected AbyssManager m_AbyssMgr => AzurWorld.abyssMgr;

	protected override void OnCreate(VarList varList = null)
	{
		AddComponent<AbyssWorldMapComponent>();
		m_TargetComponent = AddComponent<AbyssTargetComponent>();
		AddComponent<AbyssGraphComponent>();
		AddComponent<AbyssTimerComponent>();
		AddComponent<AbyssStoryComponent>();
		AddComponent<AbyssSkillInputIgnoreComponent>();
	}

	protected override void OnDispose(VarList varList = null)
	{
		abyssLevelData = default;
		m_TargetComponent = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
	}

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		AbyssEnemyGroupBattleWaveComponent abyssEnemyGroupBattleWaveComponent;
		if (!waveMode)
		{
			abyssEnemyGroupBattleWaveComponent = GetComponent<AbyssEnemyGroupBattleWaveComponent>();
			if (abyssEnemyGroupBattleWaveComponent == null)
			{
				return;
			}
		}
		else
		{
			abyssEnemyGroupBattleWaveComponent = AddComponent<AbyssEnemyGroupBattleWaveComponent>();
		}
		abyssEnemyGroupBattleWaveComponent.SetWaveMode(waveMode);
	}

	public void ServerInfoSync(AbyssGlobalData info)
	{
		if (info.currentDungeonId != 0 && abyssLevelData.dungeonId != info.currentDungeonId)
		{
			abyssLevelData.dungeonId = info.currentDungeonId;
			abyssLevelData.limitTime = 0;
			SetDungeonLimitTime(info.totalBattleTime);
		}
		if (info.levelId != 0 && abyssLevelData.levelId != info.levelId)
		{
			abyssLevelData.levelId = info.levelId;
			m_TargetComponent.SetDungeonChallenge();
		}
		m_TargetComponent.RefreshChallengeByServer(info.task1Status, info.task2Status, info.task3Status);
	}

	public void ServerInfoSync(SCAbyssDungeonInfoSync info)
	{
		if (info != null)
		{
			if (info.ShouldSerializeDungeonId() && info.dungeonId != 0 && abyssLevelData.dungeonId != (int)info.dungeonId)
			{
				abyssLevelData.dungeonId = (int)info.dungeonId;
				abyssLevelData.limitTime = 0;
				SetDungeonLimitTime(info.totalBattleTime);
			}
			if (info.ShouldSerializeAbyssLevel() && info.abyssLevel != 0 && abyssLevelData.levelId != (int)info.abyssLevel)
			{
				abyssLevelData.levelId = (int)info.abyssLevel;
				m_TargetComponent.SetDungeonChallenge();
			}
			m_TargetComponent.RefreshChallengeByServer(info.taskTagsLists);
		}
	}

	public void ServerEndInfoSync(SCAbyssDungeonEndSync info)
	{
		if (info != null)
		{
			m_TargetComponent?.RefreshChallengeByServer(info.taskTagsLists);
		}
	}

	private void SetDungeonLimitTime(uint totalBattleTime)
	{
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(abyssLevelData.dungeonId);
		if (data == null)
		{
			MJLog.LogError("[深渊关卡] 找不到副本表. id:{0}", abyssLevelData.dungeonId, ELogModule.Abyss);
			return;
		}
		List<List<int>> failConditionList = data.GetFailConditionList();
		if (failConditionList == null || failConditionList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < failConditionList.Count; i++)
		{
			List<int> list = failConditionList.get_Item(i);
			if (list != null && list.Count >= 2 && list.get_Item(0) == 2901)
			{
				int num = list.get_Item(1) - (int)totalBattleTime;
				if (num > 0)
				{
					abyssLevelData.limitTime = num;
				}
				break;
			}
		}
	}
}
