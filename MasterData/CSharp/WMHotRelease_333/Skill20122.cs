using System.Collections.Generic;

public class Skill20122 : ActiveSkillCtrl, ITrigger
{
	private const int INVALID_ID = -999;

	private int _startRound = -1;

	private bool _isActed;

	private bool _unitDelivered;

	private BaseUnitCtrl _loadUnit;

	private SkillInfo _skill20113;

	private List<Dictionary<string, object>> _selfRecords = new List<Dictionary<string, object>>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		UndoCtrl.inst.Remove(this);
		UndoCtrl.inst.Add(this, UndoPriority.High);
		int skId = int.Parse(skill.skBase.SkillParameterValue[0]);
		_skill20113 = SkillInfoManager.inst.GetSkillInfo(SkillMode.Command, skId, 0);
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
		BattleEventSystem.Inst.AddEventListener(0, OnBattleRound, this);
	}

	public override void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam = null)
	{
		if (!_unit.model.IsDead && (int)_unit.model.Hp > 0)
		{
			RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.None);
			MapGridItemCtrl mapGridItemCtrl = targets.get_Item(0);
			GridVector gridPos = mapGridItemCtrl.gridPos;
			BaseUnitCtrl loadUnit = _loadUnit;
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntValue = loadUnit.model.dynamicId;
			battleData.GridVector = gridPos;
			RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, battleData, finishOnTrigger: false);
			RawMoveCommand.CreateAndExcute(data, loadUnit, loadUnit.model.pos, gridPos, "VFX_warp02", needTimelineEvent: false, isTimelineMove: false);
			RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
			int id = SkillInfo.skBase.BuffData.get_Item(0).Id;
			if (_unit.BuffContainer.CheckHadBuff(id))
			{
				RawRemoveBuffCommand.CreateAndExcute(data, _unit, null, id);
			}
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unitDelivered = true;
		}
		UnitManager.Inst.AddUnitCtrl(_loadUnit);
		UnitManager.Inst.RemoveTempUnitCtrl(_loadUnit.model.dynamicId);
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unitDelivered = false;
		}
		UnitManager.Inst.TempRemoveUnitCtrl(_loadUnit.model.dynamicId);
		UnitManager.Inst.AddTempUnitCtrl(_loadUnit);
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 0:
		{
			BattleUnitIconCtrl iconCtrlByDynamicId = BattleUI.inst.battleUnitIconManager.GetIconCtrlByDynamicId(_loadUnit.model.dynamicId);
			if (iconCtrlByDynamicId != null)
			{
				iconCtrlByDynamicId.BeingLoadedIntoUnit = -1;
			}
			UnitManager.Inst.AddUnitCtrl(_loadUnit);
			UnitManager.Inst.RemoveTempUnitCtrl(_loadUnit.model.dynamicId);
			_loadUnit.model.UpdateOriginPosition();
			ActiveSkillCtrl activeSkillCtrl = _unit.skillCtrl.CreateActiveSkill(_skill20113);
			if (activeSkillCtrl != null)
			{
				activeSkillCtrl.Start(null);
				_unit.model.CommandSkill = _skill20113;
			}
			_loadUnit.UnitAI.SetAIEnable(isEnable: true);
			if (_startRound == RoundManager.inst.CurRound)
			{
				if (!_isActed)
				{
					_loadUnit.UnitAI.SetNotActed();
				}
			}
			else
			{
				_loadUnit.UnitAI.SetNotActed();
			}
			_loadUnit = null;
			_startRound = -1;
			_isActed = false;
			break;
		}
		case 1:
			_loadUnit = null;
			break;
		}
	}

	public void SetLoadUnitInfo(BaseUnitCtrl loadUnit)
	{
		_isActed = loadUnit.UnitAI.AlreadyActed;
		_startRound = RoundManager.inst.CurRound;
		_loadUnit = loadUnit;
		UnitManager.Inst.TempRemoveUnitCtrl(loadUnit.model.dynamicId);
		UnitManager.Inst.AddTempUnitCtrl(_loadUnit);
		BattleUnitIconCtrl iconCtrlByDynamicId = BattleUI.inst.battleUnitIconManager.GetIconCtrlByDynamicId(loadUnit.model.dynamicId);
		if (iconCtrlByDynamicId != null)
		{
			iconCtrlByDynamicId.BeingLoadedIntoUnit = _unit.model.dynamicId;
		}
	}

	public BaseUnitCtrl GetLoadUnit()
	{
		return _loadUnit;
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId == _unit.model.dynamicId)
		{
			BaseUnitCtrl loadUnit = _loadUnit;
			if (!_unitDelivered)
			{
				RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, null, finishOnTrigger: false);
				RawChangeAttributeCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, -1, loadUnit, AttributeType.IsDead, 1);
				RawUnitDeadCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, loadUnit, -1, DamageType.None, forceDead: true);
			}
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		if (!(_loadUnit == null))
		{
			BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
			RawPassiveRepairCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, _loadUnit, _unit.model.MaxHp, onlyArmor: false);
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(4, OnUnitDead, this);
		BattleEventSystem.Inst.RemoveEventListener(0, OnBattleRound, this);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	protected override void CheckAddGridBuff(PerformData data, List<MapGridItemCtrl> targets)
	{
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		Dictionary<string, object> dictionary = _selfRecords.Undo();
		if (dictionary == null)
		{
			this.RemoveUndo();
			return;
		}
		int num = int.Parse(dictionary.get_Item("loadUnitId").ToString());
		if (_loadUnit != null && num == -999)
		{
			UnitManager.Inst.AddUnitCtrl(_loadUnit);
			UnitManager.Inst.RemoveTempUnitCtrl(_loadUnit.model.dynamicId);
			_loadUnit.UnitAI.SetAIEnable(isEnable: true);
			Dictionary<string, object> dictionary2 = dictionary.get_Item("isActed") as Dictionary<string, object>;
			if (!(dictionary2.get_Item(_loadUnit.model.dynamicId.ToString()).ToString() == "1"))
			{
				_loadUnit.UnitAI.SetNotActed();
			}
			BattleUnitIconCtrl iconCtrlByDynamicId = BattleUI.inst.battleUnitIconManager.GetIconCtrlByDynamicId(_loadUnit.model.dynamicId);
			if (iconCtrlByDynamicId != null)
			{
				iconCtrlByDynamicId.BeingLoadedIntoUnit = -1;
			}
			_loadUnit = null;
			_startRound = -1;
			_isActed = false;
		}
		if (_loadUnit == null && num != -999)
		{
			_isActed = dictionary.get_Item("isActed").ToString() == "1";
			_startRound = int.Parse(dictionary.get_Item("startRound").ToString());
			int num2 = int.Parse(dictionary.get_Item("loadUnitId").ToString());
			_loadUnit = UnitManager.Inst.GetUnitCtrl(num2);
			UnitManager.Inst.TempRemoveUnitCtrl(num2);
			UnitManager.Inst.AddTempUnitCtrl(_loadUnit);
			BattleUnitIconCtrl iconCtrlByDynamicId2 = BattleUI.inst.battleUnitIconManager.GetIconCtrlByDynamicId(num2);
			if (iconCtrlByDynamicId2 != null)
			{
				iconCtrlByDynamicId2.BeingLoadedIntoUnit = _unit.model.dynamicId;
			}
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("loadUnitId", (!(_loadUnit == null)) ? _loadUnit.model.dynamicId : (-999));
		dictionary.Add("startRound", _startRound);
		Dictionary<string, object> dictionary2 = dictionary;
		if (_loadUnit == null)
		{
			List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _unit.model.dynamicId);
			Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
			foreach (BaseUnitCtrl item in allAliveUnitByTypeWithoutSelf)
			{
				dictionary3.Add(item.model.dynamicId.ToString(), item.UnitAI.AlreadyActed ? 1 : 0);
			}
			dictionary2.set_Item("isActed", (object)dictionary3);
		}
		else
		{
			dictionary2.set_Item("isActed", (object)(_loadUnit.UnitAI.AlreadyActed ? 1 : 0));
		}
		_selfRecords.Record(dictionary2);
	}
}
