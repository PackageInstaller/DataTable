using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffCreateLinearEffect : DCombatBuff
{
	private uint _selfSerial;

	private uint _rootSerial;

	private int _type;

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		if (_core.Self.BindChar != null)
		{
			_selfSerial = _core.Self.BindChar.RemoteSerial;
		}
		if (_instigator != null && _instigator.combater != null && _instigator.combater.BindChar != null)
		{
			_rootSerial = _instigator.combater.BindChar.RemoteSerial;
		}
		_type = _buffData.intParam[0];
		bool in_loop = _buffData.intParam[1] == 1;
		string in_rootBindPoint = _buffData.stringParam[0];
		string in_charBindPoint = _buffData.stringParam[1];
		string in_effectName = _buffData.stringParam[2];
		Singleton<SignalManager>.Get().Find<Signal_Combat__LinearBuffAdd>()?.Invoke(in_effectName, _type, _buffData.ID, _selfSerial, _rootSerial, in_charBindPoint, in_rootBindPoint, in_loop);
	}

	public override void Cancel()
	{
		Singleton<SignalManager>.Get().Find<Signal_Combat__LinearBuffRemove>()?.Invoke(_type, _buffData.ID, _selfSerial, _rootSerial);
	}
}
