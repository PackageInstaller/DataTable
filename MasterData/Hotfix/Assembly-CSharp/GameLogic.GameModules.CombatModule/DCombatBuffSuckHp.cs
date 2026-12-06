using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffSuckHp : DCombatBuff
{
	public int ratio;

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		ratio = _buffData.intParam[0];
		ratio = ratio.Multi(GetCountBonus);
		_core.suckHpBuffs.Add(this);
	}

	public override void Cancel()
	{
		_core.suckHpBuffs.Remove(this);
	}
}
