using System;
using Azur.Gameplay.Core;
using Lens.Framework;

namespace Lens.Gameplay.Story;

public class StoryProcess : IClass
{
	private EStoryProcessState m_State;

	private Action<StoryProcess, EStoryProcessState> m_OnStateChanged;

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected StoryController controller { get; private set; }

	public EStoryProcessState state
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

	public bool isComplete => m_State == EStoryProcessState.Complete;

	public virtual bool waitComplete => false;

	public bool hasError { get; protected set; }

	public virtual void OnReset()
	{
		controller = null;
		m_State = EStoryProcessState.None;
		m_OnStateChanged = null;
		hasError = false;
	}

	public void Initialize(StoryController controller, Action<StoryProcess, EStoryProcessState> onStateChanged = null)
	{
		this.controller = controller;
		m_OnStateChanged = onStateChanged;
	}

	public void Start(VarList args = null)
	{
		state = EStoryProcessState.Start;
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
