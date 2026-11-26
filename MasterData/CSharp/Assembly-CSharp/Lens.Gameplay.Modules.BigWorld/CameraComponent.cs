using Lens.Framework.Managers;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class CameraComponent
{
	protected NewCameraTacticsBase m_Owner;

	public virtual void Init(NewCameraTacticsBase owner, object option)
	{
		m_Owner = owner;
	}

	public virtual void Update()
	{
	}

	public virtual void WorldUpdate(float dt)
	{
	}

	public virtual void Dispose()
	{
	}

	public virtual void OnEnter()
	{
	}

	public virtual void OnExit()
	{
	}

	public virtual void OnExitAndComplete()
	{
	}
}
