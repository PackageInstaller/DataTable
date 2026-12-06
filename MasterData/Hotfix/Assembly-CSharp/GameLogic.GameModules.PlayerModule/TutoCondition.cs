using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;

namespace GameLogic.GameModules.PlayerModule;

public abstract class TutoCondition : IDisposable
{
	protected int _type;

	protected string _conditionStr;

	public int Type => _type;

	public string ConditionStr => _conditionStr;

	public abstract void Dispose();

	public abstract void Init(string in_conditionStr);

	public abstract bool IsConditionFit();

	public static TutoCondition CreateTutoCondition(int in_type, string in_conditionStr)
	{
		TutoCondition tutoCondition = null;
		if (in_conditionStr.IsNullOrEmpty())
		{
			return tutoCondition;
		}
		switch (in_type)
		{
		case 1:
			tutoCondition = new TutoCondition_playerLevel();
			break;
		case 2:
			tutoCondition = new TutoCondition_uiOpen();
			break;
		case 3:
			tutoCondition = new TutoCondition_passDungeonId();
			break;
		case 4:
			tutoCondition = new TutoCondition_mainScenePage();
			break;
		case 5:
			tutoCondition = new TutoCondition_resultUiType();
			break;
		case 6:
			tutoCondition = new TutoCondition_growUpUiPage();
			break;
		case 7:
			tutoCondition = new TutoCondition_suitEquiped();
			break;
		case 8:
			tutoCondition = new TutoCondition_rogueProgress();
			break;
		case 9:
			tutoCondition = new TutoCondition_rogueTemplate();
			break;
		case 10:
			tutoCondition = new TutoCondition_rogueTeamDie();
			break;
		case 11:
			tutoCondition = new TutoCondition_systemOpenGoto();
			break;
		case 12:
			tutoCondition = new TutoCondition_dungeonEntranceOfId();
			break;
		}
		if (tutoCondition != null)
		{
			tutoCondition._type = in_type;
			tutoCondition._conditionStr = in_conditionStr;
			tutoCondition.Init(in_conditionStr);
		}
		return tutoCondition;
	}

	protected List<VecInt2> getListOfProgressType_IntInt(string in_str, int in_type)
	{
		List<VecInt2> list = new List<VecInt2>();
		List<List<string>> list2 = in_str.ParseCommonMultiStrFromStr_cache();
		for (int i = 0; i < list2.Count; i++)
		{
			List<string> list3 = list2.get_Item(i);
			if (list3 != null && list3.Count == 3)
			{
				int result = -1;
				VecInt2 zero = VecInt2.zero;
				int.TryParse(list3.get_Item(0), out result);
				int.TryParse(list3.get_Item(1), out zero.x);
				int.TryParse(list3.get_Item(2), out zero.y);
				if (result == in_type)
				{
					list.Add(zero);
				}
			}
		}
		return list;
	}

	protected List<VecStrInt> getListOfProgressType_StrInt(string in_str, int in_type)
	{
		List<VecStrInt> list = new List<VecStrInt>();
		List<List<string>> list2 = in_str.ParseCommonMultiStrFromStr_cache();
		for (int i = 0; i < list2.Count; i++)
		{
			List<string> list3 = list2.get_Item(i);
			if (list3 != null && list3.Count == 3)
			{
				int result = -1;
				VecStrInt zero = VecStrInt.zero;
				int.TryParse(list3.get_Item(0), out result);
				zero.x = list3.get_Item(1);
				int.TryParse(list3.get_Item(2), out zero.y);
				if (result == in_type)
				{
					list.Add(zero);
				}
			}
		}
		return list;
	}
}
