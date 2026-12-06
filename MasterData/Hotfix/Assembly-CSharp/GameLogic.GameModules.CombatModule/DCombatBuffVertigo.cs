namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffVertigo : DCombatBuff
{
	private bool _inStatus;

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		DCombater self = _core.Self;
		_inStatus = self.Valid && self.Alive && self.Priority < 61;
		if (_inStatus)
		{
			CommonModel activeModel = _core.BindChar.ActiveModel;
			_core.vertigo++;
			if (_core.vertigo == 1)
			{
				_core.statusParams.priority = 61;
				self.SetState(DCombatDefine.State.Status);
				activeModel.StopMove();
				activeModel.PlayAnimation(_buffData.stringParam[1], loop: false, 0.3f);
				activeModel.PlayAnimationQueue(_buffData.stringParam[0], loop: true, 0.3f);
				activeModel.ChangeDefaultActionName(_buffData.stringParam[0]);
			}
		}
	}

	public override void Cancel()
	{
		if (_inStatus)
		{
			_core.vertigo--;
			DCombater self = _core.Self;
			if (self != null && self.Valid && self.Alive && _core.vertigo == 0)
			{
				self.SetToIdle();
			}
			_inStatus = false;
		}
	}
}
