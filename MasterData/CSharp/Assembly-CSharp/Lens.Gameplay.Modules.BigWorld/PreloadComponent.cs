using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.CostProfiler;
using Azur.Gameplay.DungeonDebug;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class PreloadComponent : IClass
{
	private sealed class SummonPreloadPath
	{
		public readonly int SummonType;

		public readonly int ConfigId;

		public readonly int Depth;

		public readonly SummonPreloadPath Parent;

		public SummonPreloadPath(int summonType, int configId, SummonPreloadPath parent)
		{
			SummonType = summonType;
			ConfigId = configId;
			Parent = parent;
			Depth = ((parent == null) ? 1 : (parent.Depth + 1));
		}
	}

	private class MarkReference
	{
		public int entityid;

		private Dictionary<Type, List<long>> m_dict = new Dictionary<Type, List<long>>();

		public void OnReset()
		{
			entityid = 0;
			m_dict.Clear();
		}

		public void Add<TObj>(long hash) where TObj : UnityEngine.Object
		{
			Type typeFromHandle = typeof(TObj);
			List<long> value = null;
			if (!m_dict.TryGetValue(typeFromHandle, out value))
			{
				value = new List<long>();
				m_dict.Add(typeFromHandle, value);
			}
			value.Add(hash);
			CommonManager<TObj>.MarkReference(hash, entityid);
		}

		public void Remove<TObj>() where TObj : UnityEngine.Object
		{
			Type typeFromHandle = typeof(TObj);
			if (m_dict.TryGetValue(typeFromHandle, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					CommonManager<TObj>.UnmarkReference(value.get_Item(i), entityid);
				}
				m_dict.Remove(typeFromHandle);
			}
		}
	}

	public enum EStoreStatus
	{
		None,
		Loading,
		ClipLoading,
		Success,
		Failed
	}

	public class PreloadHandle
	{
		public CancellationTokenSource cts_PreloadTask;

		public CancellationTokenSource cts_FrameCreateTask;

		public CancellationTokenSource cts_CreateEntity;

		public void OnReset()
		{
			cts_PreloadTask = null;
			cts_FrameCreateTask = null;
			cts_CreateEntity = null;
		}
	}

	protected Dictionary<long, ModelStoreData> m_modelStoreDic = new Dictionary<long, ModelStoreData>();

	private Dictionary<long, EffectStoreData> m_effectStoreDic = new Dictionary<long, EffectStoreData>();

	private Dictionary<long, string> m_bulletStoreDic = new Dictionary<long, string>();

	private Dictionary<long, TimelineStoreData> m_timelineStoreDic = new Dictionary<long, TimelineStoreData>();

	private Dictionary<long, TextureStoreData> m_textureStoreDic = new Dictionary<long, TextureStoreData>();

	private Dictionary<long, GraphStoreData> m_graphStoreDic = new Dictionary<long, GraphStoreData>();

	private List<ReferenceClipLoadTaskHandle> m_preloadClipHandles = new List<ReferenceClipLoadTaskHandle>();

	private Dictionary<int, string> m_commonSkillPreload = new Dictionary<int, string>();

	private Dictionary<long, string> m_fsmConfigStoreDic = new Dictionary<long, string>();

	private PreloadAnimatorData m_animatorControllerPreloadData;

	private Dictionary<long, string> m_MountControlConfigStoreDic = new Dictionary<long, string>();

	private Dictionary<long, string> m_CharacterControlConfigStoreDic = new Dictionary<long, string>();

	private Dictionary<long, string> m_bakeAnimationConfigStoreDic = new Dictionary<long, string>();

	private string animatorTimelinePreloadPath;

	private Dictionary<long, string> m_animatorTimelineStoreDic = new Dictionary<long, string>();

	private List<string> m_bulletPath = new List<string>();

	private readonly Dictionary<long, int> m_bulletExtraPreloadCounts = new Dictionary<long, int>();

	private readonly Dictionary<long, int> m_effectExtraPreloadCounts = new Dictionary<long, int>();

	private List<int> m_elementIds = new List<int>();

	public int priority;

	public string preloadName;

	public Action onPreloadFinish;

	public long controllerHash;

	private bool m_cancelPreload;

	private const int MaxSummonPreloadDepth = 16;

	private SummonPreloadPath m_summonPreloadPath;

	private List<ConfigPreloadSummonInfo> summonList = new List<ConfigPreloadSummonInfo>();

	private List<ConfigPreloadHenShinInfo> henShinList = new List<ConfigPreloadHenShinInfo>();

	private bool isSkillAnimationLoaded = true;

	private readonly MarkReference m_markReference = new MarkReference();

	private ClassHandler<PreloadComponent> m_childPreload;

	private List<ClassHandler<PreloadComponent>> m_bulletPreloads = new List<ClassHandler<PreloadComponent>>();

	private List<ClassHandler<PreloadComponent>> m_summonPreloads = new List<ClassHandler<PreloadComponent>>();

	private List<ClassHandler<PreloadComponent>> m_henShinPreloads = new List<ClassHandler<PreloadComponent>>();

	private List<ClassHandler<PreloadComponent>> m_skillPreloads;

	protected PreloadHandle m_preloadHandle = new PreloadHandle();

	public LoadPriority Priority { get; set; }

	public abstract string className { get; }

	protected abstract int configID { get; set; }

	protected abstract int entityID { get; set; }

	public int ConfigID => configID;

	public int EntityID
	{
		get
		{
			return entityID;
		}
		protected set
		{
			entityID = value;
			m_markReference.entityid = entityID;
		}
	}

	public bool cancelPreload
	{
		get
		{
			return m_cancelPreload;
		}
		set
		{
			if (m_cancelPreload != value)
			{
				m_cancelPreload = value;
				if (m_cancelPreload)
				{
					Cancel();
				}
			}
			if (childPreload != null)
			{
				childPreload.cancelPreload = value;
			}
			if (m_skillPreloads != null)
			{
				foreach (ClassHandler<PreloadComponent> skillPreload in m_skillPreloads)
				{
					skillPreload.classObj.cancelPreload = value;
				}
			}
			if (m_bulletPreloads != null)
			{
				foreach (ClassHandler<PreloadComponent> bulletPreload in m_bulletPreloads)
				{
					ClassManager.Free(bulletPreload.classObj);
					bulletPreload.Reset();
				}
				m_bulletPreloads.Clear();
			}
			if (m_summonPreloads == null)
			{
				return;
			}
			foreach (ClassHandler<PreloadComponent> summonPreload in m_summonPreloads)
			{
				ClassManager.Free(summonPreload.classObj);
				summonPreload.Reset();
			}
			m_summonPreloads.Clear();
			summonList.Clear();
		}
	}

	public PreloadComponent childPreload
	{
		get
		{
			return m_childPreload.classObj;
		}
		set
		{
			if (value != null)
			{
				m_childPreload = new ClassHandler<PreloadComponent>(value);
			}
			else
			{
				m_childPreload.Reset();
			}
		}
	}

	protected virtual EntityPreloadManager.EFrameActionTaskGroup frameActionTaskGroup => EntityPreloadManager.EFrameActionTaskGroup.NULL;

	protected virtual int frameActionTaskWeight => 1;

	private bool isBattleType
	{
		get
		{
			bool result = true;
			if (!(this is PreloadHeroComponent) && !(this is PreloadMonsterComponent) && !(this is PreloadPetComponent))
			{
				result = false;
			}
			return result;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected void RememberLoadPath(string path, string manager, [CallerMemberName] string source = null)
	{
	}

	protected void PreloadModelByPath(ConfigResourceMap data)
	{
		if (!(data != null) || !(data.models != null))
		{
			return;
		}
		for (int i = 0; i < data.models.Count; i++)
		{
			string value = data.models[i].value;
			if (!string.IsNullOrEmpty(value))
			{
				PreloadModelByPath(value);
			}
		}
	}

	protected void PreloadModelByPath(string path)
	{
		int hashCode = path.GetHashCode();
		if (m_modelStoreDic.ContainsKey(hashCode))
		{
			ModelStoreData value = m_modelStoreDic.get_Item((long)hashCode);
			value.count++;
			m_modelStoreDic.set_Item((long)hashCode, value);
		}
		else
		{
			m_modelStoreDic.Add(hashCode, new ModelStoreData
			{
				index = hashCode,
				count = 1,
				path = path
			});
		}
		UnpreloadComponent.AddModelMark(hashCode, EntityID);
		RememberLoadPath(path, "ModelManager", "PreloadModelByPath");
	}

	protected void PreloadHitEffect(ConfigResourceMap data, int preLoadCnt, EStreamLoadPriority streamLoadPriority, EStreamLoadSubPriority streamLoadSubPriority = EStreamLoadSubPriority.Priority1)
	{
		if (data != null && data.hitEffects != null)
		{
			for (int i = 0; i < data.hitEffects.Count; i++)
			{
				PreloadMediaPackEffect(data.hitEffects[i].value, hit: true, preLoadCnt, streamLoadPriority, streamLoadSubPriority);
			}
		}
	}

	protected void PreloadEffect(ConfigResourceMap data, EStreamLoadPriority streamLoadPriority = EStreamLoadPriority.PriorityMax, EStreamLoadSubPriority streamLoadSubPriority = EStreamLoadSubPriority.Priority0)
	{
		if (data != null && data.effects != null)
		{
			for (int i = 0; i < data.effects.Count; i++)
			{
				PreloadMediaPackEffect(data.effects[i].value, hit: false, 1, streamLoadPriority, streamLoadSubPriority);
			}
		}
	}

	protected void PreloadBullets(ConfigResourceMap data)
	{
		if (data != null && data.bullets != null && data.bullets.Count > 0)
		{
			for (int i = 0; i < data.bullets.Count; i++)
			{
				VString vString = data.bullets[i];
				int extraPreloadCount = ((data.bulletExtraPreloadCounts != null && i < data.bulletExtraPreloadCounts.Count) ? Math.Max(0, data.bulletExtraPreloadCounts[i]) : 0);
				PreloadBullet(vString.value, 1, extraPreloadCount);
			}
		}
		if (data != null && data.bulletElements != null && data.bulletElements.Count > 0)
		{
			for (int j = 0; j < data.bulletElements.Count; j++)
			{
				PreloadElement(data.bulletElements[j], 1);
			}
		}
	}

	private static bool TryCreateSummonPath(SummonPreloadPath parent, int summonType, int configId, out SummonPreloadPath path, out string rejectReason)
	{
		path = null;
		rejectReason = null;
		for (SummonPreloadPath summonPreloadPath = parent; summonPreloadPath != null; summonPreloadPath = summonPreloadPath.Parent)
		{
			if (summonPreloadPath.SummonType == summonType && summonPreloadPath.ConfigId == configId)
			{
				rejectReason = "cycle";
				return false;
			}
		}
		if (parent != null && parent.Depth >= 16)
		{
			rejectReason = "depth_limit";
			return false;
		}
		path = new SummonPreloadPath(summonType, configId, parent);
		return true;
	}

	private static void BindSummonPath(PreloadComponent target, SummonPreloadPath path)
	{
		target.m_summonPreloadPath = path;
	}

	[Conditional("MANJUU_ENABLE_LOG")]
	private void LogSummonPreloadRejected(SummonPreloadPath parent, int summonType, int configId, string rejectReason)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Stack<SummonPreloadPath> val = new Stack<SummonPreloadPath>();
		for (SummonPreloadPath summonPreloadPath = parent; summonPreloadPath != null; summonPreloadPath = summonPreloadPath.Parent)
		{
			val.Push(summonPreloadPath);
		}
		StringBuilder stringBuilder = new StringBuilder();
		Enumerator<SummonPreloadPath> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SummonPreloadPath current = enumerator.Current;
				stringBuilder.Append((ESummonedEntityType)current.SummonType).Append(':').Append(current.ConfigId);
				stringBuilder.Append(" -> ");
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		stringBuilder.Append((ESummonedEntityType)summonType).Append(':').Append(configId);
		string arg = stringBuilder.ToString();
		string arg2 = $"{(ESummonedEntityType)summonType}:{configId}";
		string arg3 = $"{objIndex}:{version}";
		int arg4 = ((parent == null) ? 1 : (parent.Depth + 1));
		MJLog.LogError("[召唤预加载保护][frame:{0}][entityId:{1}][preloader:{2}][objIndex:version:{3}][reason:{4}][depth:{5}][target:{6}][path:{7}]", Time.frameCount, EntityID, className, arg3, rejectReason, arg4, arg2, arg, ELogModule.Entity);
	}

	protected void PreloadSummonUnit(ConfigResourceMap data)
	{
		if (!Macro.SUMMONED_PRELOAD || data == null || !(data.allSummonInfos != null) || data.allSummonInfos.Count <= 0)
		{
			return;
		}
		foreach (ConfigPreloadSummonInfo allSummonInfo in data.allSummonInfos)
		{
			summonList.Add(allSummonInfo);
		}
	}

	protected void PreloadHenShinUnit(ConfigResourceMap data)
	{
		if (!(data.henShinInfos != null) || data.henShinInfos.Count <= 0)
		{
			return;
		}
		foreach (ConfigPreloadHenShinInfo henShinInfo in data.henShinInfos)
		{
			henShinList.Add(henShinInfo);
		}
	}

	public long GetAnimatorHash()
	{
		return m_animatorControllerPreloadData.controllerHash;
	}

	public long GetFirstModelHash()
	{
		using (Dictionary<long, ModelStoreData>.Enumerator enumerator = m_modelStoreDic.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current.Key;
			}
		}
		return 0L;
	}

	protected void PreloadSkillAnimationList(List<ConfigSkillAnimation> anims, EStreamLoadPriority streamLoadPriority)
	{
		if (!Macro.ENTITY_WAIT_ANIMATION_LOADED || anims.Count == 0)
		{
			return;
		}
		isSkillAnimationLoaded = false;
		int count = anims.Count;
		Action action = () =>
		{
			count--;
			if (count <= 0)
			{
				isSkillAnimationLoaded = true;
			}
		};
		for (int num = 0; num < anims.Count; num++)
		{
			if (!ResStrategyMgr.preloadSkill.PreloadAllAsset)
			{
				switch (streamLoadPriority)
				{
				case EStreamLoadPriority.PriorityMax:
					break;
				case EStreamLoadPriority.PriorityMiddle:
				{
					ReferenceClipLoadTaskHandle referenceClipLoadTaskHandle2 = AnimatorControllerManager.LoadClipNoBucketsAsync(controllerHash, anims.get_Item(num).stateName, 0, StatePriority.Lod3);
					if (!referenceClipLoadTaskHandle2.isValid)
					{
						action();
						continue;
					}
					referenceClipLoadTaskHandle2.OnCompleted += action;
					RememberSkillAnimationResources(referenceClipLoadTaskHandle2, anims.get_Item(num).stateName);
					m_preloadClipHandles.Add(referenceClipLoadTaskHandle2);
					continue;
				}
				case EStreamLoadPriority.PriorityLow:
				{
					ReferenceClipLoadTaskHandle referenceClipLoadTaskHandle = AnimatorControllerManager.LoadClipNoBucketsAsync(controllerHash, anims.get_Item(num).stateName, 0, StatePriority.Lod4);
					if (!referenceClipLoadTaskHandle.isValid)
					{
						action();
						continue;
					}
					referenceClipLoadTaskHandle.OnCompleted += action;
					RememberSkillAnimationResources(referenceClipLoadTaskHandle, anims.get_Item(num).stateName);
					m_preloadClipHandles.Add(referenceClipLoadTaskHandle);
					continue;
				}
				default:
					continue;
				}
			}
			ReferenceClipLoadTaskHandle referenceClipLoadTaskHandle3 = AnimatorControllerManager.LoadClipNoBucketsAsync(controllerHash, anims.get_Item(num).stateName, 0, StatePriority.Lod2);
			if (!referenceClipLoadTaskHandle3.isValid)
			{
				action();
				continue;
			}
			referenceClipLoadTaskHandle3.OnCompleted += action;
			RememberSkillAnimationResources(referenceClipLoadTaskHandle3, anims.get_Item(num).stateName);
			m_preloadClipHandles.Add(referenceClipLoadTaskHandle3);
		}
	}

	protected void PreloadSkillAnimation(ConfigResourceMap data, EStreamLoadPriority streamLoadPriority)
	{
		if (!(data != null) || !(data.allSkillAnimations != null) || data.allSkillAnimations.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < data.allSkillAnimations.Count; i++)
		{
			if (!ResStrategyMgr.preloadSkill.PreloadAllAsset)
			{
				switch (streamLoadPriority)
				{
				case EStreamLoadPriority.PriorityMax:
					break;
				case EStreamLoadPriority.PriorityMiddle:
				{
					ReferenceClipLoadTaskHandle referenceClipLoadTaskHandle2 = AnimatorControllerManager.PreloadClip(controllerHash, data.allSkillAnimations[i].stateName, StatePriority.Lod3);
					RememberSkillAnimationResources(referenceClipLoadTaskHandle2, data.allSkillAnimations[i].stateName);
					m_preloadClipHandles.Add(referenceClipLoadTaskHandle2);
					continue;
				}
				case EStreamLoadPriority.PriorityLow:
				{
					ReferenceClipLoadTaskHandle referenceClipLoadTaskHandle = AnimatorControllerManager.PreloadClip(controllerHash, data.allSkillAnimations[i].stateName, StatePriority.Lod4);
					RememberSkillAnimationResources(referenceClipLoadTaskHandle, data.allSkillAnimations[i].stateName);
					m_preloadClipHandles.Add(referenceClipLoadTaskHandle);
					continue;
				}
				default:
					continue;
				}
			}
			ReferenceClipLoadTaskHandle referenceClipLoadTaskHandle3 = AnimatorControllerManager.PreloadClip(controllerHash, data.allSkillAnimations[i].stateName, StatePriority.Lod2);
			RememberSkillAnimationResources(referenceClipLoadTaskHandle3, data.allSkillAnimations[i].stateName);
			m_preloadClipHandles.Add(referenceClipLoadTaskHandle3);
		}
	}

	public string GetAnimatorTimelinePreloadPath()
	{
		return animatorTimelinePreloadPath;
	}

	protected void PreloadTimelineList(string path)
	{
		int hashCode = path.GetHashCode();
		if (!m_animatorTimelineStoreDic.ContainsKey(hashCode))
		{
			m_animatorTimelineStoreDic.Add(hashCode, path);
			UnpreloadComponent.AddAnimatorTimelineMark(hashCode, EntityID);
		}
		RememberLoadPath(path, "AnimatorTimelineManager", "PreloadTimelineList");
	}

	protected void PreloadBullet(string path, int preLoadCnt, int extraPreloadCount = 0)
	{
		int hashCode = path.GetHashCode();
		if (!m_bulletStoreDic.ContainsKey(hashCode))
		{
			m_bulletStoreDic.Add(hashCode, path);
			m_bulletPath.Add(path);
		}
		if (extraPreloadCount > 0)
		{
			m_bulletExtraPreloadCounts.set_Item((long)hashCode, m_bulletExtraPreloadCounts.TryGetValue(hashCode, out var value) ? Math.Max(value, extraPreloadCount) : extraPreloadCount);
		}
		RememberLoadPath(path, "SkillConfigManager", "PreloadBullet");
	}

	protected void PreloadElement(int elementId, int preLoadCnt)
	{
		if (!m_elementIds.Contains(elementId))
		{
			m_elementIds.Add(elementId);
		}
	}

	protected void PreloadHitEffect(string path, int preLoadCnt, EStreamLoadPriority streamLoadPriority, EStreamLoadSubPriority streamLoadSubPriority)
	{
		RememberLoadPath(path, "EffectManager", "PreloadHitEffect");
		if (AzurAssets.CheckLocationValid(path))
		{
			int hashCode = path.GetHashCode();
			if (m_effectStoreDic.ContainsKey(hashCode))
			{
				EffectStoreData value = m_effectStoreDic.get_Item((long)hashCode);
				value.count += preLoadCnt;
				m_effectStoreDic.set_Item((long)hashCode, value);
			}
			else
			{
				EffectManager.EGroupPriority priorityByPath = TDEffectPriorityTable.GetPriorityByPath(path);
				m_effectStoreDic.Add(hashCode, new EffectStoreData
				{
					index = hashCode,
					path = path,
					count = preLoadCnt,
					priority = priorityByPath,
					loadPriority = Priority,
					streamLoadPriority = streamLoadPriority,
					streamLoadSubPriority = streamLoadSubPriority
				});
			}
			UnpreloadComponent.AddEffectMark(hashCode, EntityID);
		}
	}

	protected void PreloadEffect(string path, EStreamLoadPriority streamLoadPriority = EStreamLoadPriority.PriorityLow, EStreamLoadSubPriority streamLoadSubPriority = EStreamLoadSubPriority.Priority1, int extraPreloadCount = 0)
	{
		RememberLoadPath(path, "EffectManager", "PreloadEffect");
		if (AzurAssets.CheckLocationValid(path))
		{
			int hashCode = path.GetHashCode();
			if (m_effectStoreDic.ContainsKey(hashCode))
			{
				EffectStoreData value = m_effectStoreDic.get_Item((long)hashCode);
				value.count++;
				m_effectStoreDic.set_Item((long)hashCode, value);
			}
			else
			{
				EffectManager.EGroupPriority priorityByPath = TDEffectPriorityTable.GetPriorityByPath(path);
				m_effectStoreDic.Add(hashCode, new EffectStoreData
				{
					index = hashCode,
					path = path,
					count = 1,
					priority = priorityByPath,
					loadPriority = Priority,
					streamLoadPriority = streamLoadPriority,
					streamLoadSubPriority = streamLoadSubPriority
				});
			}
			if (extraPreloadCount > 0)
			{
				m_effectExtraPreloadCounts.set_Item((long)hashCode, m_effectExtraPreloadCounts.TryGetValue(hashCode, out var value2) ? Math.Max(value2, extraPreloadCount) : extraPreloadCount);
			}
			UnpreloadComponent.AddEffectMark(hashCode, EntityID);
		}
	}

	private void RememberSkillAnimationResources(ReferenceClipLoadTaskHandle handle, string stateName)
	{
	}

	protected void PreloadMediaPackEffect(string mediaPackName, bool hit = false, int cnt = 0, EStreamLoadPriority streamLoadPriority = EStreamLoadPriority.PriorityLow, EStreamLoadSubPriority streamLoadSubPriority = EStreamLoadSubPriority.Priority0, int extraPreloadCount = 0)
	{
		if (string.IsNullOrEmpty(mediaPackName))
		{
			return;
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaPackName);
		if (!(mediaPack == null) && !string.IsNullOrEmpty(mediaPack.GetVfxPrefab(0)) && AzurAssets.CheckLocationValid(mediaPack.GetVfxPrefab(0)))
		{
			if (hit)
			{
				PreloadHitEffect(mediaPack.GetVfxPrefab(0), cnt, streamLoadPriority, streamLoadSubPriority);
			}
			else
			{
				PreloadEffect(mediaPack.GetVfxPrefab(0), streamLoadPriority, streamLoadSubPriority, extraPreloadCount);
			}
		}
	}

	protected void PreloadTimeline(List<string> timelines, EStreamLoadPriority priority = EStreamLoadPriority.PriorityLow)
	{
		for (int i = 0; i < timelines.Count; i++)
		{
			string text = timelines.get_Item(i);
			int hashCode = text.GetHashCode();
			if (m_timelineStoreDic.ContainsKey(hashCode))
			{
				TimelineStoreData value = m_timelineStoreDic.get_Item((long)hashCode);
				value.count++;
				m_timelineStoreDic.set_Item((long)hashCode, value);
			}
			else
			{
				m_timelineStoreDic.Add(hashCode, new TimelineStoreData
				{
					index = hashCode,
					count = 1,
					path = text,
					priority = priority
				});
			}
			UnpreloadComponent.AddTimelineMark(hashCode, EntityID);
			RememberLoadPath(text, "TimelineManager", "PreloadTimeline");
		}
	}

	protected void PreloadTimeline(ConfigArray<VString> timelines, EStreamLoadPriority priority = EStreamLoadPriority.PriorityLow)
	{
		for (int i = 0; i < timelines.Count; i++)
		{
			string value = timelines[i].value;
			int hashCode = value.GetHashCode();
			if (m_timelineStoreDic.ContainsKey(hashCode))
			{
				TimelineStoreData value2 = m_timelineStoreDic.get_Item((long)hashCode);
				value2.count++;
				m_timelineStoreDic.set_Item((long)hashCode, value2);
			}
			else
			{
				m_timelineStoreDic.Add(hashCode, new TimelineStoreData
				{
					index = hashCode,
					count = 1,
					path = value,
					priority = priority
				});
			}
			UnpreloadComponent.AddTimelineMark(hashCode, EntityID);
			RememberLoadPath(value, "TimelineManager", "PreloadTimeline");
		}
	}

	protected void PreloadTimeline(ConfigResourceMap data, EStreamLoadPriority priority = EStreamLoadPriority.PriorityLow)
	{
		if (data != null && data.timelines != null)
		{
			PreloadTimeline(data.timelines, priority);
		}
	}

	protected void PreloadTexture(ConfigResourceMap data)
	{
		if (!(data != null) || !(data.textures != null))
		{
			return;
		}
		for (int i = 0; i < data.textures.Count; i++)
		{
			string value = data.textures[i].value;
			RememberLoadPath(value, "TextureManager", "PreloadTexture");
			int hashCode = value.GetHashCode();
			if (!m_textureStoreDic.ContainsKey(hashCode))
			{
				m_textureStoreDic.Add(hashCode, new TextureStoreData
				{
					index = hashCode,
					path = value
				});
			}
			UnpreloadComponent.AddTextureMark(hashCode, EntityID);
		}
	}

	protected void PreloadAudio(ConfigResourceMap data)
	{
		if (data != null && data.audios != null)
		{
			for (int i = 0; i < data.audios.Count; i++)
			{
				_ = data.audios[i];
			}
		}
	}

	public void PreloadGraph(string path, int count = 1)
	{
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		RememberLoadPath(path, "GraphManager", "PreloadGraph");
		int hashCode = path.GetHashCode();
		if (m_graphStoreDic.TryGetValue(hashCode, out var _))
		{
			GraphStoreData value2 = m_graphStoreDic.get_Item((long)hashCode);
			value2.count += count;
			m_graphStoreDic.set_Item((long)hashCode, value2);
		}
		else
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new Exception("Graph路径为空");
			}
			LoadPriority loadPriority = Priority;
			EntityHandle entity = EntityManager.GetEntity(EntityID);
			if (entity != null && entity.IsValid())
			{
				AliveEntity entity2 = entity.GetEntity<AliveEntity>();
				bool isMainControl = entity2.data.isMainControl;
				switch (entity2.data.entityType)
				{
				case EEntityType.Hero:
				case EEntityType.ControllableEntity:
					loadPriority = ((!isMainControl) ? AssetLoadPriority.GetPriority("Battle_OtherHero_Bt") : AssetLoadPriority.GetPriority("Battle_Hero_Bt"));
					break;
				case EEntityType.Pet:
					loadPriority = ((!isMainControl) ? AssetLoadPriority.GetPriority("Battle_OtherPet_Bt") : AssetLoadPriority.GetPriority("Battle_Pet_Bt"));
					break;
				case EEntityType.KiBoBoss:
				case EEntityType.KiBoAiFriend:
				case EEntityType.KiBo:
				case EEntityType.DefenseTower:
				case EEntityType.BaseTower:
				case EEntityType.KiBoRingNpcEntity:
					loadPriority = AssetLoadPriority.GetPriority("Battle_Monster_Bt");
					break;
				case EEntityType.BattleField:
				case EEntityType.KiBoPVEField:
					loadPriority = AssetLoadPriority.GetPriority("Battle_Field_Fsm");
					break;
				}
			}
			if (loadPriority < Priority)
			{
				loadPriority = Priority;
			}
			m_graphStoreDic.Add(hashCode, new GraphStoreData
			{
				index = hashCode,
				path = path,
				count = count,
				priority = loadPriority
			});
		}
		UnpreloadComponent.AddGraphMark(hashCode, EntityID);
	}

	protected void PreloadModel(string path, int count = 1, int overrideId = -1)
	{
		int num = path.GetHashCode();
		if (overrideId > 0)
		{
			num = overrideId;
		}
		if (m_modelStoreDic.ContainsKey(num))
		{
			if (path == null)
			{
				m_modelStoreDic.Remove(num);
				return;
			}
			ModelStoreData value = m_modelStoreDic.get_Item((long)num);
			value.count += count;
			m_modelStoreDic.set_Item((long)num, value);
			UnpreloadComponent.AddModelMark(num, EntityID);
		}
		else if (string.IsNullOrEmpty(path))
		{
			MJLog.LogError("ID :{0}  的路径为空", num);
		}
		else
		{
			m_modelStoreDic.Add(num, new ModelStoreData
			{
				index = num,
				count = count,
				path = path
			});
			UnpreloadComponent.AddModelMark(num, EntityID);
			RememberLoadPath(path, "ModelManager", "PreloadModel");
		}
	}

	public void PreloadAnimatorController(string path)
	{
		m_animatorControllerPreloadData = new PreloadAnimatorData(path);
		UnpreloadComponent.AddAnimatorConfigMark(m_animatorControllerPreloadData.controllerHash, EntityID);
		RememberLoadPath(path, "AnimatorControllerManager", "PreloadAnimatorController");
	}

	public void PreloadAnimatorController(string path, PriorityData defaultPriorityData)
	{
		m_animatorControllerPreloadData = new PreloadAnimatorData(path, defaultPriorityData);
		UnpreloadComponent.AddAnimatorConfigMark(m_animatorControllerPreloadData.controllerHash, EntityID);
		RememberLoadPath(path, "AnimatorControllerManager", "PreloadAnimatorController");
	}

	public void PreloadAnimatorController(string path, PriorityData defaultPriorityData, PriorityData overridePriorityData)
	{
		m_animatorControllerPreloadData = new PreloadAnimatorData(path, defaultPriorityData, overridePriorityData);
		UnpreloadComponent.AddAnimatorConfigMark(m_animatorControllerPreloadData.controllerHash, EntityID);
		RememberLoadPath(path, "AnimatorControllerManager", "PreloadAnimatorController");
	}

	public void PreloadAnimatorController(string path, string[] stateNames)
	{
		m_animatorControllerPreloadData = new PreloadAnimatorData(path, stateNames);
		UnpreloadComponent.AddAnimatorConfigMark(m_animatorControllerPreloadData.controllerHash, EntityID);
		RememberLoadPath(path, "AnimatorControllerManager", "PreloadAnimatorController");
	}

	public void PreloadAnimatorController(string path, string[] stateNames, PriorityData defaultPriorityData, PriorityData overridePriorityData)
	{
		m_animatorControllerPreloadData = new PreloadAnimatorData(path, defaultPriorityData, stateNames, overridePriorityData);
		UnpreloadComponent.AddAnimatorConfigMark(m_animatorControllerPreloadData.controllerHash, EntityID);
		RememberLoadPath(path, "AnimatorControllerManager", "PreloadAnimatorController");
	}

	public void PreloadAnimatorController(AnimatorController controller)
	{
		m_animatorControllerPreloadData = new PreloadAnimatorData(controller);
		UnpreloadComponent.AddAnimatorConfigMark(m_animatorControllerPreloadData.controllerHash, EntityID);
	}

	public void PreloadAnimatorController(AnimatorController controller, PriorityData defaultPriorityData)
	{
		m_animatorControllerPreloadData = new PreloadAnimatorData(controller, defaultPriorityData);
		UnpreloadComponent.AddAnimatorConfigMark(m_animatorControllerPreloadData.controllerHash, EntityID);
	}

	public void PreloadAnimatorController(AnimatorController controller, PriorityData defaultPriorityData, PriorityData overridePriorityData)
	{
		m_animatorControllerPreloadData = new PreloadAnimatorData(controller, defaultPriorityData, overridePriorityData);
		UnpreloadComponent.AddAnimatorConfigMark(m_animatorControllerPreloadData.controllerHash, EntityID);
	}

	public void EarlyStoreAnimatorController()
	{
		if (m_animatorControllerPreloadData.controllerHash != 0)
		{
			AnimatorControllerManager.EnsureDicEntry(m_animatorControllerPreloadData.controllerHash);
		}
	}

	public async UniTask PreloadAnimatorTimeline(string path, CancellationToken token, StateModeTypeMask modeTypeMask)
	{
		RememberLoadPath(path, "AnimatorTimelineManager", "PreloadAnimatorTimeline");
		if (!AzurAssets.CheckLocationValid(path))
		{
			return;
		}
		animatorTimelinePreloadPath = path;
		long hash = path.GetHashCode();
		bool storeOneOver = false;
		CostProfiler.BeginRecord(entityID, path, CostType.Load, this, "PreloadAnimatorTimeline");
		CommonManager<AnimatorStateTimeLineConfigPreloadData>.StoreOne(hash, path, () =>
		{
			storeOneOver = true;
			CostProfiler.EndRecord(entityID, path, CostType.Load, "PreloadAnimatorTimeline", this, "PreloadAnimatorTimeline");
		}, EntityID, Priority);
		if (!storeOneOver)
		{
			await UniTask.WaitUntil(() => storeOneOver, PlayerLoopTiming.Update, token);
		}
		ConfigAnimatorStateTimeLineConfigPreloadData config = ConfigUObjectTable.GetConfig<ConfigAnimatorStateTimeLineConfigPreloadData>(path);
		if (config == null)
		{
			MJLog.LogError("PreloadAnimatorTimeline config[{0}] is null", path);
			DungeonDebugEntityLoadTracker.ReportResourceFailure(path, "animator_timeline_config_missing");
			return;
		}
		List<string> modeStateNames = TDPreloadStatePriorityTable.GetModeStateNames(modeTypeMask);
		if (modeStateNames == null || modeStateNames.Count == 0)
		{
			return;
		}
		m_markReference.Add<AnimatorStateTimeLineConfigPreloadData>(hash);
		bool flag = false;
		if (config.timelinePaths != null)
		{
			for (int num = 0; num < config.timelinePaths.Count; num++)
			{
				ConfigTimelinePath configTimelinePath = config.timelinePaths[num];
				if (!modeStateNames.Contains(configTimelinePath.stateName))
				{
					continue;
				}
				PreloadTimelineList(config.timelinePaths[num].timelinePath);
				if (!(configTimelinePath.resourceMapIndex == null) && configTimelinePath.resourceMapIndex.Count > 0)
				{
					flag = true;
					for (int num2 = 0; num2 < configTimelinePath.resourceMapIndex.Count; num2++)
					{
						PreloadAnimatorTimelineResource(config.resourceMap, configTimelinePath.resourceMapIndex[num2]);
					}
				}
			}
		}
		if (!flag && config.resourceMap != null)
		{
			ConfigResourceMap resourceMap = config.resourceMap;
			PreloadModelByPath(resourceMap);
			PreloadEffect(resourceMap);
			PreloadTimeline(resourceMap);
			PreloadTexture(resourceMap);
			PreloadAudio(resourceMap);
			PreloadBullets(resourceMap);
		}
	}

	public void PreloadAnimatorTimelineResource(ConfigResourceMap resourceMap, ConfigResourceMapIndex mapIndex)
	{
		switch (mapIndex.Type)
		{
		case RuntimeResourceType.Effect:
			PreloadEffect(resourceMap, mapIndex.IndexList);
			break;
		case RuntimeResourceType.Model:
			PreloadModelByPath(resourceMap, mapIndex.IndexList);
			break;
		case RuntimeResourceType.Bullet:
			PreloadBullets(resourceMap, mapIndex.IndexList);
			break;
		case RuntimeResourceType.Timeline:
			PreloadTimeline(resourceMap, mapIndex.IndexList);
			break;
		case RuntimeResourceType.Audio:
		case RuntimeResourceType.HitEffect:
		case RuntimeResourceType.Skill:
			break;
		}
	}

	protected void PreloadEffect(ConfigResourceMap data, ConfigArray<int> indexList)
	{
		if (!(data == null) && !(data.effects == null))
		{
			for (int i = 0; i < indexList.Count; i++)
			{
				int index = indexList[i];
				PreloadMediaPackEffect(data.effects[index].value, hit: false, 1);
			}
		}
	}

	protected void PreloadTimeline(ConfigResourceMap data, ConfigArray<int> indexList)
	{
		if (!(data == null) && !(data.timelines == null))
		{
			List<string> list = new List<string>();
			for (int i = 0; i < indexList.Count; i++)
			{
				int index = indexList[i];
				list.Add(data.timelines[index].value);
			}
			PreloadTimeline(list);
		}
	}

	protected void PreloadBullets(ConfigResourceMap data, ConfigArray<int> indexList)
	{
		if (data != null && data.bullets != null && data.bullets.Count > 0)
		{
			for (int i = 0; i < indexList.Count; i++)
			{
				int num = indexList[i];
				VString vString = data.bullets[num];
				int extraPreloadCount = ((data.bulletExtraPreloadCounts != null && num >= 0 && num < data.bulletExtraPreloadCounts.Count) ? Math.Max(0, data.bulletExtraPreloadCounts[num]) : 0);
				PreloadBullet(vString.value, 1, extraPreloadCount);
			}
		}
		if (data != null && data.bulletElements != null && data.bulletElements.Count > 0)
		{
			for (int j = 0; j < indexList.Count; j++)
			{
				int index = indexList[j];
				PreloadElement(data.bulletElements[index], 1);
			}
		}
	}

	protected void PreloadModelByPath(ConfigResourceMap data, ConfigArray<int> indexList)
	{
		if (data == null || data.models == null)
		{
			return;
		}
		for (int i = 0; i < indexList.Count; i++)
		{
			int index = indexList[i];
			VString vString = data.models[index];
			if (!string.IsNullOrEmpty(vString.value))
			{
				PreloadModelByPath(vString.value);
			}
		}
	}

	public void PreloadFsm(EFsmConfigType configType, string[] fsmConfigs)
	{
		if (fsmConfigs.Length > (int)configType)
		{
			PreloadFsm(fsmConfigs[(int)configType]);
		}
	}

	public void PreloadFsm(string path)
	{
		int hashCode = path.GetHashCode();
		if (!m_fsmConfigStoreDic.ContainsKey(hashCode))
		{
			m_fsmConfigStoreDic.Add(hashCode, path);
			UnpreloadComponent.AddFsmMark(hashCode, EntityID);
		}
		RememberLoadPath(path, "FSMManager", "PreloadFsm");
	}

	protected void PreloadMountControlConfig(string path)
	{
		int hashCode = path.GetHashCode();
		if (!m_MountControlConfigStoreDic.ContainsKey(hashCode))
		{
			m_MountControlConfigStoreDic.Add(hashCode, path);
			UnpreloadComponent.AddMountControlMark(hashCode, EntityID);
		}
		RememberLoadPath(path, "MountControlConfigManager", "PreloadMountControlConfig");
	}

	protected void PreloadCharacterControlConfig(string path)
	{
		int hashCode = path.GetHashCode();
		if (!m_CharacterControlConfigStoreDic.ContainsKey(hashCode))
		{
			m_CharacterControlConfigStoreDic.Add(hashCode, path);
			UnpreloadComponent.AddCharacterControlMark(hashCode, EntityID);
		}
		RememberLoadPath(path, "CharacterControlConfigManager", "PreloadCharacterControlConfig");
	}

	protected void PreloadBakeAnimationConfig(string path)
	{
		int hashCode = path.GetHashCode();
		if (!m_bakeAnimationConfigStoreDic.ContainsKey(hashCode))
		{
			m_bakeAnimationConfigStoreDic.Add(hashCode, path);
			UnpreloadComponent.AddBakeAnimationMark(hashCode, EntityID);
		}
		RememberLoadPath(path, "BakeAnimationConfigManager", "PreloadBakeAnimationConfig");
	}

	public CancellationTokenSource PreparePreloadTaskCTS()
	{
		m_preloadHandle.cts_PreloadTask = new CancellationTokenSource();
		return m_preloadHandle.cts_PreloadTask;
	}

	public CancellationTokenSource PrepareCreateEntityCTS()
	{
		m_preloadHandle.cts_CreateEntity = new CancellationTokenSource();
		return m_preloadHandle.cts_CreateEntity;
	}

	public virtual void Build()
	{
		Build(onPreloadFinish).Forget();
	}

	public void AddSkillPreload(PreloadSkillComponent skillPreload)
	{
		if (m_skillPreloads == null)
		{
			m_skillPreloads = new List<ClassHandler<PreloadComponent>>();
		}
		m_skillPreloads.Add(new ClassHandler<PreloadComponent>(skillPreload));
	}

	public async UniTask BuildTask(CancellationToken? _token = null)
	{
		SummonPreloadPath summonParentPath = m_summonPreloadPath;
		DungeonDebugEntityLoadTracker.SetStage(EntityID, "resource_preload");
		CostProfiler.BeginRecord(entityID, "BuildTask", CostType.None, this, "BuildTask");
		_token?.ThrowIfCancellationRequested();
		ReferenceCallback refCall = ClassManager.Get<ReferenceCallback>();
		refCall.GetHashCode();
		refCall.AddRef();
		int modelWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "ModelManager");
		refCall.AddRef();
		CostProfiler.BeginRecord(entityID, "ModelManager.Store", CostType.None, this, "BuildTask");
		ModelManager.Store(m_modelStoreDic, () =>
		{
			refCall?.DecRef();
			DungeonDebugEntityLoadTracker.CompleteWait(EntityID, modelWait);
			CostProfiler.EndRecord(entityID, "ModelManager.Store", CostType.None, "BuildTask", this, "BuildTask");
		}, entityID, _token, Priority);
		if (m_effectStoreDic.Count > 0)
		{
			int effectWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "EffectManager");
			refCall.AddRef();
			if (Macro.OPEN_WAIT_EFFECT_LOAD_CREATEENTITY)
			{
				CostProfiler.BeginRecord(entityID, "EffectManager.Store", CostType.None, this, "BuildTask");
				EffectManager.Store(m_effectStoreDic, () =>
				{
					refCall.DecRef();
					DungeonDebugEntityLoadTracker.CompleteWait(EntityID, effectWait);
					CostProfiler.EndRecord(entityID, "EffectManager.Store", CostType.None, "BuildTask", this, "BuildTask");
				}, m_effectExtraPreloadCounts);
			}
			else
			{
				EffectManager.Store(m_effectStoreDic, null, m_effectExtraPreloadCounts);
				refCall.DecRef();
				DungeonDebugEntityLoadTracker.CompleteWait(EntityID, effectWait);
			}
		}
		if (!DeviceGradeHelper.IsLowMemoryDevice())
		{
			int timelineWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "TimelineManager");
			refCall.AddRef();
			CostProfiler.BeginRecord(entityID, "TimelineManager.Store", CostType.None, this, "BuildTask");
			TimelineManager.Store(m_timelineStoreDic, () =>
			{
				refCall?.DecRef();
				DungeonDebugEntityLoadTracker.CompleteWait(EntityID, timelineWait);
				CostProfiler.EndRecord(entityID, "TimelineManager.Store", CostType.None, "BuildTask", this, "BuildTask");
			}, _token, Priority);
		}
		int textureWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "TextureManager");
		refCall.AddRef();
		CostProfiler.BeginRecord(entityID, "TextureManager.Store", CostType.None, this, "BuildTask");
		TextureManager.Store(m_textureStoreDic, () =>
		{
			refCall?.DecRef();
			DungeonDebugEntityLoadTracker.CompleteWait(EntityID, textureWait);
			CostProfiler.EndRecord(entityID, "TextureManager.Store", CostType.None, "BuildTask", this, "BuildTask");
		}, Priority);
		int graphWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "GraphManager");
		refCall.AddRef();
		CostProfiler.BeginRecord(entityID, "GraphManager.Store", CostType.None, this, "BuildTask");
		GraphManager.Store(EntityID, m_graphStoreDic, () =>
		{
			refCall?.DecRef();
			DungeonDebugEntityLoadTracker.CompleteWait(EntityID, graphWait);
			CostProfiler.EndRecord(entityID, "GraphManager.Store", CostType.None, "BuildTask", this, "BuildTask");
		}, ExternalManager.ELoadMode.Async, Priority);
		int fsmWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "FSMManager");
		refCall.AddRef();
		CostProfiler.BeginRecord(entityID, "FSMManager.Store", CostType.None, this, "BuildTask");
		FSMManager.Store(EntityID, m_fsmConfigStoreDic, () =>
		{
			refCall?.DecRef();
			DungeonDebugEntityLoadTracker.CompleteWait(EntityID, fsmWait);
			CostProfiler.EndRecord(entityID, "FSMManager.Store", CostType.None, "BuildTask", this, "BuildTask");
		}, isSync: false, Priority);
		CostProfiler.BeginRecord(entityID, "MountControlConfigManager.Store", CostType.None, this, "BuildTask");
		int mountControlWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "MountControlConfigManager");
		refCall.AddRef();
		MountControlConfigManager.Store(EntityID, m_MountControlConfigStoreDic, () =>
		{
			refCall?.DecRef();
			DungeonDebugEntityLoadTracker.CompleteWait(EntityID, mountControlWait);
			CostProfiler.EndRecord(entityID, "MountControlConfigManager.Store", CostType.None, "BuildTask", this, "BuildTask");
		}, isSync: false, Priority);
		CostProfiler.BeginRecord(entityID, "CharacterControlConfigManager.Store", CostType.None, this, "BuildTask");
		int characterControlWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "CharacterControlConfigManager");
		refCall.AddRef();
		CharacterControlConfigManager.Store(EntityID, m_CharacterControlConfigStoreDic, () =>
		{
			refCall?.DecRef();
			DungeonDebugEntityLoadTracker.CompleteWait(EntityID, characterControlWait);
			CostProfiler.EndRecord(entityID, "CharacterControlConfigManager.Store", CostType.None, "BuildTask", this, "BuildTask");
		}, isSync: false, Priority);
		CostProfiler.BeginRecord(entityID, "BakeAnimationConfigManager.Store", CostType.None, this, "BuildTask");
		int bakeAnimationWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "BakeAnimationConfigManager");
		refCall.AddRef();
		BakeAnimationConfigManager.Store(EntityID, m_bakeAnimationConfigStoreDic, () =>
		{
			refCall?.DecRef();
			DungeonDebugEntityLoadTracker.CompleteWait(EntityID, bakeAnimationWait);
			CostProfiler.EndRecord(entityID, "BakeAnimationConfigManager.Store", CostType.None, "BuildTask", this, "BuildTask");
		}, isSync: false, Priority);
		CostProfiler.BeginRecord(entityID, "SkillConfigManager.StoreBullets", CostType.None, this, "BuildTask");
		int bulletWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "SkillConfigManager");
		refCall.AddRef();
		SkillConfigManager.StoreBullets(EntityID, m_bulletPath, () =>
		{
			if (Macro.BULLET_PRELOAD)
			{
				int count3 = m_bulletPath.Count;
				if (count3 == 0)
				{
					refCall?.DecRef();
					DungeonDebugEntityLoadTracker.CompleteWait(EntityID, bulletWait);
					CostProfiler.EndRecord(entityID, "SkillConfigManager.StoreBullets", CostType.None, "BuildTask", this, "BuildTask");
					return;
				}
				Action onStoreOver = () =>
				{
					count3--;
					if (count3 <= 0)
					{
						refCall?.DecRef();
						DungeonDebugEntityLoadTracker.CompleteWait(EntityID, bulletWait);
						CostProfiler.EndRecord(entityID, "SkillConfigManager.StoreBullets", CostType.None, "BuildTask", this, "BuildTask");
					}
				};
				foreach (string item in m_bulletPath)
				{
					ConfigBulletConfig bulletConfigBySourceId = SkillConfigManager.GetBulletConfigBySourceId(item.GetHashCode());
					if (bulletConfigBySourceId == null)
					{
						onStoreOver();
						DungeonDebugEntityLoadTracker.ReportResourceFailure(item, "bullet_config_missing");
						UnityEngine.Debug.LogError($"BuildTask[{entityID}] 子弹bulletPath找不到配置");
					}
					else
					{
						PreloadBulletComponent bulletPreload = ClassManager.Get<PreloadBulletComponent>();
						int extraPreloadCount = (m_bulletExtraPreloadCounts.TryGetValue(item.GetHashCode(), out var value) ? value : 0);
						bulletPreload.PreLoad(EntityID, bulletConfigBySourceId, () =>
						{
							UniTask.Void(async () =>
							{
								if (bulletPreload.cancelPreload)
								{
									bulletPreload.DelayFree();
								}
							});
							onStoreOver();
						}, _token, extraPreloadCount);
						m_bulletPreloads.Add(new ClassHandler<PreloadComponent>(bulletPreload));
					}
				}
			}
			else
			{
				refCall?.DecRef();
				DungeonDebugEntityLoadTracker.CompleteWait(EntityID, bulletWait);
			}
			CostProfiler.EndRecord(entityID, "SkillConfigManager.StoreBullets", CostType.None, "BuildTask", this, "BuildTask");
		}, Priority);
		bool loadAllClip = Macro.OPEN_LOADALLCLIP && isBattleType;
		int animatorControllerWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "AnimatorControllerManager");
		refCall.AddRef();
		CostProfiler.BeginRecord(entityID, "AnimatorControllerManager.Store", CostType.None, this, "BuildTask");
		AnimatorControllerManager.Store(EntityID, m_animatorControllerPreloadData, () =>
		{
			refCall?.DecRef();
			DungeonDebugEntityLoadTracker.CompleteWait(EntityID, animatorControllerWait);
			CostProfiler.EndRecord(entityID, "AnimatorControllerManager.Store", CostType.None, "BuildTask", this, "BuildTask");
		}, loadAllClip, ExternalManager.ELoadMode.Async, Priority);
		int animatorTimelineWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "AnimatorTimelineManager");
		refCall.AddRef();
		CostProfiler.BeginRecord(entityID, "AnimatorTimelineManager.Store", CostType.None, this, "BuildTask");
		AnimatorTimelineManager.Store(EntityID, m_animatorTimelineStoreDic, () =>
		{
			refCall?.DecRef();
			DungeonDebugEntityLoadTracker.CompleteWait(EntityID, animatorTimelineWait);
			CostProfiler.EndRecord(entityID, "AnimatorTimelineManager.Store", CostType.None, "BuildTask", this, "BuildTask");
		}, Priority);
		CostProfiler.BeginRecord(entityID, "Preload summonList", CostType.None, this, "BuildTask");
		if (summonList.Count > 0)
		{
			int summonWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "SummonPreload");
			refCall.AddRef();
			int count = summonList.Count;
			Action onStoreEnd = () =>
			{
				count--;
				if (count <= 0)
				{
					refCall?.DecRef();
					DungeonDebugEntityLoadTracker.CompleteWait(EntityID, summonWait);
				}
			};
			foreach (ConfigPreloadSummonInfo info in summonList)
			{
				if (!TryCreateSummonPath(summonParentPath, info.summonType, info.unitId, out var summonPath, out var _))
				{
					onStoreEnd();
					continue;
				}
				switch ((ESummonedEntityType)info.summonType)
				{
				case ESummonedEntityType.Enemy:
				{
					PreloadMonsterComponent monsterPreload = ClassManager.Get<PreloadMonsterComponent>();
					BindSummonPath(monsterPreload, summonPath);
					monsterPreload.Priority = Priority;
					EntityManager.CreateMonsterData data3 = new EntityManager.CreateMonsterData
					{
						configID = info.unitId
					};
					m_summonPreloads.Add(new ClassHandler<PreloadComponent>(monsterPreload));
					await monsterPreload.Preload(EntityID, data3, null, () =>
					{
						IModel model = ModelManager.TryGetFreeModel(monsterPreload.GetFirstModelHash());
						if (model != null)
						{
							BiologyAvatar biologyAvatar = model.Get<BiologyAvatar>();
							if ((bool)biologyAvatar)
							{
								biologyAvatar.Init();
							}
						}
						List<int> list = DataPropertyUtility.AnalysisMonsterSkillList(info.unitId);
						if (list == null || list.Count <= 0)
						{
							onStoreEnd();
						}
						else
						{
							PreloadSkillComponent preloadSkillComponent = ClassManager.Get<PreloadSkillComponent>();
							preloadSkillComponent.Priority = monsterPreload.Priority;
							BindSummonPath(preloadSkillComponent, summonPath);
							preloadSkillComponent.PreloadSkills(list, EntityID, preloadSkillAnimation: false, monsterPreload.GetAnimatorHash(), onStoreEnd);
							monsterPreload.childPreload = preloadSkillComponent;
						}
					}, _token);
					break;
				}
				case ESummonedEntityType.Item:
				{
					PreloadItemComponent itemPreload = ClassManager.Get<PreloadItemComponent>();
					BindSummonPath(itemPreload, summonPath);
					itemPreload.Priority = Priority;
					m_summonPreloads.Add(new ClassHandler<PreloadComponent>(itemPreload));
					await itemPreload.PreloadItem(EntityID, info.unitId, () =>
					{
						List<int> list = DataPropertyUtility.AnalysisItemSkillList(info.unitId);
						if (list == null || list.Count <= 0)
						{
							onStoreEnd();
						}
						else
						{
							PreloadSkillComponent preloadSkillComponent = ClassManager.Get<PreloadSkillComponent>();
							preloadSkillComponent.Priority = itemPreload.Priority;
							BindSummonPath(preloadSkillComponent, summonPath);
							preloadSkillComponent.PreloadSkills(list, EntityID, preloadSkillAnimation: false, itemPreload.GetAnimatorHash(), onStoreEnd);
							itemPreload.childPreload = preloadSkillComponent;
						}
					}, _token);
					break;
				}
				case ESummonedEntityType.KiBoPet:
				{
					PreloadKiBoEntityComponent kiboPreload = ClassManager.Get<PreloadKiBoEntityComponent>();
					BindSummonPath(kiboPreload, summonPath);
					kiboPreload.Priority = Priority;
					EntityManager.CreateKiBoPetSummonData data2 = new EntityManager.CreateKiBoPetSummonData
					{
						petID = info.unitId
					};
					m_summonPreloads.Add(new ClassHandler<PreloadComponent>(kiboPreload));
					await kiboPreload.Preload(EntityID, data2, () =>
					{
						List<int> list = DataPropertyUtility.AnalysisKiboPetSkillList(info.unitId);
						if (list == null || list.Count <= 0)
						{
							onStoreEnd();
						}
						else
						{
							PreloadSkillComponent preloadSkillComponent = ClassManager.Get<PreloadSkillComponent>();
							preloadSkillComponent.Priority = kiboPreload.Priority;
							BindSummonPath(preloadSkillComponent, summonPath);
							preloadSkillComponent.PreloadSkills(list, EntityID, preloadSkillAnimation: false, kiboPreload.GetAnimatorHash(), onStoreEnd);
							kiboPreload.childPreload = preloadSkillComponent;
						}
					}, _token);
					break;
				}
				case ESummonedEntityType.KiBoMonster:
				{
					PreloadKiBoMonsterComponent kiboMonsterPreload = ClassManager.Get<PreloadKiBoMonsterComponent>();
					BindSummonPath(kiboMonsterPreload, summonPath);
					kiboMonsterPreload.Priority = Priority;
					EntityManager.CreateKiBoMonsterSummonData data = new EntityManager.CreateKiBoMonsterSummonData
					{
						configID = info.unitId
					};
					m_summonPreloads.Add(new ClassHandler<PreloadComponent>(kiboMonsterPreload));
					await kiboMonsterPreload.Preload(EntityID, data, () =>
					{
						List<int> list = DataPropertyUtility.AnalysisMonsterSkillList(info.unitId);
						if (list == null || list.Count <= 0)
						{
							onStoreEnd();
						}
						else
						{
							PreloadSkillComponent preloadSkillComponent = ClassManager.Get<PreloadSkillComponent>();
							preloadSkillComponent.Priority = kiboMonsterPreload.Priority;
							BindSummonPath(preloadSkillComponent, summonPath);
							preloadSkillComponent.PreloadSkills(list, EntityID, preloadSkillAnimation: false, kiboMonsterPreload.GetAnimatorHash(), onStoreEnd);
							kiboMonsterPreload.childPreload = preloadSkillComponent;
						}
					}, _token);
					break;
				}
				}
			}
		}
		CostProfiler.EndRecord(entityID, "Preload summonList", CostType.None, "BuildTask", this, "BuildTask");
		CostProfiler.BeginRecord(entityID, "Preload henShinList", CostType.None, this, "BuildTask");
		if (henShinList.Count > 0)
		{
			int henShinWait = DungeonDebugEntityLoadTracker.BeginWait(EntityID, "HenShinPreload");
			refCall.AddRef();
			int count2 = henShinList.Count;
			Action onStoreEnd2 = () =>
			{
				count2--;
				if (count2 <= 0)
				{
					refCall?.DecRef();
					DungeonDebugEntityLoadTracker.CompleteWait(EntityID, henShinWait);
				}
			};
			foreach (ConfigPreloadHenShinInfo henShin in henShinList)
			{
				PreloadHenShinComponent preloadHenShinComponent = ClassManager.Get<PreloadHenShinComponent>();
				string[] array = new string[henShin.stateNames.Count];
				for (int num = 0; num < henShin.stateNames.Count; num++)
				{
					array[num] = henShin.stateNames[num].value;
				}
				EntityManager.CreateHenShiData data4 = new EntityManager.CreateHenShiData
				{
					enemyId = henShin.enemyId,
					stateNames = array
				};
				m_summonPreloads.Add(new ClassHandler<PreloadComponent>(preloadHenShinComponent));
				await preloadHenShinComponent.Preload(EntityID, data4, null, onStoreEnd2, _token);
			}
		}
		CostProfiler.EndRecord(entityID, "Preload henShinList", CostType.None, "BuildTask", this, "BuildTask");
		UnpreloadComponent.MarkAllReference();
		bool allfinish = false;
		refCall.onCallback = () =>
		{
			allfinish = true;
		};
		refCall.DecRef();
		try
		{
			for (int num2 = 0; num2 < m_preloadClipHandles.Count; num2++)
			{
				RememberSkillAnimationResources(m_preloadClipHandles.get_Item(num2), null);
			}
			int skillAnimationWait = ((!isSkillAnimationLoaded) ? DungeonDebugEntityLoadTracker.BeginWait(EntityID, "SkillAnimation") : 0);
			if (!allfinish || !isSkillAnimationLoaded)
			{
				await UniTask.WaitUntil(() => allfinish && isSkillAnimationLoaded, PlayerLoopTiming.Update, _token ?? CancellationToken.None);
			}
			DungeonDebugEntityLoadTracker.CompleteWait(EntityID, skillAnimationWait);
			DungeonDebugEntityLoadTracker.MarkResourcePreloadCompleted(EntityID);
			CostProfiler.EndRecord(entityID, "BuildTask", CostType.None, null, this, "BuildTask");
		}
		catch (OperationCanceledException)
		{
			DungeonDebugEntityLoadTracker.CancelEntity(EntityID, "resource_preload_cancelled");
			throw;
		}
		catch (Exception ex2)
		{
			DungeonDebugEntityLoadTracker.FailEntity(EntityID, ex2.Message);
			LogManager.LogError(string.Format("[{0}-{1}]BuildTask失败._token:{2}\n{3}", EntityID, GetHashCode(), _token.HasValue ? ((object)_token.Value.IsCancellationRequested) : "null", ex2.ToString()));
		}
	}

	protected async UniTask Build(Action onStoreOver, CancellationToken? _token = null)
	{
		CostProfiler.BeginRecord(entityID, "Build", CostType.None, this, "Build");
		await BuildTask(_token);
		if (frameActionTaskGroup != EntityPreloadManager.EFrameActionTaskGroup.NULL)
		{
			if (!_token.HasValue)
			{
				if (m_preloadHandle.cts_FrameCreateTask != null)
				{
					MJLog.LogError("PreloadHandle[{0}-{1}-{2}].cts_FrameCreateTask is NOT null:{3}", GetType().Name, entityID, GetHashCode(), m_preloadHandle.cts_FrameCreateTask.IsCancellationRequested);
					m_preloadHandle.cts_FrameCreateTask.Cancel();
					m_preloadHandle.cts_FrameCreateTask.Dispose();
					m_preloadHandle.cts_FrameCreateTask = null;
				}
				m_preloadHandle.cts_FrameCreateTask = new CancellationTokenSource();
				_token = m_preloadHandle.cts_FrameCreateTask.Token;
			}
			EntityPreloadManager.FrameActionTask(frameActionTaskGroup, () =>
			{
				onStoreOver?.Invoke();
				CostProfiler.EndRecord(entityID, "Build", CostType.None, null, this, "Build");
			}, frameActionTaskWeight, _token).Forget();
		}
		else
		{
			onStoreOver?.Invoke();
			CostProfiler.EndRecord(entityID, "Build", CostType.None, null, this, "Build");
		}
	}

	private void Cancel()
	{
		bool flag = false;
		if (0 != 0 && m_preloadHandle.cts_PreloadTask != null)
		{
			flag = true;
		}
		m_preloadHandle.cts_PreloadTask?.Cancel();
		m_preloadHandle.cts_PreloadTask?.Dispose();
		m_preloadHandle.cts_PreloadTask = null;
		if (0 != 0 && m_preloadHandle.cts_FrameCreateTask != null)
		{
			flag = true;
		}
		m_preloadHandle.cts_FrameCreateTask?.Cancel();
		m_preloadHandle.cts_FrameCreateTask?.Dispose();
		m_preloadHandle.cts_FrameCreateTask = null;
		if (0 != 0 && m_preloadHandle.cts_CreateEntity != null)
		{
			flag = true;
		}
		m_preloadHandle.cts_CreateEntity?.Cancel();
		m_preloadHandle.cts_CreateEntity?.Dispose();
		m_preloadHandle.cts_CreateEntity = null;
		if (0 != 0 && !flag && !(this is PreloadSkillComponent))
		{
			MJLog.LogError("[{0}][{1}-{2}]Cancel!!CAN NOT FIND Location", className, GetHashCode(), EntityID, ELogModule.Entity);
		}
	}

	public virtual void OnReset()
	{
		m_summonPreloadPath = null;
		isSkillAnimationLoaded = true;
		m_modelStoreDic.Clear();
		m_effectStoreDic.Clear();
		m_timelineStoreDic.Clear();
		m_textureStoreDic.Clear();
		m_commonSkillPreload.Clear();
		m_graphStoreDic.Clear();
		m_bulletPath.Clear();
		m_bulletExtraPreloadCounts.Clear();
		m_effectExtraPreloadCounts.Clear();
		m_elementIds.Clear();
		m_bulletStoreDic.Clear();
		AnimatorControllerManager.RemovePriority(m_animatorControllerPreloadData.controllerHash, entityID);
		animatorTimelinePreloadPath = "";
		m_CharacterControlConfigStoreDic.Clear();
		m_bakeAnimationConfigStoreDic.Clear();
		m_animatorTimelineStoreDic.Clear();
		m_fsmConfigStoreDic.Clear();
		foreach (ReferenceClipLoadTaskHandle preloadClipHandle in m_preloadClipHandles)
		{
			preloadClipHandle.Release();
		}
		m_preloadClipHandles.Clear();
		cancelPreload = false;
		onPreloadFinish = null;
		preloadName = string.Empty;
		m_preloadHandle.OnReset();
		m_markReference.Remove<AnimatorStateTimeLineConfigPreloadData>();
		m_markReference.OnReset();
		if (childPreload != null)
		{
			ClassManager.Free(childPreload);
		}
		childPreload = null;
		if (m_bulletPreloads != null)
		{
			foreach (ClassHandler<PreloadComponent> bulletPreload in m_bulletPreloads)
			{
				ClassManager.Free(bulletPreload.classObj);
				bulletPreload.Reset();
			}
			m_bulletPreloads.Clear();
		}
		if (m_summonPreloads != null)
		{
			foreach (ClassHandler<PreloadComponent> summonPreload in m_summonPreloads)
			{
				ClassManager.Free(summonPreload.classObj);
				summonPreload.Reset();
			}
			m_summonPreloads.Clear();
			summonList.Clear();
		}
		if (m_skillPreloads != null)
		{
			foreach (ClassHandler<PreloadComponent> skillPreload in m_skillPreloads)
			{
				ClassManager.Free(skillPreload.classObj);
				skillPreload.Reset();
			}
			m_skillPreloads.Clear();
			m_skillPreloads = null;
		}
		entityID = 0;
		Priority = LoadPriority.Low;
	}

	public void DelayFree()
	{
		UniTask.Void(async () =>
		{
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
			ClassManager.Free(this);
		});
	}
}
