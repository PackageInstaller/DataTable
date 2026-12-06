using System.Collections.Generic;
using UnityEngine;

public class Skill45028Buff : PassiveSkillCtrl
{
	private int _forcePercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_forcePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(119, OnBeforeDeadUnitDestroy, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 119);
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
		SkillIndicatorData skillRange = SkillIndicator.GetSkillRange(_unit.model, _unit.model.pos, SkillType.Attack, MapGridType.Bomb, _skill.skBase.gridRangeType, _skill.skBase.rangeGridsFilter, RangeGrids);
		List<GridVector> redPos = skillRange.GetRedPos(_unit.model.pos);
		GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
		battleData.CreateRandomBomb(_unit, redPos, "VFX_zibao_hurt2");
		data.AppendPerform(battleData);
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < skillTargets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = skillTargets.get_Item(i);
			if (!baseUnitCtrl.model.IsDead)
			{
				data.TryAddPreviewUnit(baseUnitCtrl);
				previewUnit.RefreshAttribute(_unit);
				previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
				DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, _skill.ID, string.Empty, needCheckAddAttack: true, GridVector.INVALID);
				DamagePerformData lastDamage = PerformDataTool.GetLastDamage(data, baseUnitCtrl);
				if (lastDamage != null)
				{
					lastDamage.HitEffect = "VFX_huopao_M_hurt";
				}
			}
		}
		for (int j = 0; j < skillTargets.Count; j++)
		{
			BaseUnitCtrl baseUnitCtrl2 = skillTargets.get_Item(j);
			if (!baseUnitCtrl2.model.IsDead)
			{
				DamageCheck.CheckTargetDefeat(data, baseUnitCtrl2, -1, addCheckPoint: false);
			}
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
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
