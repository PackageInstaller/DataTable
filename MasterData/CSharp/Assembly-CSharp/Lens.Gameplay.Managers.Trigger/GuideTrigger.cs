using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Managers.Trigger;

public abstract class GuideTrigger : IGuideTrigger, IEventCondition
{
	private GuideTriggerParams _guideTriggerParams = new GuideTriggerParams();

	public abstract int TriggerID { get; }

	public abstract bool Check(object eventPar, string cfgData);

	public abstract void RegEvent();

	public abstract void UnRegEvent();

	public TDGuideCondition GetTableData(int id)
	{
		return TDBaseTable<TDGuideConditionTable, TDGuideCondition, int>.GetData(id);
	}

	protected void TryTriggerGuideByParams(object evetPar)
	{
		_guideTriggerParams.guideParams.Clear();
		_guideTriggerParams.AddParam(TriggerID, evetPar);
		LuaShitManager.GuideManager.DoAction("tryTriggerGuideByParams", _guideTriggerParams.ToLuaTable());
	}

	protected bool TryParseInt(string cfgPar, out int v)
	{
		return int.TryParse(cfgPar, out v);
	}

	public List<int> TryParseListInt(string par)
	{
		List<int> list = new List<int>();
		if (string.IsNullOrEmpty(par))
		{
			return list;
		}
		string[] array = par.Split('|');
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(int.TryParse(text, out var result) ? result : 0);
			}
		}
		return list;
	}
}
