#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Com.CSnapHotfix.Hotfix;
using Com.CSnapHotfix.Subpackage;
using Google.Protobuf;
using Model;
using ProtoCsmsg;
using Sirenix.Utilities;
using UnityEngine;
using cfg.client;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class SubpackageDownloadUnitManager : MonoBehaviour
{
	private Dictionary<string, SubpackageDownloadUnit> _downloadUnits;

	private Dictionary<string, SubpackageDownloadUnitGroup> _downloadUnitGroup;

	private HashSet<string> _tagDic;

	private long totalSize;

	private Dictionary<string, HashSet<string>> allAssets;

	private Dictionary<string, List<string>> allAsset2group;

	private Dictionary<string, HashSet<string>> groupAssets;

	private Dictionary<string, long> groupsSize;

	private LinkedList<string> downloadQueue = new LinkedList<string>();

	private static AssetManagerSetting _assetManagerSetting;

	private bool suspend;

	private Dictionary<int, SubpackageModeInfo> _subpackageModeInfos = new Dictionary<int, SubpackageModeInfo>();

	private Dictionary<string, int> modeInfosConvert = new Dictionary<string, int>();

	private Dictionary<int, string> modesId2Tag = new Dictionary<int, string>();

	private static SubpackageDownloadUnitManager _instance;

	public static SubpackageDownloadUnitManager Instance
	{
		get
		{
			if (_instance == null)
			{
				GameObject gameObject = new GameObject("SubpackageDownloadManager");
				_instance = gameObject.AddComponent<SubpackageDownloadUnitManager>();
				_instance.Init();
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return _instance;
		}
	}

	private static bool IsUseSubpackage()
	{
		if (_assetManagerSetting == null)
		{
			_assetManagerSetting = AssetManagerSetting.LoadSetting();
		}
		if (_assetManagerSetting != null)
		{
			return _assetManagerSetting.IsUseSubpackage();
		}
		return false;
	}

	private void Init()
	{
		if (!IsUseSubpackage())
		{
			return;
		}
		NetManager.Instance.RegisterMessage(typeof(SC_DownloadLobbyRes), On_SC_DownloadLobbyRes);
		NetManager.Instance.RegisterMessage(typeof(SC_GainDownloadAllResReward), On_SC_GainDownloadAllResReward);
		Signals.Get<SubpackageTagCompletedSignal>().AddListener(OnAssetsTagCompletedSignal);
		Signals.Get<SubpackageUnitCompletedSignal>().AddListener(OnUnitCompleted);
		_downloadUnits = new Dictionary<string, SubpackageDownloadUnit>();
		_downloadUnitGroup = new Dictionary<string, SubpackageDownloadUnitGroup>();
		_tagDic = new HashSet<string>();
		_tagDic.AddRange(SubpackageService.Instance.GetAllTags());
		allAssets = new Dictionary<string, HashSet<string>>();
		allAsset2group = new Dictionary<string, List<string>>();
		foreach (SubPackageAllAssets data in PbConfigManager.GetTables().TbSubPackageAllAssets.DataList)
		{
			IEnumerable<SubPackageAssetsGroups> enumerable = PbConfigManager.GetTables().TbSubPackageAssetGroups.DataList.Where((SubPackageAssetsGroups groupdata) => groupdata.IsEnable && groupdata.GroupType == data.GroupsOrType);
			List<string> list = new List<string>();
			foreach (SubPackageAssetsGroups item in enumerable)
			{
				list.Insert(0, item.GroupName);
			}
			allAsset2group.TryAdd(data.PackageName, list);
		}
		CollectPackageAssetGroup();
		foreach (KeyValuePair<string, List<string>> item2 in allAsset2group)
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (string item3 in item2.Value)
			{
				if (groupAssets.ContainsKey(item3))
				{
					hashSet.AddRange(groupAssets.get_Item(item3));
				}
			}
			allAssets.TryAdd(item2.Key, hashSet);
		}
		totalSize = 0L;
		foreach (KeyValuePair<string, HashSet<string>> allAsset in allAssets)
		{
			foreach (string item4 in allAsset.Value)
			{
				totalSize += SubpackageService.Instance.GetChunkSize(item4);
			}
		}
		_subpackageModeInfos.Clear();
		List<GameModeLobby> dataList = PbConfigManager.GetTables().TbGameModeLobby.DataList;
		TbGameModesConfig tbGameModesConfig = PbConfigManager.GetTables().TbGameModesConfig;
		TbBaseSceneConfig tbBaseSceneConfig = PbConfigManager.GetTables().TbBaseSceneConfig;
		foreach (GameModeLobby item5 in dataList)
		{
			if (!_subpackageModeInfos.ContainsKey(item5.Id))
			{
				_subpackageModeInfos.Add(item5.Id, new SubpackageModeInfo());
				Dictionary<string, int> dictionary = modeInfosConvert;
				int id = item5.Id;
				dictionary.TryAdd(id.ToString(), item5.Id);
				foreach (KeyValuePair<int, int> item6 in item5.MapPool)
				{
					int key = item6.Key;
					_subpackageModeInfos.get_Item(item5.Id).AllMaps.Add(key);
					SceneGameModeConfig sceneGameModeConfig = tbGameModesConfig.Get(key);
					if (sceneGameModeConfig == null)
					{
						continue;
					}
					BaseSceneConfig baseSceneConfig = tbBaseSceneConfig.Get(sceneGameModeConfig.IdScene);
					if (baseSceneConfig != null)
					{
						string text = GetTag(baseSceneConfig);
						if (!string.IsNullOrEmpty(text))
						{
							_subpackageModeInfos.get_Item(item5.Id).AllMapsTag.Add(text);
						}
					}
				}
				foreach (int item7 in item5.MinMap)
				{
					_subpackageModeInfos.get_Item(item5.Id).NecessaryMaps.Add(item7);
					SceneGameModeConfig sceneGameModeConfig2 = tbGameModesConfig.Get(item7);
					if (sceneGameModeConfig2 == null)
					{
						continue;
					}
					BaseSceneConfig baseSceneConfig2 = tbBaseSceneConfig.Get(sceneGameModeConfig2.IdScene);
					if (baseSceneConfig2 != null)
					{
						string text2 = GetTag(baseSceneConfig2);
						if (!string.IsNullOrEmpty(text2))
						{
							_subpackageModeInfos.get_Item(item5.Id).NecessaryMapsTag.Add(text2);
						}
					}
				}
			}
			else
			{
				int id = item5.Id;
				Log.Error("data duplicate" + id);
			}
		}
		foreach (SceneGameModeConfig data2 in tbGameModesConfig.DataList)
		{
			BaseSceneConfig baseSceneConfig3 = tbBaseSceneConfig.Get(data2.IdScene);
			if (baseSceneConfig3 != null)
			{
				string value = GetTag(baseSceneConfig3);
				if (!string.IsNullOrEmpty(value))
				{
					modesId2Tag.Add(data2.IdMS, value);
				}
			}
		}
	}

	private void On_SC_GainDownloadAllResReward(IMessage message)
	{
		if (((SC_GainDownloadAllResReward)message).ErrorCode == 0)
		{
			ModelFacade4All.GetModel<ModelDecoration>().SetSubpackageReward();
			MonoSingleton<UIViewManager>.Instance.CloseScreen("SubPackageWindowController");
			Signals.Get<SubpackageRefreshReward>().Dispatch();
		}
	}

	private void On_SC_DownloadLobbyRes(IMessage message)
	{
		SC_DownloadLobbyRes sC_DownloadLobbyRes = (SC_DownloadLobbyRes)message;
		Debug.Log("On_SC_DownloadLobbyRes" + sC_DownloadLobbyRes.NotifyMapId);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SubpackageModeDownloadController", new SubpackageModeDownloadParam(sC_DownloadLobbyRes.LobbyModeId, sC_DownloadLobbyRes.NotifyMapId));
	}

	public List<int> GetNecessaryMaps(int modeId)
	{
		if (_subpackageModeInfos.ContainsKey(modeId))
		{
			return _subpackageModeInfos.get_Item(modeId).NecessaryMaps;
		}
		return null;
	}

	public HashSet<string> GetNecessaryMapsTag(int modeId)
	{
		if (_subpackageModeInfos.ContainsKey(modeId))
		{
			return _subpackageModeInfos.get_Item(modeId).NecessaryMapsTag;
		}
		return null;
	}

	public int GetAlreayDownloadedMapsCount(HashSet<string> tags)
	{
		int num = 0;
		foreach (string tag in tags)
		{
			if (CheckUnitDownload(tag))
			{
				num++;
			}
		}
		return num;
	}

	public int GetNecessaryAlreayDownloadedMapsCount(int modeId)
	{
		if (_subpackageModeInfos.ContainsKey(modeId))
		{
			HashSet<string> necessaryMapsTag = _subpackageModeInfos.get_Item(modeId).NecessaryMapsTag;
			int num = 0;
			{
				foreach (string item in necessaryMapsTag)
				{
					if (CheckUnitDownload(item))
					{
						num++;
					}
				}
				return num;
			}
		}
		return 0;
	}

	public SubpackageDownloadTask GetSubpackageDownloadTask(string tag)
	{
		foreach (KeyValuePair<string, SubpackageDownloadUnit> downloadUnit in _downloadUnits)
		{
			SubpackageDownloadTask subpackageDownloadTask = downloadUnit.Value.GetSubpackageDownloadTask(tag);
			if (subpackageDownloadTask != null)
			{
				return subpackageDownloadTask;
			}
		}
		return null;
	}

	private void OnUnitCompleted(string unitName)
	{
		if (!modeInfosConvert.ContainsKey(unitName))
		{
			return;
		}
		bool flag = false;
		if (!_subpackageModeInfos.ContainsKey(modeInfosConvert.get_Item(unitName)))
		{
			return;
		}
		SubpackageModeInfo infos = _subpackageModeInfos.get_Item(modeInfosConvert.get_Item(unitName));
		foreach (string item in infos.AllMapsTag)
		{
			if (!CheckUnitDownload(item))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		string language = LocalizationManager.Instance.GetLanguage(166705uL);
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(modeInfosConvert.get_Item(unitName));
		if (gameModeLobby == null)
		{
			return;
		}
		language = string.Format(language, LocalizationManager.Instance.GetLanguage((ulong)gameModeLobby.GameModeName.Value));
		if (PlayerPrefsManager.IsTodayNoTips("SubpackageModeDownTip"))
		{
			return;
		}
		MonoSingleton<UIViewManager>.Instance.ShowMessageBox(language, LocalizationManager.Instance.GetLanguage(711uL), 4, () =>
		{
			foreach (string item2 in infos.AllMapsTag)
			{
				if (!CheckUnitDownload(item2))
				{
					DownloadTag(item2);
				}
			}
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(180011uL);
			Instance.SetModeDownloadAllMaps();
		}, null, null, (bool isOn) =>
		{
			Debug.LogError(isOn);
			if (isOn)
			{
				PlayerPrefsManager.SetTodayNoTips("SubpackageModeDownTip");
			}
		}, "", 180009);
	}

	private void OnAssetsTagCompletedSignal(string tag)
	{
		bool flag = false;
		foreach (KeyValuePair<int, string> item in modesId2Tag)
		{
			if (item.Value.Equals(tag))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			SendWaitingDownloadMap();
		}
	}

	public void SendWaitingDownloadMap()
	{
		CS_UpdateUserDownloadMap cS_UpdateUserDownloadMap = GenericPool<CS_UpdateUserDownloadMap>.Get();
		cS_UpdateUserDownloadMap.WaitingDownloadMap.Clear();
		cS_UpdateUserDownloadMap.WaitingDownloadMap.AddRange(Instance.GetWaitingDownloadMap());
		NetManager.Instance.Send(cS_UpdateUserDownloadMap);
	}

	public int[] GetWaitingDownloadMap()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, string> item in modesId2Tag)
		{
			if (!CheckUnitDownload(item.Value))
			{
				list.Add(item.Key);
			}
		}
		return list.ToArray();
	}

	public string GetScenePath(BaseSceneConfig baseSceneConfig)
	{
		string scenePath = baseSceneConfig.ScenePath;
		if (PathMapper.GetCurrentPlatform() == PlatformType.Windows)
		{
			string arg = "Mobile";
			if (baseSceneConfig.HasPCScene)
			{
				arg = "PC";
			}
			return string.Format(scenePath, arg);
		}
		return string.Format(scenePath, "Mobile");
	}

	public string GetTag(BaseSceneConfig baseSceneConfig)
	{
		return AssetBundleManager.GetSubpackageTag(GetScenePath(baseSceneConfig));
	}

	public string GetTagBySceneId(int id)
	{
		if (modesId2Tag.ContainsKey(id))
		{
			return modesId2Tag.get_Item(id);
		}
		return "";
	}

	private void Awake()
	{
		if (IsUseSubpackage())
		{
			HotfixNetworkManager.Instance.RegisterOnNetworkDisconnected(OnNetworkChangeNotReachable);
			HotfixNetworkManager.Instance.RegisterOnNetworkConnectedWiFi(OnNetworkChangeLANorWiFi);
			HotfixNetworkManager.Instance.RegisterOnNetworkConnectedMobile(OnNetworkChangeMobileData);
		}
	}

	private void OnDestroy()
	{
		if (IsUseSubpackage())
		{
			HotfixNetworkManager.Instance.RegisterOnNetworkDisconnected(OnNetworkChangeNotReachable);
			HotfixNetworkManager.Instance.RegisterOnNetworkConnectedWiFi(OnNetworkChangeLANorWiFi);
			HotfixNetworkManager.Instance.RegisterOnNetworkConnectedMobile(OnNetworkChangeMobileData);
		}
	}

	public void AutoDownloadNecessaryModeMaps()
	{
		suspend = false;
		if (!IsUseSubpackage() || !IsCurrentWifiNetwork() || !IsAutoDownloadModeMaps())
		{
			return;
		}
		foreach (KeyValuePair<int, SubpackageModeInfo> subpackageModeInfo in _subpackageModeInfos)
		{
			foreach (string item in subpackageModeInfo.Value.NecessaryMapsTag)
			{
				if (!CheckUnitDownload(item))
				{
					DownloadTag(item);
				}
			}
		}
	}

	public void ValidateSceneDownloaded(string path, Action<bool> callback)
	{
		if (!IsUseSubpackage())
		{
			callback?.Invoke(obj: true);
			return;
		}
		string subpackageTag = AssetBundleManager.GetSubpackageTag(path);
		if (!string.IsNullOrEmpty(subpackageTag))
		{
			if (!CheckUnitDownload(subpackageTag))
			{
				StartCoroutine(_WaitingSceneDownload(subpackageTag, callback));
			}
			else
			{
				callback?.Invoke(obj: true);
			}
		}
		else
		{
			callback?.Invoke(obj: true);
		}
	}

	private IEnumerator _WaitingSceneDownload(string tag, Action<bool> callback)
	{
		if (!CheckUnitDownload(tag))
		{
			suspend = false;
			DownloadTag(tag);
			SubpackageDownloadUnit downloadUnit = GetSubpackageDownloadUnit(tag);
			if (downloadUnit != null)
			{
				while (downloadUnit.GetSubpackageDownloadUnitState() != SubpackageDownloadUnitState.Done)
				{
					yield return null;
				}
				Debug.LogError("downloaded" + tag);
				callback(obj: true);
				yield break;
			}
			callback(obj: true);
		}
		yield return null;
	}

	public void CheckModeMapDownload(int modeId, Action<bool> callback)
	{
		if (!IsUseSubpackage())
		{
			callback?.Invoke(obj: true);
		}
		else if (_ModeMapNeedDownload(modeId))
		{
			if (_subpackageModeInfos.ContainsKey(modeId))
			{
				HashSet<string> hashSet = new HashSet<string>();
				SubpackageModeInfo subpackageModeInfo = _subpackageModeInfos.get_Item(modeId);
				hashSet = ((!IsModeDownloadMinMaps()) ? subpackageModeInfo.AllMapsTag : subpackageModeInfo.NecessaryMapsTag);
				List<string> list = new List<string>();
				foreach (string item in hashSet)
				{
					if (!CheckUnitDownload(item))
					{
						list.Add(item);
					}
				}
				DownloadTag(modeId.ToString(), list);
			}
			callback?.Invoke(obj: true);
		}
		else
		{
			callback?.Invoke(obj: true);
		}
	}

	private bool _ModeMapNeedDownload(int modeId)
	{
		bool result = false;
		if (_subpackageModeInfos.ContainsKey(modeId))
		{
			foreach (string item in _subpackageModeInfos.get_Item(modeId).NecessaryMapsTag)
			{
				if (!CheckUnitDownload(item))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private void Update()
	{
		if (!IsUseSubpackage() || suspend)
		{
			return;
		}
		foreach (KeyValuePair<string, SubpackageDownloadUnit> downloadUnit in _downloadUnits)
		{
			if (downloadUnit.Value.GetSubpackageDownloadUnitState() == SubpackageDownloadUnitState.Start)
			{
				downloadUnit.Value.Update();
				Signals.Get<UpdateAssetsTagDownloadSignal>().Dispatch(downloadUnit.Value.UnitName);
				Signals.Get<UpdateDownloadPackageSignal>().Dispatch(downloadUnit.Value.UnitName);
			}
		}
		if (downloadQueue.Count <= 0)
		{
			return;
		}
		string value = downloadQueue.First.Value;
		if (!_downloadUnits.ContainsKey(value))
		{
			downloadQueue.Remove(value);
			Signals.Get<UpdateDownloadPackageSignal>().Dispatch(value);
			return;
		}
		switch (_downloadUnits.get_Item(value).GetSubpackageDownloadUnitState())
		{
		case SubpackageDownloadUnitState.Delete:
		case SubpackageDownloadUnitState.Done:
			downloadQueue.Remove(value);
			Signals.Get<UpdateDownloadPackageSignal>().Dispatch(value);
			break;
		case SubpackageDownloadUnitState.None:
		case SubpackageDownloadUnitState.Pause:
			_downloadUnits.get_Item(value).Start();
			break;
		}
	}

	public void DownloadPackage(string packageName)
	{
		if (!AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			return;
		}
		SubpackageDownloadUnitGroup downloadUnitGroup = CreateDownloadPackage(packageName);
		if (!IsAllowMobileDataDownload())
		{
			if (MonoSingleton<GuideManager>.Instance.Guiding)
			{
				return;
			}
			if (IsCurrentCarrierDataNetwork())
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageBox(new MessageBoxData(0, 711, 923, () =>
				{
					PlayerPrefs.SetInt(MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_DownLoadNetType), 1);
					List<SubpackageDownloadUnit> downloadUnits3 = downloadUnitGroup.GetDownloadUnits();
					if (downloadUnits3 != null)
					{
						foreach (SubpackageDownloadUnit item in downloadUnits3)
						{
							AddDownloadUnitQueue(item.UnitName);
						}
					}
				}));
				return;
			}
			List<SubpackageDownloadUnit> downloadUnits = downloadUnitGroup.GetDownloadUnits();
			if (downloadUnits == null)
			{
				return;
			}
			{
				foreach (SubpackageDownloadUnit item2 in downloadUnits)
				{
					AddDownloadUnitQueue(item2.UnitName);
				}
				return;
			}
		}
		List<SubpackageDownloadUnit> downloadUnits2 = downloadUnitGroup.GetDownloadUnits();
		if (downloadUnits2 == null)
		{
			return;
		}
		foreach (SubpackageDownloadUnit item3 in downloadUnits2)
		{
			AddDownloadUnitQueue(item3.UnitName);
		}
	}

	public SubpackageDownloadUnit DownloadUnit(string unitName)
	{
		if (groupAssets.ContainsKey(unitName))
		{
			return DownloadTag(unitName, groupAssets.get_Item(unitName).ToList());
		}
		return null;
	}

	public SubpackageDownloadUnit DownloadTag(string unitName, List<string> tags = null, bool add2DownloadQueue = true)
	{
		if (!AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			return null;
		}
		if (!_downloadUnits.ContainsKey(unitName))
		{
			if (tags != null)
			{
				_downloadUnits.TryAdd(unitName, new SubpackageDownloadUnit(unitName, tags));
			}
			else
			{
				_downloadUnits.TryAdd(unitName, new SubpackageDownloadUnit(unitName, new List<string> { unitName }));
			}
		}
		SubpackageDownloadUnit packageUnit = GetSubpackageDownloadUnit(unitName);
		if (packageUnit == null)
		{
			return null;
		}
		if (add2DownloadQueue)
		{
			if (!IsAllowMobileDataDownload())
			{
				if (MonoSingleton<GuideManager>.Instance.Guiding)
				{
					return null;
				}
				if (IsCurrentCarrierDataNetwork())
				{
					MonoSingleton<UIViewManager>.Instance.ShowMessageBox(new MessageBoxData(0, 711, 923, () =>
					{
						PlayerPrefs.SetInt(MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_DownLoadNetType), 1);
						AddDownloadUnitQueue(packageUnit.UnitName);
					}));
				}
				else
				{
					AddDownloadUnitQueue(packageUnit.UnitName);
				}
			}
			else
			{
				AddDownloadUnitQueue(packageUnit.UnitName);
			}
		}
		return packageUnit;
	}

	public bool IsAutoDownloadModeMaps()
	{
		return PlayerPrefs.GetInt(MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoDownloadBaseResources), 1) == 1;
	}

	public bool IsModeDownloadMinMaps()
	{
		return PlayerPrefs.GetInt(MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SubcontractingDownloadType), 0) == 0;
	}

	public void SetModeDownloadAllMaps()
	{
		PlayerPrefs.SetInt(MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SubcontractingDownloadType), 1);
	}

	public bool IsAllowMobileDataDownload()
	{
		return PlayerPrefs.GetInt(MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_DownLoadNetType), 1) == 0;
	}

	public bool IsCurrentWifiNetwork()
	{
		return Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork;
	}

	public bool IsCurrentCarrierDataNetwork()
	{
		return Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork;
	}

	private void AddDownloadUnitQueue(string unitName)
	{
		if (!IsUseSubpackage())
		{
			return;
		}
		foreach (string item in downloadQueue)
		{
			if (_downloadUnits.ContainsKey(item))
			{
				_downloadUnits.get_Item(item).Pause();
			}
		}
		RemoveDownloadUnitQueue(unitName);
		downloadQueue.AddFirst(unitName);
	}

	private void RemoveDownloadUnitQueue(string unitName)
	{
		if (downloadQueue.Contains(unitName))
		{
			downloadQueue.Remove(unitName);
			Signals.Get<UpdateDownloadPackageSignal>().Dispatch(unitName);
		}
	}

	public void Pause(string unitName)
	{
		if (!IsUseSubpackage())
		{
			return;
		}
		if (_downloadUnits.ContainsKey(unitName))
		{
			_downloadUnits.get_Item(unitName).Pause();
			List<string> list = new List<string>();
			foreach (string item in downloadQueue)
			{
				if (_downloadUnits.get_Item(unitName).IsContainTag(item))
				{
					list.Add(item);
				}
			}
			foreach (string item2 in list)
			{
				if (_downloadUnits.ContainsKey(item2))
				{
					_downloadUnits.get_Item(item2).Pause();
				}
				downloadQueue.Remove(item2);
				Signals.Get<UpdateDownloadPackageSignal>().Dispatch(unitName);
			}
		}
		RemoveDownloadUnitQueue(unitName);
	}

	public void PauseCurrentDownload()
	{
		if (!IsUseSubpackage())
		{
			return;
		}
		foreach (KeyValuePair<string, SubpackageDownloadUnit> downloadUnit in _downloadUnits)
		{
			downloadUnit.Value.Pause();
		}
		suspend = true;
	}

	public void ResumeLastDownload()
	{
		if (IsUseSubpackage())
		{
			suspend = false;
		}
	}

	public void StartAllDownload()
	{
		if (!IsUseSubpackage())
		{
			return;
		}
		foreach (KeyValuePair<string, SubpackageDownloadUnit> downloadUnit in _downloadUnits)
		{
			if (downloadUnit.Value.GetSubpackageDownloadUnitState() != SubpackageDownloadUnitState.Done)
			{
				downloadUnit.Value.Start();
			}
		}
	}

	public void PauseAllDownload()
	{
		if (!IsUseSubpackage())
		{
			return;
		}
		foreach (KeyValuePair<string, SubpackageDownloadUnit> downloadUnit in _downloadUnits)
		{
			if (downloadUnit.Value.GetSubpackageDownloadUnitState() != SubpackageDownloadUnitState.Done)
			{
				downloadUnit.Value.Pause();
			}
		}
		suspend = true;
	}

	public static void GetDependents(string tag, ref HashSet<string> tags)
	{
		if (!IsUseSubpackage() || tags.Contains(tag))
		{
			return;
		}
		tags.Add(tag);
		List<string> tagDependents = SubpackageService.Instance.GetTagDependents(tag);
		if (tagDependents == null || tagDependents.Count <= 0)
		{
			return;
		}
		foreach (string item in tagDependents)
		{
			GetDependents(item, ref tags);
		}
	}

	public List<string> GetDownloadNecessaryAssets()
	{
		List<string> allTags = SubpackageService.Instance.GetAllTags();
		List<SubPackageAllAssets> dataList = PbConfigManager.GetTables().TbSubPackageAllAssets.DataList;
		List<string> list = new List<string>();
		foreach (SubPackageAllAssets item in dataList)
		{
			if (!item.IsNecessary)
			{
				continue;
			}
			SubpackageDownloadUnitGroup subpackageDownloadUnitGroup = Instance.CreateDownloadPackage(item.PackageName);
			if (subpackageDownloadUnitGroup == null)
			{
				continue;
			}
			foreach (string tag in subpackageDownloadUnitGroup.GetTags())
			{
				if (allTags.Contains(tag) && !SubpackageService.Instance.CheckSubpackageDownloaded(tag) && !list.Contains(tag))
				{
					list.Add(tag);
				}
			}
		}
		return list;
	}

	public float GetTotalSize()
	{
		if (!IsUseSubpackage())
		{
			return 0f;
		}
		return totalSize;
	}

	public float GetDownloadTotalSize()
	{
		if (!IsUseSubpackage())
		{
			return 0f;
		}
		float num = 0f;
		foreach (KeyValuePair<string, HashSet<string>> allAsset in allAssets)
		{
			foreach (string item in allAsset.Value)
			{
				SubPackageTagStateInfo subpackageChunkDownloadState = SubpackageService.Instance.GetSubpackageChunkDownloadState(item);
				if (subpackageChunkDownloadState == null)
				{
					num += (float)SubpackageService.Instance.GetChunkSize(item);
				}
				else
				{
					num = ((!subpackageChunkDownloadState.IsDownloaded) ? (num + (float)subpackageChunkDownloadState.DownLoadedNumber) : (num + (float)SubpackageService.Instance.GetChunkSize(item)));
				}
			}
		}
		return num;
	}

	public bool HasSubpackageDownloading()
	{
		if (!IsUseSubpackage())
		{
			return false;
		}
		foreach (KeyValuePair<string, SubpackageDownloadUnit> downloadUnit in _downloadUnits)
		{
			if (downloadUnit.Value.GetSubpackageDownloadUnitState() == SubpackageDownloadUnitState.Start)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckAllAssetDownloaded()
	{
		if (!IsUseSubpackage())
		{
			return true;
		}
		foreach (KeyValuePair<string, HashSet<string>> allAsset in allAssets)
		{
			foreach (string item in allAsset.Value)
			{
				SubPackageTagStateInfo subpackageChunkDownloadState = SubpackageService.Instance.GetSubpackageChunkDownloadState(item);
				if (subpackageChunkDownloadState != null && !subpackageChunkDownloadState.IsDownloaded)
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool IsInDownloadQueue(string unitName)
	{
		if (downloadQueue.Contains(unitName))
		{
			return true;
		}
		return false;
	}

	public SubpackageDownloadUnitState GetTempDownloadState(string unitName)
	{
		SubpackageDownloadUnit subpackageDownloadUnit = GetSubpackageDownloadUnit(unitName);
		foreach (KeyValuePair<string, SubpackageDownloadUnit> downloadUnit in _downloadUnits)
		{
			if (subpackageDownloadUnit.IsContainTag(downloadUnit.Key) && _downloadUnits.get_Item(downloadUnit.Key).GetSubpackageDownloadUnitState() == SubpackageDownloadUnitState.Start)
			{
				return SubpackageDownloadUnitState.Start;
			}
		}
		return subpackageDownloadUnit.GetSubpackageDownloadUnitState();
	}

	public SubpackageDownloadUnitGroup GetSubpackageDownloadUnitGroup(string unitName)
	{
		if (!IsUseSubpackage())
		{
			return null;
		}
		if (_downloadUnitGroup.ContainsKey(unitName))
		{
			return _downloadUnitGroup.get_Item(unitName);
		}
		return null;
	}

	public SubpackageDownloadUnit GetSubpackageDownloadUnit(string unitName)
	{
		if (!IsUseSubpackage())
		{
			return null;
		}
		if (_downloadUnits.ContainsKey(unitName))
		{
			return _downloadUnits.get_Item(unitName);
		}
		return null;
	}

	public void CollectPackageAssetGroup()
	{
		groupAssets = new Dictionary<string, HashSet<string>>();
		groupsSize = new Dictionary<string, long>();
		foreach (SubPackageAssetsGroups t in PbConfigManager.GetTables().TbSubPackageAssetGroups.DataList.Where((SubPackageAssetsGroups data) => data.IsEnable))
		{
			List<SubPackageTags> list = PbConfigManager.GetTables().TbSubPackageTags.DataList.Where((SubPackageTags data) => (t.GroupName.Equals(data.Group) && t.IsEnable) ? true : false).ToList();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (SubPackageTags item in list)
			{
				if (_tagDic.Contains(item.Tag))
				{
					hashSet.Add(item.Tag);
					HashSet<string> tags = new HashSet<string>();
					GetDependents(item.Tag, ref tags);
					if (tags != null && tags.Count > 0)
					{
						hashSet.AddRange(tags);
					}
				}
			}
			groupAssets.TryAdd(t.GroupName, hashSet);
			long num = 0L;
			foreach (string item2 in hashSet)
			{
				num += SubpackageService.Instance.GetChunkSize(item2);
			}
			groupsSize.TryAdd(t.GroupName, num);
		}
	}

	public static List<string> CollectPackageTags(string packageName)
	{
		if (!IsUseSubpackage())
		{
			return null;
		}
		List<SubPackageAllAssets> packagesTable = PbConfigManager.GetTables().TbSubPackageAllAssets.DataList.Where((SubPackageAllAssets package) => package.IsEnable && package.PackageName.Equals(packageName)).ToList();
		List<SubPackageAssetsGroups> group = PbConfigManager.GetTables().TbSubPackageAssetGroups.DataList.Where((SubPackageAssetsGroups data) =>
		{
			foreach (SubPackageAllAssets item in packagesTable)
			{
				if (item.GroupsOrType.Equals(data.GroupType) && item.IsEnable)
				{
					return true;
				}
			}
			return false;
		}).ToList();
		List<SubPackageTags> list = PbConfigManager.GetTables().TbSubPackageTags.DataList.Where((SubPackageTags data) =>
		{
			foreach (SubPackageAssetsGroups item2 in group)
			{
				if (item2.GroupName.Equals(data.Group) && item2.IsEnable)
				{
					return true;
				}
			}
			return false;
		}).ToList();
		List<string> list2 = new List<string>();
		foreach (SubPackageTags item3 in list)
		{
			list2.Add(item3.Tag);
		}
		return list2;
	}

	public List<string> GetAllAsset2Group(string packageName)
	{
		if (!allAsset2group.ContainsKey(packageName))
		{
			return null;
		}
		return allAsset2group.get_Item(packageName);
	}

	public SubpackageDownloadUnitGroup CreateDownloadPackage(string packageName)
	{
		if (!IsUseSubpackage())
		{
			return null;
		}
		if (!allAsset2group.ContainsKey(packageName))
		{
			return null;
		}
		if (_downloadUnitGroup.ContainsKey(packageName))
		{
			return _downloadUnitGroup.get_Item(packageName);
		}
		List<string> list = allAsset2group.get_Item(packageName);
		List<SubpackageDownloadUnit> list2 = new List<SubpackageDownloadUnit>();
		foreach (string item in list)
		{
			if (!_downloadUnits.ContainsKey(item))
			{
				SubpackageDownloadUnit value = new SubpackageDownloadUnit(item, groupAssets.get_Item(item).ToList());
				_downloadUnits.TryAdd(item, value);
			}
			list2.Add(_downloadUnits.get_Item(item));
		}
		SubpackageDownloadUnitGroup subpackageDownloadUnitGroup = new SubpackageDownloadUnitGroup(packageName, list2);
		_downloadUnitGroup.TryAdd(packageName, subpackageDownloadUnitGroup);
		return subpackageDownloadUnitGroup;
	}

	public bool CheckGroupIsDownloaded(string groupName)
	{
		if (!IsUseSubpackage())
		{
			return true;
		}
		foreach (string item in groupAssets.get_Item(groupName))
		{
			if (!CheckUnitDownload(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckPackageIsDownloaded(string packageName)
	{
		if (!IsUseSubpackage())
		{
			return true;
		}
		foreach (string item in allAssets.get_Item(packageName))
		{
			if (!CheckUnitDownload(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckUnitDownload(string tag)
	{
		if (!IsUseSubpackage())
		{
			return true;
		}
		if (!_tagDic.Contains(tag))
		{
			return true;
		}
		if (!SubpackageService.Instance.CheckSubpackageDownloaded(tag))
		{
			return false;
		}
		List<string> tagDependents = SubpackageService.Instance.GetTagDependents(tag);
		if (tagDependents != null && tagDependents.Count > 0)
		{
			foreach (string item in tagDependents)
			{
				if (!SubpackageService.Instance.CheckSubpackageDownloaded(item))
				{
					return false;
				}
			}
		}
		return true;
	}

	private void OnNetworkChangeNotReachable()
	{
		if (!IsUseSubpackage() || _downloadUnits.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, SubpackageDownloadUnit> downloadUnit in _downloadUnits)
		{
			downloadUnit.Value.Pause();
		}
	}

	private void OnNetworkChangeMobileData()
	{
		if (!IsUseSubpackage() || _downloadUnits.Count <= 0 || IsAllowMobileDataDownload())
		{
			return;
		}
		foreach (KeyValuePair<string, SubpackageDownloadUnit> downloadUnit in _downloadUnits)
		{
			downloadUnit.Value.Pause();
		}
		Signals.Get<NetWorkStatusChangeSignal>().Dispatch(NetworkReachability.ReachableViaCarrierDataNetwork);
	}

	private void OnNetworkChangeLANorWiFi()
	{
		if (IsUseSubpackage())
		{
			_ = _downloadUnits.Count;
			_ = 0;
		}
	}
}
