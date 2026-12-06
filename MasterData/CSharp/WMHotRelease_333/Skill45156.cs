using System.Collections.Generic;

public class Skill45156 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	private SkillFlag _hasTriggerFlag;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(88, OnBeforeChangeRound, this);
		_hasTriggerFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_hasTriggerFlag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_unit.BuffContainer.AddPassiveTag(BuffTag.ImmuneSystemCrash);
		_skillEventListener.RawAddListener(performData, 88);
	}

	private void OnBeforeChangeRound(int id, IParam param)
	{
		if (_hasTriggerFlag.GetFlag())
		{
			return;
		}
		BeforeChangeRoundParam beforeChangeRoundParam = param as BeforeChangeRoundParam;
		List<MapGridItemCtrl> gridsByEffect = MapGridLayout.inst.GetGridsByEffect(GridEffect.DX51);
		MapGridItemCtrl mapGridItemCtrl = gridsByEffect.get_Item(0);
		int num = mapGridItemCtrl.gridPos.ManhattanDistanceTo(_unit.model.pos);
		if (num > 5)
		{
			return;
		}
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(_unit, 1);
		if (surroundingUnits.Count == 0)
		{
			RawOnlyPerformCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, _unit, "Passive_3", needInterceptPerform: false);
		}
		else
		{
			RawPlayTimeLineCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, _unit, surroundingUnits.get_Item(0), "Passive_3", DamageType.SkillDamage);
			foreach (BaseUnitCtrl item in surroundingUnits)
			{
				beforeChangeRoundParam.PerformData.TryAddPreviewUnit(item);
			}
			DamageCheck.GetSkillFieldDamageData(beforeChangeRoundParam.PerformData, _unit, surroundingUnits, 100, 0, _skill.ID);
			RawTimeLineFinishCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, _unit.model.dynamicId, needWaitFinish: true);
		}
		if (_unit.BuffContainer.CheckHadBuff(113))
		{
			RawRemoveBuffCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, _unit, null, 113);
		}
		RawAddBuffCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		_hasTriggerFlag.RawSetFlag(beforeChangeRoundParam.PerformData, value: true);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		_unit.BuffContainer.RemovePassiveTag(BuffTag.ImmuneSystemCrash);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		_unit.BuffContainer.AddPassiveTag(BuffTag.ImmuneSystemCrash);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 88);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
