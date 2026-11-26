using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

internal sealed class LegacyCreateDependencyAdapter : ICreateDependencyAdapter
{
	private PlayableObject m_OwnerObject;

	private PlayableObjectCreateDependencyComponent m_Component;

	private List<PlayableObject> m_Dependencies;

	private bool m_IsActive;

	public PlayableObjectConfig OwnerConfig => m_OwnerObject?.Cfg;

	public PlayableUnit OwnerUnit => m_OwnerObject?.belongUnit;

	public int OwnerObjectId => m_OwnerObject?.id ?? (-1);

	public LegacyCreateDependencyAdapter(PlayableObject ownerObject)
	{
		m_OwnerObject = ownerObject;
	}

	public void Activate(PlayableObjectCreateDependencyComponent component)
	{
		m_Component = component;
		if (!m_IsActive && m_OwnerObject != null)
		{
			m_IsActive = true;
			m_OwnerObject.OnEntityDestroyed -= OnOwnerEntityDestroyed;
			m_OwnerObject.OnEntityDestroyed += OnOwnerEntityDestroyed;
		}
	}

	public void Deactivate()
	{
		if (m_IsActive)
		{
			ClearDependencySubscriptions();
			if (m_OwnerObject != null)
			{
				m_OwnerObject.OnEntityDestroyed -= OnOwnerEntityDestroyed;
			}
			m_Component = null;
			m_IsActive = false;
		}
	}

	public void Dispose()
	{
		Deactivate();
		m_OwnerObject = null;
		m_Dependencies = null;
	}

	public bool TrySubscribeDependency(int dependencyId)
	{
		PlayableObject playableObject = OwnerUnit?.FindPlayableObject(dependencyId);
		if (playableObject == null)
		{
			m_Component?.LogMissingDependency(dependencyId);
			return false;
		}
		if (playableObject.IsEnemyGroup())
		{
			MJLog.LogError("【玩法子对象】【创建依赖】旧框架暂不支持依赖怪物组 playableId:{0} objectId:{1} dependencyId:{2}", OwnerUnit?.id ?? 0, OwnerObjectId, dependencyId, ELogModule.Playable);
			return false;
		}
		if (m_Dependencies == null)
		{
			m_Dependencies = new List<PlayableObject>(m_Component?.ConfigDependencyCount ?? 0);
		}
		m_Dependencies.Add(playableObject);
		playableObject.OnEntityCreated -= OnDependencyEntityCreated;
		playableObject.OnEntityCreated += OnDependencyEntityCreated;
		playableObject.BeforeInstanceDestroyed -= OnDependencyEntityDestroying;
		playableObject.BeforeInstanceDestroyed += OnDependencyEntityDestroying;
		playableObject.OnEntityDestroyed -= OnDependencyEntityDestroyed;
		playableObject.OnEntityDestroyed += OnDependencyEntityDestroyed;
		return true;
	}

	public void ClearDependencySubscriptions()
	{
		for (int i = 0; i < (m_Dependencies?.Count ?? 0); i++)
		{
			PlayableObject playableObject = m_Dependencies.get_Item(i);
			if (playableObject != null)
			{
				playableObject.OnEntityCreated -= OnDependencyEntityCreated;
				playableObject.BeforeInstanceDestroyed -= OnDependencyEntityDestroying;
				playableObject.OnEntityDestroyed -= OnDependencyEntityDestroyed;
			}
		}
		m_Dependencies?.Clear();
	}

	public bool IsDependencyCreated(int dependencyId)
	{
		return IsInstanceCreated(OwnerUnit?.FindPlayableObject(dependencyId));
	}

	public bool TryGetDependencyConfig(int objectId, out PlayableObjectConfig objectConfig)
	{
		objectConfig = OwnerUnit?.FindPlayableObject(objectId)?.Cfg;
		return objectConfig != null;
	}

	public bool IsOwnerInstanceCreatingOrCreated()
	{
		return m_OwnerObject?.IsInstanceCreatingOrCreated() ?? false;
	}

	public void SetOwnerIgnoreAoi(bool ignore)
	{
		m_OwnerObject?.SetIgnoreAoi(ignore);
	}

	public void DestroyOwnerByDependency()
	{
		m_OwnerObject?.DestroyByDependency();
	}

	public void RecreateOwnerByDependency()
	{
		m_OwnerObject?.RecreateByDependency();
	}

	private void OnDependencyEntityCreated(PlayableObject dependency)
	{
		if (dependency != null)
		{
			m_Component?.OnDependencyCreated(dependency.id);
		}
	}

	private void OnDependencyEntityDestroying(PlayableObject dependency)
	{
		if (dependency != null)
		{
			m_Component?.OnDependencyDestroyed(dependency.id);
		}
	}

	private void OnDependencyEntityDestroyed(PlayableObject dependency, int entityId)
	{
		if (dependency != null)
		{
			m_Component?.OnDependencyDestroyed(dependency.id);
		}
	}

	private void OnOwnerEntityDestroyed(PlayableObject owner, int entityId)
	{
		m_Component?.OnOwnerInstanceDestroyed();
	}

	private static bool IsInstanceCreated(PlayableObject dependency)
	{
		if (dependency == null || dependency.isCreating)
		{
			return false;
		}
		if (dependency.IsEnemyGroup())
		{
			return dependency.enemyGroup != null;
		}
		return dependency.entity?.IsValid() ?? false;
	}
}
