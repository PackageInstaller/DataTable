using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;

namespace GameLogic.WorldModule;

public class DungeonContext_endConditionMonitor : IDisposable
{
	private List<DungeonContext_endCondition> _listEndCondition = new List<DungeonContext_endCondition>();

	private bool _end;

	public DungeonContext_endConditionMonitor(GameData_Dungeon in_data)
	{
		parseDungeonConditon(in_data);
		_end = false;
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__EndConditionCheck>(callBack_Signal_Dungeon__EndConditionCheck);
	}

	public void Dispose()
	{
		for (int i = 0; i < _listEndCondition.Count; i++)
		{
			_listEndCondition.get_Item(i).Dispose();
		}
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__EndConditionCheck>(callBack_Signal_Dungeon__EndConditionCheck);
	}

	public void UpdateMe()
	{
	}

	public static bool IsConditionTrue(EnumDungeonEndConditionType in_type, int in_intFlag)
	{
		DungeonEndConditionTypeAttribute attributeRefl = Misc.GetAttributeRefl<EnumDungeonEndConditionType, DungeonEndConditionTypeAttribute>(in_type.ToString());
		return (in_intFlag & attributeRefl.FlagToken) > 0;
	}

	private void parseDungeonConditon(GameData_Dungeon in_DungeonData)
	{
		if (in_DungeonData == null)
		{
			return;
		}
		DungeonContext_endCondition dungeonContext_endCondition = null;
		bool flag = false;
		if (!string.IsNullOrEmpty(in_DungeonData.endCondition))
		{
			string[] array = in_DungeonData.endCondition.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				VecIntIntStr vecIntIntStr = GLMisc.ParseVecIISFromStr_cache(array[i]);
				dungeonContext_endCondition = createEndCondition(vecIntIntStr);
				if (dungeonContext_endCondition != null)
				{
					_listEndCondition.Add(dungeonContext_endCondition);
					if (vecIntIntStr.x == 25)
					{
						flag = true;
					}
				}
			}
		}
		if (!string.IsNullOrEmpty(in_DungeonData.winCondition))
		{
			string[] array2 = in_DungeonData.winCondition.Split('|');
			for (int j = 0; j < array2.Length; j++)
			{
				VecIntIntStr in_xyz = GLMisc.ParseVecIISFromStr_cache(array2[j]);
				dungeonContext_endCondition = createEndCondition(in_xyz);
				if (dungeonContext_endCondition != null)
				{
					_listEndCondition.Add(dungeonContext_endCondition);
				}
			}
		}
		if (!string.IsNullOrEmpty(in_DungeonData.loseCondition))
		{
			string[] array3 = in_DungeonData.loseCondition.Split('|');
			for (int k = 0; k < array3.Length; k++)
			{
				VecIntIntStr in_xyz2 = GLMisc.ParseVecIISFromStr_cache(array3[k]);
				dungeonContext_endCondition = createEndCondition(in_xyz2);
				if (dungeonContext_endCondition != null)
				{
					_listEndCondition.Add(dungeonContext_endCondition);
				}
			}
		}
		if (!flag)
		{
			_listEndCondition.Add(createEndCondition(new VecIntIntStr(15, 0, string.Empty)));
		}
		_listEndCondition.Add(createEndCondition(new VecIntIntStr(18, 0, string.Empty)));
		_listEndCondition.Add(createEndCondition(new VecIntIntStr(22, 0, string.Empty)));
	}

	private DungeonContext_endCondition createEndCondition(VecIntIntStr in_xyz)
	{
		DungeonContext_endCondition dungeonContext_endCondition = null;
		if (in_xyz.x == 1)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__bossDie();
		}
		else if (in_xyz.x == 2)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__groupDie();
		}
		else if (in_xyz.x == 3)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__behaviacWin();
		}
		else if (in_xyz.x == 18)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__playerCancel();
		}
		else if (in_xyz.x == 4)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__parryNumber();
		}
		else if (in_xyz.x == 5)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__comboNumber();
		}
		else if (in_xyz.x == 6)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__floatNumber();
		}
		else if (in_xyz.x == 7)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__ougiUseNumber();
		}
		else if (in_xyz.x == 8)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__killEnemyInSec();
		}
		else if (in_xyz.x == 9)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__damageInSec();
		}
		else if (in_xyz.x == 10)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__deathCharacterNumber();
		}
		else if (in_xyz.x == 11)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__beHitNumber();
		}
		else if (in_xyz.x == 12)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__bePunchBack();
		}
		else if (in_xyz.x == 13)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__beHitByTrap();
		}
		else if (in_xyz.x == 15)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__playerDie();
		}
		else if (in_xyz.x == 20)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__redDie();
		}
		else if (in_xyz.x == 16)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__timeOut();
		}
		else if (in_xyz.x == 19)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__baseDestroy();
		}
		else if (in_xyz.x == 21)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__ddgWin();
		}
		else if (in_xyz.x == 22)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__ddgFail();
		}
		else if (in_xyz.x == 23)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__timeOk();
		}
		else if (in_xyz.x == 24)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__triggerWin();
		}
		else if (in_xyz.x == 25)
		{
			dungeonContext_endCondition = new DungeonContext_endCondition__playerDieWin();
		}
		if (dungeonContext_endCondition != null)
		{
			dungeonContext_endCondition.Init(in_xyz.y, in_xyz.z);
			dungeonContext_endCondition.ConditionType = in_xyz.x;
		}
		return dungeonContext_endCondition;
	}

	private void callBack_Signal_Dungeon__EndConditionCheck()
	{
		if (_end)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		for (int i = 0; i < _listEndCondition.Count; i++)
		{
			EnumDungeonEndConditionType conditionType = (EnumDungeonEndConditionType)_listEndCondition.get_Item(i).ConditionType;
			DungeonEndConditionTypeAttribute attributeRefl = Misc.GetAttributeRefl<EnumDungeonEndConditionType, DungeonEndConditionTypeAttribute>(conditionType.ToString());
			if (attributeRefl.IsWinCondition)
			{
				if (attributeRefl.IsEndCondition)
				{
					if (_listEndCondition.get_Item(i).IsTrue())
					{
						num3++;
						num5 |= attributeRefl.FlagToken;
					}
					continue;
				}
				num++;
				if (_listEndCondition.get_Item(i).IsTrue())
				{
					num2++;
					num5 |= attributeRefl.FlagToken;
				}
			}
			else if (_listEndCondition.get_Item(i).IsTrue())
			{
				num4++;
				num5 |= attributeRefl.FlagToken;
			}
		}
		int num6 = ((num4 > 0) ? 1 : ((num3 > 0) ? ((num2 != num) ? 1 : 2) : 0));
		if (num6 != 0 && num5 > 0)
		{
			_end = true;
			if (MonoSingleton<VGMain>.Get().MemoryLess4G)
			{
				MonoSingleton<VGMain>.Get().Purge(unloadUnusedResources: true, null);
			}
			if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null)
			{
				MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().EndConditionFlag = num5;
			}
			Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndConditionResult>()?.Invoke(num6 != 1, num5);
			Singleton<UIHpBarManager>.Get().DisableAfterWin = true;
		}
	}
}
