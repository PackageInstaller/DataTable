using System;
using System.Collections.Generic;
using UnityEngine;

public class RetreatCtrl : IUndo
{
	private Dictionary<int, List<MapGridItemCtrl>> _npcTargets = new Dictionary<int, List<MapGridItemCtrl>>();

	private List<int> _targetsSort = new List<int>();

	private Dictionary<int, MapGridItemCtrl> _unitTargetRecord = new Dictionary<int, MapGridItemCtrl>();

	private Dictionary<int, int> _unitTargetIndexRecord = new Dictionary<int, int>();

	private List<Dictionary<string, object>> _selfRecords = new List<Dictionary<string, object>>();

	public RetreatCtrl()
	{
		UndoCtrl.inst.Add(this);
		BattleEventSystem.Inst.AddEventListener(87, OnUnitActEnd, this);
	}

	public void Destroy()
	{
		BattleEventSystem.Inst.RemoveEventListener(87, OnUnitActEnd, this);
	}

	private void OnUnitActEnd(int eventId, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (_unitTargetRecord.ContainsKey(battleUnitActEndEvtParam.dynamicId))
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitActEndEvtParam.dynamicId);
			MapGridItemCtrl mapGridItemCtrl = _unitTargetRecord.get_Item(battleUnitActEndEvtParam.dynamicId);
			if (mapGridItemCtrl.IsOccupyByUnit(unitCtrl))
			{
				_unitTargetRecord.set_Item(battleUnitActEndEvtParam.dynamicId, (MapGridItemCtrl)null);
			}
		}
	}

	public void SearchNPCTargetPoint()
	{
		foreach (KeyValuePair<int, MapGridItemCtrl> lstItem in MapGridLayout.inst.lstItems)
		{
			MapGridItemCtrl value = lstItem.Value;
			if (value.data.isNPCTargetPoint)
			{
				int num = int.Parse(value.data.GetEffectParam(GridEffect.DX37));
				if (!_npcTargets.ContainsKey(num))
				{
					_npcTargets.set_Item(num, new List<MapGridItemCtrl>());
					_targetsSort.Add(num);
				}
				_npcTargets.get_Item(num).Add(value);
			}
		}
		_targetsSort.Sort((int a, int b) => (a > b) ? 1 : ((a < b) ? (-1) : 0));
	}

	public GridVector GetNPCTargetPoint(int npcId)
	{
		try
		{
			if (_unitTargetRecord.ContainsKey(npcId) && _unitTargetRecord.get_Item(npcId) != null)
			{
				return _unitTargetRecord.get_Item(npcId).gridPos;
			}
			if (!_unitTargetRecord.ContainsKey(npcId))
			{
				_unitTargetIndexRecord.set_Item(npcId, 0);
			}
			List<MapGridItemCtrl> list = _npcTargets.get_Item(_targetsSort.get_Item(_unitTargetIndexRecord.get_Item(npcId)));
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(npcId);
			int num = int.MaxValue;
			int index = 0;
			for (int i = 0; i < list.Count; i++)
			{
				int count = GridPathHelper.FindPathIgnoreUnit(unitCtrl, unitCtrl.model.pos, list.get_Item(i).gridPos, 0).Count;
				if (num > count)
				{
					num = count;
					index = i;
				}
			}
			_unitTargetRecord.set_Item(npcId, list.get_Item(index));
			_unitTargetIndexRecord.get_Item(npcId)++;
			return _unitTargetRecord.get_Item(npcId).gridPos;
		}
		catch (Exception ex)
		{
			Debug.LogError("搜索目的地出错:" + ex.ToString());
			return UnitManager.Inst.GetUnitCtrl(npcId).model.pos;
		}
	}

	public void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _selfRecords.Undo();
		if (dictionary == null)
		{
			this.RemoveUndo();
			return;
		}
		_npcTargets = new Dictionary<int, List<MapGridItemCtrl>>(dictionary.get_Item("_npcTargets") as Dictionary<int, List<MapGridItemCtrl>>);
		_targetsSort = new List<int>(dictionary.get_Item("_targetsSort") as List<int>);
		_unitTargetRecord = new Dictionary<int, MapGridItemCtrl>(dictionary.get_Item("_unitTargetRecord") as Dictionary<int, MapGridItemCtrl>);
		_unitTargetIndexRecord = new Dictionary<int, int>(dictionary.get_Item("_unitTargetIndexRecord") as Dictionary<int, int>);
	}

	public void Record()
	{
		Dictionary<int, List<MapGridItemCtrl>> value = new Dictionary<int, List<MapGridItemCtrl>>(_npcTargets);
		List<int> value2 = new List<int>(_targetsSort);
		Dictionary<int, MapGridItemCtrl> value3 = new Dictionary<int, MapGridItemCtrl>(_unitTargetRecord);
		Dictionary<int, int> value4 = new Dictionary<int, int>(_unitTargetIndexRecord);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_npcTargets", value);
		dictionary.Add("_targetsSort", value2);
		dictionary.Add("_unitTargetRecord", value3);
		dictionary.Add("_unitTargetIndexRecord", value4);
		Dictionary<string, object> data = dictionary;
		_selfRecords.Record(data);
	}
}
