using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using GameLogic.WorldModule;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_winLioAndBreakOugi : TaskProgress
{
	public TaskProgress_winLioAndBreakOugi()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__EndConditionResult>(CallBack_EndConditionResult);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__EndConditionResult>(CallBack_EndConditionResult);
	}

	private void CallBack_EndConditionResult(bool win, int conditionFlag)
	{
		if (!win)
		{
			return;
		}
		DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
		if (dungeonContext != null && dungeonContext.GeLioOugiUseCount() > 0)
		{
			return;
		}
		DungeonContext_battleStatisticListener__monsterCreate dungeonContext_battleStatisticListener__monsterCreate = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext()?.GetMonsterCreateStatistic();
		if (dungeonContext_battleStatisticListener__monsterCreate == null || !CheckExistBoss(dungeonContext_battleStatisticListener__monsterCreate.MonsterList))
		{
			return;
		}
		foreach (KeyValuePair<int, tpInfo> item in _dictInfo)
		{
			tpInfo value = item.Value;
			if (value.Progress < value.Goal)
			{
				proto_Task_updateProgress(item.Key, value.Goal);
			}
		}
	}

	private bool CheckExistBoss(List<Character> monsters)
	{
		if (monsters != null)
		{
			for (int i = 0; i < monsters.Count; i++)
			{
				if (monsters.get_Item(i).Data != null && monsters.get_Item(i).Data.alias.LineSpliteContain_and("QinMonsterEnemy"))
				{
					return true;
				}
			}
		}
		return false;
	}
}
