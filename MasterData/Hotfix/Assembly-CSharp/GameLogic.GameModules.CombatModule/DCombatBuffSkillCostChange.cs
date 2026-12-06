using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffSkillCostChange : DCombatBuff
{
	public int skillId;

	public int type;

	public float costRatio;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		skillId = _buffData.intParam[0];
		costRatio = _buffData.floatParam[0].ToFloat10000();
		type = _buffData.intParam[1];
	}
}
