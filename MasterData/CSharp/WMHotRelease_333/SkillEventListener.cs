using System;
using System.Collections.Generic;

public class SkillEventListener : SkillComponent
{
	private Dictionary<int, Action<int, IParam>> _funcDic = new Dictionary<int, Action<int, IParam>>();

	private Dictionary<int, object> _objectDic = new Dictionary<int, object>();

	private SkillFlag _pause;

	private bool _disable;

	private List<int> _records = new List<int>();

	public void AddEventInfo(int id, Action<int, IParam> func, object obj)
	{
		_funcDic.Add(id, func);
		_objectDic.Add(id, obj);
	}

	public void AddListener(int id)
	{
		_disable = false;
		BattleEventSystem.Inst.AddEventListener(id, _funcDic.get_Item(id), _objectDic.get_Item(id));
	}

	public void RemoveListener(int id)
	{
		_disable = true;
		BattleEventSystem.Inst.RemoveEventListener(id, _funcDic.get_Item(id), _objectDic.get_Item(id));
	}

	public void RawAddListener(PerformData performData, int id)
	{
		SkillEventListenerData battleData = BattleDataPool.Inst.GetBattleData<SkillEventListenerData>();
		battleData.Init(Id, id, add: true);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}

	public void RawRemoveListener(PerformData performData, int id)
	{
		if (_pause == null || !_pause.GetFlag())
		{
			SkillEventListenerData battleData = BattleDataPool.Inst.GetBattleData<SkillEventListenerData>();
			battleData.Init(Id, id, add: false);
			battleData.PreExcute();
			performData.AppendPerform(battleData);
		}
	}

	public void Pause(PerformData performData)
	{
		foreach (KeyValuePair<int, Action<int, IParam>> item in _funcDic)
		{
			RawRemoveListener(performData, item.Key);
		}
		if (_pause == null)
		{
			_pause = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		}
		_pause.RawSetFlag(performData, value: true);
	}

	public void Continue(PerformData performData)
	{
		foreach (KeyValuePair<int, Action<int, IParam>> item in _funcDic)
		{
			RawAddListener(performData, item.Key);
		}
		if (_pause != null)
		{
			_pause.RawSetFlag(performData, value: false);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_disable = false;
		_funcDic.Clear();
		_objectDic.Clear();
		_records.Clear();
		if (_pause != null)
		{
			SkillComponentManager.Inst.ClearComponent(_pause);
			_pause = null;
		}
	}

	public override void Record()
	{
		base.Record();
		_records.Record(_disable ? 1 : 0);
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _records.Undo();
		if (num == -1)
		{
			this.RemoveUndo();
			return;
		}
		bool flag = num == 1;
		if (flag == _disable)
		{
			return;
		}
		foreach (KeyValuePair<int, Action<int, IParam>> item in _funcDic)
		{
			int key = item.Key;
			if (flag)
			{
				RemoveListener(key);
			}
			else
			{
				AddListener(key);
			}
		}
	}
}
