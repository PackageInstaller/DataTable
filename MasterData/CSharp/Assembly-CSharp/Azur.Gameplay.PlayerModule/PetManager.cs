using System;
using System.Collections.Generic;
using System.Text;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;
using YooAsset;

namespace Azur.Gameplay.PlayerModule;

public class PetManager : BasePlay<EPetEvent>
{
	public class KiboLoadOptions
	{
		public int special;

		public bool isFlash;

		public int starColorId;

		public int petSkinId;

		public Transform parent;

		public bool isHighPriority;
	}

	private class PetSkillFailInfo
	{
		public bool alwaysSuccess;

		public readonly Queue<bool> failQueue = new Queue<bool>();

		public float lastRequestTime;
	}

	private const string PET_VOICE_FORMAT = "Play_QVO_System_{0}_{1}";

	private static readonly string[] k_PetQSkillFailWordsKeys = new string[3] { "notice_pet_skill_fail_reason_01", "notice_pet_skill_fail_reason_02", "notice_pet_skill_fail_reason_03" };

	private const float k_PetSkillFailVecReqTimeout = 5f;

	private const int CatchCurrencyId = 22;

	private readonly Dictionary<ulong, PetSkillFailInfo> m_petSkillFailDic = new Dictionary<ulong, PetSkillFailInfo>();

	private PetStore m_PetStore => StoreManager.GetStore<PetStore>();

	private MountManager m_MountMgr => AzurWorld.mountMgr;

	protected override void OnCreate()
	{
		base.OnCreate();
		RegisterNetListener();
		RegisterPetSkillFailVecEvents();
	}

	protected override void OnDispose()
	{
		UnregisterPetSkillFailVecEvents();
		ClearPetSkillFailData();
		base.OnDispose();
	}

	public int CreatePetEntity(EntityManager.CreatePetData data, Action<EntityHandle> callback)
	{
		if (data.uid == 0L || data.configID == 0)
		{
			callback?.Invoke(null);
			return 0;
		}
		return EntityManager.CreatePetEntity(data, callback);
	}

	public Lens.Gameplay.UI.PetData GetPetItemByConfigId(int configId)
	{
		foreach (KeyValuePair<ulong, Lens.Gameplay.UI.PetData> item in m_PetStore.GetOwnPetDic())
		{
			Lens.Gameplay.UI.PetData value = item.Value;
			if (value.configId == configId)
			{
				return value;
			}
		}
		return null;
	}

	public void GetTmpPetDataList(PetbaseInfo baseInfo, out Lens.Gameplay.UI.PetData petDataList)
	{
		petDataList = null;
		ulong guid = baseInfo.guid;
		petDataList = new Lens.Gameplay.UI.PetData(guid);
		petDataList.Populate(baseInfo);
	}

	public uint LoadPetObj(int configId, Action<uint, GameObject> callback, int special = 0, int starColorId = 0, bool isFlash = false, Transform parent = null, bool isHighPriority = false)
	{
		string modelPath = TDUnitTable.GetModelPath(configId, special);
		return PrefabManager.Instance.InstantiateAsync(modelPath, EAssetOperationModule.UI, (uint id, GameObject obj) =>
		{
			(obj?.GetComponentInChildren<BiologyAvatar>(includeInactive: true))?.SetStarColor(starColorId);
			callback?.Invoke(id, obj);
			if (isFlash)
			{
				InitFlashEffect(id, obj);
			}
		}, parent, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
	}

	public uint LoadPetSkinObj(int petSkinId, Action<uint, GameObject> callback, int special = 0, bool isFlash = false, Transform parent = null, bool isHighPriority = false)
	{
		string modelPath = TDUnitTable.GetModelPath(TDBaseTable<TDPetTable, TDPet, int>.GetData(TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(petSkinId).kiboId).unitId, special, petSkinId);
		return PrefabManager.Instance.InstantiateAsync(modelPath, EAssetOperationModule.UI, (uint id, GameObject obj) =>
		{
			callback?.Invoke(id, obj);
			if (isFlash)
			{
				InitFlashEffect(id, obj);
			}
		}, parent, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
	}

	public void PlayPetVoiceSound(int petId, string voidType)
	{
		int petAudio = TDPetTable.GetPetAudio(petId);
		AudioManager.Play(StringTool.Format("Play_QVO_System_{0}_{1}", petAudio, voidType));
	}

	public bool CheckCanCatchPet()
	{
		if (Macro.IsBattleSimulator)
		{
			return true;
		}
		int num = 1006;
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(num))
		{
			return false;
		}
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.Home)
		{
			return false;
		}
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId);
		bool flag = false;
		for (int i = 0; i < data.featureBlockList.Count; i++)
		{
			if (data.featureBlockList.get_Item(i) == num)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return false;
		}
		List<BagManager.CapturePetBallInfo> allCapturePetBall = AzurWorld.BagMgr.GetAllCapturePetBall();
		bool flag2 = false;
		for (int j = 0; j < allCapturePetBall.Count; j++)
		{
			if (allCapturePetBall.get_Item(j).num > 0)
			{
				flag2 = true;
				break;
			}
		}
		if (!flag2)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_noPetcatchitem"));
			return false;
		}
		if (AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl() == null)
		{
			return false;
		}
		if (EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.catchCoolDown > 0f)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_pet_catchcd"));
			return false;
		}
		return true;
	}

	public bool CheckCanScanPet()
	{
		int num = 1006;
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(num))
		{
			return false;
		}
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.Home)
		{
			return false;
		}
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId);
		for (int i = 0; i < data.featureBlockList.Count; i++)
		{
			if (data.featureBlockList.get_Item(i) == num)
			{
				return false;
			}
		}
		return true;
	}

	public int GetScanLevel()
	{
		int scanUsingItemId = AzurWorld.BagMgr.getScanUsingItemId();
		if (scanUsingItemId == 0)
		{
			return 1;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> petCatchLensItemId in PetConst.PetCatchLensItemIds)
		{
			if (petCatchLensItemId.Value == scanUsingItemId)
			{
				num = petCatchLensItemId.Key;
				break;
			}
		}
		if (!PetConst.PetCatchLensItemIds.TryGetValue(num, out var value) || AzurWorld.BagMgr.getItemNumByItemId(value) <= 0)
		{
			return 1;
		}
		return num;
	}

	private void InitFlashEffect(uint InstanceId, GameObject go)
	{
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(TDGameTable.GetData("PET_FLASH_EFFECT_PATH_PAGE").value);
		if (!(mediaPack != null))
		{
			return;
		}
		string vfxPrefab = mediaPack.GetVfxPrefab(0);
		PrefabManager.Instance.InstantiateAsync(vfxPrefab, EAssetOperationModule.UI, (uint id, GameObject obj) =>
		{
			EffectMaterialHelper componentInChildren = obj.transform.GetComponentInChildren<EffectMaterialHelper>();
			if (componentInChildren != null)
			{
				componentInChildren.characterRoot = go;
			}
			ImmuneBuffHelper componentInChildren2 = obj.transform.GetComponentInChildren<ImmuneBuffHelper>();
			if (componentInChildren2 != null)
			{
				componentInChildren2.characterRoot = go;
			}
			BindMeshEffect componentInChildren3 = obj.transform.GetComponentInChildren<BindMeshEffect>();
			if (componentInChildren3 != null)
			{
				componentInChildren3.BindMeshBody(go);
			}
			obj.transform.localPosition = Vector3.zero;
			obj.transform.localRotation = Quaternion.identity;
			obj.transform.localScale = Vector3.one;
			TimerMgr.instance.Once((float _) =>
			{
				obj.gameObject.SetActive(value: false);
				obj.gameObject.SetActive(value: true);
			}, 0.02f);
		}, go.transform);
	}

	public GameObject InitFlashEffectSync(GameObject go)
	{
		if (go == null)
		{
			return null;
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(TDGameTable.GetData("PET_FLASH_EFFECT_PATH_PAGE").value);
		if (mediaPack != null)
		{
			string vfxPrefab = mediaPack.GetVfxPrefab(0);
			GameObject gameObject = PrefabManager.Instance.Instantiate(vfxPrefab, EAssetOperationModule.UI);
			if (gameObject == null)
			{
				return null;
			}
			EffectMaterialHelper componentInChildren = gameObject.transform.GetComponentInChildren<EffectMaterialHelper>();
			if (componentInChildren != null)
			{
				componentInChildren.characterRoot = go;
			}
			ImmuneBuffHelper componentInChildren2 = gameObject.transform.GetComponentInChildren<ImmuneBuffHelper>();
			if (componentInChildren2 != null)
			{
				componentInChildren2.characterRoot = go;
			}
			BindMeshEffect componentInChildren3 = gameObject.transform.GetComponentInChildren<BindMeshEffect>();
			if (componentInChildren3 != null)
			{
				componentInChildren3.BindMeshBody(go);
			}
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			gameObject.gameObject.SetActive(value: true);
			return gameObject;
		}
		return null;
	}

	public bool CheckPetClothingBlocked(int skinId)
	{
		TDPetSkin data = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(skinId, showErrorTips: false);
		if (data.rowOffset == 0 || data.kiboId <= 0)
		{
			return true;
		}
		ulong petGuidForSkin = GetPetGuidForSkin(data.kiboId);
		return !CheckPetCanChangeSkin(petGuidForSkin);
	}

	public void JumpToWearPetSkin(int skinId, bool autoSelectSkin = true, Action onClose = null)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(505))
		{
			onClose?.Invoke();
			return;
		}
		TDPetSkin data = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(skinId, showErrorTips: false);
		if (data.rowOffset == 0 || data.kiboId <= 0)
		{
			onClose?.Invoke();
			return;
		}
		ulong petGuidForSkin = GetPetGuidForSkin(data.kiboId);
		if (petGuidForSkin == 0L)
		{
			onClose?.Invoke();
			return;
		}
		if (!CheckPetCanChangeSkin(petGuidForSkin))
		{
			onClose?.Invoke();
			return;
		}
		UIManager.Open("pagePetSkin", new PagePetSkinOptions
		{
			petGuid = petGuidForSkin,
			skinId = (autoSelectSkin ? skinId : 0),
			onClose = onClose
		});
	}

	private ulong GetPetGuidForSkin(int petConfigId)
	{
		Lens.Gameplay.UI.PetData petData = null;
		foreach (KeyValuePair<ulong, Lens.Gameplay.UI.PetData> item in m_PetStore.GetOwnPetDic())
		{
			Lens.Gameplay.UI.PetData value = item.Value;
			if (value != null && value.configId == petConfigId && IsBetterPetForSkin(value, petData))
			{
				petData = value;
			}
		}
		return petData?.guid ?? 0;
	}

	private static bool IsBetterPetForSkin(Lens.Gameplay.UI.PetData petData, Lens.Gameplay.UI.PetData currentPetData)
	{
		if (currentPetData == null)
		{
			return true;
		}
		bool flag = IsPetInFormation(petData);
		bool flag2 = IsPetInFormation(currentPetData);
		if (flag != flag2)
		{
			return flag;
		}
		if (petData.lv != currentPetData.lv)
		{
			return petData.lv > currentPetData.lv;
		}
		if (petData.grade != currentPetData.grade)
		{
			return petData.grade > currentPetData.grade;
		}
		return petData.guid < currentPetData.guid;
	}

	private static bool IsPetInFormation(Lens.Gameplay.UI.PetData petData)
	{
		if (petData != null)
		{
			return petData.heroId != 0;
		}
		return false;
	}

	public bool CheckPetCanChangeSkin(ulong petGuid)
	{
		if (CheckPetInBattle(petGuid) || KiboDuelAPI.IsInKiBoDuel())
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_kibo_change_skin_fight_limit"));
			return false;
		}
		if (CheckPetRiding(petGuid))
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_kibo_change_skin_ride_limit"));
			return false;
		}
		return true;
	}

	private static bool CheckPetInBattle(ulong petGuid)
	{
		if (petGuid == 0L || !LuaShitManager.BattleDataManager.DoFunc<bool>("checkPlayerBattle"))
		{
			return false;
		}
		MyPlayerData myPlayerData = AzurWorld.playerMgr.myPlayerData;
		for (int i = 0; i < 4; i++)
		{
			Lens.Gameplay.Modules.BigWorld.PetData petData = myPlayerData.GetPetEntity(i)?.GetEntity<PetEntity>()?.data;
			if (petData != null && petData.UUID == petGuid)
			{
				return true;
			}
		}
		return false;
	}

	private static bool CheckPetRiding(ulong petGuid)
	{
		if (petGuid == 0L)
		{
			return false;
		}
		MyPlayerData myPlayerData = AzurWorld.playerMgr.myPlayerData;
		PlayerUnitMount mountData = myPlayerData.mountData;
		if (myPlayerData.GetPlayerIsInRidingFlow())
		{
			return mountData.mountGuid == petGuid;
		}
		return false;
	}

	public bool GetGainPet(int petConfigId)
	{
		return GetPetItemByConfigId(petConfigId) != null;
	}

	public bool GetGainPetGroup(int petConfigId)
	{
		TDPetRank data = TDBaseTable<TDPetRankTable, TDPetRank, int>.GetData(petConfigId);
		foreach (KeyValuePair<int, TDPetRank> item in TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance())
		{
			if (item.Value.petGroup == data.petGroup && item.Value.petId != petConfigId && GetGainPet(item.Value.petId))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetGainPetByGroupId(int petGroupId)
	{
		if (petGroupId <= 0)
		{
			return false;
		}
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		foreach (KeyValuePair<ulong, Lens.Gameplay.UI.PetData> item in m_PetStore.GetOwnPetDic())
		{
			Lens.Gameplay.UI.PetData value = item.Value;
			if (value != null && EntityManager.GetFightObjType(value.guid) == FightObjType.FOPet && DataUtil.GetUuid2PlayerId(value.guid) == myPlayerId)
			{
				TDPetRank data = TDBaseTable<TDPetRankTable, TDPetRank, int>.GetData(value.configId, showErrorTips: false);
				if (data.rowOffset != 0 && data.petGroup == petGroupId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public uint LoadKiboModelByConfigId(int configId, KiboLoadOptions opts, Action<uint, GameObject> callback)
	{
		if (opts == null)
		{
			opts = new KiboLoadOptions();
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId);
		if (data == null)
		{
			Debug.LogError($"[PetManager] LoadKiboModelByConfigId: 找不到奇波配置 configId={configId}");
			callback?.Invoke(0u, null);
			return 0u;
		}
		string modelPath = TDUnitTable.GetModelPath(data.unitId, opts.special, opts.petSkinId);
		LoadPriority loadPriority = (opts.isHighPriority ? AssetLoadPriority.GetPriority("UI_Page") : AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
		return PrefabManager.Instance.InstantiateAsync(modelPath, EAssetOperationModule.UI, (uint id, GameObject obj) =>
		{
			if (obj == null)
			{
				callback?.Invoke(id, null);
			}
			else
			{
				if (opts.isFlash)
				{
					InitFlashEffect(id, obj);
				}
				if (opts.starColorId > 0)
				{
					BiologyAvatar component = obj.GetComponent<BiologyAvatar>();
					if (component != null)
					{
						component.SetStarColor(opts.starColorId);
					}
				}
				callback?.Invoke(id, obj);
			}
		}, opts.parent, loadPriority);
	}

	public uint LoadKiboModelByPetData(Lens.Gameplay.UI.PetData petData, Transform parent, Action<uint, GameObject> callback, bool isHighPriority = false)
	{
		if (petData == null)
		{
			Debug.LogError("[PetManager] LoadKiboModelByPetData: petData is null");
			callback?.Invoke(0u, null);
			return 0u;
		}
		KiboLoadOptions opts = new KiboLoadOptions
		{
			special = GetSpecialParam(petData.special),
			isFlash = HasFlashGene(petData.special),
			starColorId = (int)petData.colorMatId,
			petSkinId = (int)petData.wearSkinId,
			parent = parent,
			isHighPriority = isHighPriority
		};
		return LoadKiboModelByConfigId(petData.configId, opts, callback);
	}

	private static int GetSpecialParam(PetSpecialType special)
	{
		if (special == PetSpecialType.PstColor || special == PetSpecialType.PstFlashColor)
		{
			return 1;
		}
		return 0;
	}

	private static bool HasFlashGene(PetSpecialType special)
	{
		if (special != PetSpecialType.PstFlash && special != PetSpecialType.PstFlashColor)
		{
			return special == PetSpecialType.PstFlashColorful;
		}
		return true;
	}

	public void ReleaseKiboModel(uint instanceId)
	{
		if (instanceId != 0)
		{
			PrefabManager.Instance.Destroy(instanceId);
		}
	}

	public void TryReqPetSkillFailVec(ulong petGuid)
	{
		if (petGuid == 0L)
		{
			return;
		}
		if (m_petSkillFailDic.TryGetValue(petGuid, out var value))
		{
			if (value.alwaysSuccess || (value.lastRequestTime > 0f && Time.realtimeSinceStartup - value.lastRequestTime < 5f))
			{
				return;
			}
		}
		else
		{
			value = new PetSkillFailInfo();
			m_petSkillFailDic.set_Item(petGuid, value);
		}
		value.lastRequestTime = Time.realtimeSinceStartup;
		ReqPetSkillFailVec(petGuid, (int errorCode, object rspData) =>
		{
			if (errorCode != 0 && m_petSkillFailDic.TryGetValue(petGuid, out var value2))
			{
				value2.lastRequestTime = 0f;
			}
		});
	}

	public bool GetCurPetSkillEnable(ulong petGuid = 0uL, bool isQSkill = false)
	{
		if (petGuid == 0L)
		{
			petGuid = GetCurEquippedPetGuid();
		}
		if (petGuid == 0L)
		{
			return true;
		}
		if (!m_petSkillFailDic.TryGetValue(petGuid, out var value))
		{
			TryReqPetSkillFailVec(petGuid);
			return true;
		}
		if (value.alwaysSuccess)
		{
			return true;
		}
		if (value.failQueue.Count == 0)
		{
			TryReqPetSkillFailVec(petGuid);
			return true;
		}
		bool flag = value.failQueue.Dequeue();
		if (value.failQueue.Count == 0)
		{
			TryReqPetSkillFailVec(petGuid);
		}
		if (flag)
		{
			if (isQSkill)
			{
				ShowPetQSkillFailTip(petGuid);
			}
			return false;
		}
		return true;
	}

	private void RegisterPetSkillFailVecEvents()
	{
		AzurWorld.playerMgr?.RegisterEvent(EPlayerEvent.ESetMainControl, OnEvent_SetMainControl);
		AzurWorld.playerMgr?.RegisterEvent(EPlayerEvent.ERefreshPlayerLevelEvent, OnEvent_PlayerLevelRefresh);
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc<LuaTable>("refreshAttr", OnEvent_CatchCurrencyRefresh);
	}

	private void UnregisterPetSkillFailVecEvents()
	{
		AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.ESetMainControl, OnEvent_SetMainControl);
		AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.ERefreshPlayerLevelEvent, OnEvent_PlayerLevelRefresh);
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc<LuaTable>("refreshAttr", OnEvent_CatchCurrencyRefresh);
	}

	private void ClearPetSkillFailData()
	{
		m_petSkillFailDic.Clear();
	}

	private void OnRecvPetSkillFailVec(SCSkillGetFailVec info)
	{
		if (info == null)
		{
			return;
		}
		ulong unitId = info.unitId;
		if (unitId == 0L)
		{
			return;
		}
		if (!m_petSkillFailDic.TryGetValue(unitId, out var value))
		{
			value = new PetSkillFailInfo();
			m_petSkillFailDic.set_Item(unitId, value);
		}
		value.lastRequestTime = 0f;
		if (info.ShouldSerializeSuccess() && info.success)
		{
			value.alwaysSuccess = true;
			value.failQueue.Clear();
			return;
		}
		value.alwaysSuccess = false;
		value.failQueue.Clear();
		if (info.failVecs != null)
		{
			for (int i = 0; i < info.failVecs.Length; i++)
			{
				value.failQueue.Enqueue(info.failVecs[i]);
			}
		}
	}

	private void ShowPetQSkillFailTip(ulong petGuid)
	{
		if (k_PetQSkillFailWordsKeys != null && k_PetQSkillFailWordsKeys.Length != 0)
		{
			string arg = m_PetStore?.GetPet(petGuid)?.GetPetName() ?? string.Empty;
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get(k_PetQSkillFailWordsKeys[UnityEngine.Random.Range(0, k_PetQSkillFailWordsKeys.Length)], arg));
		}
	}

	private ulong GetCurEquippedPetGuid()
	{
		MyPlayerData myPlayerData = AzurWorld.playerMgr?.myPlayerData;
		if (myPlayerData == null)
		{
			return 0uL;
		}
		return myPlayerData.GetFormationHero()?.createData.petGuid ?? 0;
	}

	private void OnEvent_SetMainControl(EPlayerEvent id, VarList args)
	{
		ulong curEquippedPetGuid = GetCurEquippedPetGuid();
		if (curEquippedPetGuid != 0L)
		{
			TryReqPetSkillFailVec(curEquippedPetGuid);
		}
	}

	private void OnEvent_PlayerLevelRefresh(EPlayerEvent id, VarList args)
	{
		ClearPetSkillFailData();
		ulong curEquippedPetGuid = GetCurEquippedPetGuid();
		if (curEquippedPetGuid != 0L)
		{
			TryReqPetSkillFailVec(curEquippedPetGuid);
		}
	}

	private void OnEvent_CatchCurrencyRefresh(LuaTable playerAttr)
	{
		if (playerAttr != null && playerAttr.Get<int>("attr_id") == 22)
		{
			ClearPetSkillFailData();
			ulong curEquippedPetGuid = GetCurEquippedPetGuid();
			if (curEquippedPetGuid != 0L)
			{
				TryReqPetSkillFailVec(curEquippedPetGuid);
			}
		}
	}

	public Lens.Gameplay.UI.PetData GetPetItem(ulong uid, bool isCreate = false)
	{
		return m_PetStore.GetPet(uid, isCreate);
	}

	public int GetPetListCount()
	{
		return m_PetStore.GetOwnPetDic().Count;
	}

	public List<Lens.Gameplay.UI.PetData> GetPetList()
	{
		return new List<Lens.Gameplay.UI.PetData>(m_PetStore.GetOwnPetDic().Values);
	}

	public void ReqHatchPetEgg(uint bldGuid, uint eggGuid, OnNetMsgCallback callback)
	{
		CSHatchOperator cSHatchOperator = ProtoFactory.Get<CSHatchOperator>();
		cSHatchOperator.buildGuid = bldGuid;
		cSHatchOperator.eggGuid = eggGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoHatchPetEgg, cSHatchOperator, callback);
	}

	public void ReqSetEggCatchCard(uint eggGuid, uint catchCardId, OnNetMsgCallback callback)
	{
		CSSetEggCatchCard cSSetEggCatchCard = ProtoFactory.Get<CSSetEggCatchCard>();
		cSSetEggCatchCard.eggGuid = eggGuid;
		cSSetEggCatchCard.catchCardId = catchCardId;
		NetManager.SendMessage(CSProtoIDType.CSProtoSetEggCatchCard, cSSetEggCatchCard, callback);
	}

	public void ReqSetDefaultCatchCard(uint catchCardId, OnNetMsgCallback callback)
	{
		CSSetDefaultCatchCard cSSetDefaultCatchCard = ProtoFactory.Get<CSSetDefaultCatchCard>();
		cSSetDefaultCatchCard.catchCardId = catchCardId;
		NetManager.SendMessage(CSProtoIDType.CSProtoSetDefaultCatchCard, cSSetDefaultCatchCard, callback);
	}

	public void ReqUpgradePet(ulong petId, LuaTable items, OnNetMsgCallback callback)
	{
		CSLvUpPet data = ProtoFactory.Get<CSLvUpPet>();
		data.petId = petId;
		items.ForEach((int index, LuaTable luaTable) =>
		{
			SimpleItem simpleItem = ProtoFactory.Get<SimpleItem>();
			simpleItem.itemId = luaTable.Get<uint>("item_id");
			simpleItem.itemNum = luaTable.Get<uint>("item_num");
			data.items.Add(simpleItem);
		});
		NetManager.SendMessage(CSProtoIDType.CSProtoLvUpPet, data, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				Rewards rewards = rspData as Rewards;
				if (callback != null)
				{
					callback(errorCode, rewards);
				}
				WorldHelper.GetRewardData(rewards, DataConst.tempDropRewardList);
				WorldAdapter.showRewards(DataConst.tempDropRewardList, isFly: false, TDWordsTable.Get("pet_manager_material_return_1"), rewards.src);
			}
		});
	}

	public void ReqRankUpPet(ulong petId, OnNetMsgCallback callback)
	{
		CSUint64 cSUint = ProtoFactory.Get<CSUint64>();
		cSUint.u64 = petId;
		NetManager.SendMessage(CSProtoIDType.CSProtoRankUpPet, cSUint, callback);
	}

	public void ReqChangePetName(ulong petId, string name, OnNetMsgCallback callback)
	{
		CSPetChangeName cSPetChangeName = ProtoFactory.Get<CSPetChangeName>();
		cSPetChangeName.guid = petId;
		cSPetChangeName.petName = Encoding.UTF8.GetBytes(name);
		NetManager.SendMessage(CSProtoIDType.CSProtoPetChangeName, cSPetChangeName, callback);
	}

	public void ReqRemovePet(LuaTable petIds, OnNetMsgCallback callback)
	{
		CSReleasePet cSReleasePet = ProtoFactory.Get<CSReleasePet>();
		List<ulong> petIdList = new List<ulong>();
		petIds.ForEach((int index, ulong petId) =>
		{
			petIdList.Add(petId);
		});
		cSReleasePet.petLists = new ulong[petIdList.Count];
		for (int num = 0; num < petIdList.Count; num++)
		{
			cSReleasePet.petLists[num] = petIdList.get_Item(num);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoDelPet, cSReleasePet, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				Rewards rewards = rspData as Rewards;
				if (callback != null)
				{
					callback(errorCode, rewards);
				}
				WorldHelper.GetRewardData(rewards, DataConst.tempDropRewardList);
				WorldAdapter.showRewards(DataConst.tempDropRewardList, isFly: false, TDWordsTable.Get("pet_manager_material_return_2"));
			}
		});
	}

	public void ReqRemovePetEgg(LuaTable petEggIds, OnNetMsgCallback callback)
	{
		CSReleasePetEgg cSReleasePetEgg = ProtoFactory.Get<CSReleasePetEgg>();
		List<uint> petEggIdList = new List<uint>();
		petEggIds.ForEach((int index, uint petId) =>
		{
			petEggIdList.Add(petId);
		});
		cSReleasePetEgg.eggLists = new uint[petEggIdList.Count];
		for (int num = 0; num < petEggIdList.Count; num++)
		{
			cSReleasePetEgg.eggLists[num] = petEggIdList.get_Item(num);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoDelEgg, cSReleasePetEgg, callback);
	}

	public void ReqLockPet(ulong petId, bool bLock, OnNetMsgCallback callback)
	{
		CSLockPet cSLockPet = ProtoFactory.Get<CSLockPet>();
		cSLockPet.guid = petId;
		cSLockPet.lockOperate = bLock;
		NetManager.SendMessage(CSProtoIDType.CSProtoPetLock, cSLockPet, callback);
	}

	public void ReqPetStation(ulong petId, uint bldType, uint bldGuid, uint srcBld, bool isOutHub, OnNetMsgCallback callback)
	{
		bool isStationPet = IsNewPetStationed(petId, bldType, bldGuid);
		AzurWorld.HomeMgr.PerformanceModule.SetIsPlayerActivelyChangeSetPass();
		CSPetStationed cSPetStationed = ProtoFactory.Get<CSPetStationed>();
		cSPetStationed.petGuid = petId;
		cSPetStationed.buildType = bldType;
		cSPetStationed.buildGuid = bldGuid;
		cSPetStationed.sourceBuild = srcBld;
		cSPetStationed.outHub = isOutHub;
		NetManager.SendMessage(CSProtoIDType.CSProtoPetStationed, cSPetStationed, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				if (isStationPet)
				{
					AliveVoiceManager.PlayEntityVoice("Home_DispatchSuccessful", isDefaultHero: true);
				}
				callback?.Invoke(errorCode, rspData);
				EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.refreshBuildingPet);
			}
		});
	}

	private bool IsNewPetStationed(ulong petGuid, uint buildType, uint buildGuid)
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		if (buildType == 3)
		{
			WorldCollectBuildData worldCollectBuildData = store.WorldCollectModule.OnGetDataByCollectBuildId((int)buildGuid);
			if (worldCollectBuildData != null)
			{
				return worldCollectBuildData.PetGuid != petGuid;
			}
			return true;
		}
		HomeBuildData buildData = store.GetBuildData(buildGuid);
		if (buildData != null)
		{
			return !buildData.GetStationedPetGuidList().Contains(petGuid);
		}
		return true;
	}

	public void ReqSetPetBox(ulong petId, uint boxId, OnNetMsgCallback callback)
	{
		CSSetPetBox cSSetPetBox = ProtoFactory.Get<CSSetPetBox>();
		cSSetPetBox.guid = petId;
		cSSetPetBox.boxId = boxId;
		NetManager.SendMessage(CSProtoIDType.CSProtoSetPetBoxInfo, cSSetPetBox, callback);
	}

	public void ReqExchangePetBoxId(ulong srcPetId, ulong dstPetId, OnNetMsgCallback callback)
	{
		CSExChangeBoxId cSExChangeBoxId = ProtoFactory.Get<CSExChangeBoxId>();
		cSExChangeBoxId.guid = srcPetId;
		cSExChangeBoxId.targetGuid = dstPetId;
		NetManager.SendMessage(CSProtoIDType.CSProtoExchangePetBoxId, cSExChangeBoxId, callback);
	}

	public void ReqOrderPetBoxInfo(uint boxIndex, OnNetMsgCallback callback)
	{
		CSOrderPetBox cSOrderPetBox = ProtoFactory.Get<CSOrderPetBox>();
		cSOrderPetBox.box = boxIndex;
		NetManager.SendMessage(CSProtoIDType.CSProtoOrderPetBoxInfo, cSOrderPetBox, callback);
	}

	public void ReqPetEatAttrFruit(ulong petId, LuaTable items, OnNetMsgCallback callback)
	{
		CSLvUpComprehension data = ProtoFactory.Get<CSLvUpComprehension>();
		data.petId = petId;
		items.ForEach((int index, LuaTable luaTable) =>
		{
			SimpleItem simpleItem = ProtoFactory.Get<SimpleItem>();
			simpleItem.itemId = luaTable.Get<uint>("item_id");
			simpleItem.itemNum = luaTable.Get<uint>("item_num");
			data.items.Add(simpleItem);
		});
		NetManager.SendMessage(CSProtoIDType.CSProtoLvUpComprehension, data, callback);
	}

	public void ReqWearPetSkin(ulong petGuid, uint skinId, OnNetMsgCallback callback)
	{
		CSWearPetSkinReq cSWearPetSkinReq = ProtoFactory.Get<CSWearPetSkinReq>();
		cSWearPetSkinReq.petGuid = petGuid;
		cSWearPetSkinReq.skinId = skinId;
		NetManager.SendMessage(CSProtoIDType.CSProtoWearPetSkin, cSWearPetSkinReq, callback);
	}

	public void ReqPetSkillFailVec(ulong petGuid, OnNetMsgCallback callback = null)
	{
		if (petGuid != 0L)
		{
			CSSkillGetFailVec cSSkillGetFailVec = ProtoFactory.Get<CSSkillGetFailVec>();
			cSSkillGetFailVec.unitId = petGuid;
			NetManager.SendMessage(CSProtoIDType.CSProtoSkillFailVec, cSSkillGetFailVec, callback);
		}
	}

	private void RegisterNetListener()
	{
		ListenNetMsg(CSProtoIDType.CSProtoPetInfoSync, OnSocket_6517);
		ListenNetMsg(CSProtoIDType.CSProtoPetEggInfoSync, OnSocket_6518);
		ListenNetMsg(CSProtoIDType.CSProtoDayChanged, OnSocket_5101);
		ListenNetMsg(CSProtoIDType.CSProtoPetSkinInfoSync, OnSocket_6549);
		ListenNetMsg(CSProtoIDType.CSProtoAllRouletteInfoSync, OnSocket_6563);
		ListenNetMsg(CSProtoIDType.SCProtoSkillFailVec, OnSocket_11151);
	}

	private void OnSocket_11151(int protoId, object netInfo)
	{
		if (netInfo is SCSkillGetFailVec info)
		{
			OnRecvPetSkillFailVec(info);
		}
	}

	private void OnSocket_6563(int protoId, object netInfo)
	{
		if (netInfo is AllRouletteInfo info)
		{
			StoreManager.GetStore<PetStore>().SyncAllRouletteInfo(info);
		}
	}

	private void OnSocket_6517(int protoId, object netInfo)
	{
		if (netInfo is SCPetInfoSync sCPetInfoSync)
		{
			StoreManager.GetStore<PetStore>().SyncPetFreeRewardNum(sCPetInfoSync.freeRewardNum);
			StoreManager.GetStore<PetStore>().SyncPetBaseInfo(sCPetInfoSync.petInfos);
			StoreManager.GetStore<PetStore>().SyncSetHasInitSync(hasSet: true);
			m_MountMgr.SyncMountRouletteData(sCPetInfoSync.petInfos);
			AzurWorld.BagMgr.setScanUsingItemId((int)sCPetInfoSync.wPetLen);
			StoreManager.GetStore<GameActDispatchSetStore>().PetsUpdate();
			if (sCPetInfoSync.firstChoosePet != 0 && sCPetInfoSync.ShouldSerializeFirstChoosePet())
			{
				StoreManager.GetStore<JourneyStore>().SetSpecialChoosePet((int)sCPetInfoSync.firstChoosePet);
			}
		}
	}

	private void OnSocket_6518(int protoId, object netInfo)
	{
		if (netInfo is SCPetEggInfoSync sCPetEggInfoSync)
		{
			StoreManager.GetStore<PetStore>().SyncPetEggBaseInfo(sCPetEggInfoSync.eggInfos);
			StoreManager.GetStore<PetStore>().SyncPetEggFreeRewardNum(sCPetEggInfoSync.freeRewardNum);
			StoreManager.GetStore<PetStore>().SyncDefaultCatchCardId(sCPetEggInfoSync.defaultCatchCardId);
		}
	}

	private void OnSocket_6549(int protoId, object netInfo)
	{
		if (netInfo is SCPetSkinInfoSync data)
		{
			StoreManager.GetStore<PetStore>().SyncPetSkinInfo(data);
		}
	}

	private void OnSocket_5101(int protoId, object netInfo)
	{
		foreach (KeyValuePair<ulong, Lens.Gameplay.UI.PetData> item in m_PetStore.GetOwnPetDic())
		{
			item.Value.dailyFavorCount = 0u;
		}
	}
}
