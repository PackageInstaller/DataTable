using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffConstFloatHit : DCombatBuff
{
	private string _floatUpActionName;

	private bool _inStatus;

	protected override void Start()
	{
		Singleton<SignalManager>.Get().Find<Signal_Combat__FloatBuffStart>()?.Invoke(_core.Self);
	}

	protected override void Update()
	{
		base.Update();
		if (_inStatus && !_core.BindChar.ActiveModel.InAction(_floatUpActionName))
		{
			_inStatus = false;
			_core.Self.SetState(DCombatDefine.State.Hit);
		}
	}

	protected override void Trigger()
	{
		_core.constFloatHit = true;
		_floatUpActionName = _buffData.stringParam[0];
		DCombater self = _core.Self;
		_inStatus = self.Valid && self.Alive && self.Priority < 62;
		if (_inStatus)
		{
			_core.BindChar.ActiveModel.StopMove(withAction: false);
			_core.BindChar.ActiveModel.PlayAnimation(_floatUpActionName);
			_core.statusParams.priority = 62;
			self.SetState(DCombatDefine.State.Status);
		}
	}

	public override void Cancel()
	{
		_inStatus = false;
		_floatUpActionName = string.Empty;
		_core.constFloatHit = false;
		Singleton<SignalManager>.Get().Find<Signal_Combat__FloatBuffFinish>()?.Invoke(_core.Self);
	}
}
