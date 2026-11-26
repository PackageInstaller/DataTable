using Azur.Gameplay.Core;

namespace Azur.Gameplay.PlayerModule;

public abstract class PlayerUnitComponent
{
	protected PlayerUnit m_Unit;

	private bool m_IsReadyForPlay = true;

	public bool isReadyForPlay
	{
		get
		{
			return m_IsReadyForPlay;
		}
		protected set
		{
			m_IsReadyForPlay = value;
			m_Unit.CheckReadyForPlayLogic();
		}
	}

	internal void Create(VarList varList = null)
	{
		m_Unit = varList.GetObject(0) as PlayerUnit;
		OnCreate();
	}

	internal void Dispose()
	{
		OnDispose();
	}

	internal void Start()
	{
		OnStart();
	}

	internal void PlayerEntityCreated()
	{
		OnPlayerEntityCreated();
	}

	protected virtual void OnPlayerEntityCreated()
	{
	}

	internal virtual void WorldDispose()
	{
		OnWorldDispose();
	}

	protected abstract void OnCreate();

	protected abstract void OnDispose();

	protected virtual void OnStart()
	{
	}

	protected virtual void OnWorldDispose()
	{
	}

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}
}
