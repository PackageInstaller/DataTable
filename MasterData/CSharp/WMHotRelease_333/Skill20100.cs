using System.Collections.Generic;

public class Skill20100 : ActiveSkillCtrl
{
	private int _skillId;

	private List<Dictionary<string, object>> _selfRecords = new List<Dictionary<string, object>>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_skillId = int.Parse(skill.skBase.SkillParameterValue[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, _unit, SkillInfo.skBase.skillPerform, DamageType.None, _phaseList);
		ReadySPGSetupComponent.PrepareSetup(data, _unit);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		ChangeActiveSkillData.RawChangeActiveSkillData(data, _unit, _unit.model.CommandSkill.ID, _skillId, refreshSkilCD: false, SkillMode.Command);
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
		ISPGMode iSPGMode = _unit.UnitAI as ISPGMode;
		SelfPropelledArtilleryMode selfPropelledArtilleryMode = (SelfPropelledArtilleryMode)int.Parse(dictionary.get_Item("SPGMode").ToString());
		if (iSPGMode.GetSPGMode() != selfPropelledArtilleryMode)
		{
			iSPGMode.SetSPGMode(selfPropelledArtilleryMode);
			_unit.view.SwitchAnimCtrl((AnimCtrollerType)int.Parse(dictionary.get_Item("AnimCtrollerType").ToString()));
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SPGMode", (int)(_unit.UnitAI as ISPGMode).GetSPGMode());
		dictionary.Add("AnimCtrollerType", (int)_unit.view.curAnimCtrlType);
		Dictionary<string, object> data = dictionary;
		_selfRecords.Record(data);
	}
}
