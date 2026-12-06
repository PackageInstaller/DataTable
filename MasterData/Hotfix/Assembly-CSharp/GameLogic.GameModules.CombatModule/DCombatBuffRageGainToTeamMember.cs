using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffRageGainToTeamMember : DCombatBuff
{
	private int _actionId;

	private float _ratio;

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		_actionId = _buffData.intParam[0];
		_ratio = _buffData.floatParam[0].ToFloat10000() * GetCountBonus;
		_core.Self.AddRpGainRatioToTeam(_actionId, _ratio);
	}

	public override void Cancel()
	{
		_core.Self.AddRpGainRatioToTeam(_actionId, -1f * _ratio);
	}
}
