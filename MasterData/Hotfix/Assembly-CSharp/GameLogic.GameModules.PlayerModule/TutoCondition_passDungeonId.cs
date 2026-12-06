using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;
using GameLogic.UI;

namespace GameLogic.GameModules.PlayerModule;

public class TutoCondition_passDungeonId : TutoCondition
{
	private class DungeonPassCondition
	{
		public List<int> ListDungeonIdOr = new List<int>();

		public bool IsPass;
	}

	private List<DungeonPassCondition> _listCond = new List<DungeonPassCondition>();

	public override void Dispose()
	{
	}

	public override void Init(string in_conditionStr)
	{
		if (in_conditionStr.IsNullOrEmpty())
		{
			return;
		}
		_listCond.Clear();
		List<VecStrInt> listOfProgressType_StrInt = getListOfProgressType_StrInt(in_conditionStr, _type);
		for (int i = 0; i < listOfProgressType_StrInt.Count; i++)
		{
			DungeonPassCondition dungeonPassCondition = new DungeonPassCondition();
			string[] array = listOfProgressType_StrInt.get_Item(i).x.Split('^');
			for (int j = 0; j < array.Length; j++)
			{
				dungeonPassCondition.ListDungeonIdOr.Add(array[j].ToInt());
			}
			dungeonPassCondition.IsPass = listOfProgressType_StrInt.get_Item(i).y == 1;
			_listCond.Add(dungeonPassCondition);
		}
	}

	public override bool IsConditionFit()
	{
		if (!MonoSingleton<UIMgr>.Valid())
		{
			return false;
		}
		for (int i = 0; i < _listCond.Count; i++)
		{
			bool flag = false;
			DungeonPassCondition dungeonPassCondition = _listCond.get_Item(i);
			for (int j = 0; j < dungeonPassCondition.ListDungeonIdOr.Count; j++)
			{
				if (Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonPassCondition.ListDungeonIdOr.get_Item(j)) == dungeonPassCondition.IsPass)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}
}
