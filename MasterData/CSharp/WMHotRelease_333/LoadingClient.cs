using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class LoadingClient : HotBehaviour
{
	private GameObject _startTip;

	private const string audioZipMD5CookieKey = "audioZipMD5";

	private Startup _startup;

	private LoadingStaticLib _loadingStaticLib;

	private LoadingAssetbundle _loadingAssetbundle;

	private WwiseDicInit _WwiseDicInit;

	private string _defaultLang;

	private static bool _haveInitSDK;

	private bool appInited;

	private bool _isComplated;

	private float _progress;

	private float _curBaseProgress;

	private float _lastSetBaseProgress;

	public static void Init(Startup startup)
	{
		LoadingClient loadingClient = startup.gameObject.RequireHotComponent<LoadingClient>();
		loadingClient.Begin(startup);
	}

	public void Begin(Startup startup)
	{
		_startup = startup;
		_defaultLang = WMClientLanguage.CurrentLanguage.ToString();
		WMVersionConfig versionCfg = Startup.versionConfig;
		CalculateTotalProgress(LoadingProgressDef.FINISH_DLL_DOWNLOAD, 1f, WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.staticDownloading));
		NetworkStatusManager.inst.InitUI();
		Cookie.InitCookiesPublic();
		_loadingStaticLib = gameObject.RequireHotComponent<LoadingStaticLib>();
		_loadingAssetbundle = gameObject.RequireHotComponent<LoadingAssetbundle>();
		_WwiseDicInit = gameObject.RequireHotComponent<WwiseDicInit>();
		long beginTimeMs = WMUtilTime.TickMS();
		LoadStaticLib(versionCfg.staticLibVersion, versionCfg.staticDownloadUrls, () =>
		{
			NeteaseLog.SendStaticFileMessage(WMUtilTime.TickMS() - beginTimeMs, versionCfg.bundleRemoteUrl);
			if (WMUtilPlatform.OSPlatform != WMOSPlatform.IOS)
			{
				string value = Cookie.GetPublic("bundleVer", string.Empty);
				if (string.IsNullOrEmpty(value))
				{
					WMUtilFile.ResetDir(WMUtilPath.BundleDownloadDir);
				}
				Cookie.SetPublic("bundleVer", versionCfg.bundleVer.ToString());
			}
			DownloadAssetBundle(versionCfg.bundleVer, versionCfg.bundleType, versionCfg.bundleRemoteUrl, () =>
			{
				CalculateTotalProgress(LoadingProgressDef.BEGIN_INIT_RESOURCE, 1f, HotBehaviour.LANG("568"));
				WMResources.Init(versionCfg.bundleType, null);
				CalculateTotalProgress(LoadingProgressDef.BEGIN_INIT_HOTAPP, 1f, HotBehaviour.LANG("568"));
				CalculateTotalProgress(LoadingProgressDef.BEGIN_INIT_WWISE, 1f, HotBehaviour.LANG("568"), animated: true, () =>
				{
					SyncDecompressMap();
					StartCoroutine(AsyncDecompressAudio(WwiseDicInit));
				});
			});
		});
	}

	private void WwiseDicInit()
	{
		_WwiseDicInit.LoadXML(() =>
		{
			_WwiseDicInit.ReadXML();
			CalculateTotalProgress(LoadingProgressDef.LOADING_COMPLETED1, 1f, HotBehaviour.LANG("568"));
			CalculateTotalProgress(LoadingProgressDef.LOADING_COMPLETED2, 1f, HotBehaviour.LANG("396"), animated: true, () =>
			{
				StartCoroutine(WaitGotoLoadScene());
			});
		});
	}

	private IEnumerator AsyncDecompressAudio(CallbackVoid onFinish)
	{
		if (WMUtilPlatform.IsEditor)
		{
			onFinish?.Invoke();
			yield break;
		}
		string text = Application.persistentDataPath + "/WMAssetBundles";
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string[] files = Directory.GetFiles(text, "*.zip");
		if (files.Length == 0)
		{
			Debug.LogError("热更目录没有文件");
		}
		else
		{
			StartDecompressAudio(text);
		}
		onFinish?.Invoke();
	}

	private void StartDecompressAudio(string zipPath)
	{
		string text = null;
		switch (WMUtilPlatform.OSPlatform)
		{
		case WMOSPlatform.ANDROID:
			text = "Android";
			break;
		case WMOSPlatform.IOS:
			text = "iOS";
			break;
		case WMOSPlatform.WIN:
			text = "Windows";
			break;
		}
		List<string> list = new List<string>();
		string outPath = Application.persistentDataPath + "/Audio/" + text;
		List<string> list2 = new List<string>();
		string outPath2 = Application.persistentDataPath + "/Audio/" + text + "/Japanese";
		List<string> zipNameList = new List<string>();
		GetFile(zipPath, list2, list, zipNameList);
		SyncDecompressAudioPathList(list, outPath);
		SyncDecompressAudioPathList(list2, outPath2);
	}

	private void SyncDecompressAudioPathList(List<string> tempPathList, string outPath)
	{
		if (!Directory.Exists(outPath))
		{
			Directory.CreateDirectory(outPath);
		}
		int[] progress = new int[1];
		ulong[] proc = new ulong[1];
		for (int i = 0; i < tempPathList.Count; i++)
		{
			string text = tempPathList.get_Item(i);
			Debug.LogError("tempPathList:" + text);
			string mD5HashFromFileIO = WMUtilFile.GetMD5HashFromFileIO(text);
			string k = tempPathList.get_Item(i) + "ZipKey";
			if (Cookie.ExistPublic(k))
			{
				string text2 = Cookie.GetPublic(k);
				if (text2 == mD5HashFromFileIO)
				{
					continue;
				}
			}
			Cookie.SetPublic(k, mD5HashFromFileIO);
			Debug.LogError("decompress_File:path:" + text + ";outPath:" + outPath);
			int num = lzip.decompress_File(text, outPath, progress, null, proc);
			if (num != 1)
			{
				Debug.Log("errorCode: " + num);
			}
			Debug.LogError("SyncDecompressAudioPathList: 解压完成");
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(outPath);
		int fileCount = GetFileCount(directoryInfo);
		Debug.Log(fileCount + ":" + outPath);
	}

	private IEnumerator CopyAudioStreamToPersistent(string streamingPath, string persistentPath)
	{
		Debug.LogError("开始解析整包bundle_config.json");
		string fullStreamingPath = streamingPath;
		if (LoginHelper.IsApple())
		{
			fullStreamingPath = "file://" + streamingPath;
		}
		UnityWebRequest request = UnityWebRequest.Get(fullStreamingPath + "/bundle_config.json");
		yield return request.SendWebRequest();
		if (!string.IsNullOrEmpty(request.error))
		{
			Debug.LogError("整包bundle_config.json解析失败:" + request.error);
		}
		string fileContent = request.downloadHandler.text;
		BundleDataConfig remoteConfig = BundleDataConfig.FromJson(fileContent);
		List<string> zipNameList = new List<string>();
		Dictionary<string, BundleData> allAudioZip = remoteConfig.BundleDatas;
		foreach (KeyValuePair<string, BundleData> item in allAudioZip)
		{
			string key = item.Key;
			if (key.StartsWith("audioVoice_") || key.StartsWith("audioEffect_"))
			{
				Debug.LogError("audioZip:" + key);
				zipNameList.Add(key);
			}
		}
		for (int i = 0; i < zipNameList.Count; i++)
		{
			UnityWebRequest uwr = UnityWebRequest.Get(streamingPath + "/" + zipNameList.get_Item(i));
			yield return uwr.SendWebRequest();
			if (string.IsNullOrEmpty(uwr.error))
			{
				File.WriteAllBytes(persistentPath + "/" + zipNameList.get_Item(i), uwr.downloadHandler.data);
				yield return new WaitForEndOfFrame();
			}
		}
	}

	private void GetFile(string zipPath, List<string> zipViocePathList, List<string> zipEffectPathList, List<string> zipNameList)
	{
		string[] files = Directory.GetFiles(zipPath);
		foreach (string text in files)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
			if (fileNameWithoutExtension.StartsWith("audioVoice_"))
			{
				Debug.LogError("GetFile:" + fileNameWithoutExtension + ";tempPath:" + text);
				zipViocePathList.Add(text);
				zipNameList.Add(fileNameWithoutExtension);
			}
			else if (fileNameWithoutExtension.StartsWith("audioEffect_"))
			{
				Debug.LogError("GetFile:" + fileNameWithoutExtension + ";tempPath:" + text);
				zipEffectPathList.Add(text);
				zipNameList.Add(fileNameWithoutExtension);
			}
		}
	}

	private void SyncDecompressOtherAB()
	{
		if (WMUtilPlatform.IsEditor)
		{
			return;
		}
		Debug.LogError("开始解压OtherAB");
		int[] progress = new int[1];
		ulong[] proc = new ulong[1];
		string text = Application.persistentDataPath + "/WMAssetBundles/";
		string[] array = null;
		if (!Directory.Exists(text))
		{
			return;
		}
		array = Directory.GetFiles(text, "*.zip");
		if (array.Length == 0)
		{
			return;
		}
		Debug.LogError("解压OtherAB: 获取所有OtherAB的压缩文件");
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (string text2 in array)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text2);
			if (fileNameWithoutExtension.StartsWith("unitspine"))
			{
				list.Add(text2);
				list2.Add(fileNameWithoutExtension);
			}
			else if (fileNameWithoutExtension.StartsWith("cardpaint"))
			{
				list.Add(text2);
				list2.Add(fileNameWithoutExtension);
			}
		}
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		for (int j = 0; j < list.Count; j++)
		{
			string text3 = list.get_Item(j);
			string mD5HashFromFileIO = WMUtilFile.GetMD5HashFromFileIO(text3);
			string k = list2.get_Item(j) + "ZipKey";
			if (Cookie.ExistPublic(k))
			{
				string text4 = Cookie.GetPublic(k);
				if (text4 == mD5HashFromFileIO)
				{
					continue;
				}
			}
			Cookie.SetPublic(k, mD5HashFromFileIO);
			int num = lzip.decompress_File(text3, text, progress, null, proc);
			if (num != 1)
			{
				Debug.LogError("errorCode: " + num);
			}
			Debug.LogError("解压OtherAB: 解压完成");
		}
		Debug.LogError("解压OtherAB: 开始记录ab信息到_abUpdated");
		Dictionary<string, long> dictionary = new Dictionary<string, long>();
		string[] files = Directory.GetFiles(text, "*.ab");
		foreach (string text5 in files)
		{
			string fileName = Path.GetFileName(text5);
			if (fileName.StartsWith("unitspine") && !WMResources.IsUpdated(fileName))
			{
				dictionary.Add(fileName, new FileInfo(text5).Length);
			}
			else if (fileName.StartsWith("cardpaint") && !WMResources.IsUpdated(fileName))
			{
				dictionary.Add(fileName, new FileInfo(text5).Length);
			}
		}
		if (dictionary.Count > 0)
		{
			WMResources.AddUpdated(dictionary);
			Debug.LogError("解压OtherAB: 记录ab信息，数量" + dictionary.Count);
		}
		Debug.LogError("解压OtherAB: 记录ab信息到完成");
	}

	private void SyncDecompressMap()
	{
		if (WMUtilPlatform.IsEditor)
		{
			return;
		}
		Debug.LogError("开始解压地图");
		int[] progress = new int[1];
		ulong[] proc = new ulong[1];
		string text = Application.persistentDataPath + "/WMAssetBundles/";
		string[] array = null;
		if (!Directory.Exists(text))
		{
			return;
		}
		array = Directory.GetFiles(text, "*.zip");
		if (array.Length == 0)
		{
			return;
		}
		int num = 0;
		string[] files = Directory.GetFiles(text, "*.ab");
		foreach (string path in files)
		{
			string fileName = Path.GetFileName(path);
			if (fileName.StartsWith("hot_scenes_map"))
			{
				num++;
			}
			else if (fileName.StartsWith("unity_"))
			{
				num++;
			}
		}
		int num2 = 0;
		bool flag = false;
		try
		{
			string text2 = text + "map_dependengcies.json";
			if (File.Exists(text2))
			{
				Debug.LogError("依赖文件存在");
				string json = WMUtilFile.IOReadUTF8(text2);
				Dictionary<string, object> dictionary = WMJson.Deserialize(json) as Dictionary<string, object>;
				num2 = dictionary.Count;
				if (num == num2)
				{
					string text3 = WMUtilFile.IOReadUTF8(text + "bundle_config.json");
					if (text3 != null)
					{
						BundleDataConfig bundleDataConfig = BundleDataConfig.FromJson(text3);
						foreach (KeyValuePair<string, object> item in dictionary)
						{
							string key = item.Key;
							object value = item.Value;
							List<object> list = value as List<object>;
							string text4 = list.get_Item(0).ToString();
							BundleData bundleDataByName = bundleDataConfig.GetBundleDataByName(key);
							if (bundleDataByName.bundleHash != text4)
							{
								flag = true;
								break;
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
		Debug.LogError(num + ";" + num2);
		bool flag2 = num != num2;
		if (num == 0 || flag)
		{
			flag2 = true;
		}
		Debug.LogError("解压地图: 获取所有地图的压缩文件");
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		foreach (string text5 in array)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text5);
			if (fileNameWithoutExtension.StartsWith("Map"))
			{
				list2.Add(text5);
				list3.Add(fileNameWithoutExtension);
			}
			else if (fileNameWithoutExtension.StartsWith("UnityAB"))
			{
				list2.Add(text5);
				list3.Add(fileNameWithoutExtension);
			}
		}
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		if (flag2)
		{
			for (int k = 0; k < list2.Count; k++)
			{
				string text6 = list2.get_Item(k);
				string mD5HashFromFileIO = WMUtilFile.GetMD5HashFromFileIO(text6);
				string text7 = list3.get_Item(k) + "ZipKey";
				int num3 = lzip.decompress_File(text6, text, progress, null, proc);
				if (num3 != 1)
				{
					Debug.LogError("errorCode: " + num3);
				}
				Debug.LogError("解压地图: 解压完成");
			}
		}
		Debug.LogError("解压地图: 开始记录ab信息到_abUpdated");
		Dictionary<string, long> dictionary2 = new Dictionary<string, long>();
		files = Directory.GetFiles(text, "*.ab");
		foreach (string text8 in files)
		{
			string fileName2 = Path.GetFileName(text8);
			if (fileName2.StartsWith("hot_scenes_map"))
			{
				dictionary2.Add(fileName2, new FileInfo(text8).Length);
			}
			else if (fileName2.StartsWith("unity_"))
			{
				dictionary2.Add(fileName2, new FileInfo(text8).Length);
			}
		}
		if (dictionary2.Count > 0)
		{
			WMResources.AddUpdated(dictionary2);
			Debug.LogError("解压地图: 记录ab信息，数量" + dictionary2.Count);
		}
		Debug.LogError("解压地图: 记录ab信息到完成");
		Debug.LogError("解压地图: 开始解析依赖信息");
		try
		{
			string text9 = text + "map_dependengcies.json";
			if (File.Exists(text9))
			{
				Debug.LogError("依赖文件存在");
				string json2 = WMUtilFile.IOReadUTF8(text9);
				Dictionary<string, object> dictionary3 = WMJson.Deserialize(json2) as Dictionary<string, object>;
				foreach (KeyValuePair<string, object> item2 in dictionary3)
				{
					string key2 = item2.Key;
					List<object> list4 = item2.Value as List<object>;
					List<string> list5 = new List<string>();
					for (int m = 2; m < list4.Count; m++)
					{
						list5.Add(list4.get_Item(m).ToString());
					}
					WMResources.AddDependencies(key2, list5);
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError(ex2.ToString());
		}
		Debug.LogError("解压地图: 解析依赖信息完成");
		Debug.LogError("解压地图完成");
	}

	private int GetFileCount(DirectoryInfo directoryInfo)
	{
		int num = directoryInfo.GetFiles().Length;
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		DirectoryInfo[] array = directories;
		foreach (DirectoryInfo directoryInfo2 in array)
		{
			Debug.LogError(directoryInfo2.FullName);
			num += GetFileCount(directoryInfo2);
		}
		return num;
	}

	private IEnumerator WaitGotoLoadScene()
	{
		yield return new WaitForFixedUpdate();
		_isComplated = true;
		GotoLoadScene();
	}

	private string CheckLanguage(Language language)
	{
		return language switch
		{
			Language.cn => "抱歉，检测到您的设备不满足最低配置要求，无法继续体验游戏。", 
			Language.jp => "申し訳ございません、対応端末の条件を満たしていません。より快適なプレイをお楽しみいただくため、公式サイトで対応端末などの情報をご確認ください。", 
			_ => "Sorry, it is detected that your device does not meet the minimum configuration requirements. You cannot continue to play the game.", 
		};
	}

	private void InitSDK(CallbackVoid callback)
	{
		Debug.Log("step2_InitSDK");
		if (!_haveInitSDK)
		{
			_haveInitSDK = true;
			string uuid = AlertManager.ShowLoading();
			LoginBase.inst.InitSDK((string err, object rst) =>
			{
				AlertManager.HideLoading(uuid);
				if (err != null)
				{
					_haveInitSDK = false;
					Debug.LogError("ERROR：InitSDK处理失败，错误信息：" + err);
					AlertManager.ShowModalWithOnlyOk(WMClientLanguage.GetString("Key147") + err, () =>
					{
						InitSDK(callback);
					}, string.Empty);
				}
				else
				{
					callback();
				}
			});
		}
		else
		{
			callback();
		}
	}

	private void CheckInitHotApp(CallbackVoid callback)
	{
		if (appInited)
		{
			callback();
			return;
		}
		appInited = true;
		HotApp.Init(() =>
		{
			callback();
		});
	}

	public void GotoLoadScene()
	{
		if (!_isComplated)
		{
			return;
		}
		LoginSendMessageNoHot.SendClickStartMessage();
		string uuid = AlertManager.ShowLoading();
		CheckInitHotApp(() =>
		{
			AlertManager.HideLoading(uuid);
			InitSDK(() =>
			{
				WMSceneManager.inst.Forward(Scenes.LoginScene);
			});
		});
	}

	private void OnDestroy()
	{
		if (_startTip != null)
		{
			HotBehaviour.Destroy(_startTip);
		}
	}

	private void LoadStaticLib(int staticLibVersion, string[] staticDownloadUrls, CallBackVoid callback)
	{
		float nextBaseProgress = LoadingProgressDef.FINISH_DOWNLOAD_STATICLIB;
		CalculateTotalProgress(nextBaseProgress, 0f, WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.staticDownloading));
		_loadingStaticLib.Begin(_defaultLang, staticLibVersion, staticDownloadUrls, () =>
		{
			callback();
		}, (float progress) =>
		{
			CalculateTotalProgress(nextBaseProgress, progress, WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.staticDownloading));
		});
	}

	private void DownloadAssetBundle(int bundleVer, WMBundleType bundleType, string bundleRemoteUrl, Action callback)
	{
		WMResources.ClearBundle();
		float nextBaseProgress = LoadingProgressDef.FINISH_DOWNLOAD_AB;
		CalculateTotalProgress(nextBaseProgress, 0f, HotBehaviour.LANG("567"));
		_loadingAssetbundle.Begin(gameObject, _defaultLang, bundleVer, bundleType, bundleRemoteUrl, (string err) =>
		{
			if (!string.IsNullOrEmpty(err))
			{
				Debug.LogError("分包处理失败，2秒后重试，异常信息：" + err);
				StartCoroutine(DelayRetry());
			}
			else
			{
				callback();
			}
		}, (float progress, string speedInfo) =>
		{
			CalculateTotalProgress(nextBaseProgress, progress, speedInfo);
		});
	}

	private IEnumerator DelayHideProgress()
	{
		yield return new WaitForSeconds(0.6f);
		_startup.ProgressBar.gameObject.SetActive(value: false);
		Canvas canvas = transform.GetComponentInParent<Canvas>();
		Vector2 canvasSize = canvas.GetComponent<RectTransform>().sizeDelta;
		_startTip = LogicUtils.AddGameObjectChild(canvas.transform, "Effect/UIEffect/star.prefab", -1, string.Empty);
		float yPos = canvasSize.y * -0.5f + 110f;
		Vector3 pos = _startTip.transform.localPosition;
		_startTip.transform.localPosition = new Vector3(pos.x, yPos, pos.z);
	}

	private IEnumerator DelayRetry()
	{
		yield return new WaitForSeconds(2f);
		Begin(_startup);
	}

	private void CalculateTotalProgress(float nextBaseProgress, float progress, string baseLog = null, bool animated = true, Action onCompleted = null)
	{
		if (_lastSetBaseProgress != nextBaseProgress)
		{
			if (_curBaseProgress != _lastSetBaseProgress)
			{
				_curBaseProgress = _lastSetBaseProgress;
			}
			_lastSetBaseProgress = nextBaseProgress;
		}
		_progress = _curBaseProgress + progress * (nextBaseProgress - _curBaseProgress);
		_startup.SetProgress(_progress, baseLog, animated, onCompleted);
	}
}
