using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffSpeedUp : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		if (_core.BindChar.ActiveModel != null)
		{
			_core.BindChar.ActiveModel.forceWalk++;
			_core.BindChar.ActiveModel.moveSpeedUpRatio += _buffData.floatParam[0].ToFloat10000();
		}
	}

	public override void Cancel()
	{
		if (_core.BindChar.ActiveModel != null)
		{
			_core.BindChar.ActiveModel.forceWalk--;
			_core.BindChar.ActiveModel.moveSpeedUpRatio -= _buffData.floatParam[0].ToFloat10000();
		}
	}
}
