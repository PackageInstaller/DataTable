using System;
using Azur.Gameplay.Core;
using Lens.Framework;

namespace Lens.Gameplay.DormProcess;

public class DormProcessProcess : IClass
{
	private EDormProcessProcessState m_State;

	private Action<DormProcessProcess, EDormProcessProcessState> m_OnStateChanged;

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected DormProcessController controller { get; private set; }

	public EDormProcessProcessState state
	{
		get
		{
			return m_State;
		}
		protected set
		{
			if (m_State != value)
			{
				m_State = value;
				m_OnStateChanged?.Invoke(this, m_State);
			}
		}
	}

	public bool isComplete => m_State == EDormProcessProcessState.Complete;

	public virtual bool waitComplete => false;

	public bool hasError { get; protected set; }

	public virtual void OnReset()
	{
		controller = null;
		m_State = EDormProcessProcessState.None;
		m_OnStateChanged = null;
		hasError = false;
	}

	public void Initialize(DormProcessController controller, Action<DormProcessProcess, EDormProcessProcessState> onStateChanged = null)
	{
		this.controller = controller;
		m_OnStateChanged = onStateChanged;
	}

	public void Start(VarList args = null)
	{
		state = EDormProcessProcessState.Start;
		OnStart(args);
	}

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	protected virtual void OnStart(VarList args = null)
	{
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}
}
