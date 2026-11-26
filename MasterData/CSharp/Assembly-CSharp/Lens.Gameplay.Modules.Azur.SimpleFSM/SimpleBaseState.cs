using Azur.Gameplay.Core;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur.SimpleFSM;

public abstract class SimpleBaseState : IClass
{
	protected float m_PassTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int StateID { get; private set; }

	public SimpleBlackBoard BlackBoard { get; private set; }

	public void Init(int stateID, SimpleBlackBoard blackBoard, VarList varList = null)
	{
		StateID = stateID;
		BlackBoard = blackBoard;
		OnInit(varList);
	}

	public void Update(float deltaTime)
	{
		m_PassTime += deltaTime;
		OnUpdate(deltaTime);
	}

	public void Enter()
	{
		m_PassTime = 0f;
		OnEnter();
	}

	public void Leave(bool force = false)
	{
		OnLeave(force);
	}

	public virtual bool CanEnter()
	{
		return true;
	}

	public virtual bool CanLeave()
	{
		return true;
	}

	public virtual bool NeedUpdate()
	{
		return false;
	}

	public virtual void OnReset()
	{
		BlackBoard = null;
	}

	protected virtual void OnInit(VarList varList = null)
	{
	}

	protected virtual void OnEnter()
	{
	}

	protected virtual void OnLeave(bool force)
	{
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	protected virtual void OnValidate()
	{
	}
}
