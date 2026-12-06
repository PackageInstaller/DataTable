using System.Collections.Generic;

public class WarningFieldStatusBase : BaseSkillStatus, IWarningBuff, ICounter
{
	protected int _warningCount;

	protected int _forcePercent;

	protected Dictionary<int, int> _curCoundAttackedInfo = new Dictionary<int, int>();

	private List<Dictionary<string, object>> _records = new List<Dictionary<string, object>>();

	protected override void OnUnitActEnd()
	{
		base.OnUnitActEnd();
		_curCoundAttackedInfo.Clear();
	}

	public void RecordAttackUnit(int dynamicId)
	{
		if (_curCoundAttackedInfo.ContainsKey(dynamicId))
		{
			_curCoundAttackedInfo.get_Item(dynamicId)++;
		}
		else
		{
			_curCoundAttackedInfo.Add(dynamicId, 1);
		}
	}

	public void RemoveAttackUnit(int dynamicId)
	{
		if (_curCoundAttackedInfo.ContainsKey(dynamicId))
		{
			_curCoundAttackedInfo.get_Item(dynamicId)--;
			if (_curCoundAttackedInfo.get_Item(dynamicId) == 0)
			{
				_curCoundAttackedInfo.Remove(dynamicId);
			}
		}
	}

	public void ChangeCount(int num)
	{
		_warningCount += num;
	}

	public void RevertCount(int num)
	{
		_warningCount -= num;
	}

	public int CurrentCount()
	{
		return _warningCount;
	}

	public void SetForcePercent(int value)
	{
		_forcePercent = value;
	}

	protected AnimCtrollerType GetWarningAnimCtrlType(string skillPerformStr)
	{
		if (skillPerformStr.Contains("_2"))
		{
			return AnimCtrollerType.Normal_Ready_Skill02;
		}
		return AnimCtrollerType.Normal_Ready_Skill01;
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		Dictionary<string, object> dictionary = _records.Undo();
		if (dictionary == null)
		{
			return;
		}
		_warningCount = int.Parse(dictionary.get_Item("_warningCount").ToString());
		_forcePercent = int.Parse(dictionary.get_Item("_forcePercent").ToString());
		Dictionary<int, int> dictionary2 = dictionary.get_Item("_curCoundAttackedInfo") as Dictionary<int, int>;
		_curCoundAttackedInfo.Clear();
		foreach (KeyValuePair<int, int> item in dictionary2)
		{
			_curCoundAttackedInfo.Add(item.Key, item.Value);
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in _curCoundAttackedInfo)
		{
			dictionary.Add(item.Key, item.Value);
		}
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		dictionary2.Add("_warningCount", _warningCount);
		dictionary2.Add("_forcePercent", _forcePercent);
		dictionary2.Add("_curCoundAttackedInfo", dictionary);
		Dictionary<string, object> data = dictionary2;
		_records.Record(data);
	}
}
