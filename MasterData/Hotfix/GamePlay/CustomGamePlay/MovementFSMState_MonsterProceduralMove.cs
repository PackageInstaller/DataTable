#define LOG_PUBLISH
using CSnap.Core;
using CSnap.HFSM;
using Entitas;

namespace CustomGamePlay;

internal class MovementFSMState_MonsterProceduralMove : MovementFSMState_DisplacementCurveMove
{
	public MovementFSMState_MonsterProceduralMove(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(7, 0, (Transition<byte> t) => !IsProceduralMove() && OwnerEntityIsIdle()));
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(7, 1, (Transition<byte> t) => !IsProceduralMove() && !OwnerEntityIsIdle()));
	}

	protected override void OnEnterState()
	{
		base.OnEnterState();
	}

	protected override void OnExitState()
	{
		base.OnExitState();
	}

	protected override bool CheckTransition()
	{
		if (!IsProceduralMove())
		{
			return true;
		}
		return false;
	}

	private bool IsProceduralMove()
	{
		return OwnerEntityIsProceduralMoving();
	}

	protected bool OwnerEntityIsProceduralMoving()
	{
		if (PawnUtil.IsMonster(PawnEntity))
		{
			MonsterMovementDataComponent component = PawnEntity.GetComponent<MonsterMovementDataComponent, Game>();
			if (component != null)
			{
				return component.IsProceduralMoving;
			}
			Log.Error(string.Format("[AI][Monster][Movement] Monster EntityId:{0}无法获取{1}组件", PawnEntity.ID, "MonsterMovementDataComponent"));
			return false;
		}
		return false;
	}
}
