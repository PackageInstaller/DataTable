using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffLockHpAtRatio : DCombatBuff
{
	public long ValueHp;

	public float RatioHp;

	public bool needSetToCurrentHp;

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		if (_buffData.stringParam[0] == "CurrentHp")
		{
			needSetToCurrentHp = true;
		}
		ValueHp = _buffData.intParam[0];
		RatioHp = _buffData.floatParam[0].ToFloat10000();
		_core.lockHpAtRatioBuffs.Add(this);
	}

	public override void Cancel()
	{
		_core.lockHpAtRatioBuffs.Remove(this);
	}
}
