using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Azur.Gameplay.Timeline;

public sealed class CustomClothesTimeline : TimelineModule
{
	private class CustomClothesTimelineState
	{
		public const string Clothing = "Clothing";

		public const string Headdress = "Headdress";

		public const string Plastron = "Plastron";

		public const string Rear = "Rear";

		public const string Weapon = "Weapon";
	}

	private const string k_StateConfigPath = "UI/Avatar/timeline_clothing_stateMachine.asset";

	private AvatarController m_avatarCtrl;

	private AvatarData m_pendingReloadAvatarData;

	private AvatarData m_loadedWardrobeData;

	private int m_curSex;

	private TimelineAsset m_cameraTransitionTimeline;

	private TimelineClip m_cameraTransitionTargetClip;

	public AvatarController AvatarCtrl => m_avatarCtrl;

	protected override void OnActorReady()
	{
		AvatarController avatarCtrl = m_runtime.ActorPipe.GetAvatarCtrl(0);
		if (avatarCtrl != null && m_pendingReloadAvatarData != null)
		{
			avatarCtrl.SetAvatarData(m_pendingReloadAvatarData, AnimatorControllerType.UIPreview, Array.Empty<string>());
		}
		m_avatarCtrl = avatarCtrl;
		m_loadedWardrobeData = avatarCtrl?.AvatarData?.Clone().Freeze();
		m_pendingReloadAvatarData = null;
	}

	public bool HasWardrobeChanged(AvatarData data)
	{
		if (data == null || m_loadedWardrobeData == null)
		{
			return false;
		}
		if (data.Sex != m_loadedWardrobeData.Sex || data.Complexion != m_loadedWardrobeData.Complexion || data.PartInfoDict.Count != m_loadedWardrobeData.PartInfoDict.Count)
		{
			return true;
		}
		foreach (KeyValuePair<int, PlayerModPartData> item in data.PartInfoDict)
		{
			if (!m_loadedWardrobeData.PartInfoDict.TryGetValue(item.Key, out var value) || item.Value.id != value.id || item.Value.typeValue != value.typeValue || !item.Value.GetColorFormulaIds().SequenceEqual(value.GetColorFormulaIds()) || !item.Value.GetColorIds().SequenceEqual(value.GetColorIds()))
			{
				return true;
			}
		}
		return false;
	}

	public void Init(Action onLoaded, string scenePath = null, int initTabIdx = -1)
	{
		UISceneManager.SetSceneVisible();
		m_curSex = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
		int playerDefaultId = MyPlayerHelper.GetPlayerDefaultId((EPlayerSexType)m_curSex);
		string initState = GetTimelineStateFromTab(initTabIdx) ?? "Clothing";
		InitTimeline(new InitLoadParams
		{
			StateConfigPath = "UI/Avatar/timeline_clothing_stateMachine.asset",
			TimelinePath = $"Assets/ResourcesAssets/Timeline/UI/Avatar/{playerDefaultId}",
			InitState = initState,
			ScenePath = (scenePath ?? GetDefaultScenePath()),
			MainActor = new ActorLoadSpec
			{
				AssetType = EAssetType.Actor,
				HeroConfigId = playerDefaultId,
				HeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid(),
				Sex = m_curSex,
				OpenMagicaCloth = true
			}
		}, onLoaded);
	}

	public void SwitchTab(int tabIdx)
	{
		string timelineStateFromTab = GetTimelineStateFromTab(tabIdx);
		if (!string.Equals(CurState, timelineStateFromTab, StringComparison.Ordinal))
		{
			Play(timelineStateFromTab);
		}
	}

	public float GetCameraTransitionProgress(PlayableDirector director)
	{
		TimelineAsset timelineAsset = director.playableAsset as TimelineAsset;
		if (m_cameraTransitionTimeline != timelineAsset)
		{
			m_cameraTransitionTimeline = timelineAsset;
			m_cameraTransitionTargetClip = FindTargetCameraClip(timelineAsset);
		}
		if (m_cameraTransitionTargetClip == null)
		{
			return 1f;
		}
		if (director.time < m_cameraTransitionTargetClip.start)
		{
			return 0f;
		}
		return m_cameraTransitionTargetClip.EvaluateMixIn(director.time);
	}

	private TimelineClip FindTargetCameraClip(TimelineAsset timeline)
	{
		if (timeline == null)
		{
			return null;
		}
		TimelineClip timelineClip = null;
		foreach (TrackAsset outputTrack in timeline.GetOutputTracks())
		{
			if (!(outputTrack is CinemachineTrack) || outputTrack.mutedInHierarchy)
			{
				continue;
			}
			foreach (TimelineClip clip in outputTrack.GetClips())
			{
				if (timelineClip == null || clip.start > timelineClip.start)
				{
					timelineClip = clip;
				}
			}
		}
		return timelineClip;
	}

	public GameObject GetTimelineRoot()
	{
		return TimelineHandle.Asset as GameObject;
	}

	public void AddOnWeaponLoaded(Action<Transform> handler)
	{
		TimelineRootFactory rootFactory = m_runtime.TimelinePrefabPipe.RootFactory;
		rootFactory.WeaponLoadedEvent = (Action<Transform>)Delegate.Combine(rootFactory.WeaponLoadedEvent, handler);
	}

	public void RemoveOnWeaponLoaded(Action<Transform> handler)
	{
		TimelineRootFactory rootFactory = m_runtime.TimelinePrefabPipe.RootFactory;
		rootFactory.WeaponLoadedEvent = (Action<Transform>)Delegate.Remove(rootFactory.WeaponLoadedEvent, handler);
	}

	public void ReloadActor(Action onCompleted = null)
	{
		m_pendingReloadAvatarData = m_avatarCtrl?.AvatarData?.Clone();
		int playerDefaultId = MyPlayerHelper.GetPlayerDefaultId((EPlayerSexType)m_curSex);
		SetAssetActive(EAssetType.Actor, active: false);
		ReloadActor(new ActorLoadSpec
		{
			AssetType = EAssetType.Actor,
			HeroConfigId = playerDefaultId,
			HeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid(),
			Sex = m_curSex,
			CustomAvatarData = m_pendingReloadAvatarData,
			OpenMagicaCloth = true
		}, () =>
		{
			ForcePlay(CurState);
			onCompleted?.Invoke();
		});
	}

	private static string GetTimelineStateFromTab(int tabIdx)
	{
		return ((ClothesControl.EClothesRegion)tabIdx) switch
		{
			ClothesControl.EClothesRegion.Cloth => "Clothing", 
			ClothesControl.EClothesRegion.Head => "Headdress", 
			ClothesControl.EClothesRegion.Breast => "Plastron", 
			ClothesControl.EClothesRegion.Back => "Rear", 
			ClothesControl.EClothesRegion.Weapon => "Weapon", 
			_ => null, 
		};
	}

	public string GetDefaultScenePath()
	{
		List<int> list = new List<int>();
		foreach (TDClothingWardrobeScene item in TDClothingWardrobeSceneTable.GetFilteredListByOnShelveKey(1))
		{
			list.Add(item.id);
		}
		list.Sort((int a, int b) => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(a).clothingOrder - TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(b).clothingOrder);
		return TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(list.get_Item(0)).sceneResource;
	}

	public string GetDefaultCaptureScenePath()
	{
		return TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(1).sceneResource;
	}

	public void SetAssetActive(EAssetType assetType, bool active)
	{
		SetAssetActive(assetType, active, 0);
	}

	public void ShutDownVolume()
	{
		Transform transform = FindVolumeTransform();
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
		}
	}

	public void RevertVolume()
	{
		Transform transform = FindVolumeTransform();
		if (transform != null)
		{
			transform.gameObject.SetActive(value: true);
		}
	}

	private Transform FindVolumeTransform()
	{
		GameObject gameObject = SceneHandle?.Asset as GameObject;
		if (gameObject == null)
		{
			return null;
		}
		return FindChildByName(gameObject.transform, "volume");
	}

	private Transform FindChildByName(Transform parent, string targetName)
	{
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (child.name == targetName)
			{
				return child;
			}
			Transform transform = FindChildByName(child, targetName);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}
}
