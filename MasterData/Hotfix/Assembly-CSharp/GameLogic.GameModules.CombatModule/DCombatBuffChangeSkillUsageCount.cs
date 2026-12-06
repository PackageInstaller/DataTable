namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffChangeSkillUsageCount : DCombatBuff
{
	private string _skillAlias = "";

	private int _changeBonus;

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		_skillAlias = _buffData.stringParam[0];
		_changeBonus = _buffData.intParam[1];
		_core.Self.SetSkillUsageCountBonus(_skillAlias, _changeBonus);
	}

	public override void Cancel()
	{
		_core.Self.SetSkillUsageCountBonus(_skillAlias, -1 * _changeBonus);
	}
}
