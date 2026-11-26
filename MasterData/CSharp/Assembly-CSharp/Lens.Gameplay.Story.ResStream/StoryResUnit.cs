using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Gameplay.Story.Identity;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using YooAsset;

namespace Lens.Gameplay.Story.ResStream;

public abstract class StoryResUnit
{
	public readonly StoryResEntry entry;

	public string realPath;

	public bool isMountedEver;

	public EResUnitState state;

	protected GameObject m_Instance;

	protected GameObject m_SourcePrefab;

	private AssetOperation m_Handle;

	private Action<StoryResUnit> m_OnLoaded;

	private BindingRecord[] m_Bindings;

	private bool[] m_Applied;

	private int m_AppliedEver;

	private bool m_IsBindingErrorReported;

	private OverrideApplier m_OverrideApplier;

	private StoryResStubSnapshot m_StubSnapshot;

	private readonly List<PlayableDirector> m_PendingRebuild = new List<PlayableDirector>();

	public bool IsLoaded => state == EResUnitState.Loaded;

	public bool IsMounted => m_Instance != null;

	public Transform InstanceTransform
	{
		get
		{
			if (!(m_Instance != null))
			{
				return null;
			}
			return m_Instance.transform;
		}
	}

	protected abstract string LogTag { get; }

	protected virtual bool IsSelfCreatedInstance => true;

	public int BindingTotal => m_Bindings?.Length ?? 0;

	public int BindingApplied
	{
		get
		{
			if (m_Applied == null)
			{
				return m_AppliedEver;
			}
			int num = 0;
			for (int i = 0; i < m_Applied.Length; i++)
			{
				if (m_Applied[i])
				{
					num++;
				}
			}
			return num;
		}
	}

	protected StoryResUnit(StoryResEntry e)
	{
		entry = e;
		realPath = e.sourcePath;
	}

	protected virtual void OnMounted(Transform container)
	{
	}

	public virtual void Load(Action<StoryResUnit> onLoaded)
	{
		m_OnLoaded = onLoaded;
		if (string.IsNullOrEmpty(realPath))
		{
			MJLog.LogError("[StoryProject][f{0}]:{1}entry 无 sourcePath 跳过", Time.frameCount, LogTag, ELogModule.Story);
			state = EResUnitState.Failed;
			m_OnLoaded?.Invoke(this);
		}
		else
		{
			state = EResUnitState.Loading;
			m_Handle = AssetManager.Instance.LoadAssetAsync<GameObject>(realPath, EAssetOperationModule.Story, OnAssetLoaded, LoadPriority.Extra);
		}
	}

	private void OnAssetLoaded(AssetOperation handle)
	{
		if (handle.Success)
		{
			m_SourcePrefab = handle.GetAsset<GameObject>();
		}
		state = (handle.Success ? EResUnitState.Loaded : EResUnitState.Failed);
		if (!handle.Success)
		{
			MJLog.LogError("[StoryProject][f{0}]:{1}加载失败 path={2}", Time.frameCount, LogTag, realPath, ELogModule.Story);
		}
		m_OnLoaded?.Invoke(this);
	}

	public void SetBindings(BindingRecord[] records)
	{
		m_Bindings = records;
	}

	public void Build(StoryObjectRegistry registry, StoryObjectMarker stub, Transform mountingRoot)
	{
		if (state != EResUnitState.Loaded || registry.Resolve(entry.ownerId) == null)
		{
			return;
		}
		if (m_Bindings == null || m_Bindings.Length == 0)
		{
			EnsureMounted(registry, stub, mountingRoot);
			return;
		}
		if (m_Applied == null)
		{
			m_Applied = new bool[m_Bindings.Length];
		}
		int num = 0;
		for (int i = 0; i < m_Bindings.Length; i++)
		{
			if (m_Applied[i])
			{
				continue;
			}
			PlayableDirector playableDirector = TimelineBindingRestorer.ResolveDirector(registry, in m_Bindings[i]);
			if (!(playableDirector == null) && (m_Bindings[i].kind != BindKind.GenericTrack || playableDirector.playableAsset is TimelineAsset))
			{
				if (!EnsureMounted(registry, stub, mountingRoot))
				{
					return;
				}
				if (TimelineBindingRestorer.RestoreRecord(in m_Bindings[i], playableDirector, registry))
				{
					m_Applied[i] = true;
					AddPendingRebuild(playableDirector);
				}
				else
				{
					num++;
				}
			}
		}
		if (num > 0 && !m_IsBindingErrorReported)
		{
			m_IsBindingErrorReported = true;
			MJLog.LogError("[StoryProject][f{0}]:{1}绑定接不上 {2}/{3} 条 uid={4} src={5}", Time.frameCount, LogTag, num, m_Bindings.Length, entry.uid, entry.sourcePath, ELogModule.Story);
		}
	}

	private bool EnsureMounted(StoryObjectRegistry registry, StoryObjectMarker stub, Transform mountingRoot)
	{
		if (m_Instance != null)
		{
			return true;
		}
		if (stub == null || stub.transform.parent == null)
		{
			MJLog.LogError("[StoryProject][f{0}]:{1}查无占位桩，放弃挂载 uid={2} src={3}", Time.frameCount, LogTag, entry.uid, entry.sourcePath, ELogModule.Story);
			state = EResUnitState.Failed;
			return false;
		}
		Transform transform = stub.transform;
		m_StubSnapshot = StoryResStubSnapshot.Capture(transform);
		Transform container = m_StubSnapshot.container;
		bool flag = mountingRoot != null && IsSelfCreatedInstance;
		Transform container2 = (flag ? mountingRoot : container);
		GameObject gameObject = CreateInstance(container2);
		if (gameObject == null)
		{
			MJLog.LogError("[StoryProject][f{0}]:{1}实例创建失败 uid={2} src={3}", Time.frameCount, LogTag, entry.uid, entry.sourcePath, ELogModule.Story);
			state = EResUnitState.Failed;
			return false;
		}
		registry.Unregister(stub);
		transform.SetParent(null);
		UnityEngine.Object.Destroy(stub.gameObject);
		if (flag)
		{
			gameObject.SetActive(value: false);
			gameObject.transform.SetParent(container, worldPositionStays: false);
		}
		gameObject.transform.localPosition = m_StubSnapshot.localPosition;
		gameObject.transform.localRotation = m_StubSnapshot.localRotation;
		gameObject.transform.localScale = m_StubSnapshot.localScale;
		ApplyRectSnapshot(gameObject.transform);
		gameObject.transform.SetSiblingIndex(m_StubSnapshot.siblingIndex);
		gameObject.name = m_StubSnapshot.goName;
		m_Instance = gameObject;
		isMountedEver = true;
		MountMarker(registry, gameObject);
		ApplyOverrideRecords(gameObject.transform);
		return true;
	}

	protected virtual GameObject CreateInstance(Transform container)
	{
		if (m_SourcePrefab == null)
		{
			MJLog.LogError("[StoryProject][f{0}]:{1}源资产为空 src={2}", Time.frameCount, LogTag, realPath, ELogModule.Story);
			return null;
		}
		return UnityEngine.Object.Instantiate(m_SourcePrefab, container, worldPositionStays: false);
	}

	private void MountMarker(StoryObjectRegistry registry, GameObject inst)
	{
		StoryObjectMarker storyObjectMarker = inst.GetComponent<StoryObjectMarker>();
		if (storyObjectMarker == null)
		{
			storyObjectMarker = inst.AddComponent<StoryObjectMarker>();
		}
		storyObjectMarker.id = entry.uid;
		storyObjectMarker.sourcePath = entry.sourcePath;
		storyObjectMarker.isStub = false;
		registry.Register(storyObjectMarker);
	}

	private void ApplyOverrideRecords(Transform instRoot)
	{
		StoryResEntry storyResEntry = entry;
		if (!storyResEntry.overrides.IsEmpty)
		{
			if (m_OverrideApplier == null)
			{
				m_OverrideApplier = new OverrideApplier();
			}
			m_OverrideApplier.Apply(in storyResEntry.overrides, instRoot);
		}
	}

	public void ActivateMounted()
	{
		if (!(m_Instance == null))
		{
			m_Instance.SetActive(m_StubSnapshot.isActiveSelf);
			OnMounted(m_StubSnapshot.container);
		}
	}

	public virtual void Unload(bool isRestoreStub, StoryObjectRegistry registry)
	{
		if (m_Instance != null)
		{
			UnmountMarker(registry);
			if (isRestoreStub && entry.uid != 0L)
			{
				try
				{
					StoryObjectMarker storyObjectMarker = StoryRuntimeHelper.CreateResStub(entry, in m_StubSnapshot);
					if (registry != null && storyObjectMarker != null)
					{
						registry.Register(storyObjectMarker);
					}
				}
				catch (Exception arg)
				{
					MJLog.LogError("[StoryProject][f{0}]:{1}回植桩失败 uid={2} ex={3}", Time.frameCount, LogTag, entry.uid, arg, ELogModule.Story);
				}
			}
			DestroyInstance();
			m_Instance = null;
		}
		if (m_Handle.IsValid)
		{
			m_Handle.Dispose();
		}
		m_Handle = default;
		m_SourcePrefab = null;
		int bindingApplied = BindingApplied;
		if (bindingApplied > m_AppliedEver)
		{
			m_AppliedEver = bindingApplied;
		}
		m_Applied = null;
		m_OverrideApplier = null;
		m_PendingRebuild.Clear();
		state = EResUnitState.Unloaded;
	}

	private void UnmountMarker(StoryObjectRegistry registry)
	{
		StoryObjectMarker component = m_Instance.GetComponent<StoryObjectMarker>();
		if (!(component == null))
		{
			registry?.Unregister(component);
			UnityEngine.Object.Destroy(component);
		}
	}

	protected virtual void DestroyInstance()
	{
		m_Instance.transform.SetParent(null);
		UnityEngine.Object.Destroy(m_Instance);
	}

	private void AddPendingRebuild(PlayableDirector director)
	{
		if (director == null)
		{
			return;
		}
		for (int i = 0; i < m_PendingRebuild.Count; i++)
		{
			if (m_PendingRebuild.get_Item(i) == director)
			{
				return;
			}
		}
		m_PendingRebuild.Add(director);
	}

	public void RebuildDirtyGraphs()
	{
		if (m_PendingRebuild.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_PendingRebuild.Count; i++)
		{
			PlayableDirector playableDirector = m_PendingRebuild.get_Item(i);
			if (!(playableDirector == null) && playableDirector.playableGraph.IsValid())
			{
				playableDirector.RebuildGraph();
			}
		}
		m_PendingRebuild.Clear();
	}

	private void ApplyRectSnapshot(Transform instT)
	{
		if (m_StubSnapshot.isRect && instT is RectTransform rectTransform)
		{
			rectTransform.anchorMin = m_StubSnapshot.anchorMin;
			rectTransform.anchorMax = m_StubSnapshot.anchorMax;
			rectTransform.pivot = m_StubSnapshot.pivot;
			rectTransform.sizeDelta = m_StubSnapshot.sizeDelta;
			rectTransform.anchoredPosition3D = m_StubSnapshot.anchoredPosition3D;
		}
	}
}
