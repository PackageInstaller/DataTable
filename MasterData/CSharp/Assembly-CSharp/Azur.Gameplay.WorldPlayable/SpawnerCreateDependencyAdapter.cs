using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

internal sealed class SpawnerCreateDependencyAdapter : ICreateDependencyAdapter
{
	private PlayableObjectBase m_OwnerObject;

	private PlayableObjectCreateDependencyComponent m_Component;

	private List<PlayableObjectSpawner> m_Dependencies;

	private List<AzurUnitInstanceComponentBase> m_SubscribedDependencyInstances;

	private AzurUnitInstanceComponentBase m_OwnerInstanceComponent;

	private bool m_IsActive;

	public PlayableObjectConfig OwnerConfig => m_OwnerObject?.Cfg;

	public PlayableUnit OwnerUnit => m_OwnerObject?.belongUnit;

	public int OwnerObjectId => m_OwnerObject?.id ?? (-1);

	public SpawnerCreateDependencyAdapter(PlayableObjectBase ownerObject)
	{
		m_OwnerObject = ownerObject;
	}

	public void Activate(PlayableObjectCreateDependencyComponent component)
	{
		m_Component = component;
		if (!m_IsActive && m_OwnerObject is PlayableObjectSpawner playableObjectSpawner)
		{
			m_IsActive = true;
			playableObjectSpawner.OnAzurUnitCreated -= OnOwnerUnitCreated;
			playableObjectSpawner.OnAzurUnitCreated += OnOwnerUnitCreated;
			playableObjectSpawner.OnAzurUnitRemove -= OnOwnerUnitRemoved;
			playableObjectSpawner.OnAzurUnitRemove += OnOwnerUnitRemoved;
			AzurUnitInstanceComponentBase ownerInstanceComponent = playableObjectSpawner.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			SetOwnerInstanceComponent(ownerInstanceComponent);
		}
	}

	public void Deactivate()
	{
		if (m_IsActive)
		{
			ClearDependencySubscriptions();
			if (m_OwnerObject is PlayableObjectSpawner playableObjectSpawner)
			{
				playableObjectSpawner.OnAzurUnitCreated -= OnOwnerUnitCreated;
				playableObjectSpawner.OnAzurUnitRemove -= OnOwnerUnitRemoved;
			}
			SetOwnerInstanceComponent(null);
			m_Component = null;
			m_IsActive = false;
		}
	}

	public void Dispose()
	{
		Deactivate();
		m_OwnerObject = null;
		m_Dependencies = null;
		m_SubscribedDependencyInstances = null;
		m_OwnerInstanceComponent = null;
	}

	public bool TrySubscribeDependency(int dependencyId)
	{
		PlayableUnit ownerUnit = OwnerUnit;
		if (ownerUnit == null || !ownerUnit.TryGetPlayableObject(dependencyId, out var target) || !(target is PlayableObjectSpawner playableObjectSpawner))
		{
			m_Component?.LogMissingDependency(dependencyId);
			return false;
		}
		if (m_Dependencies == null)
		{
			m_Dependencies = new List<PlayableObjectSpawner>(m_Component?.ConfigDependencyCount ?? 0);
		}
		m_Dependencies.Add(playableObjectSpawner);
		playableObjectSpawner.OnAzurUnitCreated -= OnDependencyUnitCreated;
		playableObjectSpawner.OnAzurUnitCreated += OnDependencyUnitCreated;
		playableObjectSpawner.OnAzurUnitRemove -= OnDependencyUnitRemoved;
		playableObjectSpawner.OnAzurUnitRemove += OnDependencyUnitRemoved;
		SubscribeDependencyInstance(playableObjectSpawner);
		playableObjectSpawner.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
		return true;
	}

	public void ClearDependencySubscriptions()
	{
		for (int i = 0; i < (m_Dependencies?.Count ?? 0); i++)
		{
			PlayableObjectSpawner playableObjectSpawner = m_Dependencies.get_Item(i);
			if (playableObjectSpawner != null)
			{
				playableObjectSpawner.OnAzurUnitCreated -= OnDependencyUnitCreated;
				playableObjectSpawner.OnAzurUnitRemove -= OnDependencyUnitRemoved;
			}
		}
		for (int j = 0; j < (m_SubscribedDependencyInstances?.Count ?? 0); j++)
		{
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = m_SubscribedDependencyInstances.get_Item(j);
			if (azurUnitInstanceComponentBase != null)
			{
				azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnDependencyInstanceCreated;
				azurUnitInstanceComponentBase.EventOnInstanceDestroy -= OnDependencyInstanceDestroyed;
			}
		}
		m_Dependencies?.Clear();
		m_SubscribedDependencyInstances?.Clear();
	}

	public bool IsDependencyCreated(int dependencyId)
	{
		PlayableUnit ownerUnit = OwnerUnit;
		PlayableObjectSpawner playableObjectSpawner = null;
		if (ownerUnit != null && ownerUnit.TryGetPlayableObject(dependencyId, out var target))
		{
			playableObjectSpawner = target as PlayableObjectSpawner;
		}
		AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = playableObjectSpawner?.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
		if (azurUnitInstanceComponentBase == null)
		{
			return false;
		}
		return azurUnitInstanceComponentBase.createState == EPlayableObjInstanceCreateState.Created;
	}

	public bool TryGetDependencyConfig(int objectId, out PlayableObjectConfig objectConfig)
	{
		objectConfig = null;
		PlayableUnit ownerUnit = OwnerUnit;
		if (ownerUnit == null || !ownerUnit.TryGetPlayableObject(objectId, out var target))
		{
			return false;
		}
		objectConfig = target.Cfg;
		return objectConfig != null;
	}

	public bool IsOwnerInstanceCreatingOrCreated()
	{
		return m_OwnerInstanceComponent?.IsInstanceCreatingOrCreated() ?? false;
	}

	public void SetOwnerIgnoreAoi(bool ignore)
	{
		m_OwnerObject?.SetIgnoreAoi(ignore);
	}

	public void DestroyOwnerByDependency()
	{
		m_OwnerInstanceComponent?.DestroyByDependency();
	}

	public void RecreateOwnerByDependency()
	{
		m_OwnerInstanceComponent?.RecreateByDependency();
	}

	private void SetOwnerInstanceComponent(AzurUnitInstanceComponentBase instanceComponent)
	{
		if (m_OwnerInstanceComponent != instanceComponent)
		{
			if (m_OwnerInstanceComponent != null)
			{
				m_OwnerInstanceComponent.EventOnInstanceDestroy -= OnOwnerInstanceDestroyed;
			}
			m_OwnerInstanceComponent = instanceComponent;
			if (m_OwnerInstanceComponent != null)
			{
				m_OwnerInstanceComponent.EventOnInstanceDestroy -= OnOwnerInstanceDestroyed;
				m_OwnerInstanceComponent.EventOnInstanceDestroy += OnOwnerInstanceDestroyed;
			}
		}
	}

	private void SubscribeDependencyInstance(PlayableObjectSpawner dependencySpawner)
	{
		AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = dependencySpawner?.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
		if (azurUnitInstanceComponentBase == null)
		{
			return;
		}
		List<AzurUnitInstanceComponentBase> subscribedDependencyInstances = m_SubscribedDependencyInstances;
		if (subscribedDependencyInstances == null || !subscribedDependencyInstances.Contains(azurUnitInstanceComponentBase))
		{
			azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnDependencyInstanceCreated;
			azurUnitInstanceComponentBase.EventOnInstanceCreated += OnDependencyInstanceCreated;
			azurUnitInstanceComponentBase.EventOnInstanceDestroy -= OnDependencyInstanceDestroyed;
			azurUnitInstanceComponentBase.EventOnInstanceDestroy += OnDependencyInstanceDestroyed;
			if (m_SubscribedDependencyInstances == null)
			{
				m_SubscribedDependencyInstances = new List<AzurUnitInstanceComponentBase>(m_Component?.ConfigDependencyCount ?? 0);
			}
			m_SubscribedDependencyInstances.Add(azurUnitInstanceComponentBase);
		}
	}

	private void UnsubscribeDependencyInstance(PlayableObjectSpawner dependencySpawner)
	{
		AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = dependencySpawner?.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
		if (azurUnitInstanceComponentBase != null)
		{
			azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnDependencyInstanceCreated;
			azurUnitInstanceComponentBase.EventOnInstanceDestroy -= OnDependencyInstanceDestroyed;
			m_SubscribedDependencyInstances?.Remove(azurUnitInstanceComponentBase);
		}
	}

	private void OnDependencyUnitCreated(PlayableObjectSpawner dependencySpawner)
	{
		SubscribeDependencyInstance(dependencySpawner);
		if (dependencySpawner != null)
		{
			dependencySpawner.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			m_Component?.OnDependencyCreated(dependencySpawner.id);
		}
	}

	private void OnDependencyUnitRemoved(PlayableObjectSpawner dependencySpawner)
	{
		if (dependencySpawner != null)
		{
			int id = dependencySpawner.id;
			UnsubscribeDependencyInstance(dependencySpawner);
			m_Component?.OnDependencyDestroyed(id);
		}
	}

	private void OnDependencyInstanceCreated(AzurUnitInstanceComponentBase instanceComponent)
	{
		int valueOrDefault = (instanceComponent?.belongObject?.id).GetValueOrDefault();
		if (valueOrDefault != 0)
		{
			m_Component?.OnDependencyCreated(valueOrDefault);
		}
	}

	private void OnDependencyInstanceDestroyed(AzurUnitInstanceComponentBase instanceComponent)
	{
		int valueOrDefault = (instanceComponent?.belongObject?.id).GetValueOrDefault();
		if (valueOrDefault != 0)
		{
			m_Component?.OnDependencyDestroyed(valueOrDefault);
		}
	}

	private void OnOwnerUnitCreated(PlayableObjectSpawner ownerSpawner)
	{
		AzurUnitInstanceComponentBase ownerInstanceComponent = ownerSpawner?.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
		SetOwnerInstanceComponent(ownerInstanceComponent);
		m_Component?.OnOwnerInstanceCreatedOrAvailable();
	}

	private void OnOwnerUnitRemoved(PlayableObjectSpawner ownerSpawner)
	{
		SetOwnerInstanceComponent(null);
	}

	private void OnOwnerInstanceDestroyed(AzurUnitInstanceComponentBase instanceComponent)
	{
		m_Component?.OnOwnerInstanceDestroyed();
	}
}
