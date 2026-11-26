using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class BaseProcess : IClass
{
	protected EProcessState m_state;

	protected Action m_endCallBack;

	protected SimpleBlackBoard m_BlackBoard;

	private int m_ID;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EProcessState State => m_state;

	public int ID => m_ID;

	public virtual void OnReset()
	{
		m_state = EProcessState.None;
		m_endCallBack = null;
		m_ID = 0;
		m_BlackBoard = null;
	}

	public void Init(Action endCallBack = null)
	{
		m_endCallBack = endCallBack;
		m_state = EProcessState.Init;
		OnInit();
	}

	public void Start()
	{
		m_state = EProcessState.Running;
		OnStart();
	}

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	public void End()
	{
		OnEnd();
		m_endCallBack?.Invoke();
		m_endCallBack = null;
		m_state = EProcessState.End;
	}

	public void InitID(int id)
	{
		m_ID = id;
	}

	public BaseProcess InitBlackBoard(SimpleBlackBoard blackBoard)
	{
		m_BlackBoard = blackBoard;
		return this;
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	protected virtual void OnEnd()
	{
	}
}
