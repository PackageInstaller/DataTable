using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.CombatModule;

public class DCombaterStateStatus : DCombaterState
{
	private byte _priority;

	public override byte Priority => _priority;

	public override DCombatDefine.State Type => DCombatDefine.State.Status;

	public override DCombatDefine.State Update(float deltaTime_ori, float deltaTime_scaled)
	{
		return Type;
	}

	protected override void Begin()
	{
		_priority = Core.statusParams.priority;
		if (Core.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__StatusBegin>()?.Invoke(Core.Self);
		}
	}

	protected override void End()
	{
		if (Core.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__StatusEnd>()?.Invoke(Core.Self);
		}
	}
}
