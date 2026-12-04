using System;
using CSnap.Core;
using CSnap.HFSM;
using Entitas;

namespace CustomGamePlay;

internal abstract class EntranceStageFsmState_Base : State<byte>
{
	protected World World;

	protected uint PawnEntityID;

	protected bool IsAutonomousEntity;

	protected float passedTime;

	public static bool IsDebugMode;

	private FSMUpdateMode fsmUpdateMode = FSMUpdateMode.Client;

	protected EntranceStageFsmComponent EntranceStageFsmComponent => PawnEntity.GetComponent<EntranceStageFsmComponent, Game>();

	protected Entity PawnEntity => World.GetEntity(PawnEntityID);

	protected EntranceStageFsmState_Base(Entity entity, World w, bool isAutonomous)
		: base((Action<State<byte, string>>)null, (Action<State<byte, string>>)null, (Action<State<byte, string>>)null, (Func<State<byte, string>, bool>)null, false, false)
	{
		World = w;
		PawnEntityID = entity.ID;
		IsAutonomousEntity = isAutonomous;
	}

	public sealed override void OnEnter()
	{
		if (FsmShouldUpdate())
		{
			timer.Reset();
			passedTime = 0f;
			OnEnterState();
		}
	}

	public sealed override void OnLogic(float dt)
	{
		if (FsmShouldUpdate())
		{
			OnExecute(dt);
		}
		passedTime += dt;
	}

	public sealed override void OnExit()
	{
		if (FsmShouldUpdate())
		{
			OnExitState();
		}
	}

	protected virtual void OnEnterState()
	{
	}

	protected virtual void OnExecute(float dt)
	{
	}

	protected virtual void OnExitState()
	{
	}

	protected bool FsmShouldUpdate()
	{
		return fsmUpdateMode switch
		{
			FSMUpdateMode.Autonomous => IsAutonomousEntity, 
			FSMUpdateMode.Client => World.IsRunningClient(), 
			FSMUpdateMode.Server => World.IsRunningDedicatedServer() | World.IsRunningSimlateDedicatedServer(), 
			_ => true, 
		};
	}
}
