using System.Collections.Generic;
using UnityEngine;

public class SkillStatus382 : BaseSkillStatus
{
	public List<GridVector> TargetGrids = new List<GridVector>();

	public List<BaseUnitCtrl> Targets = new List<BaseUnitCtrl>();

	private int _oldActiveSkill = -1;

	private int _newActiveSkill = -1;

	private AnimCtrollerType _originAnimCtrlType;

	private List<GameObject> _chargeEffs = new List<GameObject>();

	private List<Transform> _skillWarningGrids;

	private List<GridVector> _skillWarningRange = new List<GridVector>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_oldActiveSkill = int.Parse(statusData.ParamFromSkill[0]);
		_newActiveSkill = int.Parse(statusData.ParamFromSkill[1]);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 85);
		List<SkillInfo> activeSkill = Target.model.ActiveSkill;
		if (activeSkill != null)
		{
			for (int i = 0; i < activeSkill.Count; i++)
			{
				if (activeSkill.get_Item(i).ID != _oldActiveSkill)
				{
					ChangeActiveSkillDisableData.RawChangeActiveSkillDisable(performData, Target, activeSkill.get_Item(i).ID, isDisable: true);
				}
			}
		}
		SkillInfo commandSkill = Target.model.CommandSkill;
		if (commandSkill != null)
		{
			ChangeActiveSkillDisableData.RawChangeActiveSkillDisable(performData, Target, commandSkill.ID, isDisable: true);
		}
		ChangeActiveSkillData.RawChangeActiveSkillData(performData, Target, _oldActiveSkill, _newActiveSkill, refreshSkilCD: false, SkillMode.Active);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 85);
		List<SkillInfo> activeSkill = Target.model.ActiveSkill;
		if (activeSkill != null)
		{
			for (int i = 0; i < activeSkill.Count; i++)
			{
				if (activeSkill.get_Item(i).ID != _oldActiveSkill)
				{
					ChangeActiveSkillDisableData.RawChangeActiveSkillDisable(performData, Target, activeSkill.get_Item(i).ID, isDisable: false);
				}
			}
		}
		SkillInfo commandSkill = Target.model.CommandSkill;
		if (commandSkill != null)
		{
			ChangeActiveSkillDisableData.RawChangeActiveSkillDisable(performData, Target, commandSkill.ID, isDisable: false);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type != PerformProcessType.Skill)
		{
			return;
		}
		BaseUnitCtrl processAttacker = battleUnitActEndAddBuff.ProcessAttacker;
		if (processAttacker.model.dynamicId == Target.model.dynamicId)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.ID == _newActiveSkill)
			{
				ChangeActiveSkillData.RawChangeActiveSkillData(battleUnitActEndAddBuff.PerformData, Target, _newActiveSkill, _oldActiveSkill, refreshSkilCD: true, SkillMode.Active);
				RawRemoveBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, null, StatusId);
			}
		}
	}

	public override void ShowUnitAddBuffEffect()
	{
		base.ShowUnitAddBuffEffect();
		for (int i = 0; i < _chargeEffs.Count; i++)
		{
			_chargeEffs.get_Item(i).SetActive(value: true);
		}
		ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(_oldActiveSkill);
		ShowWarningGrids(activeSkill.SkillInfo, show: true);
		_originAnimCtrlType = Target.view.curAnimCtrlType;
		if (activeSkill.SkillInfo.skBase.skillPerform.Contains("1"))
		{
			Target.view.SwitchAnimCtrl(AnimCtrollerType.PreWarningSkill01, immediately: true);
		}
		else
		{
			Target.view.SwitchAnimCtrl(AnimCtrollerType.PreWarningSkill02, immediately: true);
		}
	}

	public override void Destroy()
	{
		base.Destroy();
		ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(_oldActiveSkill);
		ShowWarningGrids(activeSkill.SkillInfo, show: false);
		for (int i = 0; i < _chargeEffs.Count; i++)
		{
			_chargeEffs.get_Item(i).SetActive(value: false);
		}
		_chargeEffs.Clear();
		_skillWarningRange.Clear();
		Target.view.SwitchAnimCtrl(_originAnimCtrlType, immediately: true);
	}

	private void ShowWarningGrids(SkillInfo skillInfo, bool show)
	{
		if (!show)
		{
			if (_skillWarningGrids != null)
			{
				for (int i = 0; i < _skillWarningGrids.Count; i++)
				{
					_skillWarningGrids.get_Item(i).position = Define.HIDE_POS;
					_skillWarningGrids.get_Item(i).gameObject.SetActive(value: false);
				}
			}
		}
		else
		{
			ShowWarningGrids(skillInfo, _skillWarningRange);
		}
	}

	private void ShowWarningGrids(SkillInfo skillInfo, List<GridVector> range)
	{
		range.Except(Target.model.GetOccupyGrids());
		if (_skillWarningGrids == null)
		{
			_skillWarningGrids = new List<Transform>();
		}
		Transform markGridsAnchor = MapCtrl.inst.MarkGridsAnchor;
		for (int i = 0; i < range.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(range.get_Item(i));
			if (byPos != null)
			{
				while (_skillWarningGrids.Count <= i)
				{
					GameObject gameObject = Object.Instantiate(WMResources.Load(skillInfo.skBase.warningGrid) as GameObject);
					Transform transform = gameObject.transform;
					transform.SetParent(markGridsAnchor);
					transform.localScale = Vector3.one;
					_skillWarningGrids.Add(transform);
				}
				Transform transform2 = _skillWarningGrids.get_Item(i);
				transform2.gameObject.SetActive(value: true);
				transform2.position = MapGridLayout.inst.ToWorldPosWithHeight(range.get_Item(i), offsetForZFight: true);
			}
		}
	}

	public void SetTargets(List<BaseUnitCtrl> targets)
	{
		Targets.AddRange(targets);
	}

	public void SetTargetGrids(GridVector grid)
	{
		TargetGrids.Add(grid);
	}

	public void SetChargeEffects(GameObject effect)
	{
		_chargeEffs.Add(effect);
	}

	public void SetWarningRange(List<GridVector> range)
	{
		_skillWarningRange.AddRange(range);
	}
}
