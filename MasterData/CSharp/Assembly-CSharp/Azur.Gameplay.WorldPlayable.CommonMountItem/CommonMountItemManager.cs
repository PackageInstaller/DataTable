using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;

namespace Azur.Gameplay.WorldPlayable.CommonMountItem;

public class CommonMountItemManager : IDungeonComponent, IClass
{
	private readonly Dictionary<int, MountItemInfo> m_MountItems = new Dictionary<int, MountItemInfo>();

	private readonly List<int> m_MountOrder = new List<int>();

	private int m_NextId;

	private bool m_BattleListening;

	private bool m_EventListening;

	private static readonly Vector3 DefaultMountOffset = new Vector3(0f, 1.2f, -0.5f);

	private const float DefaultFlyDuration = 0.5f;

	private const float DefaultScale = 0.5f;

	private const float DefaultBattleFadeDuration = 1f;

	private const string DefaultMountedTimeline = "[Playable4]";

	private const string DefaultSubmitArrivedTimeline = "[Playable0]";

	private const string DefaultMountedVirtualState = "交互完成";

	private Vector3[] m_MountOffsets;

	private float m_FlyDuration = 0.5f;

	private float m_scale = 0.5f;

	private int m_ParsedSpawnerId;

	private string m_MountedTimeline = "[Playable4]";

	private string m_SubmitArrivedTimeline = "[Playable0]";

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.CommonMountItem;
	}

	public void Init(IDungeonComponentData data)
	{
		EnsureEventListener();
	}

	public void Execute(IDungeonComponentData data)
	{
	}

	public void Refresh(IDungeonComponentData data)
	{
	}

	public void Update(float deltaTime)
	{
	}

	public void Stop()
	{
		Clear();
		DisableEventListener();
	}

	public void OnReset()
	{
		Clear();
		DisableEventListener();
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, MountItemInfo> mountItem in m_MountItems)
		{
			DestroyInstance(mountItem.Value);
			mountItem.Value.owner = null;
		}
		m_MountItems.Clear();
		m_MountOrder.Clear();
		RemoveBattleListener();
		m_NextId = 0;
		m_ParsedSpawnerId = 0;
		m_MountOffsets = null;
		m_FlyDuration = 0.5f;
		m_scale = 0.5f;
		m_MountedTimeline = "[Playable4]";
		m_SubmitArrivedTimeline = "[Playable0]";
	}

	public int GetMountedCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, MountItemInfo> mountItem in m_MountItems)
		{
			if (mountItem.Value.state == EMountItemState.Mounted)
			{
				num++;
			}
		}
		return num;
	}

	public bool HasMountedItems()
	{
		return GetMountedCount() > 0;
	}

	public void SetMountOffsets(Vector3[] offsets)
	{
		m_MountOffsets = offsets;
	}

	public int Mount(GameObject sourceGo, int spawnerId, Action onMounted = null, int sourceWorldGuid = 0)
	{
		ParseSpawnerParams(spawnerId);
		Vector3 offsetByIndex = GetOffsetByIndex(m_MountOrder.Count);
		return MountWithOffset(sourceGo, offsetByIndex, m_FlyDuration, m_scale, onMounted, spawnerId, sourceWorldGuid);
	}

	private int MountWithOffset(GameObject sourceGo, Vector3 mountOffset, float flyDuration, float scale, Action onMounted, int spawnerId, int sourceWorldGuid)
	{
		if (sourceGo == null)
		{
			MJLog.LogError("CommonMountItemManager.Mount: sourceGo is null", ELogModule.Playable);
			return 0;
		}
		if (spawnerId <= 0)
		{
			MJLog.LogError("CommonMountItemManager.Mount: spawnerId is invalid", ELogModule.Playable);
			return 0;
		}
		Vector3 position = sourceGo.transform.position;
		Quaternion rotation = sourceGo.transform.rotation;
		int num = ++m_NextId;
		MountItemInfo mountItemInfo = new MountItemInfo
		{
			owner = this,
			mountId = num,
			spawnerId = spawnerId,
			sourceWorldGuid = sourceWorldGuid,
			sourceGo = sourceGo,
			sourcePosition = position,
			sourceRotation = rotation,
			mountOffset = mountOffset,
			flyDuration = flyDuration,
			scale = scale,
			onMounted = onMounted,
			state = EMountItemState.Creating,
			mountedTimeline = m_MountedTimeline,
			submitArrivedTimeline = m_SubmitArrivedTimeline
		};
		m_MountItems.set_Item(num, mountItemInfo);
		m_MountOrder.Add(num);
		EnsureBattleListener();
		WorldInstanceCreationData createData = new WorldInstanceCreationData
		{
			spawnerId = spawnerId,
			pos = position,
			rot = rotation,
			scale = Vector3.one,
			callback = mountItemInfo
		};
		AzurWorld.WorldInstanceMgr.TryCreateInstance<WorldInstance>(createData, out var id);
		mountItemInfo.instanceId = id;
		return num;
	}

	internal void OnInstanceCreated(int mountId, IWorldInstance worldInstance)
	{
		if (!m_MountItems.TryGetValue(mountId, out var info))
		{
			return;
		}
		WorldInstance worldInstance2 = worldInstance as WorldInstance;
		if (worldInstance2 == null || worldInstance2.gameObject == null)
		{
			MJLog.LogError("CommonMountItemManager.OnInstanceCreated: WorldInstance is null, mountId: {0}", mountId, ELogModule.Playable);
			CleanupItem(info);
			return;
		}
		GameObject gameObject = worldInstance2.gameObject;
		info.cloneGo = gameObject;
		ItemModelControl component = gameObject.GetComponent<ItemModelControl>();
		if (component != null)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(info.spawnerId);
			List<ItemEffectControl> itemEffectControls = component.itemEffectControls;
			if (data != null && itemEffectControls != null)
			{
				int resourceId = data.resourceId;
				for (int i = 0; i < itemEffectControls.Count; i++)
				{
					ItemEffectControl itemEffectControl = itemEffectControls.get_Item(i);
					if (!(itemEffectControl == null))
					{
						itemEffectControl.Init(resourceId);
						itemEffectControl.SetShouldBeCulled(shouldBeCulled: false);
					}
				}
			}
		}
		EntityHandle playerEntity = EntityManager.ControllingEntity;
		if (playerEntity?.entity?.data?.transform?.gameObject?.transform == null)
		{
			MJLog.LogError("CommonMountItemManager.OnInstanceCreated: player transform is null", ELogModule.Playable);
			CleanupItem(info);
			return;
		}
		gameObject.SetActive(value: true);
		PlayTimeline(gameObject, info.mountedTimeline);
		ApplySourceMountedVirtualState(info);
		RetireSource(info);
		info.state = EMountItemState.Flying;
		FollowTargetObject follow = gameObject.AddComponent<FollowTargetObject>();
		follow.StartFlyAndFollow(playerEntity, info.mountOffset, info.flyDuration, info.scale, () =>
		{
			if (m_MountItems.ContainsKey(mountId))
			{
				info.state = EMountItemState.Mounted;
				follow.InitFollowTargetObject(playerEntity, "", useDoTweenFloat: true, info.mountOffset, Vector3.zero, 0f, usingMainControlEntity: true);
				info.onMounted?.Invoke();
			}
		}, 0f, usingMainControlEntity: true);
	}

	private Vector3 GetOffsetByIndex(int index)
	{
		if (m_MountOffsets != null && index >= 0 && index < m_MountOffsets.Length)
		{
			return m_MountOffsets[index];
		}
		return DefaultMountOffset;
	}

	private void ParseSpawnerParams(int spawnerId)
	{
		if (m_ParsedSpawnerId == spawnerId && m_MountOffsets != null)
		{
			return;
		}
		m_ParsedSpawnerId = spawnerId;
		m_FlyDuration = 0.5f;
		m_scale = 0.5f;
		m_MountOffsets = null;
		m_MountedTimeline = "[Playable4]";
		m_SubmitArrivedTimeline = "[Playable0]";
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			return;
		}
		List<List<string>> ineractParams = data.GetIneractParams();
		if (ineractParams == null || ineractParams.Count == 0)
		{
			return;
		}
		List<Vector3> list = new List<Vector3>();
		bool flag = false;
		foreach (List<string> item in ineractParams)
		{
			if (item == null || item.Count == 0)
			{
				continue;
			}
			foreach (string item2 in item)
			{
				if (string.IsNullOrEmpty(item2))
				{
					continue;
				}
				string[] array = item2.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Trim().Split(',');
					float result4;
					float result5;
					if (array2.Length == 3 && float.TryParse(array2[0], out var result) && float.TryParse(array2[1], out var result2) && float.TryParse(array2[2], out var result3))
					{
						list.Add(new Vector3(result, result2, result3));
					}
					else if (array2.Length == 1 && !flag && float.TryParse(array2[0], out result4))
					{
						m_FlyDuration = result4;
						flag = true;
					}
					else if (((array2.Length == 1) & flag) && float.TryParse(array2[0], out result5))
					{
						m_scale = result5;
					}
				}
			}
		}
		if (list.Count > 0)
		{
			m_MountOffsets = list.ToArray();
		}
		Dictionary<string, string> expandParams = data.expandParams;
		if (expandParams != null)
		{
			if (expandParams.TryGetValue("one", out var value) && !string.IsNullOrEmpty(value))
			{
				m_MountedTimeline = value;
			}
			if (expandParams.TryGetValue("two", out var value2) && !string.IsNullOrEmpty(value2))
			{
				m_SubmitArrivedTimeline = value2;
			}
		}
	}

	public void Unmount(int mountId, Vector3 targetWorldPos, float flyDuration = 0.8f, float scale = 1f, Action onComplete = null, float fadeDuration = 0f, float? targetYaw = null)
	{
		if (!m_MountItems.TryGetValue(mountId, out var info))
		{
			onComplete?.Invoke();
			return;
		}
		if (info.state == EMountItemState.Creating || info.cloneGo == null)
		{
			CleanupItem(info);
			onComplete?.Invoke();
			return;
		}
		info.state = EMountItemState.Unmounting;
		MountItemVisibilityFader visibilityFader = info.cloneGo.GetComponent<MountItemVisibilityFader>();
		if (visibilityFader != null)
		{
			visibilityFader.ResetToVisible();
		}
		if (fadeDuration > 0f)
		{
			if ((object)visibilityFader == null)
			{
				visibilityFader = info.cloneGo.GetOrAddComponent<MountItemVisibilityFader>();
			}
			if (!visibilityFader.TryPrepareFade(fadeDuration))
			{
				fadeDuration = 0f;
			}
		}
		FollowTargetObject orAddComponent = info.cloneGo.GetOrAddComponent<FollowTargetObject>();
		orAddComponent.Reset();
		orAddComponent.StartFly(targetWorldPos, flyDuration, scale, () =>
		{
			CleanupItem(info);
			onComplete?.Invoke();
		}, fadeDuration, () =>
		{
			PlayTimeline(info.cloneGo, info.submitArrivedTimeline);
			if (fadeDuration > 0f)
			{
				visibilityFader?.StartEffectFadeOut(fadeDuration);
			}
		}, targetYaw);
	}

	public int GetMountedCountBySpawner(int spawnerId)
	{
		int num = 0;
		foreach (KeyValuePair<int, MountItemInfo> mountItem in m_MountItems)
		{
			if (mountItem.Value.spawnerId == spawnerId)
			{
				num++;
			}
		}
		return num;
	}

	public void UnmountAll(int spawnerId, Vector3 targetWorldPos, float flyDuration = 0.8f, float scale = 1f, Action<bool, int> onAllComplete = null, float fadeDuration = 0f, float? targetYaw = null)
	{
		if (m_MountItems.Count == 0)
		{
			onAllComplete?.Invoke(arg1: false, GetMountedCountBySpawner(spawnerId));
			return;
		}
		int totalCount = m_MountItems.Count;
		int completeCount = 0;
		List<int> list = new List<int>(m_MountItems.Keys);
		int allCount = GetMountedCountBySpawner(spawnerId);
		foreach (int item in list)
		{
			Unmount(item, targetWorldPos, flyDuration, scale, () =>
			{
				completeCount++;
				if (completeCount >= totalCount)
				{
					onAllComplete?.Invoke(arg1: true, allCount);
				}
			}, fadeDuration, targetYaw);
		}
	}

	public void SetAllMountedVisible(bool visible)
	{
		foreach (KeyValuePair<int, MountItemInfo> mountItem in m_MountItems)
		{
			if (mountItem.Value.state == EMountItemState.Mounted && mountItem.Value.cloneGo != null)
			{
				bool flag = mountItem.Value.cloneGo.GetOrAddComponent<MountItemVisibilityFader>().SetVisible(visible, 1f);
				if (visible & flag)
				{
					PlayTimeline(mountItem.Value.cloneGo, mountItem.Value.mountedTimeline);
				}
			}
		}
	}

	private void CleanupItem(MountItemInfo info)
	{
		DestroyInstance(info);
		m_MountItems.Remove(info.mountId);
		m_MountOrder.Remove(info.mountId);
		info.owner = null;
		if (m_MountItems.Count == 0)
		{
			RemoveBattleListener();
		}
	}

	private static void ApplySourceMountedVirtualState(MountItemInfo info)
	{
		if (info.sourceWorldGuid > 0)
		{
			WorldUnitVirtualStateComponent worldUnitVirtualStateComponent = AzurWorld.WorldMapMgr.GetWorldMapUnit(info.sourceWorldGuid)?.GetComponent<WorldUnitVirtualStateComponent>();
			if (worldUnitVirtualStateComponent != null && worldUnitVirtualStateComponent.HasVirtualState("交互完成"))
			{
				worldUnitVirtualStateComponent.SetVirtualState("交互完成");
			}
		}
	}

	private static void RetireSource(MountItemInfo info)
	{
		if (info.sourceGo != null)
		{
			info.sourceGo.SetActive(value: false);
		}
		if (info.sourceWorldGuid > 0)
		{
			AzurWorld.service.map.MarkObjectActiveState(info.sourceWorldGuid, isActive: false);
			AzurWorld.WorldMapMgr.DestroyWorldMap(AzurWorld.Instance.CurWorldId, info.sourceWorldGuid);
			info.sourceWorldGuid = 0;
		}
	}

	private static void PlayTimeline(GameObject go, string timelineNodeName)
	{
		if (go == null || string.IsNullOrEmpty(timelineNodeName))
		{
			return;
		}
		Transform transform = go.transform.Find(timelineNodeName);
		if (!(transform == null))
		{
			PlayableDirector component = transform.GetComponent<PlayableDirector>();
			if (!(component == null) && component.isActiveAndEnabled && !(component.playableAsset == null))
			{
				component.Play();
			}
		}
	}

	private void DestroyInstance(MountItemInfo info)
	{
		if (info.instanceId <= 0)
		{
			return;
		}
		FollowTargetObject followTargetObject = ((info.cloneGo != null) ? info.cloneGo.GetComponent<FollowTargetObject>() : null);
		if (followTargetObject != null)
		{
			followTargetObject.Reset();
		}
		if (info.cloneGo != null)
		{
			ItemModelControl component = info.cloneGo.GetComponent<ItemModelControl>();
			if (component != null)
			{
				List<ItemEffectControl> itemEffectControls = component.itemEffectControls;
				if (itemEffectControls != null)
				{
					for (int i = 0; i < itemEffectControls.Count; i++)
					{
						ItemEffectControl itemEffectControl = itemEffectControls.get_Item(i);
						if (itemEffectControl != null)
						{
							itemEffectControl.ReleaseEffectImmediately();
						}
					}
				}
			}
		}
		AzurWorld.WorldInstanceMgr.DestroyInstance(info.instanceId);
		info.instanceId = 0;
		info.cloneGo = null;
	}

	private void EnsureEventListener()
	{
		if (!m_EventListening)
		{
			m_EventListening = true;
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnMountItemRequest, OnMountItemRequest);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnUnmountAllRequest, OnUnmountAllRequest);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnMountItemClear, OnClearRequest);
		}
	}

	private void DisableEventListener()
	{
		if (m_EventListening)
		{
			m_EventListening = false;
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnMountItemRequest, OnMountItemRequest);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnUnmountAllRequest, OnUnmountAllRequest);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnMountItemClear, OnClearRequest);
		}
	}

	private void OnMountItemRequest(EWorldEvent id, VarList args)
	{
		if (args == null || args.count < 2)
		{
			MJLog.LogError("CommonMountItemManager.OnMountItemRequest: invalid args", ELogModule.Playable);
			return;
		}
		GameObject sourceGo = args.GetObject(0) as GameObject;
		int spawnerId = args.GetInt(1);
		int sourceWorldGuid = ((args.count > 2) ? args.GetInt(2) : 0);
		Mount(sourceGo, spawnerId, null, sourceWorldGuid);
	}

	private void OnUnmountAllRequest(EWorldEvent id, VarList args)
	{
		if (args == null || args.count < 2)
		{
			MJLog.LogError("CommonMountItemManager.OnUnmountAllRequest: invalid args", ELogModule.Playable);
			return;
		}
		Vector3 v = args.GetV3(0);
		int spawnerId = args.GetInt(1);
		float flyDuration = ((args.count > 2) ? args.GetFloat(2) : 0.8f);
		float scale = ((args.count > 3) ? args.GetFloat(3) : 1f);
		UnmountAll(spawnerId, v, flyDuration, scale);
	}

	private void OnClearRequest(EWorldEvent id, VarList args)
	{
		Clear();
	}

	private void EnsureBattleListener()
	{
		if (!m_BattleListening)
		{
			m_BattleListening = true;
			EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChanged);
			EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleStateChanged);
		}
	}

	private void RemoveBattleListener()
	{
		if (m_BattleListening)
		{
			m_BattleListening = false;
			EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChanged);
		}
	}

	private void OnBattleStateChanged(EBattleEvents id, VarList args)
	{
		if (id == EBattleEvents.BattleStateChange && args != null && args.GetInt(3) == 0)
		{
			switch ((EBattleFieldState)args.GetInt(1))
			{
			case EBattleFieldState.EnterState:
			case EBattleFieldState.StartState:
				SetAllMountedVisible(visible: false);
				break;
			case EBattleFieldState.ForceOutState:
			case EBattleFieldState.FinishState:
				SetAllMountedVisible(visible: true);
				break;
			}
		}
	}
}
