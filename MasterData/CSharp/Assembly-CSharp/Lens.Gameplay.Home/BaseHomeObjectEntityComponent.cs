using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Home;

public class BaseHomeObjectEntityComponent : IClass
{
	protected EntityHandle m_EntityHandle;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void InitComponent(EntityHandle homeObjectEntity)
	{
		m_EntityHandle = homeObjectEntity;
	}

	public virtual void OnReset()
	{
		m_EntityHandle = null;
	}
}
