using Azur.Gameplay.Core;
using Lens.Framework;

namespace Azur.Gameplay.Units.World.UnitMove;

public abstract class BaseSteeringBehaviour : IClass
{
	protected WorldUnit m_Owner;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
	}

	public virtual bool IsFinished()
	{
		return false;
	}

	public void Init(WorldUnit worldUnit, VarList varList = null)
	{
		m_Owner = worldUnit;
		OnInit(varList);
	}

	public void Start()
	{
		OnStart();
	}

	public void Stop()
	{
		OnStop();
	}

	public void Update(UnitMoveState moveState, float deltaTime)
	{
		OnUpdate(moveState, deltaTime);
	}

	protected abstract void OnInit(VarList varList = null);

	protected abstract void OnStart();

	protected abstract void OnStop();

	protected abstract void OnUpdate(UnitMoveState moveState, float deltaTime);
}
