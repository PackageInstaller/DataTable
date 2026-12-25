using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.ConfigData;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Tools;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using Google.Protobuf;
using UnityEngine;

namespace BlackJack.ProjectU;

public class ProjectUGameManager : GameManager
{
	private const int UploadClientLogDaysThree = 3;

	private const int UploadClientLogDaysTen = 10;

	private const float HoursPerDay = 24f;

	private bool m_isReloadingConfigDataForGM;

	public new PlayerContextBase PlayerContext
	{
		get
		{
			if (m_playerContext == null)
			{
				m_playerContext = new ProjectUPlayerContext();
			}
			return m_playerContext;
		}
	}

	public override bool Initlize()
	{
		GameManager.m_deviceMemory = GameManager.GetDeviceLimitMemory();
		Singleton<TickManager>.CreateInstance();
		Singleton<TimerManager>.CreateInstance();
		Singleton<TimeScaleManager>.CreateInstance();
		bool flag = base.Initlize();
		if (GameClientSetting.AudioSetting.EnableCRI)
		{
			AudioManager4CRI.Instance.SetCRIProvider(new CRIProvider());
		}
		if (m_gameClientSetting.AudioSetting.EnableWwise)
		{
			AudioManager4Wwise.Instance.SetProvider(new WwiseProvider());
		}
		if (flag)
		{
			flag = InitializeResourceSetting();
		}
		LogDeviceInfo();
		return flag;
	}

	public override void OnApplicationQuit()
	{
		if (m_networkClient != null)
		{
			Debug.Log("OnAppliactionQuit m_networkClient.Close");
			m_networkClient.Disconnect();
			m_networkClient.Close();
		}
		base.OnApplicationQuit();
	}

	public override bool InitGameNetworkClient()
	{
		TypeDNName p = new TypeDNName("Assembly-CSharp@BlackJack.ProjectU.PlayerContext.ProjectUPlayerContextWrapper");
		object obj = ClassLoader.Instance.CreateInstance(p, GameManager.Instance.PlayerContext);
		TypeDNName p2 = new TypeDNName("Assembly-CSharp@BlackJack.ProjectU.LibClient.ClientFactory");
		object obj2 = ClassLoader.Instance.LoadType(p2).InvokeMember("CreateClient", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[2]
		{
			obj,
			new Func<Stream, Type, int, object>(DeserializeProtoBufMessage)
		});
		TypeDNName p3 = new TypeDNName("Assembly-CSharp@BlackJack.ProjectU.PlayerContext.NetWorkClient");
		m_networkClient = ClassLoader.Instance.CreateInstance(p3, obj2) as IPlayerContextNetworkClient;
		return true;
	}

	public override bool InitPlayerContext()
	{
		TypeDNName p = new TypeDNName("Assembly-CSharp@BlackJack.ProjectU.PlayerContext.ProjectUPlayerContext");
		m_playerContext = ClassLoader.Instance.CreateInstance(p) as PlayerContextBase;
		return true;
	}

	public override void Return2Login(bool p1)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.Stop();
		}
		if (Singleton<BattleSceneManager>.HasInstance)
		{
			Singleton<BattleSceneManager>.Instance.Stop();
		}
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.FlushPlayerContextPersistenceData();
		}
		Singleton<HappeningManager>.DestroyInstance();
		Singleton<GuideManager>.DestroyInstance();
		Singleton<RedPointListener>.DestroyInstance();
		Singleton<RedPointSystem>.DestroyInstance();
		MessageBox.ResetConfirmMask();
		Singleton<TimeScaleManager>.Instance.ResetStaticTimeScale(ETimeScaleId.Global);
		MonoSingleton<CharacterPrefabPoolManager>.DestroyInstance();
		LoadingUITask.StopLoadingUITask();
		base.Return2Login(p1);
		ResourceManager.Instance.UnloadAllBundle("ProjectuGameManager.Return2Login");
		ResourceManager.Instance.UnloadUnusedResourceAll();
	}

	public override void Clear4Return2Login(bool p1)
	{
		if (GameStaticVar.gamePlayer != null)
		{
			GameStaticVar.playerContext.FlushPlayerContextPersistenceData();
		}
		base.Clear4Return2Login(p1);
	}

	protected override bool OnLoadConfigDataEnd(Action<bool> p1)
	{
		InitializeLoadedConfigData(p1: false);
		return false;
	}

	public bool ReloadConfigDataForGM(Action<bool> p1, out int p2)
	{
		p2 = 0;
		if (m_isReloadingConfigDataForGM)
		{
			Debug.LogWarning("ReloadConfigDataForGM is already running");
			return false;
		}
		if (m_state != GMState.InitGraphSettingEnd)
		{
			Debug.LogError("ReloadConfigDataForGM fail GameManager not ready");
			return false;
		}
		if (m_resourceManager.State != ResourceManager.RMState.AssetBundleManifestLoadEnd)
		{
			Debug.LogError("ReloadConfigDataForGM fail ResourceManager not ready");
			return false;
		}
		ClientConfigDataLoaderBase newConfigDataLoader = m_classLoader.CreateInstance(new TypeDNName(m_gameClientSetting.ConfigDataSetting.ConfigDataLoaderTypeDNName), true) as ClientConfigDataLoaderBase;
		if (newConfigDataLoader == null)
		{
			Debug.LogError("ReloadConfigDataForGM fail can not CreateInstance for m_configDataLoader");
			return false;
		}
		ClientConfigDataLoaderBase oldConfigDataLoader = m_configDataLoader;
		StringTableManagerBase oldStringTableManager = m_stringTableManager;
		m_isReloadingConfigDataForGM = true;
		newConfigDataLoader.ConfigDataAssetAllowNull = m_gameClientSetting.ConfigDataSetting.ConfigDataAssetAllowNullSetting;
		bool flag = newConfigDataLoader.StartInitializeFromAsset((bool flag2) =>
		{
			if (!flag2)
			{
				FinishReloadConfigDataForGM(p1, p2: false);
			}
			else
			{
				m_configDataLoader = newConfigDataLoader;
				if (!InitStringTableManager((bool flag3) =>
				{
					if (!flag3)
					{
						RestoreConfigDataForGM(oldConfigDataLoader, oldStringTableManager);
						FinishReloadConfigDataForGM(p1, p2: false);
						return;
					}
					try
					{
						InitializeLoadedConfigData(p1: true);
						FinishReloadConfigDataForGM(p1, p2: true);
					}
					catch (Exception ex)
					{
						Debug.LogError(ex);
						RestoreConfigDataForGM(oldConfigDataLoader, oldStringTableManager);
						FinishReloadConfigDataForGM(p1, p2: false);
					}
				}))
				{
					RestoreConfigDataForGM(oldConfigDataLoader, oldStringTableManager);
					FinishReloadConfigDataForGM(p1, p2: false);
				}
			}
		}, out p2);
		if (!flag)
		{
			m_isReloadingConfigDataForGM = false;
		}
		return flag;
	}

	private void InitializeLoadedConfigData(bool p1)
	{
		if (p1)
		{
			BlackJack.ConfigData.ConfigDataLoader.ReplaceForDebug((IConfigDataLoader)ConfigDataLoader);
			ClearConfigDataCacheForGM();
		}
		else
		{
			BlackJack.ConfigData.ConfigDataLoader.Init((IConfigDataLoader)ConfigDataLoader);
		}
		ConfigDataHelper._0024shb(GameManager.Instance.ConfigDataLoader as IConfigDataLoader, GameManager.Instance.StringTableManager as IStringTableProvider);
		((ClientConfigDataLoader)ConfigDataLoader).UtilityInitialize();
		ConfigDataBattleMapLoader.Init(m_gameClientSetting.ConfigDataSetting.ConfigDataAssetTargeRoot + "/Bin");
	}

	private void ClearConfigDataCacheForGM()
	{
		ConfigDataPreInitStaticCacheCleaner.ClearConfigDataCacheForGM();
		ConfigDataExtensions.ClearConfigDataCacheForGM();
		SoulUIUtil.ClearConfigDataCacheForGM();
		YunShanUIUtility.ClearConfigDataCacheForGM();
		PeakArenaUIController.ClearConfigDataCacheForGM();
		SystemUtility.ClearConfigDataCacheForGM();
	}

	private void RestoreConfigDataForGM(ClientConfigDataLoaderBase p1, StringTableManagerBase p2)
	{
		m_configDataLoader = p1;
		m_stringTableManager = p2;
		if (p1 != null)
		{
			BlackJack.ConfigData.ConfigDataLoader.ReplaceForDebug((IConfigDataLoader)p1);
			ConfigDataHelper._0024shb(p1 as IConfigDataLoader, p2 as IStringTableProvider);
			ConfigDataBattleMapLoader.Init(m_gameClientSetting.ConfigDataSetting.ConfigDataAssetTargeRoot + "/Bin");
		}
	}

	private void FinishReloadConfigDataForGM(Action<bool> p1, bool p2)
	{
		m_isReloadingConfigDataForGM = false;
		p1?.Invoke(p2);
	}

	public override void Tick()
	{
		Singleton<TickManager>.Instance.Tick(Time.deltaTime);
		base.Tick();
		BattleLogManager.Instance.Tick();
	}

	public override void Clear4Relogin()
	{
		Debug.Log("ProjectUGameManager -- Clear4Relogin");
	}

	private object DeserializeProtoBufMessage(Stream p1, Type p2, int p3)
	{
		TimerHelper.Start();
		object obj = Activator.CreateInstance(p2);
		((IMessage)obj).MergeFrom(p1);
		TimerHelper.Stop("@@@DeserializeProtoBufMessage", p2: true, 50.0);
		return obj;
	}

	public override bool InitGraphSetting(Action<bool> p1)
	{
		return base.InitGraphSetting(p1);
	}

	private bool InitializeResourceSetting()
	{
		return true;
	}

	protected override string GetUploadFileServerSaveName(string p1, bool p2 = false)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		string p3 = null;
		if (projectUPlayerContext != null)
		{
			if (!p2)
			{
				p3 = projectUPlayerContext.GamePlayer._0024qkD();
			}
			return HttpUtil.GetUploadFileServerSaveName(Application.platform, Application.version, projectUPlayerContext.GetClientVersion(), "", projectUPlayerContext.ServerId, "", p3, p1);
		}
		if (Singleton<SDKProxy>.Instance.IsInit)
		{
			if (!p2)
			{
				p3 = Singleton<SDKProxy>.Instance.UserId;
			}
			return HttpUtil.GetUploadFileServerSaveName(Application.platform, Application.version, "-1", "", "login", "", p3, p1);
		}
		return HttpUtil.GetUploadFileServerSaveName(Application.platform, Application.version, "-1", "", "-1", "", "-1", p1);
	}

	protected override string GetClientLogUploadUrl()
	{
		if (string.IsNullOrEmpty(m_gameClientSetting.UpLoadSetting.UploadUrl))
		{
			return Singleton<ServerSettingManager>.Instance.GetServerSettingInfoValue(Singleton<ServerSettingManager>.Instance.UploadLogUrl);
		}
		return m_gameClientSetting.UpLoadSetting.UploadUrl;
	}

	private void LogDeviceInfo()
	{
		Debug.Log($"Android Model:  {SystemInfo.deviceModel}");
		Debug.Log($"Android GPU:  {SystemInfo.graphicsDeviceName}");
		Debug.Log($"Android CPU Count:  {SystemInfo.processorCount}");
		Debug.Log($"Android CPU Freq:  {SystemInfo.processorFrequency}");
		Debug.Log($"Android Memory:  {SystemInfo.systemMemorySize}");
	}

	public override IEnumerator UploadClientLogFile(Action<bool> p1, string p2 = "")
	{
		yield return UploadClientLogFileWithLimitHours(p1, p2, m_gameClientSetting.UpLoadSetting.LimintHours, p4: false);
	}

	public IEnumerator UploadClientLogFileByDays(Action<bool> p1, int p2, string p3 = "")
	{
		if (!TryGetUploadLogLimitHours(p2, out var p4))
		{
			p1?.Invoke(obj: false);
		}
		else
		{
			yield return UploadClientLogFileWithLimitHours(p1, p3, p4, p4: true);
		}
	}

	private IEnumerator UploadClientLogFileWithLimitHours(Action<bool> p1, string p2, float p3, bool p4)
	{
		if (m_gameClientSetting == null)
		{
			Debug.LogError("UploadClientLogFile::m_gameClientSetting == null");
			p1?.Invoke(obj: false);
			yield break;
		}
		string uploadUrl = GetClientLogUploadUrl();
		if (string.IsNullOrEmpty(uploadUrl))
		{
			Debug.LogError("UploadClientLogFile::uploadUrl == NullOrEmpty");
			p1?.Invoke(obj: false);
			yield break;
		}
		DateTime currTime = DateTime.Now;
		DateTime minLogTime = DateTime.MinValue;
		if (p3 != 0f)
		{
			minLogTime = currTime.AddHours(0f - p3);
		}
		string logPath = GetFileLogPath();
		Debug.Log(string.Format("上传日志: 日志路径-{0}，上传路径-{1}，上传时间段-{2}小时内,\n 额外上传描述-{3}", logPath, uploadUrl, (p3 == 0f) ? "所有" : p3.ToString(), string.IsNullOrEmpty(p2) ? "无" : p2));
		string tempFilePath = Path.Combine(logPath, "temp");
		if (File.Exists(tempFilePath))
		{
			File.Delete(tempFilePath);
		}
		List<FileInfo> list = new List<FileInfo>();
		string[] files = Directory.GetFiles(logPath, "Log*.txt");
		for (int i = 0; i < files.Length; i++)
		{
			FileInfo fileInfo = new FileInfo(files[i]);
			if (!(fileInfo.LastWriteTime < minLogTime))
			{
				list.Add(fileInfo);
			}
		}
		list.Sort(FileInfoComparer);
		foreach (FileInfo item in list)
		{
			File.Copy(item.FullName, tempFilePath);
			bool uploadLogResult = false;
			yield return HttpUtil.UploadFileToHttp(tempFilePath, uploadUrl, GetUploadFileServerSaveName(item.Name), (bool flag) =>
			{
				uploadLogResult = flag;
			});
			File.Delete(tempFilePath);
			if (uploadLogResult)
			{
				try
				{
					File.Delete(item.FullName);
				}
				catch (Exception arg)
				{
					Debug.Log(string.Format("{0} : {1}", "GameManager.UploadClientLogFile", arg));
				}
			}
		}
		if (!string.IsNullOrEmpty(p2))
		{
			string text = string.Format("BugDesc{0}.txt", currTime.ToString("yyyy_MMdd_HHmm_ss"));
			string bugDescFilePath = Path.Combine(logPath, text);
			File.WriteAllText(bugDescFilePath, p2);
			yield return HttpUtil.UploadFileToHttp(bugDescFilePath, uploadUrl, GetUploadFileServerSaveName(text), (bool flag) =>
			{
			});
			File.Delete(bugDescFilePath);
		}
		bool result = true;
		new Dictionary<string, string>();
		Dictionary<string, string> dictionary = ((!p4) ? BattleLocalManager.Instance.GetNearestFilePathList(10) : BattleLocalManager.Instance.GetFilePathListByMinTime(minLogTime));
		foreach (KeyValuePair<string, string> item2 in dictionary)
		{
			yield return HttpUtil.UploadFileToHttp(item2.Value, uploadUrl, GetUploadFileServerSaveName(item2.Key, p2: true), (bool flag) =>
			{
				result &= flag;
			});
			Debug.Log(string.Format("{0} : {1}", "GameManager.UploadBattleLocalFile", item2.Key));
		}
		if (BattleLogManager.Instance.TryGetNearestLogPath(out var p5, out var p6))
		{
			string p7 = p5;
			yield return HttpUtil.UploadFileToHttp(p6, uploadUrl, GetUploadFileServerSaveName(p7, p2: true), (bool flag) =>
			{
				result &= flag;
			});
		}
		p1?.Invoke(result);
	}

	private bool TryGetUploadLogLimitHours(int p1, out float p2)
	{
		if (p1 == 3 || p1 == 10)
		{
			p2 = (float)p1 * 24f;
			return true;
		}
		Debug.LogError($"UploadClientLogFileByDays invalid uploadDays: {p1}");
		p2 = 0f;
		return false;
	}
}
