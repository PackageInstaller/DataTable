using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeModule_Pet : BaseHomeModule
{
	private enum EHomePetAOICategory
	{
		FieldWorker,
		Stationed,
		BuildIdle,
		RanchIdle
	}

	private List<ulong> ranchPets = new List<ulong>();

	private HashSet<HomePet> m_wildPets = new HashSet<HomePet>();

	private HashSet<string> m_petHideKeys = new HashSet<string>();

	private FrameUpdaterCollect<IFrameUpdateable> m_HomePetsUpdater;

	private FrameUpdaterCollect<IFrameUpdateable> m_WildPetsUpdater;

	private const int PET_UPDATES_PER_FRAME = 1;

	private HashSet<ulong> m_delHomePets = new HashSet<ulong>();

	private bool m_isHasInitHugCdConfig;

	private int m_hugCdGlobal = -1;

	private int m_hugCdPersonal = -1;

	private double m_lastPetHugTime;

	private List<ulong> m_WaitPetQueue = new List<ulong>(42);

	private HashSet<ulong> m_WaitPetHash = new HashSet<ulong>(42);

	private float m_WaitPetQueueTimer;

	private const float WAIT_PET_QUEUE_INTERVAL = 1f;

	private PetStore m_PetStore;

	private const string PET_AOI_MAX_COUNT_KEY = "HOME_PERFORMANCE_KIBO_AOI_MAX_COUNT";

	private const string PET_AOI_PLANT_INTERVAL_KEY = "HOME_PERFORMANCE_KIBO_AOI_PLANT_INTERVAL";

	private const string PET_AOI_WATER_INTERVAL_KEY = "HOME_PERFORMANCE_KIBO_AOI_WATER_INTERVAL";

	private const string PET_AOI_HARVEST_INTERVAL_KEY = "HOME_PERFORMANCE_KIBO_AOI_HARVEST_INTERVAL";

	private readonly HashSet<ulong> m_AOISelectedPets = new HashSet<ulong>();

	private readonly HashSet<ulong> m_AOITargetPets = new HashSet<ulong>();

	private readonly HashSet<ulong> m_PendingIdleExitPets = new HashSet<ulong>();

	private readonly List<ulong> m_AOIFieldWorkers = new List<ulong>();

	private readonly List<ulong> m_AOIStationedPets = new List<ulong>();

	private readonly List<ulong> m_AOIBuildIdlePets = new List<ulong>();

	private readonly List<ulong> m_AOIRanchIdlePets = new List<ulong>();

	private readonly List<ulong> m_AOIRemoveBuffer = new List<ulong>();

	private float m_PetAOIRefreshTimer;

	private float m_PlantTimer;

	private float m_WaterTimer;

	private float m_HarvestTimer;

	private float m_PlantInterval;

	private float m_WaterInterval;

	private float m_HarvestInterval;

	private bool m_IsPlayerInRanch;

	protected override string MODULE_NAME => "Pet";

	public Dictionary<ulong, HomePet> homePets { get; private set; } = new Dictionary<ulong, HomePet>();

	public bool homePetHasInit { get; private set; }

	public bool hideAllPet => m_petHideKeys.Count > 0;

	public bool IsPetNecessaryModel { get; private set; }

	public int HugCdGlobal => m_hugCdGlobal;

	public int HugCdPersonal => m_hugCdPersonal;

	public int MaxIdlePetCount { get; private set; }

	public int CurIdlePetCount { get; private set; }

	public PetStore PetStore
	{
		get
		{
			if (m_PetStore == null)
			{
				m_PetStore = StoreManager.GetStore<PetStore>();
			}
			return m_PetStore;
		}
	}

	public int MaxVisiblePetCount { get; private set; } = 10;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		TryInitHugCdConfig();
	}

	protected override void OnInitHomeScene()
	{
	}

	protected override void OnEnterHomeScene()
	{
		InitializePetAOI();
		if (m_HomePetsUpdater == null)
		{
			m_HomePetsUpdater = new FrameUpdaterCollect<IFrameUpdateable>();
		}
		if (m_WildPetsUpdater == null)
		{
			m_WildPetsUpdater = new FrameUpdaterCollect<IFrameUpdateable>();
		}
		homePetHasInit = true;
		_RefreshHomePet();
		UpdateWildPetsFrameUpdater();
	}

	protected override void OnExitHomeScene()
	{
		OnClearAllHomePet();
		DisposePetAOI();
		if (m_HomePetsUpdater != null)
		{
			m_HomePetsUpdater.OnClear();
		}
		foreach (HomePet wildPet in m_wildPets)
		{
			wildPet.OnReset();
			ClassManager.Free(wildPet);
		}
		m_wildPets.Clear();
		if (m_WildPetsUpdater != null)
		{
			m_WildPetsUpdater.OnClear();
		}
		homePetHasInit = false;
		m_PetStore = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (InHomeScene)
		{
			OnRefreshPetQueue(deltaTime);
			m_HomePetsUpdater?.OnUpdate();
		}
		else
		{
			m_WildPetsUpdater?.OnUpdate();
		}
	}

	protected override void OnDispose()
	{
		ranchPets.Clear();
	}

	protected override void OnRegisterSceneEvents()
	{
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshPet, _RefreshHomePetEvent);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshPetWorkStatus, OnEventMessageWorkStatus);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshWearPetSkin, OnEventMessageWearPetSkin);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshStarColor, OnEventMessageStarColor);
	}

	protected override void OnUnregisterSceneEvents()
	{
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshPet, _RefreshHomePetEvent);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshPetWorkStatus, OnEventMessageWorkStatus);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshWearPetSkin, OnEventMessageWearPetSkin);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshStarColor, OnEventMessageStarColor);
	}

	private void _RefreshHomePetEvent(EPetStoreEvent id, VarList args)
	{
		_RefreshHomePet();
	}

	public bool TryGetRanchPet(int index, out ulong petGuid, bool excludePickup = true)
	{
		petGuid = 0uL;
		if (ranchPets.Count == 0)
		{
			return false;
		}
		index %= ranchPets.Count;
		if (index < 0)
		{
			index += ranchPets.Count;
		}
		petGuid = ranchPets.get_Item(index);
		if (!excludePickup)
		{
			return true;
		}
		HomeRanchData ranchData = StoreManager.GetStore<HomeStore>().GetRanchData(201u);
		if (petGuid != (ranchData?.harvestPetGuid ?? 0))
		{
			return true;
		}
		petGuid = ((ranchPets.Count > 1) ? ranchPets.get_Item((index + 1) % ranchPets.Count) : 0);
		return petGuid != 0;
	}

	private int _RefreshHomePet()
	{
		if (!InHomeScene)
		{
			return 0;
		}
		int result = 0;
		DataConst.tempListULong.Clear();
		foreach (KeyValuePair<ulong, HomePet> homePet in homePets)
		{
			if (!IsPetInHome(homePet.Key) || (IsPetNecessaryModel && !OnIsNecessaryPet(homePet.Key)))
			{
				DataConst.tempListULong.Add(homePet.Key);
			}
		}
		foreach (ulong item in DataConst.tempListULong)
		{
			OnRemoveHomePet(item);
		}
		for (int num = m_WaitPetQueue.Count - 1; num >= 0; num--)
		{
			ulong num2 = m_WaitPetQueue.get_Item(num);
			if (!IsPetInHome(num2) || (IsPetNecessaryModel && !OnIsNecessaryPet(num2)))
			{
				m_WaitPetQueue.RemoveAt(num);
				m_WaitPetHash.Remove(num2);
			}
		}
		ranchPets.Clear();
		foreach (KeyValuePair<ulong, Lens.Gameplay.UI.PetData> item2 in PetStore.GetOwnPetDic())
		{
			ulong key = item2.Key;
			Lens.Gameplay.UI.PetData value = item2.Value;
			if (value.workStatus == PetStationedWorkStatusType.PswstRanchWork)
			{
				ranchPets.Add(key);
			}
			if (IsPetInHome(key) && !homePets.ContainsKey(key) && !m_delHomePets.Contains(key) && (!IsPetNecessaryModel || OnIsNecessaryPet(key)) && IsIdlePetInHome(value))
			{
				OnAddPetWaitQueue(key);
			}
		}
		AzurWorld.HomeMgr.Dispatch(EHomeEvents.RefreshAllHomePet);
		UpdateHomePetsFrameUpdater();
		RefreshPetAOI(forceRefresh: true);
		return result;
	}

	private void UpdateHomePetsFrameUpdater()
	{
		if (m_HomePetsUpdater == null)
		{
			return;
		}
		m_HomePetsUpdater.OnClear();
		foreach (HomePet value in homePets.Values)
		{
			m_HomePetsUpdater.OnAddItem(value);
		}
	}

	private void UpdateWildPetsFrameUpdater()
	{
		if (m_WildPetsUpdater == null)
		{
			return;
		}
		m_WildPetsUpdater.OnClear();
		foreach (HomePet wildPet in m_wildPets)
		{
			m_WildPetsUpdater.OnAddItem(wildPet);
		}
	}

	public void OnRemoveAllOutAOIHomePet()
	{
		DataConst.tempListULong.Clear();
		foreach (KeyValuePair<ulong, HomePet> homePet in homePets)
		{
			if (!homePet.Value.IsInAOIRange)
			{
				DataConst.tempListULong.Add(homePet.Key);
			}
		}
		foreach (ulong item in DataConst.tempListULong)
		{
			OnRemoveHomePet(item, addDelQueue: true);
		}
	}

	public void OnRemoveAllHomePet()
	{
		OnClearAllHomePet();
	}

	public void OnRecoverAllAOIHomePet()
	{
		m_delHomePets.Clear();
		_RefreshHomePet();
	}

	public bool IsPetInHome(ulong guid)
	{
		Lens.Gameplay.UI.PetData pet = PetStore.GetPet(guid);
		if (pet == null)
		{
			return false;
		}
		if (pet.workStatus == PetStationedWorkStatusType.PswstHomeRest || pet.workStatus == PetStationedWorkStatusType.PswstHomeWork || pet.workStatus == PetStationedWorkStatusType.PswstRanchWork || pet.workStatus == PetStationedWorkStatusType.PswstFieldWork || pet.workStatus == PetStationedWorkStatusType.PswstCenter)
		{
			return true;
		}
		return false;
	}

	public bool IsIdlePetInHome(ulong guid)
	{
		Lens.Gameplay.UI.PetData pet = PetStore.GetPet(guid);
		return IsIdlePetInHome(pet);
	}

	public bool IsIdlePetInHome(Lens.Gameplay.UI.PetData petData)
	{
		if (petData == null)
		{
			return false;
		}
		if (petData.workBuild == 0)
		{
			return true;
		}
		if (petData.workStatus == PetStationedWorkStatusType.PswstRanchWork)
		{
			return true;
		}
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(petData.workBuild);
		if (buildData == null)
		{
			return true;
		}
		if (buildData.GetBuildType() == WorldMapBuildType.WmbtFieldHouse)
		{
			return false;
		}
		if (!buildData.IsProducting())
		{
			return true;
		}
		return false;
	}

	public bool IsPetInHomeBuildArea(ulong guid)
	{
		Lens.Gameplay.UI.PetData pet = PetStore.GetPet(guid);
		if (pet == null)
		{
			return false;
		}
		if (pet.workStatus != PetStationedWorkStatusType.PswstRanchWork || pet.workStatus == PetStationedWorkStatusType.PswstWildRest || pet.workStatus == PetStationedWorkStatusType.PswstWildWork)
		{
			return true;
		}
		return false;
	}

	public HomePet GetHomePet(ulong petGuid)
	{
		return OnGetHomePet(petGuid);
	}

	public Dictionary<ulong, HomePet> GetAllHomePets()
	{
		return homePets;
	}

	public int GetHomePetCount()
	{
		return homePets.Count;
	}

	public void SetAllPetHide(bool isHide, string key)
	{
		if (isHide)
		{
			m_petHideKeys.Add(key);
		}
		else
		{
			m_petHideKeys.Remove(key);
		}
		OnDispatchEvent(EHomeEvents.PetHideFlagChange);
	}

	public void AddPetHideKey(string key)
	{
		SetAllPetHide(isHide: true, key);
	}

	public void RemovePetHideKey(string key)
	{
		SetAllPetHide(isHide: false, key);
	}

	public void ClearAllPetHideKeys()
	{
		m_petHideKeys.Clear();
		OnDispatchEvent(EHomeEvents.PetHideFlagChange);
	}

	public HomePet GetWildPet()
	{
		HomePet homePet = ClassManager.Get<HomePet>();
		m_wildPets.Add(homePet);
		if (m_WildPetsUpdater != null)
		{
			m_WildPetsUpdater.OnAddItem(homePet);
		}
		return homePet;
	}

	public void ReturnWildPet(HomePet pet)
	{
		m_wildPets.Remove(pet);
		if (m_WildPetsUpdater != null)
		{
			UpdateWildPetsFrameUpdater();
		}
		ClassManager.Free(pet);
	}

	public void ClearAllWildPets()
	{
		foreach (HomePet wildPet in m_wildPets)
		{
			wildPet.OnReset();
			ClassManager.Free(wildPet);
		}
		m_wildPets.Clear();
		if (m_WildPetsUpdater != null)
		{
			m_WildPetsUpdater.OnClear();
		}
	}

	public int GetWildPetCount()
	{
		return m_wildPets.Count;
	}

	public void DisposeHomePets()
	{
	}

	public void OnSetPetNecessaryModel(bool isNecessary)
	{
		IsPetNecessaryModel = isNecessary;
		_RefreshHomePet();
	}

	public bool OnIsNecessaryPet(ulong guidPet)
	{
		if (!InHomeScene)
		{
			return true;
		}
		Lens.Gameplay.UI.PetData pet = PetStore.GetPet(guidPet);
		if (pet == null)
		{
			return false;
		}
		if (pet.workStatus == PetStationedWorkStatusType.PswstFieldWork)
		{
			return true;
		}
		return false;
	}

	private void TryInitHugCdConfig()
	{
		if (!m_isHasInitHugCdConfig)
		{
			if (AppConfigManager.IsPcPlatformForUI)
			{
				m_hugCdGlobal = TDGameTable.GetDataByDefaultInt("HOME_KIBO_HUGCD_GLOBAL_2_PC", 0);
				m_hugCdPersonal = TDGameTable.GetDataByDefaultInt("HOME_KIBO_HUGCD_PERSONAL_1_PC", 0);
			}
			else
			{
				m_hugCdGlobal = TDGameTable.GetDataByDefaultInt("HOME_KIBO_HUGCD_GLOBAL_2_MOBILE", 0);
				m_hugCdPersonal = TDGameTable.GetDataByDefaultInt("HOME_KIBO_HUGCD_PERSONAL_1_MOBILE", 0);
			}
			m_isHasInitHugCdConfig = true;
		}
	}

	public bool CheckIsPetHugOverGcd()
	{
		if (m_lastPetHugTime == 0.0)
		{
			return true;
		}
		if (TimeUtility.NowServer - m_lastPetHugTime >= (double)m_hugCdGlobal)
		{
			return true;
		}
		return false;
	}

	public void SetLastPetHugTime(double curTime)
	{
		m_lastPetHugTime = curTime;
	}

	public HomePet OnGetHomePet(ulong petGuid)
	{
		if (homePets != null && homePets.TryGetValue(petGuid, out var value))
		{
			return value;
		}
		return null;
	}

	private HomePet OnCreateHomePet(ulong petGuid)
	{
		if (homePets.ContainsKey(petGuid))
		{
			return null;
		}
		HomePet homePet = ClassManager.Get<HomePet>();
		homePets.Add(petGuid, homePet);
		homePets.get_Item(petGuid).Init(petGuid);
		m_HomePetsUpdater.OnAddItem(homePet);
		AzurWorld.HomeMgr.GroupAOIModule.RegisterObject(homePet);
		m_AOISelectedPets.Add(petGuid);
		OnDelPetWaitQueue(petGuid, needLog: false);
		if (IsIdlePetInHome(petGuid))
		{
			CurIdlePetCount++;
		}
		return homePet;
	}

	public bool OnRemoveHomePet(ulong petGuid, bool addDelQueue = false, bool addWaitQueue = false)
	{
		if (!InHomeScene || !homePets.TryGetValue(petGuid, out var value))
		{
			return false;
		}
		if (IsIdlePetInHome(petGuid))
		{
			CurIdlePetCount--;
		}
		m_HomePetsUpdater.OnRemoveItem(value);
		AzurWorld.HomeMgr.GroupAOIModule.UnregisterObject(value);
		ClassManager.Free(value);
		homePets.Remove(petGuid);
		m_AOISelectedPets.Remove(petGuid);
		OnDelPetWaitQueue(petGuid, needLog: false);
		if (addDelQueue)
		{
			m_delHomePets.Add(petGuid);
		}
		if (addWaitQueue)
		{
			OnAddPetWaitQueue(petGuid);
		}
		return true;
	}

	private void OnClearAllHomePet()
	{
		ranchPets.Clear();
		if (homePets == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, HomePet> homePet in homePets)
		{
			HomePet value = homePet.Value;
			AzurWorld.HomeMgr.GroupAOIModule.UnregisterObject(value);
			value.OnReset();
			ClassManager.Free(value);
		}
		homePets.Clear();
		m_AOISelectedPets.Clear();
		OnClearPetQueue();
	}

	public Lens.Gameplay.UI.PetData OnGetPetDataByGuid(ulong guid)
	{
		return PetStore.GetPet(guid);
	}

	private void OnRefreshPetQueue(float deltaTime, bool isForceRefresh = false)
	{
		UpdatePetAOI(deltaTime, isForceRefresh);
	}

	private void OnClearPetQueue()
	{
		m_WaitPetQueue.Clear();
		m_WaitPetHash.Clear();
		CurIdlePetCount = 0;
	}

	private void OnAddPetWaitQueue(ulong guidPet)
	{
		if (IsIdlePetInHome(guidPet) && !m_WaitPetQueue.Contains(guidPet))
		{
			m_WaitPetQueue.Add(guidPet);
		}
	}

	private void OnDelPetWaitQueue(ulong guidPet, bool needLog = true)
	{
		if (m_WaitPetQueue.Contains(guidPet))
		{
			m_WaitPetQueue.Remove(guidPet);
		}
	}

	private ulong OnGetPetByQueue(bool delPet = true)
	{
		if (m_WaitPetQueue.Count == 0)
		{
			return 0uL;
		}
		bool flag = true;
		int num = -1;
		if (AzurWorld.HomeMgr.BlockModule.OnIsBuildBlockWithPlay(-15))
		{
			num = OnGetBuildPetWithWaitQueue();
		}
		if (num < 0 && AzurWorld.HomeMgr.BlockModule.OnIsRanchBlockWithPlay())
		{
			flag = false;
			num = OnGetRanchPetWithWaitQueue();
		}
		if (num < 0 && AzurWorld.HomeMgr.BlockModule.OnIsBuildBlockWithPlay() && AzurWorld.HomeMgr.BlockModule.OnIsRanchBlockWithPlay(20))
		{
			if (RandomUtility.Range(0, 100) < 40)
			{
				flag = false;
				num = OnGetRanchPetWithWaitQueue();
			}
			else
			{
				num = OnGetBuildPetWithWaitQueue();
			}
		}
		if (num < 0 && !AzurWorld.HomeMgr.BlockModule.OnIsBuildBlockWithPlay(20) && AzurWorld.HomeMgr.BlockModule.OnIsRanchBlockWithPlay(20))
		{
			flag = false;
			num = OnGetRanchPetWithWaitQueue();
		}
		if (num < 0 && AzurWorld.HomeMgr.BlockModule.OnIsBuildBlockWithPlay(20) && !AzurWorld.HomeMgr.BlockModule.OnIsRanchBlockWithPlay(20))
		{
			flag = false;
			num = OnGetBuildPetWithWaitQueue();
		}
		if (num < 0)
		{
			return 0uL;
		}
		ulong num2 = m_WaitPetQueue.get_Item(num);
		if (delPet)
		{
			m_WaitPetQueue.RemoveAt(num);
			if (flag)
			{
				m_WaitPetHash.Add(num2);
			}
		}
		return num2;
	}

	private int OnGetRanchPetWithWaitQueue(bool defaultFirst = true)
	{
		int num = -1;
		for (int i = 0; i < m_WaitPetQueue.Count; i++)
		{
			if (OnIsRanchPet(m_WaitPetQueue.get_Item(i)))
			{
				num = i;
				break;
			}
		}
		if ((num < 0) & defaultFirst)
		{
			num = 0;
		}
		return num;
	}

	private int OnGetBuildPetWithWaitQueue(bool defaultFirst = true)
	{
		int num = -1;
		for (int i = 0; i < m_WaitPetQueue.Count; i++)
		{
			if (!OnIsRanchPet(m_WaitPetQueue.get_Item(i)))
			{
				num = i;
				break;
			}
		}
		if ((num < 0) & defaultFirst)
		{
			num = 0;
		}
		return num;
	}

	public bool OnIsHadIdleQueuePet()
	{
		return m_WaitPetQueue.Count > 0;
	}

	private void OnEventMessageWorkStatus(EPetStoreEvent id, VarList args)
	{
		_RefreshHomePet();
	}

	private void OnEventMessageWearPetSkin(EPetStoreEvent id, VarList args)
	{
		if (!(args.GetObject(0) is List<ulong> list))
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			ulong petGuid = list.get_Item(i);
			if (OnGetHomePet(petGuid) != null)
			{
				OnRemoveHomePet(petGuid, addDelQueue: false, addWaitQueue: true);
			}
		}
	}

	private void OnEventMessageStarColor(EPetStoreEvent id, VarList args)
	{
		if (args.GetObject(0) is List<ulong> list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				ulong petGuid = list.get_Item(i);
				OnGetHomePet(petGuid)?.OnRefreshSetStarColor();
			}
		}
	}

	public bool OnIsRanchPet(ulong guidPet, bool containPickup = false)
	{
		Lens.Gameplay.UI.PetData petData = OnGetPetDataByGuid(guidPet);
		if (petData == null)
		{
			return false;
		}
		return petData.workStatus == PetStationedWorkStatusType.PswstRanchWork;
	}

	public bool OnIsSpecialIdlePet(ulong guidPet, bool needDel = true)
	{
		if (m_WaitPetHash.Contains(guidPet))
		{
			m_WaitPetHash.Remove(guidPet);
			return true;
		}
		return false;
	}

	public void OnSetAllPetVisible(bool visible, EEntityHideSource hideSource = EEntityHideSource.HomeScene)
	{
		Dictionary<ulong, HomePet> dictionary = homePets;
		if (dictionary != null && dictionary.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<ulong, HomePet> homePet in homePets)
		{
			homePet.Value.OnSetHomeEntityVisible(visible, hideSource);
		}
	}

	public void OnRefreshAllPetEffect()
	{
		Dictionary<ulong, HomePet> dictionary = homePets;
		if (dictionary != null && dictionary.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<ulong, HomePet> homePet in homePets)
		{
			homePet.Value.OnRefreshEffect();
		}
	}

	private void InitializePetAOI()
	{
		HomeModule_Config configModule = AzurWorld.HomeMgr.ConfigModule;
		MaxVisiblePetCount = Mathf.Max(1, configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_KIBO_AOI_MAX_COUNT", 10));
		MaxIdlePetCount = MaxVisiblePetCount;
		m_PlantInterval = Mathf.Max(1, configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_KIBO_AOI_PLANT_INTERVAL", 25));
		m_WaterInterval = Mathf.Max(1, configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_KIBO_AOI_WATER_INTERVAL", 26));
		m_HarvestInterval = Mathf.Max(1, configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_KIBO_AOI_HARVEST_INTERVAL", 27));
		m_PetAOIRefreshTimer = 0f;
		m_PlantTimer = 0f;
		m_WaterTimer = m_WaterInterval / 3f;
		m_HarvestTimer = m_HarvestInterval * 2f / 3f;
		m_PendingIdleExitPets.Clear();
	}

	private void DisposePetAOI()
	{
		m_AOISelectedPets.Clear();
		m_AOITargetPets.Clear();
		m_PendingIdleExitPets.Clear();
		ClearPetAOICategoryLists();
		m_AOIRemoveBuffer.Clear();
	}

	private void UpdatePetAOI(float deltaTime, bool forceRefresh)
	{
		m_PetAOIRefreshTimer += deltaTime;
		m_PlantTimer += deltaTime;
		m_WaterTimer += deltaTime;
		m_HarvestTimer += deltaTime;
		bool flag = m_PendingIdleExitPets.Count > 0;
		if ((forceRefresh | flag) || m_PetAOIRefreshTimer >= 1f)
		{
			m_PetAOIRefreshTimer = 0f;
			RefreshPetAOI(forceRefresh | flag);
		}
		UpdateOffscreenProductionTimers();
	}

	private void RefreshPetAOI(bool forceRefresh)
	{
		if (InHomeScene && PetStore != null)
		{
			CollectPetAOICandidates();
			m_AOITargetPets.Clear();
			bool flag = AzurWorld.HomeMgr.BlockModule.OnIsRanchBlockWithPlay();
			bool flag2 = AzurWorld.HomeMgr.BlockModule.OnIsBuildBlockWithPlay(-15);
			m_IsPlayerInRanch = flag && !flag2;
			if (m_IsPlayerInRanch)
			{
				AddActiveIdlePets(m_AOIRanchIdlePets);
				AddLatestWaitingIdlePets(m_AOIRanchIdlePets);
				AddPets(m_AOIFieldWorkers);
				AddPets(m_AOIStationedPets);
				AddActiveIdlePets(m_AOIBuildIdlePets);
				AddLatestWaitingIdlePets(m_AOIBuildIdlePets);
			}
			else
			{
				AddPets(m_AOIFieldWorkers);
				AddPets(m_AOIStationedPets);
				AddActiveIdlePets(m_AOIBuildIdlePets);
				AddLatestWaitingIdlePets(m_AOIBuildIdlePets);
				AddActiveIdlePets(m_AOIRanchIdlePets);
				AddLatestWaitingIdlePets(m_AOIRanchIdlePets);
			}
			ReconcilePetInstances();
			m_PendingIdleExitPets.Clear();
			if (forceRefresh)
			{
				AzurWorld.HomeMgr.GroupAOIModule.OnForceRefreshByGroupType(EAOIGroupType.Kipo);
			}
		}
	}

	private void CollectPetAOICandidates()
	{
		ClearPetAOICategoryLists();
		foreach (KeyValuePair<ulong, Lens.Gameplay.UI.PetData> item in PetStore.GetOwnPetDic())
		{
			ulong key = item.Key;
			Lens.Gameplay.UI.PetData value = item.Value;
			if (IsPetInHome(key) && !m_delHomePets.Contains(key) && (!IsPetNecessaryModel || OnIsNecessaryPet(key)))
			{
				switch (GetPetAOICategory(value))
				{
				case EHomePetAOICategory.FieldWorker:
					m_AOIFieldWorkers.Add(key);
					break;
				case EHomePetAOICategory.Stationed:
					m_AOIStationedPets.Add(key);
					break;
				case EHomePetAOICategory.BuildIdle:
					m_AOIBuildIdlePets.Add(key);
					break;
				case EHomePetAOICategory.RanchIdle:
					m_AOIRanchIdlePets.Add(key);
					break;
				}
			}
		}
		m_AOIStationedPets.Sort(ComparePetAnchorDistance);
	}

	private void ClearPetAOICategoryLists()
	{
		m_AOIFieldWorkers.Clear();
		m_AOIStationedPets.Clear();
		m_AOIBuildIdlePets.Clear();
		m_AOIRanchIdlePets.Clear();
	}

	private EHomePetAOICategory GetPetAOICategory(Lens.Gameplay.UI.PetData petData)
	{
		if (petData.workStatus == PetStationedWorkStatusType.PswstFieldWork && IsFieldLabor(petData))
		{
			return EHomePetAOICategory.FieldWorker;
		}
		if (petData.workStatus == PetStationedWorkStatusType.PswstRanchWork)
		{
			return EHomePetAOICategory.RanchIdle;
		}
		if (!IsIdlePetInHome(petData))
		{
			return EHomePetAOICategory.Stationed;
		}
		return EHomePetAOICategory.BuildIdle;
	}

	private static bool IsFieldLabor(Lens.Gameplay.UI.PetData petData)
	{
		HomeLaborType capacityId = (HomeLaborType)petData.capacityId;
		if (capacityId != HomeLaborType.PLANT && capacityId != HomeLaborType.WATER)
		{
			return capacityId == HomeLaborType.HARVEST;
		}
		return true;
	}

	private int ComparePetAnchorDistance(ulong left, ulong right)
	{
		float petAnchorSquareDistance = GetPetAnchorSquareDistance(left);
		float petAnchorSquareDistance2 = GetPetAnchorSquareDistance(right);
		int num = petAnchorSquareDistance.CompareTo(petAnchorSquareDistance2);
		if (num == 0)
		{
			return left.CompareTo(right);
		}
		return num;
	}

	private float GetPetAnchorSquareDistance(ulong guid)
	{
		Lens.Gameplay.UI.PetData pet = PetStore.GetPet(guid);
		HomeBuildData homeBuildData = ((pet == null) ? null : StoreManager.GetStore<HomeStore>().GetBuildData(pet.workBuild));
		if (homeBuildData == null)
		{
			return float.MaxValue;
		}
		Vector2 vector = HomeUtil.OnGetPlayerGridPos();
		Vector2 vector2 = HomeUtil.GridId2Pos(homeBuildData.gridId);
		return (vector - vector2).sqrMagnitude;
	}

	private void AddPets(List<ulong> pets)
	{
		for (int i = 0; i < pets.Count; i++)
		{
			if (m_AOITargetPets.Count >= MaxVisiblePetCount)
			{
				break;
			}
			m_AOITargetPets.Add(pets.get_Item(i));
		}
	}

	private void AddActiveIdlePets(List<ulong> pets)
	{
		for (int i = 0; i < pets.Count; i++)
		{
			if (m_AOITargetPets.Count >= MaxVisiblePetCount)
			{
				break;
			}
			ulong num = pets.get_Item(i);
			if (homePets.ContainsKey(num) && !m_PendingIdleExitPets.Contains(num))
			{
				m_AOITargetPets.Add(num);
			}
		}
	}

	private void AddLatestWaitingIdlePets(List<ulong> pets)
	{
		int num = m_WaitPetQueue.Count - 1;
		while (num >= 0 && m_AOITargetPets.Count < MaxVisiblePetCount)
		{
			ulong item = m_WaitPetQueue.get_Item(num);
			if (pets.Contains(item) && !m_PendingIdleExitPets.Contains(item))
			{
				m_AOITargetPets.Add(item);
			}
			num--;
		}
	}

	public void OnIdlePetExitAOIRange(ulong petGuid)
	{
		if (InHomeScene && IsIdlePetInHome(petGuid))
		{
			m_PendingIdleExitPets.Add(petGuid);
		}
	}

	private void ReconcilePetInstances()
	{
		m_AOIRemoveBuffer.Clear();
		foreach (KeyValuePair<ulong, HomePet> homePet in homePets)
		{
			if (!m_AOITargetPets.Contains(homePet.Key))
			{
				m_AOIRemoveBuffer.Add(homePet.Key);
			}
		}
		for (int i = 0; i < m_AOIRemoveBuffer.Count; i++)
		{
			ulong num = m_AOIRemoveBuffer.get_Item(i);
			OnRemoveHomePet(num, addDelQueue: false, IsIdlePetInHome(num));
		}
		foreach (ulong aOITargetPet in m_AOITargetPets)
		{
			if (!homePets.ContainsKey(aOITargetPet))
			{
				Lens.Gameplay.UI.PetData pet = PetStore.GetPet(aOITargetPet);
				if (pet != null && GetPetAOICategory(pet) == EHomePetAOICategory.BuildIdle)
				{
					m_WaitPetHash.Add(aOITargetPet);
				}
				OnCreateHomePet(aOITargetPet);
			}
		}
		CurIdlePetCount = 0;
		foreach (KeyValuePair<ulong, HomePet> homePet2 in homePets)
		{
			if (IsIdlePetInHome(homePet2.Key))
			{
				CurIdlePetCount++;
			}
		}
	}

	private void UpdateOffscreenProductionTimers()
	{
		if (m_PlantTimer >= m_PlantInterval)
		{
			m_PlantTimer = 0f;
			TryRunOffscreenFieldWork(HomeLaborType.PLANT);
		}
		else if (m_WaterTimer >= m_WaterInterval)
		{
			m_WaterTimer = 0f;
			TryRunOffscreenFieldWork(HomeLaborType.WATER);
		}
		else if (m_HarvestTimer >= m_HarvestInterval)
		{
			m_HarvestTimer = 0f;
			TryRunOffscreenFieldWork(HomeLaborType.HARVEST);
		}
	}

	private bool TryRunOffscreenFieldWork(HomeLaborType laborType)
	{
		ulong num = 0uL;
		for (int i = 0; i < m_AOIFieldWorkers.Count; i++)
		{
			ulong num2 = m_AOIFieldWorkers.get_Item(i);
			Lens.Gameplay.UI.PetData pet = PetStore.GetPet(num2);
			if (!m_AOISelectedPets.Contains(num2) && pet != null && pet.capacityId == (uint)laborType)
			{
				num = num2;
				break;
			}
		}
		if (num == 0L)
		{
			return false;
		}
		foreach (KeyValuePair<uint, HomeBuildData> buildData in StoreManager.GetStore<HomeStore>().GetBuildDatas())
		{
			HomeBuildData value = buildData.Value;
			if (!value.IsFieldBuild() || AzurWorld.HomeMgr.CropModule.GetIsAnyHomePetAutoWorkingOnTargetFieldBuild(value.guid))
			{
				continue;
			}
			HomeCropState state = value.crop.GetState();
			bool flag = false;
			switch (laborType)
			{
			case HomeLaborType.PLANT:
				flag = state == HomeCropState.NONE && !HomeModule_Crop.GetIsRecentlyEradicated(value.guid);
				break;
			case HomeLaborType.WATER:
				flag = value.crop.GetIsNeedWater();
				break;
			case HomeLaborType.HARVEST:
				flag = state == HomeCropState.HARVEST;
				break;
			}
			if (flag)
			{
				AzurWorld.HomeMgr.CropModule.TrySetHomePetAutoWorkData(new HomeModule_Crop.HomePetAutoWorkParams
				{
					homeLaborType = laborType,
					petGuid = num,
					fieldBuildGuid = value.guid
				});
				HomeCropBuild homeCropBuild = AzurWorld.HomeMgr.BuildModule.GetHomeBuild(value.guid) as HomeCropBuild;
				switch (laborType)
				{
				case HomeLaborType.PLANT:
					value.crop.Req_Plant(0u, isPet: true);
					break;
				case HomeLaborType.WATER:
					homeCropBuild?.OnPlantWater(isPet: true);
					break;
				case HomeLaborType.HARVEST:
					homeCropBuild?.InvokePetHarvest();
					break;
				}
				return true;
			}
		}
		return false;
	}
}
