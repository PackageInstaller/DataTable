using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffChangeElementEndureRatio : DCombatBuff
{
	public int type;

	public int changeValue;

	public float changeRatio;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		type = _buffData.intParam[0];
		changeValue = _buffData.intParam[1];
		changeRatio = _buffData.floatParam[0].ToFloat10000();
	}
}
