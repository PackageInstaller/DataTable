using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.CombatModule;

public class DCombaterStateMove : DCombaterState
{
	private byte _priority;

	public override byte Priority => _priority;

	public override DCombatDefine.State Type => DCombatDefine.State.Move;

	public override DCombatDefine.State Update(float deltaTime_ori, float deltaTime_scaled)
	{
		if (Core.BindChar.ActiveModel.IsStopped())
		{
			return DCombatDefine.State.Think;
		}
		return Type;
	}

	protected override void Begin()
	{
		DCombatDefine.MoveParams moveParams = Core.moveParams;
		if (moveParams.moveSpeed != 0f)
		{
			Core.BindChar.ActiveModel.Move(moveParams.moveDest, moveParams.moveSpeed, moveParams.withRunAction ? MotionBody.MoveAction.Run : MotionBody.MoveAction.Walk, moveParams.smooth);
		}
		_priority = (byte)(moveParams.manual ? 5 : 4);
		if (Core.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__MoveBegin>()?.Invoke(Core.Self);
		}
	}

	protected override void End()
	{
		if (Core.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__MoveEnd>()?.Invoke(Core.Self);
		}
	}
}
