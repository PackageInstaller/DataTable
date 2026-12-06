namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffTutorialBattle : DCombatBuff
{
	public enum EnumTutorialBuffId
	{
		ElementEndure = 1,
		AttackImmu
	}

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		TutorialBuffId = _buffData.intParam[0];
	}
}
