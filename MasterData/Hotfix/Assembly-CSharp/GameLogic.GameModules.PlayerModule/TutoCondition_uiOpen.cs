using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;
using GameLogic.UI;

namespace GameLogic.GameModules.PlayerModule;

public class TutoCondition_uiOpen : TutoCondition
{
	private Dictionary<string, int> _listCond = new Dictionary<string, int>();

	public override void Dispose()
	{
	}

	public override void Init(string in_conditionStr)
	{
		if (!in_conditionStr.IsNullOrEmpty())
		{
			_listCond.Clear();
			List<VecStrInt> listOfProgressType_StrInt = getListOfProgressType_StrInt(in_conditionStr, _type);
			for (int i = 0; i < listOfProgressType_StrInt.Count; i++)
			{
				_listCond.Add(listOfProgressType_StrInt.get_Item(i).x, listOfProgressType_StrInt.get_Item(i).y);
			}
		}
	}

	public override bool IsConditionFit()
	{
		if (!MonoSingleton<UIMgr>.Valid())
		{
			return false;
		}
		foreach (KeyValuePair<string, int> item in _listCond)
		{
			string key = item.Key;
			bool flag = item.Value == 1;
			UIBase uI = MonoSingleton<UIMgr>.Get().GetUI<UIBase>(key);
			if (flag)
			{
				if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(key) || uI == null || uI.InAnim)
				{
					return false;
				}
			}
			else if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(key))
			{
				return false;
			}
		}
		return true;
	}
}
