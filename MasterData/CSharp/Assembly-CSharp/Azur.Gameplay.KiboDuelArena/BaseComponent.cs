namespace Azur.Gameplay.KiboDuelArena;

public abstract class BaseComponent
{
	protected KiboDuelArenaFlowController m_Controller;

	private bool m_IsPreLoadEnd = true;

	protected KiboDuelArenaRuntimeData m_Data => m_Controller.data;

	public virtual bool IsPreLoadEnd
	{
		get
		{
			return m_IsPreLoadEnd;
		}
		protected set
		{
			m_IsPreLoadEnd = value;
			m_Controller.CheckPreloadEnd();
		}
	}

	public void Create(KiboDuelArenaFlowController controller)
	{
		m_Controller = controller;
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

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	public virtual void OnPreload()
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
