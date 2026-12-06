using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PreWarningSkillCtrl : ActiveSkillCtrl
{
	protected bool _isWarning;

	public ShowWarningGridsData _showWarningGridsData;

	private AnimCtrollerType _originAnimCtrlType;

	public bool isWarning
	{
		[CompilerGenerated]
		get
		{
			return _isWarning;
		}
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		if (!_isWarning)
		{
			_showWarningGridsData = ShowWarningGridsData.RawShowWarningGridsData(data, _unit, SkillInfo, this);
		}
	}

	public override void SkillEnterCD(PerformData performData)
	{
		if (_isWarning)
		{
			base.SkillEnterCD(performData);
		}
	}

	protected virtual void OnTriggerSkill()
	{
		_isWarning = !_isWarning;
		_unit.skillCtrl.NotifySkillWithWarning(SkillInfo, _isWarning);
		if (_isWarning)
		{
			_originAnimCtrlType = _unit.view.curAnimCtrlType;
			if (base.GetTimelineName(SkillInfo).Contains("1"))
			{
				_unit.view.SwitchAnimCtrl(AnimCtrollerType.PreWarningSkill01, immediately: true);
			}
			else
			{
				_unit.view.SwitchAnimCtrl(AnimCtrollerType.PreWarningSkill02, immediately: true);
			}
		}
		else
		{
			_showWarningGridsData.ShowWarningGrids(show: false);
			_unit.view.SwitchAnimCtrl(_originAnimCtrlType, immediately: true);
		}
	}

	protected override string GetTimelineName(SkillInfo skillInfo)
	{
		string text = base.GetTimelineName(skillInfo);
		if (_isWarning)
		{
			text += "a";
		}
		return text;
	}

	public virtual List<GridVector> CalcWarningGrids()
	{
		BaseUnitModel model = _unit.model;
		SkillIndicatorData skillRange = SkillIndicator.GetSkillRange(model, SkillInfo.skBase, model.OriginPos);
		return skillRange.GetRedPos(model.OriginPos);
	}

	protected override void CheckAddGridBuff(PerformData data, List<MapGridItemCtrl> targets)
	{
		if (_isWarning)
		{
			base.CheckAddGridBuff(data, targets);
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		if (_isWarning)
		{
			base.CheckAddBuff(data, targets);
		}
	}

	protected GameObject CreateChargeEff(string effectName, string anchorName)
	{
		return Common.AddChild(EffectAnchorUtils.GetAnchorByName(anchorName, _unit.view.spine.transform), "Effect/RoleEffects/" + effectName).gameObject;
	}

	public override void Clear()
	{
		base.Clear();
		if (_showWarningGridsData != null)
		{
			_showWarningGridsData.ShowWarningGrids(show: false);
		}
	}
}
