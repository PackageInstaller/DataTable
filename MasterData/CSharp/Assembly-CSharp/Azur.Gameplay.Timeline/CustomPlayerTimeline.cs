using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using DG.Tweening;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Azur.Gameplay.Timeline;

public sealed class CustomPlayerTimeline : TimelineModule
{
	private const string k_StateConfigPath = "UI/Avatar/timeline_avatar_stateMachine.asset";

	private AvatarController m_avatarCtrl;

	private BiologyAvatar m_biologyAvatar;

	private int m_curSex;

	private Tweener m_fadeTweener;

	public BiologyAvatar BiologyAvatar => m_biologyAvatar;

	public AvatarController AvatarCtrl => m_avatarCtrl;

	public void Init(Action onLoaded, AvatarData customAvatarData)
	{
		m_curSex = customAvatarData.Sex;
		int playerDefaultId = MyPlayerHelper.GetPlayerDefaultId();
		int playerDefaultId2 = MyPlayerHelper.GetPlayerDefaultId(EPlayerSexType.Male);
		ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
		string initState = ((m_curSex == 1) ? "MalePray" : "FemalePray");
		InitTimeline(new InitLoadParams
		{
			StateConfigPath = "UI/Avatar/timeline_avatar_stateMachine.asset",
			TimelinePath = "Assets/ResourcesAssets/Timeline/UI/Avatar/Avatar",
			InitState = initState,
			ScenePath = GetDefaultScenePath(),
			MainActor = new ActorLoadSpec
			{
				AssetType = EAssetType.Actor,
				HeroConfigId = playerDefaultId2,
				HeroGuid = defaultHeroGuid,
				Sex = 1,
				DefaultCostume = true,
				CustomAvatarData = ((customAvatarData != null && customAvatarData.Sex == 1) ? customAvatarData : null),
				BindName = "[assets]/Actor/199002/pre_1_15_199002",
				ActorSlot = 0
			},
			OtherActors = new List<ActorLoadSpec>
			{
				new ActorLoadSpec
				{
					AssetType = EAssetType.Actor,
					HeroConfigId = playerDefaultId,
					HeroGuid = defaultHeroGuid,
					Sex = 2,
					DefaultCostume = true,
					CustomAvatarData = ((customAvatarData != null && customAvatarData.Sex == 2) ? customAvatarData : null),
					BindName = "[assets]/Actor/199001/pre_1_06_199001",
					ActorSlot = 1
				}
			}
		}, onLoaded);
	}

	public bool Switch2TargetState(ECustomPlayerAction actionType, int sex, bool beHardSwitch = false)
	{
		if (IsTransition() && !beHardSwitch)
		{
			return false;
		}
		if (actionType == ECustomPlayerAction.Pray2Half || actionType == ECustomPlayerAction.Pray2Whole)
		{
			AudioManager.Play("Play_SFX_System_UI_Dressing_Zoom_In_L2");
		}
		string text = "";
		switch (actionType)
		{
		case ECustomPlayerAction.Whole2Half:
			text = ((sex == 1) ? "MaleHalfBody" : "FemaleHalfBody");
			break;
		case ECustomPlayerAction.Half2Whole:
			text = ((sex == 1) ? "MaleWholeBody" : "FemaleWholeBody");
			break;
		case ECustomPlayerAction.Pray2Half:
			text = ((sex == 1) ? "MaleHalfBody" : "FemaleHalfBody");
			DoFadeBySex((sex != 1) ? 1 : 2, 0f);
			break;
		case ECustomPlayerAction.Pray2Whole:
			text = ((sex == 1) ? "MaleWholeBody" : "FemaleWholeBody");
			DoFadeBySex((sex != 1) ? 1 : 2, 0f);
			break;
		case ECustomPlayerAction.Male2Female:
			text = "FemalePray";
			break;
		case ECustomPlayerAction.Female2Male:
			text = "MalePray";
			break;
		default:
			text = "None";
			CancelFade();
			break;
		}
		Play(text);
		return true;
	}

	protected override void OnActorReady()
	{
		UpdateAvatarBySex(m_curSex);
	}

	public void UpdateActorVisibility(bool isVisible)
	{
		SetAssetActive(EAssetType.Actor, isVisible, 0);
		SetAssetActive(EAssetType.Actor, isVisible, 1);
	}

	public void SetAssetActive(EAssetType assetType, bool active)
	{
		SetAssetActive(assetType, active, 0);
	}

	public void UpdateAvatarBySex(int sex)
	{
		m_curSex = sex;
		GameObject gameObject = ((sex == 1) ? GetHandle(EAssetType.Actor) : GetHandle(EAssetType.Actor, 1))?.Asset as GameObject;
		if (gameObject != null)
		{
			m_biologyAvatar = GameUtil.GetModComponent(typeof(BiologyAvatar), gameObject.transform.GetChild(0).gameObject) as BiologyAvatar;
			if (m_biologyAvatar == null)
			{
				m_biologyAvatar = gameObject.GetComponentInChildren<BiologyAvatar>();
			}
		}
		if (m_avatarCtrl != null && m_avatarCtrl.AvatarData != null)
		{
			m_avatarCtrl.AvatarData?.ClearClothes();
		}
		if (sex == 1)
		{
			m_avatarCtrl = m_runtime.ActorPipe.GetAvatarCtrl(0);
		}
		else
		{
			m_avatarCtrl = m_runtime.ActorPipe.GetAvatarCtrl(1);
		}
		m_avatarCtrl.SetDontRecreateAnimator(dontRecreateAnimator: true);
	}

	private string GetDefaultScenePath()
	{
		List<int> list = new List<int>();
		foreach (TDClothingWardrobeScene item in TDClothingWardrobeSceneTable.GetFilteredListByOnShelveKey(2))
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

	public void ReloadActorAndRebind(AvatarData avatarData, bool isOutfit = false, Action callback = null)
	{
		int playerDefaultId = MyPlayerHelper.GetPlayerDefaultId();
		int playerDefaultId2 = MyPlayerHelper.GetPlayerDefaultId(EPlayerSexType.Male);
		ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
		ReloadAllActors(new ActorLoadSpec
		{
			AssetType = EAssetType.Actor,
			HeroConfigId = playerDefaultId2,
			HeroGuid = defaultHeroGuid,
			Sex = 1,
			BindName = "[assets]/Actor/199002/pre_1_15_199002",
			DefaultCostume = (m_curSex != 1 || !isOutfit),
			CustomAvatarData = ((avatarData.Sex == 1) ? avatarData : null),
			ActorSlot = 0
		}, new List<ActorLoadSpec>
		{
			new ActorLoadSpec
			{
				AssetType = EAssetType.Actor,
				HeroConfigId = playerDefaultId,
				HeroGuid = defaultHeroGuid,
				Sex = 2,
				BindName = "[assets]/Actor/199001/pre_1_06_199001",
				DefaultCostume = (m_curSex != 2 || !isOutfit),
				CustomAvatarData = ((avatarData.Sex == 2) ? avatarData : null),
				ActorSlot = 1
			}
		}, () =>
		{
			CancelFade();
			callback?.Invoke();
		});
	}

	public void DoFadeBySex(int sex = 1, float val = 1f, float duration = 1f)
	{
		ModelControl modelCtrl = (((sex == 1) ? GetHandle(EAssetType.Actor) : GetHandle(EAssetType.Actor, 1))?.Asset as GameObject)?.GetComponentInChildren<ModelControl>();
		if (!(modelCtrl == null) && modelCtrl.renderBev != null)
		{
			m_fadeTweener?.Kill();
			float fadeVal = modelCtrl.renderBev.GetFadeVal();
			m_fadeTweener = DOVirtual.Float(fadeVal, val, duration, (float v) =>
			{
				modelCtrl.renderBev.ApplyFade(v, ERenderLayer.BiologyAvatar);
			}).SetEase(Ease.Linear);
		}
	}

	public void CancelFade()
	{
		m_fadeTweener?.Kill();
		GameObject gameObject = GetHandle(EAssetType.Actor)?.Asset as GameObject;
		GameObject obj = GetHandle(EAssetType.Actor, 1)?.Asset as GameObject;
		ModelControl modelControl = gameObject?.GetComponentInChildren<ModelControl>();
		ModelControl modelControl2 = obj?.GetComponentInChildren<ModelControl>();
		if (modelControl != null && modelControl.renderBev != null)
		{
			modelControl.renderBev.CancelFade(ERenderLayer.BiologyAvatar);
		}
		if (modelControl2 != null && modelControl2.renderBev != null)
		{
			modelControl2.renderBev.CancelFade(ERenderLayer.BiologyAvatar);
		}
	}
}
