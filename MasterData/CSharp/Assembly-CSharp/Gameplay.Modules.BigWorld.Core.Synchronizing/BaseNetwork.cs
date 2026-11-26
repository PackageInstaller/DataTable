using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Service;

namespace Gameplay.Modules.BigWorld.Core.Synchronizing;

public class BaseNetwork : INetwork
{
	protected EntityHandle m_EntityHandle;

	protected AliveEntity m_entity => m_EntityHandle?.GetEntity<AliveEntity>();

	public virtual void InitNetwork(EntityHandle entityHandle)
	{
		m_EntityHandle = entityHandle;
	}

	public virtual void Dispose()
	{
		m_EntityHandle = null;
	}

	public bool IsValid()
	{
		return m_entity != null;
	}

	public virtual void ChangePlayerNetworkState()
	{
	}
}
