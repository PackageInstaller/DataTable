using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffCloaking : DCombatBuff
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
		if (++_core.cloaking == 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__RemoveCombaterFromTarget>()?.Invoke(_core.Self);
			if (MonoSingleton<DCombatFramePlayer>.Get().MarkTarget == _core.Self)
			{
				MonoSingleton<DCombatFramePlayer>.Get().ClearMarkTarget();
			}
		}
	}

	public override void Cancel()
	{
		DCombatCore core = _core;
		byte cloaking = (byte)(core.cloaking - 1);
		core.cloaking = cloaking;
	}
}
