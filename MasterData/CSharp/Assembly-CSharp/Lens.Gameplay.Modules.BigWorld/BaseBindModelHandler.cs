using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class BaseBindModelHandler : IClass
{
	protected EntityHandle m_EntityHandle;

	protected float m_DisappearTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int ID { get; private set; }

	public virtual bool IsDisappearEnd => true;

	public bool IsActive { get; private set; } = true;

	public virtual void OnReset()
	{
		IsActive = true;
		m_EntityHandle = null;
		ID = 0;
	}

	public virtual void Init(EntityHandle owner, int id)
	{
		m_EntityHandle = owner;
		ID = id;
	}

	public virtual void StartDisappear(float disappearTime)
	{
		m_DisappearTime = disappearTime;
	}

	public virtual void Update(float deltaTime)
	{
	}

	public virtual void SetActive(bool active)
	{
		IsActive = active;
	}

	public virtual void Pause()
	{
	}

	public virtual void Resume()
	{
	}
}
