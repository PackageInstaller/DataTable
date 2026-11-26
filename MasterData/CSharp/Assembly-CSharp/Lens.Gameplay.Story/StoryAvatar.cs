using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.MagicaCloth;
using MagicaCloth2;
using RootMotion.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class StoryAvatar
{
	private EStoryAvatarLoadStatus m_LoadStatus;

	private bool m_IsDestroy;

	public BiologyAvatar biologyAvatar { get; private set; }

	public CharacterActor characterActor { get; private set; }

	public bool isLoaded
	{
		get
		{
			if (m_LoadStatus != EStoryAvatarLoadStatus.LoadIgnore)
			{
				return m_LoadStatus == EStoryAvatarLoadStatus.BiologyAvatarReady;
			}
			return true;
		}
	}

	public bool isError
	{
		get
		{
			if (m_LoadStatus != EStoryAvatarLoadStatus.GameObjectError)
			{
				return m_LoadStatus == EStoryAvatarLoadStatus.BiologyAvatarError;
			}
			return true;
		}
	}

	public bool isLoading
	{
		get
		{
			if (m_LoadStatus != EStoryAvatarLoadStatus.Loading)
			{
				return m_LoadStatus == EStoryAvatarLoadStatus.GameObjectReady;
			}
			return true;
		}
	}

	private event Action m_OnLoaded;

	public void Init(BiologyAvatar biology, CharacterActor character)
	{
		biologyAvatar = biology;
		characterActor = character;
		m_LoadStatus = EStoryAvatarLoadStatus.None;
		m_OnLoaded = null;
	}

	public void SetCharacterActor(CharacterActor character)
	{
		characterActor = character;
	}

	public void Destroy()
	{
		if (!m_IsDestroy)
		{
			m_IsDestroy = true;
			if ((bool)biologyAvatar)
			{
				biologyAvatar.RemoveAllPartUpdateListener(OnAllPartUpdateListener);
				biologyAvatar = null;
			}
			characterActor = null;
			m_LoadStatus = EStoryAvatarLoadStatus.None;
			m_OnLoaded = null;
		}
	}

	public void CheckLoaded(Action onLoaded)
	{
		if (isLoaded)
		{
			onLoaded?.Invoke();
			return;
		}
		m_OnLoaded += onLoaded;
		if (m_LoadStatus != EStoryAvatarLoadStatus.None)
		{
			return;
		}
		m_LoadStatus = EStoryAvatarLoadStatus.Loading;
		if (biologyAvatar != null)
		{
			m_LoadStatus = EStoryAvatarLoadStatus.GameObjectReady;
			InitBiologyData();
		}
		else if (characterActor != null)
		{
			GetCharacterActorBiologyAvatar((BiologyAvatar biology) =>
			{
				biologyAvatar = biology;
				if (biologyAvatar != null)
				{
					m_LoadStatus = EStoryAvatarLoadStatus.GameObjectReady;
					InitBiologyData();
				}
				else
				{
					InvokeLoadCallback(m_LoadStatus);
				}
			});
		}
		else
		{
			MJLog.LogError("biologyAvatar 和 characterActor 都是 null", ELogModule.Story);
			InvokeLoadCallback(EStoryAvatarLoadStatus.GameObjectError);
		}
	}

	private void GetCharacterActorBiologyAvatar(Action<BiologyAvatar> onLoaded)
	{
		if (characterActor == null)
		{
			onLoaded?.Invoke(null);
			return;
		}
		if (characterActor.assetReference == null)
		{
			MJLog.LogError("prefab 未找到, assetPreference is null", ELogModule.Story);
			m_LoadStatus = EStoryAvatarLoadStatus.GameObjectError;
			onLoaded?.Invoke(null);
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(characterActor.assetReference);
		gameObject.name = characterActor.assetReference.name;
		MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = LayerMask.NameToLayer("Character");
		}
		EffectControl[] componentsInChildren2 = gameObject.GetComponentsInChildren<EffectControl>();
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			componentsInChildren2[j].playOnAwake = true;
		}
		BiologyAvatar componentInChildren = gameObject.GetComponentInChildren<BiologyAvatar>(includeInactive: true);
		if (componentInChildren == null)
		{
			MJLog.LogError("prefab 里未找到 BiologyAvatar 组件", ELogModule.Story);
			m_LoadStatus = EStoryAvatarLoadStatus.GameObjectError;
		}
		onLoaded?.Invoke(componentInChildren);
	}

	private void InvokeLoadCallback(EStoryAvatarLoadStatus status)
	{
		m_LoadStatus = status;
		m_OnLoaded?.Invoke();
		m_OnLoaded = null;
	}

	private void InitBiologyData()
	{
		if (biologyAvatar == null)
		{
			InvokeLoadCallback(EStoryAvatarLoadStatus.BiologyAvatarError);
			return;
		}
		CharacterActor.MagicaClothData magicaClothData = characterActor?.magicaClothData;
		if (magicaClothData != null && magicaClothData.enabled)
		{
			CharacterActor.EMagicaClothItem[] items = magicaClothData.items;
			if (items != null && items.Length != 0)
			{
				goto IL_0056;
			}
		}
		biologyAvatar.magicaClothActive = false;
		goto IL_0056;
		IL_0056:
		IMagicaCloth[] componentsInChildren = biologyAvatar.GetComponentsInChildren<IMagicaCloth>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			StoryRuntimeHelper.TryUpdateMagicaCloth(componentsInChildren[i], magicaClothData);
		}
		MagicaBoneSpring[] componentsInChildren2 = biologyAvatar.GetComponentsInChildren<MagicaBoneSpring>(includeInactive: true);
		foreach (MagicaBoneSpring obj in componentsInChildren2)
		{
			obj.gameObject.SetActive(value: false);
			obj.enabled = false;
		}
		GrounderIK component = biologyAvatar.GetComponent<GrounderIK>();
		if ((bool)component)
		{
			component.enabled = false;
		}
		PartAsset.LodLv lodLv = PartAsset.LodLv.extra;
		if (characterActor != null && characterActor.avatarData.lodLevel != PartAsset.LodLv.None)
		{
			lodLv = characterActor.avatarData.lodLevel;
		}
		biologyAvatar.AddAllPartUpdateListener(OnAllPartUpdateListener);
		ExecuteLodChange(biologyAvatar, lodLv, lockLod: true);
		OnBiologyAvatarLodLoaded();
		StoryLodChangeQueue.RecordApplied(characterActor, lodLv, lockLod: true);
		void OnBiologyAvatarLodLoaded()
		{
			InvokeLoadCallback(EStoryAvatarLoadStatus.BiologyAvatarReady);
		}
	}

	public void ExecuteLodChange(BiologyAvatar biology, PartAsset.LodLv lodLv, bool lockLod)
	{
		if (biology == null)
		{
			return;
		}
		biology.isSync = true;
		if (AppConfigManager.IsEditor)
		{
			if (lockLod)
			{
				biology.UsePreviewLevel(lodLv);
			}
			else
			{
				biology.CancelPreviewLevel();
				biology.lod.lockLod = false;
				biology.SetLodAfterOffset(-1);
			}
		}
		else if (AppConfigManager.IsPcPlatform)
		{
			biology.UsePreviewLevel(lodLv);
		}
		else if (lockLod)
		{
			if (lodLv == PartAsset.LodLv.lod0 || lodLv == PartAsset.LodLv.lod1)
			{
				lodLv = PartAsset.LodLv.lod3;
			}
			biology.UsePreviewLevel(lodLv);
		}
		else
		{
			biology.CancelPreviewLevel();
			biology.lod.lockLod = false;
			biology.SetLodAfterOffset(-1);
		}
		biology.SetUpdateWhenOffscreen(val: true, EUpdateWhenOffscreenLayer.Timeline);
		biology.Init();
	}

	private void OnAllPartUpdateListener()
	{
		if (!m_IsDestroy && CheckAllPartLoaded(biologyAvatar) && characterActor?.m_entityGo != null)
		{
			characterActor?.control?.RebindAfterLodChange();
		}
	}

	private bool CheckAllPartLoaded(BiologyAvatar biology)
	{
		if (biology == null)
		{
			return false;
		}
		foreach (KeyValuePair<string, AvatarPart> item in biology.part.avatarPartMap)
		{
			if (!item.Value.isLoaded)
			{
				return false;
			}
		}
		return true;
	}
}
