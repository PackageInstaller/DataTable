using System.Collections.Generic;

public class SkillPhases : SkillPerformLogic
{
	private List<string> _phases = new List<string>();

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_phases.AddRange(performData.Phases);
	}

	public string AddPhase(List<string> phaseList)
	{
		phaseList.AddRange(_phases);
		return PerformData.NextPerform[0];
	}
}
