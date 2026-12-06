using System.Collections.Generic;

public class Skill40012Buff : PassiveSkillCtrl
{
	private List<int> PositiveStatusList = new List<int>();

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		GetAllPositiveStatus();
		_skillEventListener.RawAddListener(performData, 0);
	}

	private void OnBattleRound(int id, IParam param)
	{
		if (RoundManager.inst.CurRound % 2 != 0)
		{
			BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
			AddStatus(battleRoundEvtParam, Switch(RandomSkill(battleRoundEvtParam.PerformData)));
		}
	}

	private void GetAllPositiveStatus()
	{
		for (int i = 0; i < _skill.skBase.SkillParameter.Length; i++)
		{
			int item = int.Parse(_skill.skBase.SkillParameter[i]);
			PositiveStatusList.Add(item);
		}
	}

	private int RandomSkill(PerformData data)
	{
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
		return probabilityTriggerData.GetRandomInt(1, 7);
	}

	private int Switch(int number)
	{
		switch (number)
		{
		case 6:
			return 3;
		case 5:
			return 2;
		case 3:
		case 4:
			return 1;
		default:
			return 0;
		}
	}

	private void AddStatus(BattleRoundEvtParam data, int count)
	{
		List<int> range = PositiveStatusList.GetRange(0, PositiveStatusList.Count);
		for (int i = 0; i < count; i++)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data.PerformData);
			int randomInt = probabilityTriggerData.GetRandomInt(0, range.Count);
			StatusData statusData = StatusData.CreateDefault();
			statusData.Id = range.get_Item(randomInt);
			statusData.Duration = _skill.skBase.Duration;
			RawAddBuffCommand.CreateAndExcute(data.PerformData, _unit, _unit, statusData);
			range.RemoveAt(randomInt);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 0);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		PositiveStatusList.Clear();
		_skillEventListener.Clear();
	}
}
