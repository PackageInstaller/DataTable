using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.PriorityQueue;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Home;

public class HomeModule_Caress : BaseHomeModule
{
	public const int KIBO_CARESS_FAVOR_UP_SOURCE_TYPE = 164;

	private const int KIBO_CARESS_INTERACT_CONFIG_ID = 114;

	private List<EmoteIndexType> m_emoteIndexTypeList = new List<EmoteIndexType>
	{
		EmoteIndexType.Happy,
		EmoteIndexType.Joy,
		EmoteIndexType.LovelyWink
	};

	private System.Random m_random = new System.Random();

	private int PET_FAVOR_UP_DAILY_MAX = TDGameTable.QueryInt(ConstType.PET_FAVORABILITY_MAX);

	private int PET_FAVOR_UP_FONDLE_DAILY_MAX = TDGameTable.QueryInt(ConstType.PET_FAVORABILITY_FONDLE_MAX);

	private EntityHandle m_heroEntity;

	private ulong m_petGuid;

	private EntityHandle m_kiboAliveEntityHandle;

	private int m_enterLoopCount;

	private KiboExpression m_kiboExpression;

	private EmoteIndexType m_preEyeEmoteIndexType;

	private EmoteIndexType m_preMouthEmoteIndexType;

	private Transform m_flyMsgRoot;

	private PetFavorUpUI m_petFavorUpUI;

	private bool m_isHasShowHud;

	private bool m_isRefreshHudKiboCaressFavorUpComponentPosition;

	private bool m_isFavorUp;

	private ulong m_favorUpPetGuid;

	private uint m_favorExpAdd;

	private int m_TimerId;

	private Dictionary<ulong, WorldInteractObject> m_petGuid2WorldInteractDic = new Dictionary<ulong, WorldInteractObject>();

	protected override string MODULE_NAME => "Caress";

	protected override void OnEnterHomeScene()
	{
		base.OnEnterHomeScene();
		InitializeCaressData();
		RefreshFormationPetCaressInteractionOnEnterHome();
		RefreshHomePetCaressInteractionOnEnterHome();
	}

	protected override void OnExitHomeScene()
	{
		ClearCaressState();
		if (m_petFavorUpUI != null)
		{
			m_petFavorUpUI.Dispose();
		}
		m_petFavorUpUI = null;
		m_flyMsgRoot = null;
		m_preMouthEmoteIndexType = EmoteIndexType.Normal;
		m_preEyeEmoteIndexType = EmoteIndexType.Normal;
		m_kiboExpression = null;
		m_kiboAliveEntityHandle = null;
		m_petGuid = 0uL;
		m_heroEntity = null;
		m_random = null;
		m_emoteIndexTypeList?.Clear();
		m_emoteIndexTypeList = null;
		m_petGuid2WorldInteractDic.Clear();
		base.OnExitHomeScene();
	}

	protected override void OnRegisterEvents()
	{
		LuaShitManager.PhotoManager.DoMgrAddListenerFunc<LuaTable>("addPhotoPetEntity", OnAddPhotoPetEntity);
		LuaShitManager.PhotoManager.DoMgrAddListenerFunc<LuaTable>("beforeRemovePhotoPetEntity", OnBeforeRemovePhotoPetEntity);
		EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.refreshSinglePet, OnRefreshSinglePet);
	}

	protected override void OnUnregisterEvents()
	{
		LuaShitManager.PhotoManager.DoMgrRemoveListenerFunc<LuaTable>("addPhotoPetEntity", OnAddPhotoPetEntity);
		LuaShitManager.PhotoManager.DoMgrRemoveListenerFunc<LuaTable>("beforeRemovePhotoPetEntity", OnBeforeRemovePhotoPetEntity);
		EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.refreshSinglePet, OnRefreshSinglePet);
	}

	protected override void OnRegisterSceneEvents()
	{
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPetCreateEvent, OnRefreshPetCreateEvent);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerOwnedEntityToClear, OnPlayerOwnedEntityToClear);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.HomePetEntityCreatedEvent, OnHomePetEntityCreate);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.BeforeHomePetEntityRemovedEvent, OnBeforeHomePetEntityRemoved);
	}

	protected override void OnUnregisterSceneEvents()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPetCreateEvent, OnRefreshPetCreateEvent);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerOwnedEntityToClear, OnPlayerOwnedEntityToClear);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomePetEntityCreatedEvent, OnHomePetEntityCreate);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.BeforeHomePetEntityRemovedEvent, OnBeforeHomePetEntityRemoved);
	}

	private void InitializeCaressData()
	{
		m_heroEntity = null;
		m_petGuid = 0uL;
		m_kiboAliveEntityHandle = null;
		m_kiboExpression = null;
		m_preEyeEmoteIndexType = EmoteIndexType.Normal;
		m_preMouthEmoteIndexType = EmoteIndexType.Normal;
		m_flyMsgRoot = null;
		m_petFavorUpUI = null;
	}

	private void ClearCaressState()
	{
		if (IsInCaressing())
		{
			EndCaress();
		}
	}

	public bool IsInCaressing()
	{
		return m_kiboAliveEntityHandle != null;
	}

	public void StartCaress(EntityHandle heroEntity, EntityHandle kiboAliveEntity)
	{
		m_heroEntity = heroEntity;
		m_kiboAliveEntityHandle = kiboAliveEntity;
		if (InHomeScene)
		{
			FlymsgManager flymsgManager = AzurWorld.FlymsgManager;
			IReadOnlyList<PriorityItem> flymsgPlaying = flymsgManager.FlymsgPlaying;
			for (int num = flymsgPlaying.Count - 1; num >= 0; num--)
			{
				if (flymsgPlaying.get_Item(num).name == "kiboDuelInvite_flyMsg")
				{
					flymsgManager.CancelFlymsg(flymsgPlaying.get_Item(num).UUID, "HomePetCaress");
				}
			}
		}
		m_kiboExpression = m_kiboAliveEntityHandle.GetEntity<AliveEntity>().model.Get<KiboExpression>();
		if (m_kiboExpression != null)
		{
			m_preEyeEmoteIndexType = (EmoteIndexType)m_kiboExpression.GetEyeIndex();
			m_preMouthEmoteIndexType = (EmoteIndexType)m_kiboExpression.GetMouthIndex();
		}
		EntityManager.ControllingEntity.entity.data.animator.stateNotify.Add(OnKiboAnimatorStateNotify);
		InitHudKiboCaressFavorUpComponentRelatedData();
		TryToImprovePetFavor();
		AzurWorld.InteractMgr.SetAllWorldInteractUIVisible(visible: false, "kiboCaress");
	}

	public void EndCaress()
	{
		AzurWorld.InteractMgr.SetAllWorldInteractUIVisible(visible: true, "kiboCaress");
		if (!m_isHasShowHud && m_isFavorUp)
		{
			SetCaressFavorUpHudAttachGoPos();
			m_isRefreshHudKiboCaressFavorUpComponentPosition = true;
			TryShowHudKiboCaressFavorUpComponent();
		}
		if (m_kiboAliveEntityHandle != null && m_kiboAliveEntityHandle.entity != null)
		{
			EntityManager.ControllingEntity.entity.data.animator.stateNotify.Remove(OnKiboAnimatorStateNotify);
		}
		m_kiboAliveEntityHandle = null;
		m_heroEntity = null;
	}

	private void SetCaressFavorUpHudAttachGoPos()
	{
		AliveEntity aliveEntity = m_kiboAliveEntityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		Transform transform = null;
		foreach (ModelControl.DefaultBoneData defaultTran in aliveEntity.transform.GetRawTransform().GetComponentInChildren<ModelControl>().defaultTrans)
		{
			if (defaultTran.key == "Head")
			{
				transform = defaultTran.defaultBone;
				break;
			}
		}
		Transform transform2 = aliveEntity.transform.GetRawTransform().FindInChildren("Global", includeHidden: false);
		if (transform == null)
		{
			MJLog.LogError("{0} modelCtrl找不到Head节点 用Global节点代替", aliveEntity.transform.GetRawTransform().gameObject.name, ELogModule.Home);
			transform = transform2;
		}
		int num = -1;
		if (aliveEntity is HomePetEntity homePetEntity)
		{
			num = homePetEntity.homePetData.petConfig.unitId;
		}
		else if (aliveEntity is PetEntity petEntity)
		{
			num = petEntity.data.unitConfig.id;
		}
		if (num == -1)
		{
			MJLog.LogError("[奇波抚摸] 宠物unitId获取不到", ELogModule.Home);
			return;
		}
		Transform transform3 = transform2.Find("kiboCaressAttachGo");
		if ((object)transform3 == null)
		{
			transform3 = new GameObject("kiboCaressAttachGo").transform;
			transform3.SetParent(transform2);
			transform3.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		}
		List<float> bloodBarPos = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(num).bloodBarPos;
		Vector3 vector = new Vector3(bloodBarPos.get_Item(0), bloodBarPos.get_Item(1), bloodBarPos.get_Item(2));
		transform3.position = transform.position + vector;
	}

	public void ForceEndCaress()
	{
		if (IsInCaressing())
		{
			EndCaress();
		}
	}

	private void OnKiboAnimatorStateNotify(int layer, StateNotifyType stateNotifyType, string stateName)
	{
		if (stateNotifyType != StateNotifyType.Exit)
		{
			return;
		}
		switch (stateName)
		{
		case "Fondle_High_Start":
		case "Fondle_Low_Start":
		case "Fondle_Start":
		{
			AliveEntity aliveEntity = m_kiboAliveEntityHandle?.GetEntity<AliveEntity>();
			if (aliveEntity == null)
			{
				break;
			}
			Transform transform = null;
			foreach (ModelControl.DefaultBoneData defaultTran in aliveEntity.transform.GetRawTransform().GetComponentInChildren<ModelControl>().defaultTrans)
			{
				if (defaultTran.key == "Head")
				{
					transform = defaultTran.defaultBone;
					break;
				}
			}
			if (transform == null)
			{
				MJLog.LogError("{0} modelCtrl找不到Head节点", aliveEntity.transform.GetRawTransform().gameObject.name, ELogModule.Home);
				break;
			}
			int num = -1;
			if (aliveEntity is HomePetEntity homePetEntity)
			{
				num = homePetEntity.homePetData.petConfig.unitId;
			}
			else if (aliveEntity is PetEntity petEntity)
			{
				num = petEntity.data.unitConfig.id;
			}
			if (num != -1)
			{
				List<float> bloodBarPos = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(num).bloodBarPos;
				Vector3 vector = new Vector3(bloodBarPos.get_Item(0), bloodBarPos.get_Item(1), bloodBarPos.get_Item(2));
				Transform transform2 = aliveEntity.transform.GetRawTransform().FindInChildren("Global", includeHidden: false);
				Transform transform3 = transform2.Find("kiboCaressAttachGo");
				if ((object)transform3 == null)
				{
					transform3 = new GameObject("kiboCaressAttachGo").transform;
					transform3.SetParent(transform2);
					transform3.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
				}
				transform3.position = transform.position + vector;
				m_isRefreshHudKiboCaressFavorUpComponentPosition = true;
				TryShowHudKiboCaressFavorUpComponent();
			}
			break;
		}
		}
	}

	private void TryToImprovePetFavor()
	{
		if (AzurWorld.photoMgr.IsTakingPhoto())
		{
			return;
		}
		m_petGuid = 0uL;
		if (m_kiboAliveEntityHandle.entity is PetEntity petEntity)
		{
			m_petGuid = petEntity.data.UUID;
		}
		else if (m_kiboAliveEntityHandle.entity is HomePetEntity homePetEntity)
		{
			m_petGuid = homePetEntity.homePetData.createHomePetData.petGuid;
		}
		if (m_petGuid == 0L)
		{
			return;
		}
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(m_petGuid);
		ReqRecordCaressCount();
		bool flag = IsDailyFavorCountValid(pet);
		if ((pet.dailyFavorCount >= PET_FAVOR_UP_DAILY_MAX) & flag)
		{
			WorldAdapter.ShowFlyMsg("notice_pet_favorability_daily_max", isWordsKey: true);
			return;
		}
		DailyFavorInfo dailyFavorInfo = pet.GetDailyFavorInfo(164);
		if ((dailyFavorInfo != null && dailyFavorInfo.favorVal >= PET_FAVOR_UP_FONDLE_DAILY_MAX) & flag)
		{
			WorldAdapter.ShowFlyMsg("notice_pet_fondle_favorability_daily_max", isWordsKey: true);
		}
		else if (pet.favorLv >= TDPetFavorabilityTable.PetFavorLevelMax)
		{
			WorldAdapter.ShowFlyMsg("notice_pet_favorability_level_max", isWordsKey: true);
		}
		else
		{
			ReqImprovePetFavorByCaress();
		}
	}

	private bool IsDailyFavorCountValid(Lens.Gameplay.UI.PetData petData)
	{
		DateTime dateTime = TimeUtility.TimestampToDateTime(petData.dailyFavorCountSyncTime);
		DateTime dateTime2 = TimeUtility.TimestampToDateTime(TimeUtility.NowServer);
		if (dateTime2.Day * 24 + dateTime2.Hour - dateTime.Day * 24 - dateTime.Hour >= 24)
		{
			return false;
		}
		if (dateTime2.Day > dateTime.Day)
		{
			if (dateTime2.Hour >= 4)
			{
				return false;
			}
			return true;
		}
		if (dateTime.Hour < 4 && 4 <= dateTime2.Hour)
		{
			return false;
		}
		return true;
	}

	private void ReqImprovePetFavorByCaress()
	{
		if (m_petGuid != 0L)
		{
			CSUint64 cSUint = ProtoFactory.Get<CSUint64>();
			cSUint.u64 = m_petGuid;
			NetManager.SendMessage(CSProtoIDType.CSProtoPetCaress, cSUint, OnImprovePetFavorByCaress);
		}
	}

	private void ReqRecordCaressCount()
	{
		if (m_petGuid != 0L)
		{
			CSUint64 cSUint = ProtoFactory.Get<CSUint64>();
			cSUint.u64 = m_petGuid;
			NetManager.SendMessage(CSProtoIDType.CSProtoPetCaressCount, cSUint, null, isMask: false);
		}
	}

	private void OnImprovePetFavorByCaress(int errorCode, object rspObject)
	{
		if (errorCode == 0 && rspObject is SCPetFavorAddInfo { favorExpAdd: >0u } sCPetFavorAddInfo)
		{
			m_favorUpPetGuid = sCPetFavorAddInfo.petGuid;
			m_favorExpAdd = sCPetFavorAddInfo.favorExpAdd;
			m_isFavorUp = true;
			TryShowHudKiboCaressFavorUpComponent();
			if (sCPetFavorAddInfo.favorLvAdd != 0)
			{
				DelayShowPetFavorLevelUpMsg(sCPetFavorAddInfo.petGuid);
			}
		}
	}

	private void TryShowHudKiboCaressFavorUpComponent()
	{
		if (m_isFavorUp && m_isRefreshHudKiboCaressFavorUpComponentPosition)
		{
			AzurWorld.HomeMgr.Dispatch(EHomeEvents.KiboCaressFavorUp, VarList.Get() < m_favorUpPetGuid < m_favorExpAdd);
			if (m_kiboAliveEntityHandle.entity is HomePetEntity)
			{
				AzurWorld.HomeMgr.HudModule.OnRegisterPetCaressFavorUpHud(m_favorUpPetGuid, m_favorExpAdd);
			}
			ResetHudKiboCaressFavorUpComponentRelatedData();
		}
	}

	private void InitHudKiboCaressFavorUpComponentRelatedData()
	{
		m_isHasShowHud = false;
		m_isRefreshHudKiboCaressFavorUpComponentPosition = false;
		m_isFavorUp = false;
		m_favorUpPetGuid = 0uL;
		m_favorExpAdd = 0u;
	}

	private void ResetHudKiboCaressFavorUpComponentRelatedData()
	{
		m_isHasShowHud = true;
		m_isRefreshHudKiboCaressFavorUpComponentPosition = false;
		m_isFavorUp = false;
		m_favorUpPetGuid = 0uL;
		m_favorExpAdd = 0u;
	}

	private void DelayShowPetFavorLevelUpMsg(ulong petGuid)
	{
		m_TimerId = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			WorldAdapter.ShowPetFavorLevelUpMsg(petGuid);
			AzurWorld.Instance.worldTimer.Stop(m_TimerId);
			m_TimerId = 0;
		}, 2f);
	}

	private void RefreshFormationPetCaressInteractionOnEnterHome()
	{
		EntityHandle petEntity = AzurWorld.playerMgr.myPlayerData.GetPetEntity();
		if (petEntity?.GetEntity<PetEntity>() != null)
		{
			int entityId = petEntity.GetEntity<PetEntity>().data.entityId;
			WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddMonoInteractByConfigId(petEntity.GetEntity<PetEntity>().transform.gameObject, 114, petEntity, entityId.ToString(), checkConflict: false);
			ulong uid = petEntity.GetEntity<PetEntity>().data.createPetData.uid;
			string petName = StoreManager.GetStore<PetStore>().GetPet(uid).petName;
			worldInteractObject.GetData().SetLangString(TDWordsTable.GetData("ui_fondle_kibo_interact").words, petName);
			worldInteractObject.UpdateTargetAngle(0f, TDGameTable.GetDataByDefaultInt("PET_FONDLE_FOLLOWING_INTERACT_ANGLE", 60));
			m_petGuid2WorldInteractDic.Add(uid, worldInteractObject);
		}
	}

	private void OnRefreshPetCreateEvent(EPlayerEvent ePlayerEvent, VarList varList)
	{
		if (AzurWorld.HomeMgr.isInHome || AzurWorld.photoMgr.IsTakingPhoto())
		{
			ulong num = varList.GetUlong(2);
			EntityHandle petByUUID = EntityManager.GetPetByUUID(num);
			if (petByUUID?.GetEntity<PetEntity>() != null)
			{
				int entityId = petByUUID.GetEntity<PetEntity>().data.entityId;
				WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddMonoInteractByConfigId(petByUUID.GetEntity<PetEntity>().transform.gameObject, 114, petByUUID, entityId.ToString(), checkConflict: false);
				string petName = StoreManager.GetStore<PetStore>().GetPet(num).petName;
				worldInteractObject.GetData().SetLangString(TDWordsTable.GetData("ui_fondle_kibo_interact").words, petName);
				worldInteractObject.UpdateTargetAngle(0f, TDGameTable.GetDataByDefaultInt("PET_FONDLE_FOLLOWING_INTERACT_ANGLE", 60));
				m_petGuid2WorldInteractDic.Add(num, worldInteractObject);
			}
		}
	}

	private void RefreshHomePetCaressInteractionOnEnterHome()
	{
		foreach (KeyValuePair<ulong, HomePet> homePet in AzurWorld.HomeMgr.PetModule.homePets)
		{
			ulong key = homePet.Key;
			HomePet value = homePet.Value;
			if (!m_petGuid2WorldInteractDic.ContainsKey(key))
			{
				EntityHandle handle = value.handle;
				if (handle?.GetEntity<HomePetEntity>() != null)
				{
					int entityId = value.EntityId;
					WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(handle, 114, entityId.ToString(), checkConflict: false);
					string petName = StoreManager.GetStore<PetStore>().GetPet(key).petName;
					worldInteractObject.GetData().SetLangString(TDWordsTable.GetData("ui_fondle_kibo_interact").words, petName);
					m_petGuid2WorldInteractDic.Add(key, worldInteractObject);
				}
			}
		}
	}

	private void OnHomePetEntityCreate(EHomeEvents eHomeEvents, VarList varList)
	{
		EntityHandle entityHandle = varList.GetObject(0) as EntityHandle;
		if (entityHandle?.GetEntity<HomePetEntity>() != null)
		{
			int entityId = entityHandle.GetEntity<HomePetEntity>().data.entityId;
			WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(entityHandle, 114, entityId.ToString(), checkConflict: false);
			ulong petGuid = entityHandle.GetEntity<HomePetEntity>().homePetData.createHomePetData.petGuid;
			string petName = StoreManager.GetStore<PetStore>().GetPet(petGuid).petName;
			worldInteractObject.GetData().SetLangString(TDWordsTable.GetData("ui_fondle_kibo_interact").words, petName);
			m_petGuid2WorldInteractDic.Add(petGuid, worldInteractObject);
		}
	}

	private void OnPlayerOwnedEntityToClear(EPlayerEvent ePlayerEvent, VarList varList)
	{
		EntityHandle petEntity = EntityManager.GetPetEntity(varList.GetInt(0));
		if (!(petEntity?.GetEntity<PetEntity>()?.transform?.gameObject == null))
		{
			ulong uid = petEntity.GetEntity<PetEntity>().data.createPetData.uid;
			m_petGuid2WorldInteractDic.Remove(uid);
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(petEntity.GetEntity<PetEntity>().transform.gameObject, 114);
		}
	}

	private void OnBeforeHomePetEntityRemoved(EHomeEvents eHomeEvents, VarList varList)
	{
		EntityHandle entityHandle = varList.GetObject(0) as EntityHandle;
		if (entityHandle?.GetEntity<HomePetEntity>() != null)
		{
			ulong petGuid = entityHandle.GetEntity<HomePetEntity>().homePetData.createHomePetData.petGuid;
			m_petGuid2WorldInteractDic.Remove(petGuid);
			AzurWorld.InteractMgr.RemoveInteractByConfigId(entityHandle, 114);
		}
	}

	private void OnAddPhotoPetEntity(LuaTable info)
	{
		EntityHandle entityHandle = info.Get<LuaTable>("entity").Get<object>("csEntity") as EntityHandle;
		if (entityHandle?.GetEntity<PhotoEntity>()?.photoEntityData != null && !entityHandle.GetEntity<PhotoEntity>().photoEntityData.isSituation)
		{
			WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(entityHandle, 114, null, checkConflict: false);
			string value = entityHandle.GetEntity<PhotoEntity>().photoEntityData.petConfig.name.value;
			worldInteractObject.GetData().SetLangString(TDWordsTable.GetData("ui_fondle_kibo_interact").words, value);
		}
	}

	private void OnBeforeRemovePhotoPetEntity(LuaTable info)
	{
		EntityHandle entityHandle = info.Get<LuaTable>("entity").Get<object>("csEntity") as EntityHandle;
		if (entityHandle?.GetEntity<PhotoEntity>()?.photoEntityData != null && !entityHandle.GetEntity<PhotoEntity>().photoEntityData.isSituation)
		{
			AzurWorld.InteractMgr.RemoveInteractByConfigId(entityHandle, 114);
		}
	}

	private void OnRefreshSinglePet(EPetStoreEvent ePetStoreEvent, VarList varList)
	{
		ulong num = varList.GetUlong(0);
		if (m_petGuid2WorldInteractDic.TryGetValue(num, out var value))
		{
			string petName = StoreManager.GetStore<PetStore>().GetPet(num).petName;
			value.GetData().SetLangString(TDWordsTable.GetData("ui_fondle_kibo_interact").words, petName);
		}
	}

	public ulong GetCurrentCaressPetGuid()
	{
		return m_petGuid;
	}

	public EntityHandle GetCurrentKiboEntity()
	{
		return m_kiboAliveEntityHandle;
	}
}
