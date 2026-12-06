using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_winGoldenPrincessAndMissFlower : TaskProgress
{
	private int _createCount;

	public TaskProgress_winGoldenPrincessAndMissFlower()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__StartBuff>(sig_Flush_Buff_Start);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__EndConditionResult>(CallBack_EndConditionResult);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__StartBuff>(sig_Flush_Buff_Start);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__EndConditionResult>(CallBack_EndConditionResult);
	}

	private void sig_Flush_Buff_Start(DCombater dc, int id, GameData_Buff buff)
	{
		if (dc != null && !(dc.BindChar == null) && buff != null && buff.ID == 60051403)
		{
			_createCount++;
		}
	}

	private void CallBack_EndConditionResult(bool win, int conditionFlag)
	{
		if (!win || _createCount > 0)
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
				if (monsters.get_Item(i).Data != null && monsters.get_Item(i).Data.alias.LineSpliteContain_and("GoldenPrincessDark"))
				{
					return true;
				}
			}
		}
		return false;
	}
}
