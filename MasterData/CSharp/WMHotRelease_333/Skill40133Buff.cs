using System.Collections.Generic;

public class Skill40133Buff : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventBurnStatusTag);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
	}

	private void OnUnitHPAndArmorChange(int eventId, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId != _dynamicId || unitHpAndArmorChangeEvtParam.NewArmor == unitHpAndArmorChangeEvtParam.OldArmor || unitHpAndArmorChangeEvtParam.OldArmor <= 0 || unitHpAndArmorChangeEvtParam.NewArmor > 0)
		{
			return;
		}
		List<BaseSkillStatus> isPositiveStatus = _unit.BuffContainer.GetIsPositiveStatus(isPositive: false);
		if (isPositiveStatus != null && isPositiveStatus.Count > 0)
		{
			for (int i = 0; i < isPositiveStatus.Count; i++)
			{
				if (isPositiveStatus.get_Item(i).GetCanDisperse())
				{
					RawRemoveBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, null, isPositiveStatus.get_Item(i).StatusId);
				}
			}
		}
		RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		_unit.BuffContainer.RemovePassiveTag(BuffTag.PreventBurnStatusTag);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventBurnStatusTag);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 1);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
