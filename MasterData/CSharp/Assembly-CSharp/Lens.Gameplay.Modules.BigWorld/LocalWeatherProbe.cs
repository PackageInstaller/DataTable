using Runtime.Collision;
using Unity.Mathematics;

namespace Lens.Gameplay.Modules.BigWorld;

public class LocalWeatherProbe : ICollisionProbe, ICollisionComponent
{
	private EntityHandle m_EntityHandle;

	public ECollisionMask kMask => ECollisionMask.LocalWeather;

	public EntityHandle entityHandle => m_EntityHandle;

	public bool Enabled
	{
		get
		{
			if (m_EntityHandle != null && m_EntityHandle.IsValid())
			{
				return EntityManager.ControllingHeroEntity == m_EntityHandle;
			}
			return false;
		}
	}

	public void Initialize(EntityHandle _entityHandle)
	{
		Dispose();
		m_EntityHandle = _entityHandle;
		this.Register();
	}

	public void Dispose()
	{
		if (m_EntityHandle != null)
		{
			this.UnRegister();
		}
		m_EntityHandle = null;
	}

	public float4 GetProbe()
	{
		if (m_EntityHandle == null || !m_EntityHandle.IsValid())
		{
			return default;
		}
		return new float4(m_EntityHandle.entity.transform.position, 0.5f);
	}
}
