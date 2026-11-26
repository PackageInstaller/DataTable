using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Story.Identity;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story.ResStream;

public class StoryResController
{
	private enum ERefResolveState
	{
		Ok,
		OwnerNotReady,
		PathMismatch
	}

	private readonly List<StoryResUnit> m_Units = new List<StoryResUnit>();

	private int m_LoadPending;

	private Action m_OnLoaded;

	private bool m_IsBaseStructureLoadStarted;

	private int m_SkippedByPlatform;

	private int m_SkippedUnstripped;

	private StoryObjectRegistry m_Registry;

	private List<StoryRefIndexRecord> m_RefIndex;

	private Dictionary<long, List<StoryRefIndexRecord>> m_RefIndexByOwner;

	private List<BindingRecord> m_BindingIndex;

	private Dictionary<TrackAsset, long> m_TrackTargetUid;

	private readonly HashSet<long> m_MainPlayerUids = new HashSet<long>();

	private const string k_MountingRootName = "[ResStreamMounting]";

	private Transform m_MountingRoot;

	private StoryResWindowScheduler m_Scheduler;

	private StorySection m_Section;

	public IReadOnlyList<StoryResUnit> Units => m_Units;

	public StoryObjectRegistry ObjectRegistry => m_Registry;

	public int SkippedByPlatform => m_SkippedByPlatform;

	public int SkippedUnstripped => m_SkippedUnstripped;

	public StoryResWindowScheduler WindowScheduler => m_Scheduler;

	public void Init(StoryResStreamConfigAsset cfg, StoryController storyController, StorySection section)
	{
		m_Scheduler?.Reset();
		m_Scheduler = new StoryResWindowScheduler();
		m_Section = section;
		m_Units.Clear();
		m_MainPlayerUids.Clear();
		m_IsBaseStructureLoadStarted = false;
		m_LoadPending = 0;
		m_OnLoaded = null;
		m_SkippedByPlatform = 0;
		m_SkippedUnstripped = 0;
		m_RefIndex = null;
		m_RefIndexByOwner = null;
		m_BindingIndex = null;
		m_TrackTargetUid = null;
		if (cfg == null)
		{
			m_Scheduler.Init(this, section);
			return;
		}
		m_RefIndex = cfg.refIndex;
		m_BindingIndex = cfg.bindingIndex;
		BuildRefIndexByOwner();
		CollectVfx(cfg.vfx, cfg.vfxMobile);
		CollectCommonVfx(cfg.commonVfx);
		CollectCharacters(cfg.characters, storyController);
		CollectL2dOrSpines(cfg.l2dOrSpines);
		CollectAssets(cfg.assets);
		DispatchBindings(m_BindingIndex);
		m_Scheduler.Init(this, section);
		int num = 0;
		for (int i = 0; i < m_Units.Count; i++)
		{
			if (m_Units.get_Item(i).entry.uid == 0L || m_Units.get_Item(i).entry.ownerId == 0L)
			{
				num++;
			}
		}
		if (num > 0)
		{
			MJLog.LogError("[StoryProject][f{0}]:【流式加载】{1} 个 unit 缺身份（uid/ownerId=0），config 未用新版采集重采，流式加载将空转", Time.frameCount, num, ELogModule.Story);
		}
	}

	private void DispatchBindings(List<BindingRecord> bindingIndex)
	{
		if (bindingIndex == null || bindingIndex.Count == 0 || m_Units.Count == 0)
		{
			return;
		}
		Dictionary<long, List<BindingRecord>> dictionary = new Dictionary<long, List<BindingRecord>>();
		for (int i = 0; i < bindingIndex.Count; i++)
		{
			long ownerId = bindingIndex.get_Item(i).target.ownerId;
			if (ownerId != 0L)
			{
				if (!dictionary.TryGetValue(ownerId, out var value))
				{
					value = new List<BindingRecord>();
					dictionary.set_Item(ownerId, value);
				}
				value.Add(bindingIndex.get_Item(i));
			}
		}
		for (int j = 0; j < m_Units.Count; j++)
		{
			if (dictionary.TryGetValue(m_Units.get_Item(j).entry.uid, out var value2))
			{
				m_Units.get_Item(j).SetBindings(value2.ToArray());
			}
		}
	}

	private static int CountStripped<T>(List<T> list) where T : StoryResEntry
	{
		if (list == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != null && list.get_Item(i).isStripped)
			{
				num++;
			}
		}
		return num;
	}

	private void CollectVfx(List<VfxResEntry> pc, List<VfxResEntry> mobile)
	{
		bool flag = AppConfigManager.IsMobilePlatform && mobile != null && mobile.Count > 0;
		List<VfxResEntry> list = (flag ? mobile : pc);
		m_SkippedByPlatform = CountStripped(flag ? pc : mobile);
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != null)
			{
				if (!list.get_Item(i).isStripped)
				{
					m_SkippedUnstripped++;
				}
				else
				{
					m_Units.Add(new VfxResUnit(list.get_Item(i)));
				}
			}
		}
	}

	private void CollectCommonVfx(List<VfxResEntry> common)
	{
		if (common == null)
		{
			return;
		}
		for (int i = 0; i < common.Count; i++)
		{
			if (common.get_Item(i) != null)
			{
				if (!common.get_Item(i).isStripped)
				{
					m_SkippedUnstripped++;
				}
				else
				{
					m_Units.Add(new VfxResUnit(common.get_Item(i)));
				}
			}
		}
	}

	private void CollectCharacters(List<CharacterResEntry> characters, StoryController storyController)
	{
		if (characters == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < characters.Count; i++)
		{
			if (characters.get_Item(i) == null)
			{
				continue;
			}
			if (!characters.get_Item(i).isStripped)
			{
				m_SkippedUnstripped++;
			}
			else if (characters.get_Item(i).isMainPlayer)
			{
				if (flag)
				{
					MJLog.LogError("[StoryProject][f{0}]:【流式加载】同一剧情多个主角槽位 src={1}", Time.frameCount, characters.get_Item(i).sourcePath, ELogModule.Story);
					continue;
				}
				flag = true;
				m_MainPlayerUids.Add(characters.get_Item(i).uid);
				m_Units.Add(new MainPlayerResUnit(characters.get_Item(i), storyController));
			}
			else
			{
				m_Units.Add(new CharacterResUnit(characters.get_Item(i)));
			}
		}
	}

	private void CollectL2dOrSpines(List<L2dOrSpineResEntry> l2dOrSpines)
	{
		if (l2dOrSpines == null)
		{
			return;
		}
		for (int i = 0; i < l2dOrSpines.Count; i++)
		{
			if (l2dOrSpines.get_Item(i) != null)
			{
				if (!l2dOrSpines.get_Item(i).isStripped)
				{
					m_SkippedUnstripped++;
				}
				else
				{
					m_Units.Add(new L2dOrSpineResUnit(l2dOrSpines.get_Item(i)));
				}
			}
		}
	}

	private void CollectAssets(List<AssetResEntry> assets)
	{
		if (assets == null)
		{
			return;
		}
		for (int i = 0; i < assets.Count; i++)
		{
			if (assets.get_Item(i) != null)
			{
				if (!assets.get_Item(i).isStripped)
				{
					m_SkippedUnstripped++;
				}
				else
				{
					m_Units.Add(new AssetResUnit(assets.get_Item(i)));
				}
			}
		}
	}

	public void LoadBaseStructure(Action onAllLoaded = null)
	{
		if (m_IsBaseStructureLoadStarted)
		{
			MJLog.LogError("[StoryProject][f{0}]:【流式加载】LoadBaseStructure 再入被拒绝 pending={1}", Time.frameCount, m_LoadPending, ELogModule.Story);
			return;
		}
		m_IsBaseStructureLoadStarted = true;
		m_OnLoaded = onAllLoaded;
		m_LoadPending = 0;
		IReadOnlyList<int> initialLoadUnits = m_Scheduler.InitialLoadUnits;
		for (int i = 0; i < initialLoadUnits.Count; i++)
		{
			if (NeedLoad(m_Units.get_Item(initialLoadUnits.get_Item(i))))
			{
				m_LoadPending++;
			}
		}
		if (m_LoadPending == 0)
		{
			FinishLoad();
			return;
		}
		for (int j = 0; j < initialLoadUnits.Count; j++)
		{
			StoryResUnit storyResUnit = m_Units.get_Item(initialLoadUnits.get_Item(j));
			if (NeedLoad(storyResUnit))
			{
				storyResUnit.Load(OnUnitLoaded);
			}
		}
	}

	private static bool NeedLoad(StoryResUnit u)
	{
		EResUnitState state = u.state;
		if (state != EResUnitState.None && state != EResUnitState.Unloaded)
		{
			return state == EResUnitState.Failed;
		}
		return true;
	}

	private void OnUnitLoaded(StoryResUnit unit)
	{
		if (--m_LoadPending <= 0)
		{
			FinishLoad();
		}
	}

	private void FinishLoad()
	{
		LogLoadResult();
		Action onLoaded = m_OnLoaded;
		m_OnLoaded = null;
		onLoaded?.Invoke();
	}

	private void LogLoadResult()
	{
		int num = 0;
		for (int i = 0; i < m_Units.Count; i++)
		{
			if (m_Units.get_Item(i).state == EResUnitState.Failed)
			{
				num++;
				MJLog.LogError("[StoryProject][f{0}]:【流式加载】装载失败 src={1}", Time.frameCount, m_Units.get_Item(i).entry.sourcePath, ELogModule.Story);
			}
		}
	}

	public void Build()
	{
		if (m_Registry != null)
		{
			for (int i = 0; i < m_Units.Count; i++)
			{
				BuildUnitInternal(m_Units.get_Item(i), m_Registry);
			}
		}
	}

	public void BuildAndStart(Transform storyRoot, Transform contentRoot, Action onStarted)
	{
		m_Registry = new StoryObjectRegistry();
		m_Registry.BuildFrom(storyRoot, contentRoot);
		EnsureMountingRoot(storyRoot);
		BuildTrackIndex();
		RegisterActorModels();
		Build();
		if (m_Scheduler == null)
		{
			m_Scheduler = new StoryResWindowScheduler();
			m_Scheduler.Init(this, m_Section);
		}
		m_Scheduler.Start();
		onStarted?.Invoke();
	}

	private void EnsureMountingRoot(Transform storyRoot)
	{
		if (!(m_MountingRoot != null) && !(storyRoot == null))
		{
			GameObject gameObject = new GameObject("[ResStreamMounting]");
			gameObject.hideFlags = HideFlags.DontSave;
			gameObject.transform.SetParent(storyRoot, worldPositionStays: false);
			gameObject.SetActive(value: false);
			m_MountingRoot = gameObject.transform;
		}
	}

	public void SetCurrentFragment(StoryFragment fragment)
	{
		m_Scheduler?.SetCurrentFragment(fragment);
	}

	public void PrewarmFragment(StoryFragment fragment)
	{
		m_Scheduler?.PrewarmFragment(fragment);
	}

	public void Update(float deltaTime)
	{
		m_Scheduler?.Update(deltaTime);
	}

	public void BuildUnit(StoryResUnit unit)
	{
		if (unit != null && m_Registry != null)
		{
			BuildUnitInternal(unit, m_Registry);
		}
	}

	private void BuildUnitInternal(StoryResUnit unit, StoryObjectRegistry registry)
	{
		if (!unit.IsLoaded)
		{
			return;
		}
		StoryObjectMarker stub = null;
		if (!unit.IsMounted && unit.entry.uid != 0L)
		{
			StoryObjectMarker storyObjectMarker = registry.ResolveMarker(unit.entry.uid);
			if (storyObjectMarker != null && storyObjectMarker.isStub)
			{
				stub = storyObjectMarker;
			}
		}
		bool isMounted = unit.IsMounted;
		unit.Build(registry, stub, m_MountingRoot);
		if (!isMounted && unit.IsMounted)
		{
			RestoreRefIndexFor(unit.entry.uid);
			RestoreRefIndexForAncestorHolders(unit);
			unit.ActivateMounted();
		}
		unit.RebuildDirtyGraphs();
	}

	private void BuildRefIndexByOwner()
	{
		m_RefIndexByOwner = null;
		if (m_RefIndex == null || m_RefIndex.Count == 0)
		{
			return;
		}
		m_RefIndexByOwner = new Dictionary<long, List<StoryRefIndexRecord>>();
		for (int i = 0; i < m_RefIndex.Count; i++)
		{
			StoryRefIndexRecord rec = m_RefIndex.get_Item(i);
			AddRefIndexOwner(rec.holder.ownerId, in rec);
			if (rec.target.ownerId != rec.holder.ownerId)
			{
				AddRefIndexOwner(rec.target.ownerId, in rec);
			}
		}
	}

	private void AddRefIndexOwner(long ownerId, in StoryRefIndexRecord rec)
	{
		if (ownerId != 0L)
		{
			if (!m_RefIndexByOwner.TryGetValue(ownerId, out var value))
			{
				value = new List<StoryRefIndexRecord>();
				m_RefIndexByOwner.set_Item(ownerId, value);
			}
			value.Add(rec);
		}
	}

	private void RestoreRefIndexFor(long uid)
	{
		if (m_RefIndexByOwner != null && m_Registry != null && m_RefIndexByOwner.TryGetValue(uid, out var value))
		{
			List<IStreamRefHolder> list = AzurCollectionPool<List<IStreamRefHolder>, IStreamRefHolder>.Get();
			for (int i = 0; i < value.Count; i++)
			{
				RestoreRefRecord(value.get_Item(i), list);
			}
			AzurCollectionPool<List<IStreamRefHolder>, IStreamRefHolder>.Release(list);
		}
	}

	private void RestoreRefIndexForAncestorHolders(StoryResUnit unit)
	{
		if (m_RefIndexByOwner == null || m_Registry == null)
		{
			return;
		}
		Transform instanceTransform = unit.InstanceTransform;
		if (instanceTransform == null || !m_RefIndexByOwner.TryGetValue(unit.entry.ownerId, out var value))
		{
			return;
		}
		List<IStreamRefHolder> list = AzurCollectionPool<List<IStreamRefHolder>, IStreamRefHolder>.Get();
		for (int i = 0; i < value.Count; i++)
		{
			StoryObjectRegistry registry = m_Registry;
			StoryRefIndexRecord storyRefIndexRecord = value.get_Item(i);
			Transform transform = registry.ResolveRef(in storyRefIndexRecord.holder);
			if (!(transform == null) && !(transform == instanceTransform) && instanceTransform.IsChildOf(transform))
			{
				RestoreRefRecord(value.get_Item(i), list);
			}
		}
		AzurCollectionPool<List<IStreamRefHolder>, IStreamRefHolder>.Release(list);
	}

	private void RestoreRefRecord(in StoryRefIndexRecord rec, List<IStreamRefHolder> holders)
	{
		Transform transform = m_Registry.ResolveRef(in rec.holder);
		if (transform == null)
		{
			return;
		}
		Transform transform2 = m_Registry.ResolveRef(in rec.target);
		if (transform2 == null)
		{
			return;
		}
		transform.GetComponents(holders);
		int num = 0;
		for (int i = 0; i < holders.Count; i++)
		{
			if (holders.get_Item(i).HolderKind == rec.holderKind)
			{
				if (num == rec.nthHolder)
				{
					holders.get_Item(i).RestoreStreamRef(rec.slot, transform2);
					return;
				}
				num++;
			}
		}
		MJLog.LogError("[StoryProject][f{0}]:【引用索引】节点上找不到该 holder node={1} kind={2} nth={3}", Time.frameCount, transform.name, rec.holderKind, rec.nthHolder, ELogModule.Story);
	}

	private void RegisterActorModels()
	{
		List<CharacterActor> characterActors = GetCharacterActors();
		if (characterActors == null)
		{
			return;
		}
		for (int i = 0; i < characterActors.Count; i++)
		{
			CharacterActor characterActor = characterActors.get_Item(i);
			if (!(characterActor == null) && characterActor.modelUid != 0L)
			{
				if (characterActor.GetEntityGo == null)
				{
					characterActor.AddLoadCompleteAction(OnActorModelLoaded);
				}
				else
				{
					RegisterActorModel(characterActor);
				}
			}
		}
	}

	private void OnActorModelLoaded()
	{
		if (m_Registry == null)
		{
			return;
		}
		List<CharacterActor> characterActors = GetCharacterActors();
		if (characterActors == null)
		{
			return;
		}
		for (int i = 0; i < characterActors.Count; i++)
		{
			CharacterActor characterActor = characterActors.get_Item(i);
			if (!(characterActor == null) && characterActor.modelUid != 0L && !(characterActor.GetEntityGo == null))
			{
				RegisterActorModel(characterActor);
			}
		}
	}

	private void RegisterActorModel(CharacterActor actor)
	{
		GameObject getEntityGo = actor.GetEntityGo;
		StoryObjectMarker storyObjectMarker = getEntityGo.GetComponent<StoryObjectMarker>();
		if (!(storyObjectMarker != null) || storyObjectMarker.id != actor.modelUid)
		{
			if (storyObjectMarker == null)
			{
				storyObjectMarker = getEntityGo.AddComponent<StoryObjectMarker>();
			}
			else if (storyObjectMarker.id != 0L)
			{
				MJLog.LogError("[StoryProject][f{0}]:【角色引用】模型根上已有他人身份 node={1} 已有={2} 新={3}", Time.frameCount, getEntityGo.name, storyObjectMarker.id, actor.modelUid, ELogModule.Story);
			}
			storyObjectMarker.id = actor.modelUid;
			storyObjectMarker.sourcePath = actor.resPath;
			storyObjectMarker.isStub = false;
			m_Registry.Register(storyObjectMarker);
			RestoreRefIndexFor(actor.modelUid);
		}
	}

	private List<CharacterActor> GetCharacterActors()
	{
		if (m_Section == null || m_Section.layout == null)
		{
			return null;
		}
		return m_Section.layout.characterActors;
	}

	public void UnloadAll()
	{
		LogFinalReconcile();
		for (int i = 0; i < m_Units.Count; i++)
		{
			m_Units.get_Item(i).Unload(isRestoreStub: false, m_Registry);
		}
		m_Units.Clear();
		m_OnLoaded = null;
		m_Registry?.Clear();
		m_Registry = null;
		m_RefIndex = null;
		m_RefIndexByOwner = null;
		m_BindingIndex = null;
		m_TrackTargetUid = null;
		m_Scheduler?.Reset();
		m_Scheduler = null;
		m_Section = null;
		if (m_MountingRoot != null)
		{
			DestroyNode(m_MountingRoot.gameObject);
			m_MountingRoot = null;
		}
	}

	public void UnloadUnit(StoryResUnit unit)
	{
		if (unit != null && unit.state != EResUnitState.None)
		{
			unit.Unload(isRestoreStub: true, m_Registry);
		}
	}

	private void LogFinalReconcile()
	{
		if (m_Units.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < m_Units.Count; i++)
		{
			StoryResUnit storyResUnit = m_Units.get_Item(i);
			if (storyResUnit.isMountedEver)
			{
				num++;
			}
			num2 += storyResUnit.BindingTotal;
			num3 += storyResUnit.BindingApplied;
		}
		int num4 = m_RefIndex?.Count ?? 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		if (m_RefIndex != null && m_Registry != null)
		{
			for (int j = 0; j < m_RefIndex.Count; j++)
			{
				StoryRefIndexRecord storyRefIndexRecord = m_RefIndex.get_Item(j);
				ERefResolveState eRefResolveState = ClassifyRef(in storyRefIndexRecord.holder);
				storyRefIndexRecord = m_RefIndex.get_Item(j);
				ERefResolveState eRefResolveState2 = ClassifyRef(in storyRefIndexRecord.target);
				if (eRefResolveState == ERefResolveState.Ok && eRefResolveState2 == ERefResolveState.Ok)
				{
					num5++;
				}
				else if (eRefResolveState == ERefResolveState.PathMismatch || eRefResolveState2 == ERefResolveState.PathMismatch)
				{
					num7++;
				}
				else
				{
					num6++;
				}
			}
		}
		if (num >= m_Units.Count && num3 < num2)
		{
		}
	}

	private ERefResolveState ClassifyRef(in StoryObjectRef reference)
	{
		Transform transform = m_Registry.ResolveMounted(reference.ownerId);
		if (transform == null)
		{
			return ERefResolveState.OwnerNotReady;
		}
		if (PathResolver.ResolveTransformSilent(transform, reference.localPath) == null)
		{
			return ERefResolveState.PathMismatch;
		}
		return ERefResolveState.Ok;
	}

	public bool IsMainPlayer(long uid)
	{
		if (uid != 0L)
		{
			return m_MainPlayerUids.Contains(uid);
		}
		return false;
	}

	public bool IsMainPlayerTakenOver()
	{
		return m_MainPlayerUids.Count > 0;
	}

	public bool IsUnitMounted(long uid)
	{
		if (uid == 0L)
		{
			return false;
		}
		for (int i = 0; i < m_Units.Count; i++)
		{
			if (m_Units.get_Item(i).entry.uid == uid)
			{
				return m_Units.get_Item(i).IsMounted;
			}
		}
		return false;
	}

	public long ResolveTrackTargetUid(TrackAsset track)
	{
		if (m_TrackTargetUid == null || track == null)
		{
			return 0L;
		}
		m_TrackTargetUid.TryGetValue(track, out var value);
		return value;
	}

	public void BuildTrackIndex()
	{
		m_TrackTargetUid = null;
		if (m_BindingIndex == null || m_BindingIndex.Count == 0)
		{
			return;
		}
		m_TrackTargetUid = new Dictionary<TrackAsset, long>();
		for (int i = 0; i < m_BindingIndex.Count; i++)
		{
			BindingRecord b = m_BindingIndex.get_Item(i);
			if (b.kind != BindKind.GenericTrack)
			{
				continue;
			}
			PlayableDirector playableDirector = TimelineBindingRestorer.ResolveDirector(m_Registry, in b);
			if (!(playableDirector == null) && playableDirector.playableAsset is TimelineAsset timelineAsset)
			{
				TrackAsset trackAsset = PathResolver.ResolveTrack(timelineAsset, b.trackPath);
				if (trackAsset == null)
				{
					MJLog.LogError("[StoryProject][f{0}]:【轨道索引】轨道解不到 director={1} timeline={2} target={3} track={4}", Time.frameCount, PathResolver.PathToString(b.director.localPath), timelineAsset.name, PathResolver.PathToString(b.target.localPath), PathResolver.PathToString(b.trackPath), ELogModule.Story);
				}
				else
				{
					m_TrackTargetUid.set_Item(trackAsset, b.target.ownerId);
				}
			}
		}
	}

	private void DestroyNode(GameObject go)
	{
		UnityEngine.Object.Destroy(go);
	}
}
