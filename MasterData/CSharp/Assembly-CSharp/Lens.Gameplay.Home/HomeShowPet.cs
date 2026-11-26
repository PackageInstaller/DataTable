using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeShowPet : IClass
{
	private int entityId;

	private const float FADE_CLIP_VALUE = 0.65f;

	private Renderer[] m_fadeRenderers;

	private bool m_fadeState;

	private int _petConfigId;

	private int _specialParam;

	private int _skinId;

	private int _starColorId;

	private bool _flashParam;

	private bool _playAppearSoundOnCreate;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EntityHandle Handle { get; private set; }

	public int EntityId => entityId;

	public uint BuildGuid { get; private set; }

	public Lens.Gameplay.UI.PetData PetData { get; private set; }

	public void OnReset()
	{
		UnregisterEvents();
		OnClearPet();
		m_fadeRenderers = null;
		m_fadeState = false;
		_playAppearSoundOnCreate = false;
	}

	public void OnInit(uint buildGuid, Lens.Gameplay.UI.PetData petData, bool playAppearSound = false)
	{
		BuildGuid = buildGuid;
		PetData = petData;
		_playAppearSoundOnCreate = playAppearSound;
		RegisterEvents();
		OnCreatePet();
	}

	private void RegisterEvents()
	{
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.EditBuildChange, _OnEditBuildChange);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.BuildPosChange, _OnBuildPosChange);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshWearPetSkin, OnEventMessageWearPetSkin);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshStarColor, OnEventMessageStarColor);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshPet, OnEventMessageRefreshPet);
	}

	private void UnregisterEvents()
	{
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.EditBuildChange, _OnEditBuildChange);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.BuildPosChange, _OnBuildPosChange);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshWearPetSkin, OnEventMessageWearPetSkin);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshStarColor, OnEventMessageStarColor);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshPet, OnEventMessageRefreshPet);
	}

	private void OnEventMessageWearPetSkin(EPetStoreEvent id, VarList args)
	{
		if (!(args.GetObject(0) is List<ulong> list))
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) == PetData.guid)
			{
				RefreshPet();
				break;
			}
		}
	}

	private void OnEventMessageStarColor(EPetStoreEvent id, VarList args)
	{
		if (!(args.GetObject(0) is List<ulong> list))
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) == PetData.guid)
			{
				RefreshPet();
				break;
			}
		}
	}

	private void OnEventMessageRefreshPet(EPetStoreEvent id, VarList args)
	{
		if (PetData != null)
		{
			RefreshPet();
		}
	}

	private void _OnEditBuildChange(EHomeEvents id, VarList args)
	{
		RefreshFade();
	}

	private void _OnBuildPosChange(EHomeStoreEvent id, VarList args)
	{
		if (args != null && args.GetUint(0) == BuildGuid)
		{
			RefreshPosition();
			RefreshFade();
		}
	}

	private void OnClearPet()
	{
		if (EntityId <= 0)
		{
			MJLog.LogError("HomeShowPet createPet break down, PetConfId: {0}, EntityId: {1}", PetData, EntityId);
			return;
		}
		EntityManager.RemoveEntityWithEntityId(entityId);
		entityId = 0;
		Handle = null;
	}

	private void OnCreatePet()
	{
		if (PetData == null || EntityId > 0)
		{
			MJLog.LogError("HomeShowPet createPet break down, PetConfId: {0}, EntityId: {1}", PetData, EntityId);
			return;
		}
		EntityManager.CreateHomePetData createData = new EntityManager.CreateHomePetData
		{
			petGuid = 0uL,
			configID = PetData.configId,
			specialParam = PetData.GetSpecialParam(),
			flashParam = PetData.HasFlashGene(),
			wearPetSkinId = (int)PetData.wearSkinId,
			starColorId = (int)PetData.colorMatId
		};
		_petConfigId = createData.configID;
		_specialParam = createData.specialParam;
		_skinId = createData.wearPetSkinId;
		_starColorId = createData.starColorId;
		_flashParam = createData.flashParam;
		EntityManager.CreateHomeShowPetEntity(out entityId, createData, OnEntityCreate);
	}

	private bool IsPetConfigChanged()
	{
		if (PetData == null)
		{
			return false;
		}
		if (_petConfigId == PetData.configId && _specialParam == PetData.GetSpecialParam() && _skinId == (int)PetData.wearSkinId && _starColorId == (int)PetData.colorMatId)
		{
			return _flashParam != PetData.HasFlashGene();
		}
		return true;
	}

	private void RefreshPet()
	{
		if (IsPetConfigChanged())
		{
			OnClearPet();
			OnCreatePet();
		}
	}

	private void OnEntityCreate(EntityHandle handle)
	{
		if (EntityId <= 0)
		{
			return;
		}
		Handle = handle;
		HomeShowPetEntity entity = handle.GetEntity<HomeShowPetEntity>();
		if (entity != null)
		{
			entity.transform.SetParent(AzurWorld.HomeMgr.root);
			m_fadeRenderers = null;
			m_fadeState = false;
			RefreshPosition();
			RefreshFade();
			RefreshVisibility();
			PlayEnterEffect();
			if (_playAppearSoundOnCreate)
			{
				_playAppearSoundOnCreate = false;
				AudioManager.Play("Play_SFX_System_UI_QiboHouse_Qibo_Appear");
			}
		}
	}

	public void RefreshVisibility()
	{
		if (Handle?.entity == null || !(AzurWorld.HomeMgr.BuildModule.GetHomeBuild(BuildGuid) is HomeShowPetBuild homeShowPetBuild))
		{
			return;
		}
		foreach (EEntityHideSource visibleEntity in homeShowPetBuild.VisibleEntities)
		{
			OnSetHomeEntityVisible(visible: false, visibleEntity);
		}
	}

	private void PlayEnterEffect()
	{
		if (Handle?.entity == null)
		{
			return;
		}
		AliveEntity e = Handle?.GetEntity<AliveEntity>();
		if (e != null)
		{
			float solveTime = 0.5f;
			e.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.PetEntitySolveEffectEx);
			e.PlaySolveEffect(solveTime, 0.1f, show: true, () =>
			{
				e.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.PetEntitySolveEffectEx);
			});
		}
	}

	public void RefreshPosition()
	{
		if (Handle?.entity == null)
		{
			return;
		}
		HomeShowPetEntity entity = Handle.GetEntity<HomeShowPetEntity>();
		if (entity != null)
		{
			BaseHomeBuild homeBuild = AzurWorld.HomeMgr.BuildModule.GetHomeBuild(BuildGuid);
			if (homeBuild != null)
			{
				Quaternion quaternion = ((homeBuild.buildNode != null) ? homeBuild.buildNode.rotation : Quaternion.identity);
				Vector3 pos = homeBuild.OnGetBuildPos() + quaternion * CalcLocalPos();
				entity.SetPosition(pos);
				entity.SetRotation(quaternion);
			}
		}
	}

	private Vector3 CalcLocalPos()
	{
		List<float> showPetSceneOffset = TDBaseTable<TDPetTable, TDPet, int>.GetData(PetData.configId).showPetSceneOffset;
		if (showPetSceneOffset == null || showPetSceneOffset.Count < 3)
		{
			return Vector3.zero;
		}
		return new Vector3(showPetSceneOffset.get_Item(0), showPetSceneOffset.get_Item(1), showPetSceneOffset.get_Item(2));
	}

	private void RefreshFade()
	{
		bool fade = AzurWorld.HomeMgr.BuildModule.GetHomeBuild(BuildGuid)?.isEditing ?? false;
		SetFade(fade);
	}

	private void SetFade(bool state)
	{
		if (Handle?.entity == null || m_fadeState == state)
		{
			return;
		}
		m_fadeState = state;
		if (m_fadeRenderers == null)
		{
			m_fadeRenderers = Handle.entity.data.transform.gameObject?.GetComponentsInChildren<Renderer>(includeInactive: true);
		}
		if (m_fadeRenderers == null)
		{
			return;
		}
		float value = (state ? 0.65f : 1f);
		for (int i = 0; i < m_fadeRenderers.Length; i++)
		{
			Renderer renderer = m_fadeRenderers[i];
			if (renderer != null)
			{
				EffectUtility.SetFadeClip(renderer, value);
			}
		}
	}

	public virtual void OnSetHomeEntityVisible(bool visible, EEntityHideSource hideSource)
	{
		AzurWorld.visbleMgr.SetHomeEntityVisible(visible, entityId, hideSource);
	}
}
