using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Azur.Core.Collection;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Timeline;
using Cinemachine;
using Gameplay.Tools.TimelineSplitTool;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers.Avatar;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Lens.Gameplay.Tools.DialogueSystem;
using Lens.Gameplay.Tools.TimelineExtensions;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Azur.Gameplay.PlayerModule;

public class TimelineRootFactory
{
	public string m_usingTimelineName;

	private int? m_lastBindHeroId;

	private string m_lastBindTimelineName;

	private string m_lastTimelineAssetName;

	private int? m_lastBoundStateInstanceId;

	private int m_weaponSkinId;

	private int m_waitHeroReadyForPlayTimerId;

	private const float HeroReadyPollIntervalSec = 0.02f;

	private const int HeroReadyMaxPolls = 750;

	public Dictionary<string, GameObject> m_prefabMap;

	public Dictionary<string, TimelineHeroState> m_timelineStateMap;

	public Action<PlayableDirector> m_handleEnd;

	public Action<PlayableDirector> m_handlePlayed;

	public Action<string, PlayableDirector> m_timelineStopHandle;

	public Action<Transform> WeaponLoadedEvent;

	public uint m_timelinePrefabInsId;

	private string m_cachedTimelineName;

	private HashSet<string> m_mergedAddonNames;

	private Dictionary<string, List<DirectorClipExposedRecord>> m_clipRecordsByTimelineName;

	private BrokenRefData m_brokenRefData;

	private List<AssetOperation> m_weaponAssetOps;

	public Camera m_camera;

	public Dictionary<string, TimelineAnimClipInfo> m_timelineAnimClipMap;

	public TimelineRootFactory()
	{
		m_prefabMap = new Dictionary<string, GameObject>();
		m_timelineStateMap = new Dictionary<string, TimelineHeroState>();
		m_mergedAddonNames = new HashSet<string>();
		m_clipRecordsByTimelineName = new Dictionary<string, List<DirectorClipExposedRecord>>();
		m_weaponAssetOps = new List<AssetOperation>();
		m_timelineAnimClipMap = new Dictionary<string, TimelineAnimClipInfo>();
		m_usingTimelineName = "";
		m_timelinePrefabInsId = 0u;
		m_handleEnd = OnTimelinePlayEnd;
	}

	public void InvalidateLastBindCache()
	{
		m_lastBindHeroId = null;
		m_lastBindTimelineName = null;
		m_lastTimelineAssetName = null;
		m_lastBoundStateInstanceId = null;
	}

	public bool IsTimelinePrefabAndStateReadyForPlay()
	{
		if (string.IsNullOrEmpty(m_usingTimelineName) || m_prefabMap == null || m_timelineStateMap == null)
		{
			return false;
		}
		if (!m_prefabMap.TryGetValue(m_usingTimelineName, out var value) || value == null)
		{
			return false;
		}
		if (m_timelineStateMap.TryGetValue(m_usingTimelineName, out var value2))
		{
			return value2 != null;
		}
		return false;
	}

	public GameObject InstantiateTimelinePrefab(string timelineName, GameObject basePrefab, GameObject platformBasePrefab, GameObject root)
	{
		if (string.IsNullOrEmpty(timelineName) || basePrefab == null)
		{
			return null;
		}
		m_usingTimelineName = timelineName;
		if (m_prefabMap != null && m_prefabMap.TryGetValue(m_usingTimelineName, out var value) && value != null)
		{
			value.ActiveTrans(isActive: false);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(basePrefab, (root != null) ? root.transform : null);
		if (gameObject == null)
		{
			return null;
		}
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.rotation = Quaternion.identity;
		MergePlatformBaseFromInstance(gameObject.transform, platformBasePrefab);
		TryApplyWeaponSlots(gameObject.transform);
		LoadTimelinePrefabFinish(m_usingTimelineName, gameObject);
		return gameObject;
	}

	private void OnTimelinePlayEnd(PlayableDirector director)
	{
		if (m_timelineStateMap != null && !string.IsNullOrEmpty(m_usingTimelineName) && m_timelineStateMap.TryGetValue(m_usingTimelineName, out var value) && !(value == null) && !(value.director != director))
		{
			m_timelineStopHandle?.Invoke(m_usingTimelineName, director);
		}
	}

	public string GetTimelineName()
	{
		return m_usingTimelineName;
	}

	public GameObject GetTimelinePrefab(string timelineName = null)
	{
		if (m_prefabMap == null)
		{
			return null;
		}
		if (string.IsNullOrEmpty(timelineName))
		{
			timelineName = m_usingTimelineName;
		}
		if (string.IsNullOrEmpty(timelineName))
		{
			return null;
		}
		m_prefabMap.TryGetValue(timelineName, out var value);
		return value;
	}

	public PlayableDirector GetCurrentPlayableDirector()
	{
		GameObject timelinePrefab = GetTimelinePrefab();
		TimelineHeroState timelineStateComponent = GetTimelineStateComponent(timelinePrefab);
		if (!(timelineStateComponent != null))
		{
			return null;
		}
		return timelineStateComponent.director;
	}

	private void GetDynamicBindingInfo(TimelineHeroState state, List<ActorBindInfo> heroList, out Dictionary<string, ActorBindInfo> dynamicBinds)
	{
		dynamicBinds = new Dictionary<string, ActorBindInfo>();
		if (state.dynamiacObjects != null && state.dynamiacObjects.Count > 0)
		{
			for (int i = 0; i < heroList.Count; i++)
			{
				ActorBindInfo value = heroList.get_Item(i);
				DynamiacObjectSlot dynamiacObjectSlot = (DynamiacObjectSlot)(i + 1);
				foreach (DynamiacObject dynamiacObject in state.dynamiacObjects)
				{
					if (dynamiacObject.type == DynamiacObjectType.Actor && dynamiacObject.slot == dynamiacObjectSlot)
					{
						dynamicBinds.set_Item(dynamiacObject.path, value);
						break;
					}
				}
			}
			return;
		}
		for (int j = 0; j < heroList.Count; j++)
		{
			ActorBindInfo actorBindInfo = heroList.get_Item(j);
			if (actorBindInfo == null)
			{
				continue;
			}
			string text = actorBindInfo.m_bindName;
			if (text == null && j == 0)
			{
				text = state.mainBindingName;
			}
			if (text != null)
			{
				TimelineActorPlayerInfo actorPlayerInfoByActorPath = state.GetActorPlayerInfoByActorPath(text);
				if (actorPlayerInfoByActorPath != null)
				{
					dynamicBinds.set_Item(actorPlayerInfoByActorPath.actorPath, actorBindInfo);
				}
			}
		}
	}

	public void PlayTimelineAsset(PlayableAsset timelineAsset, List<ActorBindInfo> heroList)
	{
		ClearWaitHeroReadyForPlayTimer();
		if (string.IsNullOrEmpty(m_usingTimelineName) || m_timelineStateMap == null || !m_timelineStateMap.TryGetValue(m_usingTimelineName, out var value) || value == null)
		{
			return;
		}
		int num = heroList.SafeGetDataSlient(0)?.m_heroId ?? 0;
		string text = ((timelineAsset != null) ? timelineAsset.name : null);
		bool flag = m_lastBindTimelineName != m_usingTimelineName;
		bool flag2 = m_lastBindHeroId != num;
		bool flag3 = m_lastTimelineAssetName != text;
		int instanceID = value.GetInstanceID();
		bool flag4 = !m_lastBoundStateInstanceId.HasValue || m_lastBoundStateInstanceId.Value != instanceID;
		if (flag | flag2 | flag3 | flag4)
		{
			value.director.playableAsset = timelineAsset;
			foreach (TimelineBindData timelineBindData in value.timelineBindDatas)
			{
				timelineBindData.QuickBind();
			}
			TimelineAssetBindData[] componentsInChildren = value.GetComponentsInChildren<TimelineAssetBindData>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].QuickBind();
			}
			GetDynamicBindingInfo(value, heroList, out var dynamicBinds);
			BindMainPlayerByPrefab(m_usingTimelineName, dynamicBinds);
			BindMainPlayer(m_usingTimelineName, dynamicBinds);
			RestoreClipBindings(value, timelineAsset as TimelineAsset);
			RestoreBrokenReferencesRuntime(value.transform);
			SetActiveVirtualCameraFromBindings(value, timelineAsset as TimelineAsset);
			m_lastBindHeroId = num;
			m_lastBindTimelineName = m_usingTimelineName;
			m_lastTimelineAssetName = text;
			m_lastBoundStateInstanceId = instanceID;
		}
		if (m_camera != null)
		{
			value.SetCamera(m_camera);
		}
		else
		{
			Transform transform = value.transform.Find("[sequence]");
			if (transform != null)
			{
				CinemachineCameraHelper component = transform.GetComponent<CinemachineCameraHelper>();
				if (component != null)
				{
					component.SetCinemachineCamera();
				}
			}
		}
		value.director.time = 0.0;
		value.director.Evaluate();
		TryStartDirectorPlayAfterHeroReady(value, heroList);
	}

	private void ClearWaitHeroReadyForPlayTimer()
	{
		if (m_waitHeroReadyForPlayTimerId != 0)
		{
			TimerMgr.instance.Stop(m_waitHeroReadyForPlayTimerId);
			m_waitHeroReadyForPlayTimerId = 0;
		}
	}

	private void TryStartDirectorPlayAfterHeroReady(TimelineHeroState state, List<ActorBindInfo> heros)
	{
		if (state == null || state.director == null)
		{
			return;
		}
		bool flag = true;
		foreach (ActorBindInfo hero in heros)
		{
			if (hero != null)
			{
				flag = flag && CheckHeroIsLoadFinish(hero);
			}
		}
		if (flag)
		{
			state.director.Play();
			return;
		}
		ActorBindInfo actorBindInfo = heros.get_Item(0);
		if (actorBindInfo != null && actorBindInfo.m_actor != null)
		{
			_ = actorBindInfo.m_actor.name;
		}
		int polls = 0;
		m_waitHeroReadyForPlayTimerId = TimerMgr.instance.Repeat((float _) =>
		{
			polls++;
			if (polls >= 750)
			{
				ClearWaitHeroReadyForPlayTimer();
				if (state.director != null)
				{
					state.director.time = 0.0;
					state.director.Evaluate();
					state.director.Play();
				}
			}
			else
			{
				bool flag2 = true;
				foreach (ActorBindInfo hero2 in heros)
				{
					if (hero2 != null)
					{
						flag2 = flag2 && CheckHeroIsLoadFinish(hero2);
					}
				}
				if (flag2)
				{
					ClearWaitHeroReadyForPlayTimer();
					if (!(state.director == null))
					{
						state.director.time = 0.0;
						state.director.Evaluate();
						state.director.Play();
					}
				}
			}
		}, 0.02f);
	}

	public void StopTimeline()
	{
		ClearWaitHeroReadyForPlayTimer();
		if (m_timelineStateMap != null && !string.IsNullOrEmpty(m_usingTimelineName) && m_timelineStateMap.TryGetValue(m_usingTimelineName, out var value) && value != null && value.director != null)
		{
			value.director.Stop();
		}
	}

	public void ReplayTimeline()
	{
		if (m_timelineStateMap != null && !string.IsNullOrEmpty(m_usingTimelineName) && m_timelineStateMap.TryGetValue(m_usingTimelineName, out var value) && value != null && value.director != null)
		{
			value.director.Stop();
			value.director.Play();
		}
	}

	private void SetActiveVirtualCameraFromBindings(TimelineHeroState state, TimelineAsset timelineAsset)
	{
		if (state == null)
		{
			return;
		}
		CinemachineVirtualCameraBase[] componentsInChildren = state.GetComponentsInChildren<CinemachineVirtualCameraBase>(includeInactive: true);
		if (componentsInChildren != null)
		{
			CinemachineVirtualCameraBase[] array = componentsInChildren;
			foreach (CinemachineVirtualCameraBase cinemachineVirtualCameraBase in array)
			{
				if (cinemachineVirtualCameraBase != null)
				{
					cinemachineVirtualCameraBase.Priority = 0;
				}
			}
		}
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase2 = FindVirtualCameraFromClipRecords(state, timelineAsset);
		if (!(cinemachineVirtualCameraBase2 == null))
		{
			cinemachineVirtualCameraBase2.Priority = 1001;
			cinemachineVirtualCameraBase2.Priority = 1000;
		}
	}

	private CinemachineVirtualCameraBase FindVirtualCameraFromClipRecords(TimelineHeroState state, TimelineAsset timelineAsset)
	{
		if (state == null || timelineAsset == null)
		{
			return null;
		}
		List<DirectorClipExposedRecord> clipRecordsForTimeline = GetClipRecordsForTimeline(timelineAsset.name);
		if (clipRecordsForTimeline == null || clipRecordsForTimeline.Count == 0)
		{
			return null;
		}
		foreach (DirectorClipExposedRecord item in clipRecordsForTimeline)
		{
			if (item == null || string.IsNullOrEmpty(item.nodePath))
			{
				continue;
			}
			Transform transform = state.transform.Find(item.nodePath);
			if (!(transform == null))
			{
				CinemachineVirtualCameraBase cinemachineVirtualCameraBase = transform.GetComponent<CinemachineVirtualCameraBase>();
				if (cinemachineVirtualCameraBase == null)
				{
					cinemachineVirtualCameraBase = transform.GetComponentInChildren<CinemachineVirtualCameraBase>(includeInactive: true);
				}
				if (cinemachineVirtualCameraBase != null)
				{
					return cinemachineVirtualCameraBase;
				}
			}
		}
		return null;
	}

	private void RestoreClipBindings(TimelineHeroState state, TimelineAsset timelineAsset)
	{
		if (state == null || timelineAsset == null)
		{
			return;
		}
		List<DirectorClipExposedRecord> clipRecordsForTimeline = GetClipRecordsForTimeline(timelineAsset.name);
		if (clipRecordsForTimeline == null || clipRecordsForTimeline.Count == 0)
		{
			return;
		}
		foreach (DirectorClipExposedRecord item in clipRecordsForTimeline)
		{
			if ((string.Equals(item.platform, "mobile", StringComparison.OrdinalIgnoreCase) && !AppConfigManager.IsMobilePlatformForUI) || (string.Equals(item.platform, "pc", StringComparison.OrdinalIgnoreCase) && AppConfigManager.IsMobilePlatformForUI))
			{
				continue;
			}
			Transform transform = state.transform.Find(item.nodePath);
			if (transform == null)
			{
				continue;
			}
			TimelineClip timelineClip = null;
			foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
			{
				if (outputTrack.mutedInHierarchy || outputTrack.name != item.trackName)
				{
					continue;
				}
				foreach (TimelineClip clip in outputTrack.GetClips())
				{
					if (clip.displayName == item.clipName)
					{
						timelineClip = clip;
						break;
					}
				}
				if (timelineClip != null)
				{
					break;
				}
			}
			if (timelineClip == null)
			{
				MJLog.LogError("[RestoreClipBindings] Clip未找到: timeline={0}, track={1}, clip={2}", item.timelineName, item.trackName, item.clipName);
			}
			else
			{
				BindClipExposedReference(state.director, timelineClip.asset, transform, item.fieldName);
			}
		}
	}

	private void BindClipExposedReferences(PlayableDirector director, UnityEngine.Object clipAsset, Transform target)
	{
		if (director == null || clipAsset == null || target == null)
		{
			return;
		}
		FieldInfo[] fields = clipAsset.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!fieldInfo.FieldType.IsGenericType || fieldInfo.FieldType.GetGenericTypeDefinition() != typeof(ExposedReference<>))
			{
				continue;
			}
			object value = fieldInfo.GetValue(clipAsset);
			if (value == null)
			{
				continue;
			}
			FieldInfo field = fieldInfo.FieldType.GetField("exposedName");
			if (!(field == null))
			{
				PropertyName id = (PropertyName)field.GetValue(value);
				Type expectedType = fieldInfo.FieldType.GetGenericArguments()[0];
				UnityEngine.Object obj = ResolveBindingObject(target, expectedType);
				if (obj != null)
				{
					director.SetReferenceValue(id, obj);
				}
			}
		}
	}

	private void BindClipExposedReference(PlayableDirector director, UnityEngine.Object clipAsset, Transform target, string fieldName)
	{
		if (director == null || clipAsset == null || target == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(fieldName))
		{
			BindClipExposedReferences(director, clipAsset, target);
			return;
		}
		FieldInfo fieldInfo = ResolveExposedReferenceField(clipAsset, fieldName, out var fieldOwner);
		if (fieldInfo == null || fieldOwner == null || !fieldInfo.FieldType.IsGenericType || fieldInfo.FieldType.GetGenericTypeDefinition() != typeof(ExposedReference<>))
		{
			return;
		}
		object value = fieldInfo.GetValue(fieldOwner);
		if (value == null)
		{
			return;
		}
		FieldInfo field = fieldInfo.FieldType.GetField("exposedName");
		if (!(field == null))
		{
			PropertyName id = (PropertyName)field.GetValue(value);
			Type expectedType = fieldInfo.FieldType.GetGenericArguments()[0];
			UnityEngine.Object obj = ResolveBindingObject(target, expectedType);
			if (obj != null)
			{
				director.SetReferenceValue(id, obj);
			}
		}
	}

	private static FieldInfo ResolveExposedReferenceField(object root, string fieldPath, out object fieldOwner)
	{
		fieldOwner = null;
		if (root == null || string.IsNullOrEmpty(fieldPath))
		{
			return null;
		}
		object obj = root;
		FieldInfo fieldInfo = null;
		int num = fieldPath.SplitSpan('.').CountSpan();
		int num2 = 0;
		SpanSplitEnumerator enumerator = fieldPath.SplitSpan('.').GetEnumerator();
		while (enumerator.MoveNext())
		{
			ReadOnlySpan<char> current = enumerator.Current;
			if (obj == null)
			{
				return null;
			}
			bool flag = ++num2 == num;
			if (int.TryParse(current, out var result))
			{
				if (!(obj is IList list) || result < 0 || result >= list.Count)
				{
					return null;
				}
				if (flag)
				{
					return null;
				}
				obj = list.get_Item(result);
				continue;
			}
			fieldInfo = ((obj is UnityEngine.Object obj2) ? obj2.GetType() : obj.GetType()).GetField(current.ToString(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (fieldInfo == null)
			{
				return null;
			}
			if (flag)
			{
				fieldOwner = obj;
				return fieldInfo;
			}
			obj = fieldInfo.GetValue(obj);
		}
		return null;
	}

	private UnityEngine.Object ResolveBindingObject(Transform target, Type expectedType)
	{
		if (target == null || expectedType == null)
		{
			return null;
		}
		if (expectedType == typeof(Transform) || expectedType.IsAssignableFrom(typeof(Transform)))
		{
			return target;
		}
		if (typeof(Component).IsAssignableFrom(expectedType))
		{
			return target.GetComponent(expectedType);
		}
		if (expectedType == typeof(GameObject) || expectedType.IsAssignableFrom(typeof(GameObject)))
		{
			return target.gameObject;
		}
		return target;
	}

	private List<DirectorClipExposedRecord> GetClipRecordsForTimeline(string timelineAssetName)
	{
		if (string.IsNullOrEmpty(timelineAssetName))
		{
			return null;
		}
		if (m_cachedTimelineName != m_usingTimelineName)
		{
			ResetCachedRuntimeData();
			m_cachedTimelineName = m_usingTimelineName;
		}
		if (m_clipRecordsByTimelineName.Count == 0)
		{
			LoadClipRecordsFromJson();
		}
		if (m_clipRecordsByTimelineName.TryGetValue(timelineAssetName, out var value))
		{
			return value;
		}
		return null;
	}

	private void LoadClipRecordsFromJson()
	{
		string text = m_usingTimelineName + "/ClipExposed.json";
		if (!AzurAssets.CheckLocationValid(text))
		{
			return;
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TextAsset>(text, EAssetOperationModule.Lua);
		if (!assetOperation.Success)
		{
			assetOperation.Dispose();
			return;
		}
		TextAsset asset = assetOperation.GetAsset<TextAsset>();
		string text2 = ((asset != null) ? asset.text : null);
		assetOperation.Dispose();
		if (string.IsNullOrEmpty(text2))
		{
			return;
		}
		List<DirectorClipExposedRecord> list = Converter.FromJson<List<DirectorClipExposedRecord>>(text2);
		if (list == null)
		{
			return;
		}
		foreach (DirectorClipExposedRecord item in list)
		{
			if (item != null && !string.IsNullOrEmpty(item.timelineName))
			{
				if (!m_clipRecordsByTimelineName.TryGetValue(item.timelineName, out var value))
				{
					value = new List<DirectorClipExposedRecord>();
					m_clipRecordsByTimelineName.set_Item(item.timelineName, value);
				}
				value.Add(item);
			}
		}
	}

	public static bool CheckHeroIsLoadFinish(ActorBindInfo actorInfo)
	{
		if (actorInfo == null)
		{
			return false;
		}
		GameObject actor = actorInfo.m_actor;
		if (actor == null)
		{
			return false;
		}
		BiologyAvatar biologyAvatar = GameUtil.GetModComponent(typeof(BiologyAvatar), actor) as BiologyAvatar;
		if (biologyAvatar == null)
		{
			return false;
		}
		bool result = false;
		List<AvatarPart> listPart = biologyAvatar.GetListPart();
		if (listPart != null)
		{
			foreach (AvatarPart item in listPart)
			{
				if (item != null)
				{
					result = true;
					if (!item.isLoaded)
					{
						return false;
					}
				}
			}
		}
		return result;
	}

	private BrokenRefData GetBrokenRefData()
	{
		if (m_brokenRefData != null)
		{
			return m_brokenRefData;
		}
		LoadBrokenRefData();
		return m_brokenRefData;
	}

	private void LoadBrokenRefData()
	{
		m_brokenRefData = new BrokenRefData();
		string text = m_usingTimelineName + "/BrokenRefs.json";
		if (!AzurAssets.CheckLocationValid(text))
		{
			return;
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TextAsset>(text, EAssetOperationModule.Lua);
		if (!assetOperation.Success)
		{
			assetOperation.Dispose();
			return;
		}
		TextAsset asset = assetOperation.GetAsset<TextAsset>();
		string text2 = ((asset != null) ? asset.text : null);
		assetOperation.Dispose();
		if (!string.IsNullOrEmpty(text2))
		{
			m_brokenRefData = Converter.FromJson<BrokenRefData>(text2) ?? new BrokenRefData();
		}
	}

	private void RestoreBrokenReferencesRuntime(Transform baseRoot)
	{
		BrokenRefRestorer.RestoreAll(baseRoot, GetBrokenRefData());
	}

	private static string DiagFormatTransformPath(Transform leaf)
	{
		if (leaf == null)
		{
			return "(null)";
		}
		List<string> list = new List<string>();
		Transform transform = leaf;
		for (int i = 0; i < 64; i++)
		{
			if (!(transform != null))
			{
				break;
			}
			list.Add(transform.name);
			transform = transform.parent;
		}
		list.Reverse();
		return string.Join("/", list);
	}

	public void BindMainPlayerByPrefab(string name, Dictionary<string, ActorBindInfo> dynamicBinds)
	{
		TimelineState timelineState = GetTimelineState(name);
		if (timelineState == null || dynamicBinds == null)
		{
			return;
		}
		foreach (System.Collections.Generic.KeyValuePair<string, ActorBindInfo> dynamicBind in dynamicBinds)
		{
			string key = dynamicBind.Key;
			ActorBindInfo value = dynamicBind.Value;
			if (key == "")
			{
				continue;
			}
			string[] array = key.Split('/');
			List<string> list = new List<string>();
			for (int i = 0; i < array.Length - 1; i++)
			{
				list.Add(array[i]);
			}
			string n = string.Join("/", list);
			Transform transform = timelineState.transform.Find(n);
			if (transform == null)
			{
				break;
			}
			if (value != null && value.m_actor != null && value.m_actor.transform != null)
			{
				Transform transform2 = value.m_actor.transform;
				DiagFormatTransformPath(transform2);
				bool flag = transform2.parent != transform;
				transform2.SetParent(transform);
				if (flag)
				{
					transform2.localPosition = Vector3.zero;
					transform2.localRotation = Quaternion.identity;
				}
			}
		}
	}

	public void BindMainPlayer(string name, Dictionary<string, ActorBindInfo> dynamicBinds)
	{
		TimelineState timelineState = GetTimelineState(name);
		if (timelineState == null || dynamicBinds == null)
		{
			return;
		}
		Dictionary<string, GameObject> dictionary = new Dictionary<string, GameObject>();
		foreach (System.Collections.Generic.KeyValuePair<string, ActorBindInfo> dynamicBind in dynamicBinds)
		{
			GameObject actor = dynamicBind.Value.m_actor;
			if (actor != null)
			{
				dictionary.set_Item(dynamicBind.Key, actor);
			}
		}
		timelineState.ReplaceActors(dictionary);
		foreach (System.Collections.Generic.KeyValuePair<string, ActorBindInfo> dynamicBind2 in dynamicBinds)
		{
			string key = dynamicBind2.Key;
			ActorBindInfo value = dynamicBind2.Value;
			ReplaceAnimationByHero(timelineState, value, key, value.m_heroId);
		}
		if (timelineState.dynamicBindDatas != null)
		{
			foreach (TimelineDynamicBindData dynamicBindData in timelineState.dynamicBindDatas)
			{
				GameObject gameObject = null;
				if (dynamicBinds.TryGetValue(dynamicBindData.actorPath, out var value2) && value2 != null)
				{
					gameObject = value2.m_actor;
				}
				GameObject gameObject2 = null;
				if (gameObject != null)
				{
					gameObject2 = TimelineSpliteHelper.GetActorNodeByBindingInfo(gameObject, dynamicBindData);
				}
				if (!(gameObject2 != null))
				{
					continue;
				}
				Transform transform = timelineState.transform.Find(dynamicBindData.path);
				if (!(transform != null))
				{
					continue;
				}
				if (dynamicBindData.scriptType == 1)
				{
					EffectMaterialHelper component = transform.GetComponent<EffectMaterialHelper>();
					if (component != null)
					{
						component.characterRoot = gameObject2;
						ImmuneBuffHelper component2 = transform.GetComponent<ImmuneBuffHelper>();
						if (component2 != null)
						{
							component2.characterRoot = gameObject2;
						}
						component.gameObject.SetActive(value: false);
						component.gameObject.SetActive(value: true);
					}
				}
				else if (dynamicBindData.scriptType == 2)
				{
					EffectCommonHelper component3 = transform.GetComponent<EffectCommonHelper>();
					if (component3 != null)
					{
						component3.characterRoot = gameObject2;
						component3.gameObject.SetActive(value: false);
						component3.gameObject.SetActive(value: true);
					}
				}
				else if (dynamicBindData.scriptType == 5)
				{
					EffectCommonHelper2 component4 = transform.GetComponent<EffectCommonHelper2>();
					if (component4 != null)
					{
						component4.characterRoot = gameObject2;
						component4.gameObject.SetActive(value: false);
						component4.gameObject.SetActive(value: true);
					}
				}
				else if (dynamicBindData.scriptType == 3)
				{
					FollowTarget component5 = transform.GetComponent<FollowTarget>();
					if (component5 != null)
					{
						component5.target = gameObject2.transform;
					}
				}
				else if (dynamicBindData.scriptType == 4)
				{
					FollowTargetList component6 = transform.GetComponent<FollowTargetList>();
					if (component6 != null && component6.targets != null && dynamicBindData.intParam1 >= 0 && dynamicBindData.intParam1 < component6.targets.Length)
					{
						component6.targets[dynamicBindData.intParam1] = gameObject2.transform;
					}
				}
			}
		}
		if (timelineState.timelineBindDatas == null)
		{
			return;
		}
		foreach (TimelineBindData timelineBindData in timelineState.timelineBindDatas)
		{
			if (!(timelineBindData.GetDirector() != null))
			{
				continue;
			}
			Dictionary<string, GameObject> dictionary2 = new Dictionary<string, GameObject>();
			if (timelineBindData.trackBindingInfo != null)
			{
				foreach (TimelineDynamicTrackBindData item in timelineBindData.trackBindingInfo)
				{
					GameObject gameObject3 = null;
					if (dynamicBinds.TryGetValue(item.actorPath, out var value3) && value3 != null)
					{
						gameObject3 = value3.m_actor;
					}
					GameObject gameObject4 = null;
					if (gameObject3 != null)
					{
						gameObject4 = TimelineSpliteHelper.GetActorNodeByBindingInfo(gameObject3, item);
					}
					if (gameObject4 != null)
					{
						dictionary2.set_Item(item.streamName, gameObject4);
					}
				}
			}
			timelineBindData.SetAttachEffectBindings(dictionary2);
		}
	}

	private void ReplaceAnimationByHero(TimelineState state, ActorBindInfo heroInfo, string actorPath, int heroId)
	{
		GameObject actor = heroInfo.m_actor;
		BiologyAvatar biologyAvatar = GameUtil.GetModComponent(typeof(BiologyAvatar), actor) as BiologyAvatar;
		if (biologyAvatar == null || state.timelineBindDatas == null)
		{
			return;
		}
		List<AvatarPart> listPart = biologyAvatar.GetListPart();
		TimelineHeroAddition component = state.GetComponent<TimelineHeroAddition>();
		foreach (TimelineBindData timelineBindData in state.timelineBindDatas)
		{
			PlayableDirector director = timelineBindData.GetDirector();
			if (director == null)
			{
				continue;
			}
			for (int i = 0; i < timelineBindData.playableBindingInfo.Count; i++)
			{
				ActorPlayerPartInfo actorPlayerPartInfo = timelineBindData.playableBindingInfo.get_Item(i);
				if (actorPlayerPartInfo == null || actorPlayerPartInfo.actorPath != actorPath)
				{
					continue;
				}
				AvatarAnimationTrack avatarAnimationTrack = TimelineSpliteHelper.GetAvatarAnimationTrack(director, director.playableAsset as TimelineAsset, timelineBindData.playableBindingName.get_Item(i));
				if (avatarAnimationTrack == null)
				{
					continue;
				}
				ApplyOffsetClipFromClothPart(avatarAnimationTrack, listPart);
				IEnumerable<TimelineClip> clips = avatarAnimationTrack.GetClips();
				if (clips == null)
				{
					continue;
				}
				foreach (TimelineClip item in clips)
				{
					AvatarAnimPlayable avatarAnimPlayable = item.asset as AvatarAnimPlayable;
					if (!(avatarAnimPlayable == null))
					{
						string actorName = ((actor != null) ? actor.name : "");
						ReplacePlayableClips(avatarAnimPlayable, listPart, component, biologyAvatar, heroId, actorName);
					}
				}
			}
		}
	}

	private void ApplyOffsetClipFromClothPart(AvatarAnimationTrack track, List<AvatarPart> partList)
	{
		if (partList == null)
		{
			return;
		}
		for (int i = 0; i < partList.Count; i++)
		{
			AvatarPart avatarPart = partList.get_Item(i);
			if (avatarPart != null && avatarPart.partName != null && avatarPart.partName.Contains("_cloth_"))
			{
				OffsetAniItem offsetByName = OffsetAniIndexer.Instance.GetOffsetByName(avatarPart.partName);
				if (offsetByName != null)
				{
					track.m_OffsetClip = offsetByName.GetItem() as AnimationClip;
				}
				break;
			}
		}
	}

	private void ReplacePlayableClips(AvatarAnimPlayable playableAsset, List<AvatarPart> partList, TimelineHeroAddition addition, BiologyAvatar biologyData, int heroId, string actorName)
	{
		string selectBodyClipName = playableAsset.selectBodyClipName;
		if (string.IsNullOrEmpty(selectBodyClipName))
		{
			return;
		}
		SpanSplitEnumerator enumerator = selectBodyClipName.SplitSpan('@').GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return;
		}
		ReadOnlySpan<char> current = enumerator.Current;
		if (enumerator.MoveNext())
		{
			int num = current.IndexOf('_');
			string numStr = ((num >= 0 && num < current.Length - 1) ? current.Slice(num + 1).ToString() : "");
			string aniName = enumerator.Current.ToString();
			if (playableAsset.clips != null && playableAsset.clips.Length != 0)
			{
				string suffix = ExtractSuffixFromActorName(actorName, numStr);
				AnimationClip[] array = (AnimationClip[])playableAsset.clips.Clone();
				Dictionary<string, string> additionAnimClipNames = CollectAdditionAnimClipNames(addition, selectBodyClipName);
				ReplaceBodyPartClipSlots(array, partList, numStr, aniName, suffix, additionAnimClipNames);
				ReplaceAdditionClipSlots(array, additionAnimClipNames);
				ReplaceBaseClipSlot(array, biologyData.raceType, numStr, aniName, suffix);
				ReplaceFaceClipSlot(array, biologyData.raceType, numStr, aniName, suffix);
				playableAsset.clips = array;
			}
		}
	}

	private Dictionary<string, string> CollectAdditionAnimClipNames(TimelineHeroAddition addition, string selectBodyClipName)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (addition == null)
		{
			return dictionary;
		}
		string[] additionAnimationClipNames = addition.GetAdditionAnimationClipNames(selectBodyClipName);
		if (additionAnimationClipNames == null)
		{
			return dictionary;
		}
		foreach (string text in additionAnimationClipNames)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			SpanSplitEnumerator spanSplitEnumerator = text.SplitSpan('@');
			SpanSplitEnumerator enumerator = spanSplitEnumerator.GetEnumerator();
			if (enumerator.MoveNext() && enumerator.MoveNext())
			{
				spanSplitEnumerator = enumerator.Current.SplitSpan('_');
				SpanSplitEnumerator enumerator2 = spanSplitEnumerator.GetEnumerator();
				if (enumerator2.MoveNext() && enumerator2.MoveNext())
				{
					dictionary.set_Item(enumerator2.Current.ToString(), text);
				}
			}
		}
		return dictionary;
	}

	private void ReplaceBodyPartClipSlots(AnimationClip[] slotClips, List<AvatarPart> partList, string numStr, string aniName, string suffix, Dictionary<string, string> additionAnimClipNames)
	{
		if (partList == null)
		{
			return;
		}
		for (int i = 0; i < partList.Count; i++)
		{
			AvatarPart avatarPart = partList.get_Item(i);
			if (avatarPart == null || string.IsNullOrEmpty(avatarPart.partName))
			{
				continue;
			}
			string text = ExtractPartKey(avatarPart.partName);
			if (text != null)
			{
				additionAnimClipNames.Remove(text);
				int num = avatarPart.partName.IndexOf('_');
				string text2 = StringTool.Format("{0}_{1}", ((num >= 0) ? avatarPart.partName.AsSpan(num + 1) : ((ReadOnlySpan<char>)avatarPart.partName)).ToString(), aniName);
				string text3 = StringTool.Format("anim_{0}@{1}", numStr, text2);
				string fullAniName = text3;
				if (!string.IsNullOrEmpty(suffix))
				{
					fullAniName = StringTool.Format("anim_{0}_{1}@{2}", numStr, suffix, text2);
				}
				string aniClipPath = CustomAniIndexerSOData.Instance.GetAniClipPath(fullAniName);
				if (string.IsNullOrEmpty(aniClipPath) && !string.IsNullOrEmpty(suffix))
				{
					aniClipPath = CustomAniIndexerSOData.Instance.GetAniClipPath(text3);
				}
				int num2 = FindClipSlotByPartKey(slotClips, text);
				if (!string.IsNullOrEmpty(aniClipPath) && num2 >= 0)
				{
					LoadAndReplaceSlot(slotClips, num2, aniClipPath);
				}
			}
		}
	}

	private void ReplaceAdditionClipSlots(AnimationClip[] slotClips, Dictionary<string, string> additionAnimClipNames)
	{
		foreach (System.Collections.Generic.KeyValuePair<string, string> additionAnimClipName in additionAnimClipNames)
		{
			if (string.IsNullOrEmpty(additionAnimClipName.Value))
			{
				continue;
			}
			string aniClipPath = CustomAniIndexerSOData.Instance.GetAniClipPath(additionAnimClipName.Value);
			if (!string.IsNullOrEmpty(aniClipPath))
			{
				int num = FindClipSlotByPartKey(slotClips, additionAnimClipName.Key);
				if (num >= 0)
				{
					LoadAndReplaceSlot(slotClips, num, aniClipPath);
				}
			}
		}
	}

	private void ReplaceBaseClipSlot(AnimationClip[] slotClips, string raceType, string numStr, string aniName, string suffix)
	{
		if (!string.IsNullOrEmpty(raceType) && slotClips.Length != 0)
		{
			string fullAniName = StringTool.Format("anim_{0}@{1}", numStr, aniName);
			string text = null;
			if (!string.IsNullOrEmpty(suffix))
			{
				string fullAniName2 = StringTool.Format("anim_{0}_{1}@{2}", numStr, suffix, aniName);
				text = CustomAniIndexerSOData.Instance.GetBaseAniClipPath(fullAniName2);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = CustomAniIndexerSOData.Instance.GetBaseAniClipPath(fullAniName);
			}
			int num = FindBaseClipSlot(slotClips, aniName);
			if (!string.IsNullOrEmpty(text) && num >= 0)
			{
				LoadAndReplaceSlot(slotClips, num, text);
			}
		}
	}

	private static int FindBaseClipSlot(AnimationClip[] slotClips, string aniName)
	{
		for (int i = 0; i < slotClips.Length; i++)
		{
			if (!(slotClips[i] == null))
			{
				string name = slotClips[i].name;
				int num = name.IndexOf('@');
				if (num >= 0 && name.AsSpan(num + 1).SequenceEqual(aniName))
				{
					return i;
				}
			}
		}
		return -1;
	}

	private void ReplaceFaceClipSlot(AnimationClip[] slotClips, string raceType, string numStr, string aniName, string suffix)
	{
		if (string.IsNullOrEmpty(raceType) || slotClips.Length == 0)
		{
			return;
		}
		string text = null;
		int num = -1;
		for (int i = 0; i < slotClips.Length; i++)
		{
			if (slotClips[i] == null)
			{
				continue;
			}
			string name = slotClips[i].name;
			int num2 = name.IndexOf('@');
			if (num2 < 0)
			{
				continue;
			}
			ReadOnlySpan<char> readOnlySpan = name.AsSpan(num2 + 1);
			if (readOnlySpan.Length > aniName.Length && readOnlySpan.get_Item(readOnlySpan.Length - aniName.Length - 1) == '_' && readOnlySpan.Slice(readOnlySpan.Length - aniName.Length).SequenceEqual(aniName))
			{
				ReadOnlySpan<char> span = readOnlySpan.Slice(0, readOnlySpan.Length - aniName.Length - 1);
				if (span.Length > 0 && char.IsDigit(span.get_Item(0)) && span.IndexOf("cloth") < 0 && span.IndexOf("hair") < 0)
				{
					text = readOnlySpan.ToString();
					num = i;
					break;
				}
			}
		}
		if (text != null && num >= 0)
		{
			string text2 = StringTool.Format("anim_{0}@{1}", numStr, text);
			string fullAniName = text2;
			if (!string.IsNullOrEmpty(suffix))
			{
				fullAniName = StringTool.Format("anim_{0}_{1}@{2}", numStr, suffix, text);
			}
			string faceAniClipPath = CustomAniIndexerSOData.Instance.GetFaceAniClipPath(fullAniName);
			if (string.IsNullOrEmpty(faceAniClipPath) && !string.IsNullOrEmpty(suffix))
			{
				faceAniClipPath = CustomAniIndexerSOData.Instance.GetFaceAniClipPath(text2);
			}
			if (!string.IsNullOrEmpty(faceAniClipPath))
			{
				LoadAndReplaceSlot(slotClips, num, faceAniClipPath);
			}
		}
	}

	private static string ExtractSuffixFromActorName(string actorName, string numStr)
	{
		if (string.IsNullOrEmpty(actorName) || string.IsNullOrEmpty(numStr))
		{
			return null;
		}
		int num = actorName.IndexOf('(');
		ReadOnlySpan<char> span = ((num >= 0) ? actorName.AsSpan(0, num) : ((ReadOnlySpan<char>)actorName));
		int num2 = span.IndexOf(numStr);
		if (num2 < 0)
		{
			return null;
		}
		int num3 = num2 + numStr.Length;
		if (num3 >= span.Length || span.get_Item(num3) != '_')
		{
			return null;
		}
		ReadOnlySpan<char> span2 = span.Slice(num3 + 1);
		int num4 = span2.IndexOf('_');
		if (num4 < 0)
		{
			return span2.ToString();
		}
		return span2.Slice(0, num4).ToString();
	}

	private void LoadAndReplaceSlot(AnimationClip[] slotClips, int slotIndex, string clipPath)
	{
		clipPath = ResolveTimelineClipPath(clipPath);
		string a = ((slotClips[slotIndex] != null) ? slotClips[slotIndex].name : "null");
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(clipPath);
		if (string.Equals(a, fileNameWithoutExtension, StringComparison.Ordinal))
		{
			return;
		}
		if (!m_timelineAnimClipMap.TryGetValue(clipPath, out var clipInfo))
		{
			clipInfo = new TimelineAnimClipInfo();
			m_timelineAnimClipMap.set_Item(clipPath, clipInfo);
		}
		if (clipInfo.obj != null)
		{
			slotClips[slotIndex] = clipInfo.obj;
			return;
		}
		LuaUtility.AsyncOperationHandleAnimationClipData asyncOperationHandleAnimationClipData = LuaUtility.LoadAnimationClip(clipPath, (AnimationClip animClip) =>
		{
			if (animClip != null)
			{
				clipInfo.obj = animClip;
				slotClips[slotIndex] = animClip;
			}
		});
		clipInfo.handle = asyncOperationHandleAnimationClipData;
	}

	private static string ResolveTimelineClipPath(string clipPath)
	{
		if (string.IsNullOrEmpty(clipPath) || !clipPath.Contains("/Animation/Story/"))
		{
			return clipPath;
		}
		return clipPath.Replace("/Animation/Story/", "/Animation/Cinematic/");
	}

	private static string ExtractPartKey(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		ReadOnlySpan<char> span = name;
		int num = span.LastIndexOf('_');
		if (num < 0)
		{
			return null;
		}
		int num2 = span.Slice(0, num).LastIndexOf('_');
		if (num2 < 0)
		{
			return span.Slice(0, num).ToString();
		}
		return span.Slice(num2 + 1, num - num2 - 1).ToString();
	}

	private static int FindClipSlotByPartKey(AnimationClip[] clips, string partKey)
	{
		if (clips == null || string.IsNullOrEmpty(partKey))
		{
			return -1;
		}
		for (int i = 0; i < clips.Length; i++)
		{
			if (clips[i] == null)
			{
				continue;
			}
			ReadOnlySpan<char> span = clips[i].name;
			int num = span.IndexOf(partKey, StringComparison.OrdinalIgnoreCase);
			while (num >= 0)
			{
				int num2 = num + partKey.Length;
				if ((num == 0 || span.get_Item(num - 1) == '_') && (num2 == span.Length || span.get_Item(num2) == '_'))
				{
					return i;
				}
				int num3 = num + 1;
				num = ((num3 < span.Length) ? span.Slice(num3).IndexOf(partKey, StringComparison.OrdinalIgnoreCase) : (-1));
				if (num >= 0)
				{
					num += num3;
				}
			}
		}
		return -1;
	}

	private void ResetCachedRuntimeData()
	{
		m_cachedTimelineName = null;
		if (m_mergedAddonNames != null)
		{
			m_mergedAddonNames.Clear();
		}
		if (m_clipRecordsByTimelineName != null)
		{
			m_clipRecordsByTimelineName.Clear();
		}
		m_brokenRefData = null;
		DisposeWeaponAssetOps();
	}

	public void SetWeaponSkinId(int skinId)
	{
		m_weaponSkinId = skinId;
	}

	public void RefreshWeaponSlotsForSkinChange()
	{
		if (!string.IsNullOrEmpty(m_usingTimelineName) && m_prefabMap != null && m_prefabMap.TryGetValue(m_usingTimelineName, out var value) && !(value == null))
		{
			DisposeWeaponAssetOps();
			Transform transform = value.transform;
			TimelineWeaponSlotHelper.RemoveAppliedWeaponInstances(transform);
			TryApplyWeaponSlots(transform);
		}
	}

	private void TryApplyWeaponSlots(Transform timelinePrefabRoot)
	{
		if (!(timelinePrefabRoot == null))
		{
			TimelineWeaponSlotHelper.ApplyWeaponSlotsIfConfigured(timelinePrefabRoot, m_weaponSkinId, m_weaponAssetOps, OnWeaponInstanceLoaded);
		}
	}

	private void OnWeaponInstanceLoaded(Transform weaponTransform)
	{
		WeaponLoadedEvent?.Invoke(weaponTransform);
	}

	private void DisposeWeaponAssetOps()
	{
		if (m_weaponAssetOps != null)
		{
			for (int i = 0; i < m_weaponAssetOps.Count; i++)
			{
				m_weaponAssetOps.get_Item(i).Dispose(0f);
			}
			m_weaponAssetOps.Clear();
		}
	}

	public bool MergeAddonFromInstance(string timelineAssetName, GameObject addonPrefab, GameObject platformAddonPrefab)
	{
		if (string.IsNullOrEmpty(m_usingTimelineName) || addonPrefab == null)
		{
			return false;
		}
		if (m_prefabMap == null || !m_prefabMap.TryGetValue(m_usingTimelineName, out var value) || value == null)
		{
			return false;
		}
		if (m_cachedTimelineName != m_usingTimelineName)
		{
			ResetCachedRuntimeData();
			m_cachedTimelineName = m_usingTimelineName;
		}
		string item = NormalizeAddonName(timelineAssetName);
		if (m_mergedAddonNames != null && m_mergedAddonNames.Contains(item))
		{
			return true;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(addonPrefab, value.transform);
		if (gameObject == null)
		{
			return false;
		}
		try
		{
			gameObject.SetActive(value: false);
			MergeAddonIntoBase(value.transform, gameObject.transform);
			MergePlatformAddonFromInstance(value.transform, platformAddonPrefab);
			if (m_mergedAddonNames == null)
			{
				m_mergedAddonNames = new HashSet<string>();
			}
			m_mergedAddonNames.Add(item);
			TryApplyWeaponSlots(value.transform);
			return true;
		}
		finally
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private string NormalizeAddonName(string timelineAssetName)
	{
		return NormalizeAddonAssetName(timelineAssetName);
	}

	public static bool TryResolveAddonPrefabPathFromPlayable(string playableAssetPath, out string addonPrefabPath)
	{
		addonPrefabPath = null;
		if (string.IsNullOrEmpty(playableAssetPath))
		{
			return false;
		}
		string text = playableAssetPath.Trim().Replace('\\', '/');
		int num = text.LastIndexOf('/');
		string text2 = ((num >= 0) ? text.Substring(0, num) : string.Empty);
		string text3 = ((num >= 0) ? text.Substring(num + 1) : text);
		if (!text3.EndsWith(".playable", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string text4 = text3.Substring(0, text3.Length - ".playable".Length);
		if (!text4.StartsWith("timeline_", StringComparison.Ordinal))
		{
			return false;
		}
		string text5 = text4.Substring("timeline_".Length);
		if (string.IsNullOrEmpty(text5))
		{
			return false;
		}
		string text6 = NormalizeAddonAssetName(text5);
		string text7 = "pre_ui_timelineAsset_Addon_" + text6 + ".prefab";
		addonPrefabPath = (string.IsNullOrEmpty(text2) ? text7 : (text2 + "/" + text7));
		return true;
	}

	public static string NormalizeAddonAssetName(string timelineAssetName)
	{
		if (string.IsNullOrEmpty(timelineAssetName))
		{
			return timelineAssetName;
		}
		if (!timelineAssetName.StartsWith("timeline_", StringComparison.Ordinal))
		{
			return "timeline_" + timelineAssetName;
		}
		return timelineAssetName;
	}

	private void MergeAddonIntoBase(Transform baseRoot, Transform addonRoot)
	{
		if (!(baseRoot == null) && !(addonRoot == null))
		{
			for (int num = addonRoot.childCount - 1; num >= 0; num--)
			{
				Transform child = addonRoot.GetChild(num);
				MergeAddonChild(baseRoot, child);
			}
		}
	}

	private void MergePlatformAddonFromInstance(Transform baseRoot, GameObject platformAddonPrefab)
	{
		if (baseRoot == null || platformAddonPrefab == null)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(platformAddonPrefab, baseRoot);
		if (gameObject == null)
		{
			return;
		}
		try
		{
			gameObject.SetActive(value: false);
			MergeAddonIntoBase(baseRoot, gameObject.transform);
		}
		finally
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private void MergePlatformBaseFromInstance(Transform baseRoot, GameObject platformBasePrefab)
	{
		if (baseRoot == null || platformBasePrefab == null)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(platformBasePrefab, baseRoot);
		if (gameObject == null)
		{
			return;
		}
		try
		{
			gameObject.SetActive(value: false);
			MergeAddonIntoBase(baseRoot, gameObject.transform);
		}
		finally
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private void MergeAddonChild(Transform baseParent, Transform addonChild)
	{
		if (baseParent == null || addonChild == null)
		{
			return;
		}
		Transform transform = baseParent.Find(addonChild.name);
		if (transform == null)
		{
			addonChild.SetParent(baseParent, worldPositionStays: false);
			return;
		}
		for (int num = addonChild.childCount - 1; num >= 0; num--)
		{
			Transform child = addonChild.GetChild(num);
			MergeAddonChild(transform, child);
		}
	}

	protected void LoadTimelinePrefabFinish(string timelineName, GameObject prefab)
	{
		if (m_prefabMap == null || prefab == null)
		{
			return;
		}
		m_usingTimelineName = timelineName;
		if (!m_prefabMap.ContainsKey(timelineName))
		{
			m_prefabMap.set_Item(timelineName, prefab);
		}
		if (!m_timelineStateMap.TryGetValue(timelineName, out var value) || value == null)
		{
			value = GetTimelineStateComponent(prefab);
			if (value != null)
			{
				m_timelineStateMap.set_Item(timelineName, value);
				if (value.director != null)
				{
					TimelineUtility.RemovePlayableDirectorOnPlayed(value.director, m_handlePlayed);
					TimelineUtility.AddPlayableDirectorOnPlayed(value.director, m_handlePlayed);
					TimelineUtility.RemovePlayableDirectorOnStoped(value.director, m_handleEnd);
					TimelineUtility.AddPlayableDirectorOnStoped(value.director, m_handleEnd);
				}
			}
		}
		if (m_prefabMap.TryGetValue(m_usingTimelineName, out var value2) && value2 != null)
		{
			value2.SetActive(value: true);
		}
	}

	protected TimelineHeroState GetTimelineStateComponent(GameObject prefab)
	{
		if (prefab == null)
		{
			return null;
		}
		return prefab.GetComponent<TimelineHeroState>();
	}

	public void SetAssetsActive(bool isActive, bool exceptCamera = false)
	{
		if (string.IsNullOrEmpty(m_usingTimelineName) || m_timelineStateMap == null || !m_timelineStateMap.TryGetValue(m_usingTimelineName, out var value) || value == null)
		{
			return;
		}
		Transform transform = value.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			GameObject gameObject = child.gameObject;
			if (exceptCamera)
			{
				if (gameObject.name == "[assets]")
				{
					for (int j = 1; j < child.childCount; j++)
					{
						child.GetChild(j).gameObject.SetActive(isActive);
					}
				}
				else if (gameObject.name != "[sequence]")
				{
					gameObject.SetActive(isActive);
				}
			}
			else if (gameObject.name != "[sequence]")
			{
				gameObject.SetActive(isActive);
			}
		}
	}

	public TimelineState GetTimelineState(string timelineName)
	{
		if (m_timelineStateMap == null || string.IsNullOrEmpty(timelineName))
		{
			return null;
		}
		m_timelineStateMap.TryGetValue(timelineName, out var value);
		return value;
	}

	public void ClearTimelinePrefabCacheExcept(string keepTimelineName)
	{
		if (m_prefabMap == null || m_timelineStateMap == null)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (System.Collections.Generic.KeyValuePair<string, TimelineHeroState> item in m_timelineStateMap)
		{
			if (string.IsNullOrEmpty(keepTimelineName) || !(item.Key == keepTimelineName))
			{
				TimelineHeroState value = item.Value;
				if (value != null && value.director != null)
				{
					TimelineUtility.RemovePlayableDirectorOnStoped(value.director, m_handleEnd);
					TimelineUtility.RemovePlayableDirectorOnPlayed(value.director, m_handlePlayed);
					value.timelineEventHandler = null;
				}
				list.Add(item.Key);
			}
		}
		foreach (string item2 in list)
		{
			m_timelineStateMap.Remove(item2);
		}
		List<string> list2 = new List<string>();
		foreach (System.Collections.Generic.KeyValuePair<string, GameObject> item3 in m_prefabMap)
		{
			if (string.IsNullOrEmpty(keepTimelineName) || !(item3.Key == keepTimelineName))
			{
				if (item3.Value != null)
				{
					PrefabManager.Instance.Destroy(item3.Value);
				}
				list2.Add(item3.Key);
			}
		}
		foreach (string item4 in list2)
		{
			m_prefabMap.Remove(item4);
		}
		DisposeWeaponAssetOps();
		if (string.IsNullOrEmpty(keepTimelineName))
		{
			m_usingTimelineName = null;
			ResetCachedRuntimeData();
		}
		else if (m_cachedTimelineName != keepTimelineName)
		{
			ResetCachedRuntimeData();
			m_cachedTimelineName = keepTimelineName;
		}
		if (list.Count > 0 && (string.IsNullOrEmpty(keepTimelineName) || (!string.IsNullOrEmpty(m_lastBindTimelineName) && list.Contains(m_lastBindTimelineName))))
		{
			InvalidateLastBindCache();
		}
	}

	public void Dispose()
	{
		StopTimeline();
		ClearTimelinePrefabCacheExcept(null);
		if (m_timelineAnimClipMap != null)
		{
			foreach (System.Collections.Generic.KeyValuePair<string, TimelineAnimClipInfo> item in m_timelineAnimClipMap)
			{
				if (item.Value == null)
				{
					continue;
				}
				if (item.Value.handle != null)
				{
					if (item.Value.handle is AssetOperation assetOperation)
					{
						assetOperation.Dispose(0f);
					}
					else if (item.Value.handle is LuaUtility.AsyncOperationHandleAnimationClipData data)
					{
						LuaUtility.DestroyAnimationClip(data);
					}
					item.Value.handle = null;
				}
				item.Value.obj = null;
			}
			m_timelineAnimClipMap.Clear();
			m_timelineAnimClipMap = null;
		}
		m_camera = null;
		m_handleEnd = null;
		m_handlePlayed = null;
		m_lastBindHeroId = null;
		m_lastBindTimelineName = null;
		m_lastTimelineAssetName = null;
		m_lastBoundStateInstanceId = null;
		m_timelinePrefabInsId = 0u;
		m_cachedTimelineName = null;
		if (m_prefabMap != null)
		{
			m_prefabMap.Clear();
			m_prefabMap = null;
		}
		if (m_timelineStateMap != null)
		{
			m_timelineStateMap.Clear();
			m_timelineStateMap = null;
		}
		if (m_mergedAddonNames != null)
		{
			m_mergedAddonNames.Clear();
			m_mergedAddonNames = null;
		}
		if (m_clipRecordsByTimelineName != null)
		{
			m_clipRecordsByTimelineName.Clear();
			m_clipRecordsByTimelineName = null;
		}
		m_brokenRefData = null;
	}
}
