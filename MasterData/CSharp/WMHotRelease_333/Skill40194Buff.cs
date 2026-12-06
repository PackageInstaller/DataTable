public class Skill40194Buff : PassiveSkillCtrl
{
	private int nomalLayer;

	private int coldAddLayer;

	private StatusData status;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		status = new StatusData(_skill.skBase.BuffData.get_Item(1));
		nomalLayer = int.Parse(_skill.skBase.SkillParameter[0]);
		coldAddLayer = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		if (GameCtrl.inst.MapInfo.climate != Climate.Frigid)
		{
			status.Layer = nomalLayer;
		}
		else
		{
			status.Layer = nomalLayer + coldAddLayer;
		}
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, status);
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
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
