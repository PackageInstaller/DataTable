using System.Collections.Generic;
using UnityEngine;

public class Skill45050 : PassiveSkillCtrl
{
	private int _forcePercent;

	private int _activeSkillId;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_forcePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_activeSkillId = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(119, OnBeforeDeadUnitDestroy, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 119);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnBeforeDeadUnitDestroy(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId == _dynamicId && battleUnitDeadEvtParam.casterDynamicId != _dynamicId)
		{
			if (battleUnitDeadEvtParam.PerformData == null)
			{
				Debug.LogError("死亡传入的performData为空");
			}
			else
			{
				AddPlanData(battleUnitDeadEvtParam.PerformData);
			}
		}
	}

	private void AddPlanData(PerformData data)
	{
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_activeSkillId);
		SkillIndicatorData skillRange = SkillIndicator.GetSkillRange(_unit.model, _unit.model.pos, SkillType.Attack, MapGridType.Bomb, _skill.skBase.gridRangeType, _skill.skBase.rangeGridsFilter, RangeGrids);
		List<GridVector> redPos = skillRange.GetRedPos(_unit.model.pos);
		GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
		battleData.CreateRandomBomb(_unit, redPos, "VFX_zibao_hurt2");
		data.AppendPerform(battleData);
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, activeSkill.SkillInfo.skBase, _unit.model.pos);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < skillTargets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = skillTargets.get_Item(i);
			if (!baseUnitCtrl.model.IsDead)
			{
				data.TryAddPreviewUnit(baseUnitCtrl);
				previewUnit.RefreshAttribute(_unit);
				previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
				previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(1));
				DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, _skill.ID, string.Empty, needCheckAddAttack: true, GridVector.INVALID);
				DamagePerformData lastDamage = PerformDataTool.GetLastDamage(data, baseUnitCtrl);
				if (lastDamage != null)
				{
					lastDamage.HitEffect = "VFX_huopao_M_hurt";
				}
			}
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && battleUnitActEndAddBuff.Type != PerformProcessType.Skill && battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack && _unit.model.IsOnQuicksandGrid())
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 119);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
