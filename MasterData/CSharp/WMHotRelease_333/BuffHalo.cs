using System.Collections.Generic;

public class BuffHalo : SkillComponent
{
	private BuffHaloCheckEnterTargetValid _checkTargetValidCallBack;

	private TargetEnterOrLeaveCommand _targetEnterCommand;

	private TargetEnterOrLeaveCommand _targetLeaveCommand;

	private List<int> _targetsInHaloId = new List<int>();

	private int _haloTargetId;

	private SkillEventListener _skillEventListener;

	private SkillFlag _isDisable;

	private List<int> _tempIdList = new List<int>();

	private List<BaseUnitCtrl> _tempNeedRemove = new List<BaseUnitCtrl>();

	private List<Dictionary<string, object>> _recordList = new List<Dictionary<string, object>>();

	public List<int> TargetsInHaloId => _targetsInHaloId;

	public void Init(BaseUnitCtrl haloTarget, BuffHaloCheckEnterTargetValid checkTargetValidCallBack, TargetEnterOrLeaveCommand targetEnterCommand, TargetEnterOrLeaveCommand targetLeaveCommand)
	{
		_haloTargetId = haloTarget.model.dynamicId;
		_checkTargetValidCallBack = checkTargetValidCallBack;
		_targetEnterCommand = targetEnterCommand;
		_targetLeaveCommand = targetLeaveCommand;
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(3, OnEventReach, this);
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
		_skillEventListener.AddEventInfo(8, OnRoleEnter, this);
		_skillEventListener.AddEventInfo(119, OnBeforeDeadUnitDestroy, this);
		_isDisable = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_isDisable.SetFlag(flag: true);
	}

	public void Excute(PerformData performData)
	{
		if (!_isDisable.GetFlag())
		{
			return;
		}
		_isDisable.RawSetFlag(performData, value: false);
		_skillEventListener.RawAddListener(performData, 3);
		_skillEventListener.RawAddListener(performData, 4);
		_skillEventListener.RawAddListener(performData, 8);
		_skillEventListener.RawAddListener(performData, 119);
		List<BaseUnitCtrl> allAliveUnitsWithoutDecoration = UnitManager.Inst.GetAllAliveUnitsWithoutDecoration();
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		for (int i = 0; i < allAliveUnitsWithoutDecoration.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitsWithoutDecoration.get_Item(i);
			if (_checkTargetValidCallBack(baseUnitCtrl, baseUnitCtrl.model.pos) && _haloTargetId != baseUnitCtrl.model.dynamicId)
			{
				BuffHaloData.UnitEnter(Id, performData, baseUnitCtrl.model.dynamicId);
				_targetEnterCommand(performData, baseUnitCtrl);
			}
		}
	}

	public void Disable(PerformData performData)
	{
		if (_isDisable.GetFlag())
		{
			return;
		}
		_isDisable.RawSetFlag(performData, value: true);
		_tempIdList.Clear();
		_tempIdList.AddRange(_targetsInHaloId);
		for (int i = 0; i < _tempIdList.Count; i++)
		{
			int dynamicId = _tempIdList.get_Item(i);
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(_tempIdList.get_Item(i));
			if (!(unitCtrl == null))
			{
				BuffHaloData.UnitLeave(Id, performData, dynamicId);
				if (_targetLeaveCommand != null)
				{
					_targetLeaveCommand(performData, unitCtrl);
				}
			}
		}
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 4);
		_skillEventListener.RawRemoveListener(performData, 8);
		_skillEventListener.RawRemoveListener(performData, 119);
	}

	public override void Clear()
	{
		base.Clear();
		_checkTargetValidCallBack = null;
		_targetEnterCommand = null;
		_targetLeaveCommand = null;
		if (_targetsInHaloId != null)
		{
			_targetsInHaloId.Clear();
		}
		_isDisable.Clear();
		SkillComponentManager.Inst.ClearComponent(_skillEventListener);
		_skillEventListener = null;
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		if (_checkTargetValidCallBack(unitCtrl, unitCtrl.model.pos))
		{
			BuffHaloData.UnitEnter(Id, battleRoleEnterEvtParam.PerformData, battleRoleEnterEvtParam.DynamicId);
			if (_targetEnterCommand != null)
			{
				_targetEnterCommand(battleRoleEnterEvtParam.PerformData, unitCtrl);
			}
		}
	}

	private void OnEventReach(int eventId, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (!battleReachGridEvtParam.isChangePos)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
		if (_haloTargetId == battleReachGridEvtParam.dynamicId)
		{
			CheckUnitInHaloUnit(battleReachGridEvtParam.PerformData);
		}
		else if (_checkTargetValidCallBack(unitCtrl, battleReachGridEvtParam.toPos))
		{
			if (!_targetsInHaloId.Contains(battleReachGridEvtParam.dynamicId))
			{
				BuffHaloData.UnitEnter(Id, battleReachGridEvtParam.PerformData, battleReachGridEvtParam.dynamicId);
				if (_targetEnterCommand != null)
				{
					_targetEnterCommand(battleReachGridEvtParam.PerformData, unitCtrl);
				}
			}
		}
		else if (_targetsInHaloId.Contains(battleReachGridEvtParam.dynamicId))
		{
			BuffHaloData.UnitLeave(Id, battleReachGridEvtParam.PerformData, battleReachGridEvtParam.dynamicId);
			if (_targetLeaveCommand != null)
			{
				_targetLeaveCommand(battleReachGridEvtParam.PerformData, unitCtrl);
			}
		}
	}

	private void OnUnitDead(int eventId, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		int victimDynamicId = battleUnitDeadEvtParam.victimDynamicId;
		if (_targetsInHaloId.Contains(victimDynamicId))
		{
			InHaloUnitDead(victimDynamicId, battleUnitDeadEvtParam.PerformData);
		}
		else if (victimDynamicId == _haloTargetId)
		{
			for (int i = 0; i < _targetsInHaloId.Count; i++)
			{
				InHaloUnitDead(_targetsInHaloId.get_Item(i), battleUnitDeadEvtParam.PerformData);
			}
		}
	}

	private void InHaloUnitDead(int id, PerformData performData)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(id);
		if (!(unitCtrl == null))
		{
			BuffHaloData.UnitLeave(Id, performData, unitCtrl.model.dynamicId);
			if (_targetLeaveCommand != null)
			{
				_targetLeaveCommand(performData, unitCtrl);
			}
		}
	}

	private void OnBeforeDeadUnitDestroy(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId == _haloTargetId)
		{
			for (int i = 0; i < _targetsInHaloId.Count; i++)
			{
				InHaloUnitDead(_targetsInHaloId.get_Item(i), battleUnitDeadEvtParam.PerformData);
			}
		}
	}

	private void CheckUnitInHaloUnit(PerformData performData)
	{
		_tempNeedRemove.Clear();
		for (int i = 0; i < _targetsInHaloId.Count; i++)
		{
			int dynamicId = _targetsInHaloId.get_Item(i);
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(dynamicId, onlyAlive: true);
			if (unitCtrl == null)
			{
				return;
			}
			if (!_checkTargetValidCallBack(unitCtrl, unitCtrl.model.pos))
			{
				_tempNeedRemove.Add(unitCtrl);
			}
		}
		for (int j = 0; j < _tempNeedRemove.Count; j++)
		{
			BaseUnitCtrl baseUnitCtrl = _tempNeedRemove.get_Item(j);
			BuffHaloData.UnitLeave(Id, performData, baseUnitCtrl.model.dynamicId);
			if (_targetLeaveCommand != null)
			{
				_targetLeaveCommand(performData, baseUnitCtrl);
			}
		}
		_tempNeedRemove.Clear();
		List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls();
		for (int k = 0; k < allAliveUnitCtrls.Count; k++)
		{
			BaseUnitCtrl baseUnitCtrl2 = allAliveUnitCtrls.get_Item(k);
			int dynamicId2 = baseUnitCtrl2.model.dynamicId;
			if (!_targetsInHaloId.Contains(dynamicId2) && dynamicId2 != _haloTargetId && _checkTargetValidCallBack(baseUnitCtrl2, baseUnitCtrl2.model.pos))
			{
				BuffHaloData.UnitEnter(Id, performData, dynamicId2);
				if (_targetEnterCommand != null)
				{
					_targetEnterCommand(performData, baseUnitCtrl2);
				}
			}
		}
	}

	public int GetUnitCountInHalo()
	{
		return _targetsInHaloId.Count;
	}

	public bool GetUnitIsInHalo(int dynamicId)
	{
		return _targetsInHaloId.Contains(dynamicId);
	}

	public void UnitEnter(int dynamicId)
	{
		_targetsInHaloId.Add(dynamicId);
	}

	public void UnitLeave(int dynamicId)
	{
		_targetsInHaloId.Remove(dynamicId);
	}

	public override void Record()
	{
		base.Record();
		List<int> list = new List<int>();
		list.AddRange(_targetsInHaloId);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("targets", list);
		Dictionary<string, object> data = dictionary;
		_recordList.Record(data);
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		Dictionary<string, object> dictionary = _recordList.Undo();
		if (dictionary == null)
		{
			this.RemoveUndo();
			return;
		}
		List<int> list = dictionary.get_Item("targets") as List<int>;
		_targetsInHaloId.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			_targetsInHaloId.Add(list.get_Item(i));
		}
	}
}
