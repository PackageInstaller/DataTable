using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Rogue;

public abstract class BaseComponent
{
	protected RoomEntity m_Entity;

	private bool m_IsSelfReadyForPlayLogic = true;

	protected RoomEntityData m_Data => m_Entity.data;

	protected RogueManager m_RogueMgr => AzurWorld.rogueMgr;

	public bool isSelfReadyForPlayLogic
	{
		get
		{
			return m_IsSelfReadyForPlayLogic;
		}
		protected set
		{
			m_IsSelfReadyForPlayLogic = value;
			m_Entity.CheckReadyForPlayLogic();
		}
	}

	public void Create(RoomEntity entity)
	{
		m_Entity = entity;
		OnCreate();
	}

	public void Dispose()
	{
		OnDispose();
	}

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	public void ScenePrepare()
	{
		OnScenePrepared();
	}

	public void ReadyForPlayLogic()
	{
		OnReadyForPlayLogic();
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	protected virtual void OnScenePrepared()
	{
	}

	protected virtual void OnReadyForPlayLogic()
	{
	}

	public virtual void OnStart()
	{
	}

	public virtual void OnEnd()
	{
	}

	protected abstract void OnCreate();

	protected abstract void OnDispose();
}
