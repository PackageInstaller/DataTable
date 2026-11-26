using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class PlayablePreloadComponent : PlayableUnitComponent
{
	private bool m_IsPreloading;

	private bool m_PreloadCalled;

	private bool m_IsPlayableNodeInitStarted;

	private bool m_PreloadAutoGenerateOnly;

	private readonly List<PlayableObject> m_LegacyPreloadObjects = new List<PlayableObject>();

	private readonly List<AzurUnitInstanceComponentBase> m_NewPreloadComponents = new List<AzurUnitInstanceComponentBase>();

	private int m_PreloadObjectCount;

	private Action m_PreloadEndHandle;

	private bool m_PreloadCompleted;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		m_IsPlayableNodeInitStarted = false;
		StopPreload();
	}

	public override void OnPlayableNodeStartInit(PlayableConfig config)
	{
		m_IsPlayableNodeInitStarted = true;
		PreloadInternal();
	}

	public override void OnPlayableNodeDispose()
	{
		m_IsPlayableNodeInitStarted = false;
		StopPreload();
	}

	public void PreloadAll(Action callback = null)
	{
		StartPreload(autoGenerateOnly: false, callback);
	}

	public void PreloadAutoGenerate(Action callback = null)
	{
		StartPreload(autoGenerateOnly: true, callback);
	}

	private void StartPreload(bool autoGenerateOnly, Action callback)
	{
		if (!m_PreloadCalled && !m_IsPreloading)
		{
			m_PreloadCalled = true;
			m_PreloadAutoGenerateOnly = autoGenerateOnly;
			m_PreloadObjectCount = 0;
			m_PreloadCompleted = false;
			m_PreloadEndHandle = (Action)Delegate.Remove(m_PreloadEndHandle, callback);
			m_PreloadEndHandle = (Action)Delegate.Combine(m_PreloadEndHandle, callback);
			if (m_IsPlayableNodeInitStarted)
			{
				PreloadInternal();
			}
		}
	}

	private void PreloadInternal()
	{
		if (playableUnit != null && !m_IsPreloading && m_PreloadCalled)
		{
			if (playableUnit.useNewPlayableFramework)
			{
				PreloadNewFramework();
			}
			else
			{
				PreloadLegacyFramework();
			}
		}
	}

	private void PreloadLegacyFramework()
	{
		foreach (PlayableObject item in playableUnit.FindAllPlayableObject())
		{
			bool flag = item.Cfg?.autoGenerate ?? false;
			if ((!m_PreloadAutoGenerateOnly || flag) && (m_PreloadAutoGenerateOnly || !item.isCreating) && item.entityId <= 0 && item.enemyGroup == null)
			{
				m_LegacyPreloadObjects.Add(item);
				item.OnEntityCreated -= OnLegacyEntityCreated;
				item.OnEntityCreated += OnLegacyEntityCreated;
			}
		}
		m_PreloadObjectCount = m_LegacyPreloadObjects.Count;
		LogPreloadStarted(useNewFramework: false);
		if (m_LegacyPreloadObjects.Count == 0)
		{
			CompletePreload();
			return;
		}
		m_IsPreloading = true;
		PlayableObject[] array = m_LegacyPreloadObjects.ToArray();
		int num = array.Length - 1;
		while (num >= 0 && m_IsPreloading)
		{
			PlayableObject playableObject = array[num];
			if (m_LegacyPreloadObjects.Contains(playableObject))
			{
				playableObject.PreloadHide = true;
				if (!playableObject.isCreating)
				{
					playableObject.CreateEntityInternal();
				}
				playableObject.SetIgnoreAoi(ignore: true);
			}
			num--;
		}
	}

	private void PreloadNewFramework()
	{
		foreach (PlayableObjectBase value in playableUnit.playableObjectDic.Values)
		{
			if (!(value is PlayableObjectSpawner playableObjectSpawner))
			{
				continue;
			}
			if (m_PreloadAutoGenerateOnly)
			{
				PlayableObjectConfig cfg = playableObjectSpawner.Cfg;
				if (cfg == null || !cfg.autoGenerate)
				{
					continue;
				}
			}
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = playableObjectSpawner.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase != null && azurUnitInstanceComponentBase.supportPreload && azurUnitInstanceComponentBase.createState != EPlayableObjInstanceCreateState.Created && azurUnitInstanceComponentBase.createState != EPlayableObjInstanceCreateState.Remove && (m_PreloadAutoGenerateOnly || azurUnitInstanceComponentBase.createState == EPlayableObjInstanceCreateState.Idle || azurUnitInstanceComponentBase.createState == EPlayableObjInstanceCreateState.Destroy))
			{
				m_NewPreloadComponents.Add(azurUnitInstanceComponentBase);
				azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnNewInstanceCreated;
				azurUnitInstanceComponentBase.EventOnInstanceCreated += OnNewInstanceCreated;
			}
		}
		m_PreloadObjectCount = m_NewPreloadComponents.Count;
		LogPreloadStarted(useNewFramework: true);
		if (m_NewPreloadComponents.Count == 0)
		{
			CompletePreload();
			return;
		}
		m_IsPreloading = true;
		AzurUnitInstanceComponentBase[] array = m_NewPreloadComponents.ToArray();
		int num = array.Length - 1;
		while (num >= 0 && m_IsPreloading)
		{
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase2 = array[num];
			if (m_NewPreloadComponents.Contains(azurUnitInstanceComponentBase2))
			{
				azurUnitInstanceComponentBase2.PreloadInstance();
			}
			num--;
		}
	}

	private void OnLegacyEntityCreated(PlayableObject playable)
	{
		playable.OnEntityCreated -= OnLegacyEntityCreated;
		if (m_IsPreloading)
		{
			m_LegacyPreloadObjects.Remove(playable);
			if (m_LegacyPreloadObjects.Count == 0)
			{
				CompletePreload();
			}
		}
	}

	private void OnNewInstanceCreated(AzurUnitInstanceComponentBase instanceComponent)
	{
		instanceComponent.EventOnInstanceCreated -= OnNewInstanceCreated;
		if (m_IsPreloading)
		{
			m_NewPreloadComponents.Remove(instanceComponent);
			if (m_NewPreloadComponents.Count == 0)
			{
				CompletePreload();
			}
		}
	}

	private void CompletePreload()
	{
		m_PreloadCompleted = true;
		m_PreloadEndHandle?.Invoke();
		StopPreload();
	}

	public void StopPreload()
	{
		if (m_PreloadCalled)
		{
			_ = m_PreloadCompleted;
		}
		bool isPreloading = m_IsPreloading;
		m_IsPreloading = false;
		foreach (PlayableObject legacyPreloadObject in m_LegacyPreloadObjects)
		{
			legacyPreloadObject.OnEntityCreated -= OnLegacyEntityCreated;
		}
		foreach (AzurUnitInstanceComponentBase newPreloadComponent in m_NewPreloadComponents)
		{
			newPreloadComponent.EventOnInstanceCreated -= OnNewInstanceCreated;
		}
		if (isPreloading)
		{
			foreach (PlayableObject legacyPreloadObject2 in m_LegacyPreloadObjects)
			{
				legacyPreloadObject2.DestroyEntity();
			}
			foreach (AzurUnitInstanceComponentBase newPreloadComponent2 in m_NewPreloadComponents)
			{
				newPreloadComponent2.DestroyInstance();
			}
		}
		m_LegacyPreloadObjects.Clear();
		m_NewPreloadComponents.Clear();
		m_PreloadEndHandle = null;
		m_PreloadCalled = false;
		m_PreloadAutoGenerateOnly = false;
		m_PreloadObjectCount = 0;
		m_PreloadCompleted = false;
	}

	private void LogPreloadStarted(bool useNewFramework)
	{
	}

	private string GetPreloadModeName()
	{
		if (!m_PreloadAutoGenerateOnly)
		{
			return "All";
		}
		return "AutoGenerate";
	}

	public float GetProgress()
	{
		if (!m_PreloadCalled)
		{
			return 1f;
		}
		if (!m_IsPlayableNodeInitStarted)
		{
			return 0f;
		}
		if (m_PreloadObjectCount == 0)
		{
			return 1f;
		}
		if (!m_IsPreloading)
		{
			return 0f;
		}
		if (playableUnit == null)
		{
			return 0f;
		}
		int num = (playableUnit.useNewPlayableFramework ? m_NewPreloadComponents.Count : m_LegacyPreloadObjects.Count);
		return (float)(m_PreloadObjectCount - num) / (float)m_PreloadObjectCount;
	}
}
