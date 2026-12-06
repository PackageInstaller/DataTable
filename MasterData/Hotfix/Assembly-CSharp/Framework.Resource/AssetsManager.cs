using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;
using UnityEngine.Networking;

namespace Framework.Resource;

public class AssetsManager : IDisposable
{
	private bool _needRestart;

	private const string CACHE = "Cache";

	private const string BUNDLE = "Bundle";

	private const string RESBUNDLEINFO = "ResBundleInfo.json";

	private ResBundleInfo _pkgBi;

	private ResBundleInfo _info;

	private bool _dirtyInfo;

	private ResDefault _resDefault = new ResDefault();

	private Dictionary<string, ResBundle> _soloFileBundles = new Dictionary<string, ResBundle>();

	private Dictionary<string, ResBundle> _multiFilesBundles = new Dictionary<string, ResBundle>();

	private List<string> _downloadingCachedFiles = new List<string>();

	private Dictionary<string, Texture2D> _cacheTexture2Ds = new Dictionary<string, Texture2D>();

	private List<string> _multiFilesBundleKeys = new List<string>();

	public bool NeedRestartGame => _needRestart;

	public void SaveInfo()
	{
		if (_dirtyInfo)
		{
			File.WriteAllText(GetLocalBundlePath() + "/ResBundleInfo.json", JsonUtility.ToJson(_info));
			_dirtyInfo = false;
		}
	}

	public void Dispose()
	{
		foreach (KeyValuePair<string, ResBundle> soloFileBundle in _soloFileBundles)
		{
			soloFileBundle.Value.DisposeAll(unloadAllLoadedObjects: true);
		}
		_soloFileBundles.Clear();
		foreach (KeyValuePair<string, ResBundle> multiFilesBundle in _multiFilesBundles)
		{
			multiFilesBundle.Value.DisposeAll(unloadAllLoadedObjects: true);
		}
		_multiFilesBundles.Clear();
		_multiFilesBundleKeys.Clear();
	}

	public void UnloadUnusedResBundles()
	{
		foreach (KeyValuePair<string, ResBundle> soloFileBundle in _soloFileBundles)
		{
			soloFileBundle.Value.CheckUnload();
		}
		foreach (KeyValuePair<string, ResBundle> multiFilesBundle in _multiFilesBundles)
		{
			multiFilesBundle.Value.CheckUnload();
		}
	}

	public IEnumerator Init()
	{
		_needRestart = false;
		Singleton<PlayerDataCacheManager>.Get().Init();
		CheckAndClearLocalCache();
		string srcPath = "envtype.txt";
		yield return GameMain.RunTask(Task_ExtractTextFromPackage(srcPath, (string s) =>
		{
			if (!string.IsNullOrEmpty(s))
			{
				Enum.TryParse<EnvInfo.Type>(s, ignoreCase: true, out var result);
				MonoSingleton<VGMain>.Get().EnvType = result;
			}
			else
			{
				Debug.LogError("load envtype fail");
			}
		}));
		_info = GetLocalBundleInfo();
		CheckLocalBundle();
		_pkgBi = new ResBundleInfo
		{
			version = string.Empty,
			gameVer = string.Empty,
			main = new ResBundle[0],
			video = new ResBundle[0],
			audio = new ResBundle[0],
			data = new ResBundle[0],
			dhao = new ResBundle[0]
		};
		yield return GameMain.RunTask(Task_ExtractTextFromPackage("Bundle/ResBundleInfo.json", (string s) =>
		{
			if (!string.IsNullOrEmpty(s))
			{
				JsonUtility.FromJsonOverwrite(s, _pkgBi);
			}
		}));
		CheckPackageBundle(_pkgBi);
		UpdateResBundles();
	}

	private void CheckLocalBundle()
	{
		UnityEngine.Debug.Log("[AssetsManager] CheckLocalBundle...");
		string localBundlePath = GetLocalBundlePath();
		string[] files = Directory.GetFiles(localBundlePath, "*", SearchOption.AllDirectories);
		Dictionary<string, long> dictionary = new Dictionary<string, long>();
		string[] array = files;
		foreach (string obj in array)
		{
			FileInfo fileInfo = new FileInfo(obj);
			string key = obj.Replace("\\", "/").Replace(localBundlePath + "/", "");
			dictionary.Add(key, fileInfo.Length);
		}
		List<ResBundle> list = new List<ResBundle>();
		ResBundle[][] array2 = new ResBundle[5][] { _info.main, _info.audio, _info.data, _info.video, _info.dhao };
		foreach (ResBundle[] array3 in array2)
		{
			foreach (ResBundle resBundle in array3)
			{
				if (!resBundle.inPackage && (!dictionary.ContainsKey(resBundle.path) || dictionary.get_Item(resBundle.path) != resBundle.length))
				{
					list.Add(resBundle);
				}
			}
		}
		if (list.Count > 0)
		{
			_info.version += "!";
		}
		DeleteResBundle(list);
		SaveInfo();
	}

	private void CheckPackageBundle(ResBundleInfo pkgBi)
	{
		UnityEngine.Debug.Log("[AssetsManager] CheckPackageBundle...");
		new List<ResBundle>();
		List<ResBundle> list = new List<ResBundle>();
		if (pkgBi.gameVer != _info.gameVer)
		{
			string localBundlePath = GetLocalBundlePath();
			if (Directory.Exists(localBundlePath))
			{
				try
				{
					Directory.Delete(localBundlePath, recursive: true);
				}
				catch (Exception ex)
				{
					Debug.LogError("[AssetsManager] Clear local bundles failed: " + ex.Message);
				}
				if (!Directory.Exists(localBundlePath))
				{
					Directory.CreateDirectory(localBundlePath);
				}
			}
			_info = new ResBundleInfo
			{
				version = "!" + pkgBi.version,
				gameVer = pkgBi.gameVer,
				main = new ResBundle[0],
				video = new ResBundle[0],
				audio = new ResBundle[0],
				data = new ResBundle[0],
				dhao = new ResBundle[0],
				Uri = localBundlePath
			};
			List<ResBundle> list2 = new List<ResBundle>();
			list2.AddRange(pkgBi.main);
			list2.AddRange(pkgBi.video);
			list2.AddRange(pkgBi.audio);
			list2.AddRange(pkgBi.data);
			list2.AddRange(pkgBi.dhao);
			foreach (ResBundle item in list2)
			{
				OverwriteResBundle(item);
			}
			_dirtyInfo = true;
			SaveInfo();
			_needRestart = false;
		}
		list.Clear();
		list.AddRange(_info.main);
		list.AddRange(_info.audio);
		list.AddRange(_info.data);
		list.AddRange(_info.video);
		list.AddRange(_info.dhao);
		foreach (ResBundle item2 in list)
		{
			if (!item2.inPackage)
			{
				continue;
			}
			string text = _info.Uri + "/" + item2.path;
			try
			{
				if (File.Exists(text))
				{
					File.Delete(text);
					UnityEngine.Debug.LogWarning("Delete bundle: " + text);
				}
			}
			catch (Exception ex2)
			{
				Debug.LogError("Delete bundle " + text + " failed: " + ex2.Message);
			}
		}
	}

	private void OverwriteResBundle(ResBundle rb)
	{
		switch (rb.path.Substring(0, rb.path.IndexOf('/')).ToLower())
		{
		case "main":
		{
			ResBundle[] arr5 = _info.main;
			OverwriteOrAdd(ref arr5, rb);
			_info.main = arr5;
			break;
		}
		case "video":
		{
			ResBundle[] arr4 = _info.video;
			OverwriteOrAdd(ref arr4, rb);
			_info.video = arr4;
			break;
		}
		case "audio":
		{
			ResBundle[] arr3 = _info.audio;
			OverwriteOrAdd(ref arr3, rb);
			_info.audio = arr3;
			break;
		}
		case "data":
		{
			ResBundle[] arr2 = _info.data;
			OverwriteOrAdd(ref arr2, rb);
			_info.data = arr2;
			break;
		}
		case "dhao":
		{
			ResBundle[] arr = _info.dhao;
			OverwriteOrAdd(ref arr, rb);
			_info.dhao = arr;
			_needRestart = rb.name != "InitManifest.json";
			break;
		}
		}
		_dirtyInfo = true;
	}

	private void DeleteResBundle(List<ResBundle> deletePool)
	{
		if (deletePool.Count <= 0)
		{
			return;
		}
		Dictionary<string, List<ResBundle>> dictionary = new Dictionary<string, List<ResBundle>>();
		for (int i = 0; i < deletePool.Count; i++)
		{
			ResBundle resBundle = deletePool.get_Item(i);
			string text = resBundle.path.Substring(0, resBundle.path.IndexOf('/')).ToLower();
			if (!dictionary.TryGetValue(text, out var value))
			{
				ResBundle[] array = null;
				switch (text)
				{
				case "main":
					array = _info.main;
					break;
				case "video":
					array = _info.video;
					break;
				case "audio":
					array = _info.audio;
					break;
				case "data":
					array = _info.data;
					break;
				case "dhao":
					array = _info.dhao;
					_needRestart = resBundle.name != "InitManifest.json";
					break;
				}
				if (array != null)
				{
					value = new List<ResBundle>(array);
					dictionary.Add(text, value);
				}
			}
			value?.Remove(resBundle);
			try
			{
				if (!resBundle.inPackage)
				{
					UnityEngine.Debug.LogWarning("Delete bundle: " + resBundle.path);
					string path = _info.Uri + "/" + resBundle.path;
					if (File.Exists(path))
					{
						File.Delete(path);
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Delete bundle " + resBundle.path + " failed: " + ex.Message);
			}
		}
		foreach (KeyValuePair<string, List<ResBundle>> item in dictionary)
		{
			if (item.Key == "main")
			{
				_info.main = item.Value.ToArray();
			}
			else if (item.Key == "video")
			{
				_info.video = item.Value.ToArray();
			}
			else if (item.Key == "audio")
			{
				_info.audio = item.Value.ToArray();
			}
			else if (item.Key == "data")
			{
				_info.data = item.Value.ToArray();
			}
			else if (item.Key == "dhao")
			{
				_info.dhao = item.Value.ToArray();
			}
		}
		_dirtyInfo = true;
	}

	public IEnumerator ShaderWarmup()
	{
		string path = "Prefab/ShaderRef/ShaderVariantRef";
		ShaderVariantRef shaderVariantRef = MonoSingleton<ShaderVariantRef>.Get();
		if (shaderVariantRef != null)
		{
			UnityEngine.Object.DestroyImmediate(shaderVariantRef.gameObject);
			UnloadResBundleByResPath(path);
		}
		GameObject gameObject = Load<GameObject>(path);
		if (gameObject == null)
		{
			Singleton<SignalManager>.Get().Find<Signal_ShaderWarmComplete>()?.Invoke();
			yield break;
		}
		Singleton<SignalManager>.Get().Find<Signal_ShaderWarmStart>()?.Invoke();
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
		UnityEngine.Object.DontDestroyOnLoad(gameObject2);
		shaderVariantRef = gameObject2.GetComponent<ShaderVariantRef>();
		UnityEngine.Debug.Log("shaderVariant.WarmUp();");
		for (int i = 0; i < shaderVariantRef.shaderVariants.Length; i++)
		{
			shaderVariantRef.shaderVariants[i].WarmUp();
			Singleton<SignalManager>.Get().Find<Signal_ShaderWarmProcess>()?.Invoke((float)i / (float)(shaderVariantRef.shaderVariants.Length + 1));
			yield return new WaitForSeconds(0.01f);
		}
		Singleton<SignalManager>.Get().Find<Signal_ShaderWarmComplete>()?.Invoke();
	}

	public IEnumerator DownloadRemoteBundleInfo(string resUri, Action<ResBundleInfo> cb)
	{
		yield return GameMain.RunTask(Task_DownloadTextFromWeb(resUri + "/ResBundleInfo.json", (string s) =>
		{
			ResBundleInfo resBundleInfo = null;
			if (!string.IsNullOrEmpty(s))
			{
				resBundleInfo = new ResBundleInfo
				{
					version = string.Empty,
					gameVer = string.Empty,
					main = new ResBundle[0],
					video = new ResBundle[0],
					audio = new ResBundle[0],
					data = new ResBundle[0],
					dhao = new ResBundle[0],
					Uri = resUri
				};
				try
				{
					JsonUtility.FromJsonOverwrite(s, resBundleInfo);
				}
				catch (Exception)
				{
					resBundleInfo = null;
				}
				if (resBundleInfo != null)
				{
					resBundleInfo.Uri = resUri;
				}
			}
			cb?.Invoke(resBundleInfo);
		}));
	}

	public string GetBundleVersion()
	{
		if (_info == null)
		{
			return string.Empty;
		}
		return _info.version.Replace("!", "");
	}

	public string GetBundleGameVersion()
	{
		if (_info == null)
		{
			return string.Empty;
		}
		return _info.gameVer;
	}

	public string GetLocalBundlePath()
	{
		return Application.persistentDataPath + "/Bundle";
	}

	public string GetLocalAudioPath()
	{
		return GetLocalBundlePath() + "/Audio";
	}

	public CheckBundleResult CheckDLCRemoteBundleInfo(string resVer)
	{
		if (!(_info.version == "!" + resVer))
		{
			return CheckBundleResult.None;
		}
		return CheckBundleResult.NeedDownload;
	}

	public long GetDownloadBundleLength(ResBundleInfo remoteInfo)
	{
		long num = 0L;
		List<ResBundle> list = new List<ResBundle>();
		CheckBundlesDiff(_info.main, remoteInfo.main, null, list, null, null, null);
		CheckBundlesDiff(_info.video, remoteInfo.video, null, list, null, null, null);
		CheckBundlesDiff(_info.audio, remoteInfo.audio, null, list, null, null, MonoSingleton<WwiseAudioMgr>.Get().IgnoreUpdateLanguage);
		CheckBundlesDiff(_info.data, remoteInfo.data, null, list, null, null, null);
		CheckBundlesDiff(_info.dhao, remoteInfo.dhao, null, list, null, null, null);
		for (int i = 0; i < list.Count; i++)
		{
			num += list.get_Item(i).length;
		}
		if (num == 0L && _info.version != remoteInfo.version)
		{
			_info.version = remoteInfo.version;
			_info.gameVer = remoteInfo.gameVer;
			File.WriteAllText(GetLocalBundlePath() + "/ResBundleInfo.json", JsonUtility.ToJson(_info));
		}
		return num;
	}

	public IEnumerator DownloadBundle(ResBundleInfo remoteInfo, Action<CheckBundleResult> finish)
	{
		List<ResBundle> deletePool = new List<ResBundle>();
		List<ResBundle> list = new List<ResBundle>();
		List<ResBundle> localStillPool = new List<ResBundle>();
		List<ResBundle> remoteStillPool = new List<ResBundle>();
		CheckBundlesDiff(_info.main, remoteInfo.main, deletePool, list, localStillPool, remoteStillPool, null);
		CheckBundlesDiff(_info.video, remoteInfo.video, deletePool, list, localStillPool, remoteStillPool, null);
		CheckBundlesDiff(_info.audio, remoteInfo.audio, deletePool, list, localStillPool, remoteStillPool, MonoSingleton<WwiseAudioMgr>.Get().IgnoreUpdateLanguage);
		CheckBundlesDiff(_info.data, remoteInfo.data, deletePool, list, localStillPool, remoteStillPool, null);
		CheckBundlesDiff(_info.dhao, remoteInfo.dhao, deletePool, list, localStillPool, remoteStillPool, null);
		finish?.Invoke(CheckBundleResult.StartDownload);
		foreach (KeyValuePair<string, ResBundle> soloFileBundle in _soloFileBundles)
		{
			soloFileBundle.Value.DisposeAll(unloadAllLoadedObjects: false);
		}
		_soloFileBundles.Clear();
		foreach (KeyValuePair<string, ResBundle> multiFilesBundle in _multiFilesBundles)
		{
			multiFilesBundle.Value.DisposeAll(unloadAllLoadedObjects: false);
		}
		_multiFilesBundles.Clear();
		_multiFilesBundleKeys.Clear();
		_ = GetLocalBundlePath() + "/ResBundleInfo.json";
		if (list.Count > 0)
		{
			BundleDownloader downloader = new BundleDownloader(_info.Uri, remoteInfo.Uri, list);
			int threadNum = Mathf.Min(list.Count, 10);
			downloader.Start(threadNum, OverwriteResBundle);
			float saveIntervalTime = 30f;
			float leftTime = saveIntervalTime;
			float onceTime = 0.2f;
			while (!downloader.Update())
			{
				leftTime -= onceTime;
				if (leftTime < 0f)
				{
					SaveInfo();
					leftTime = saveIntervalTime;
				}
				yield return new WaitForSeconds(onceTime);
			}
		}
		for (int i = 0; i < localStillPool.Count; i++)
		{
			localStillPool.get_Item(i).deps = remoteStillPool.get_Item(i).deps;
		}
		DeleteResBundle(deletePool);
		GC.Collect();
		_info.version = remoteInfo.version;
		_info.gameVer = remoteInfo.gameVer;
		SaveInfo();
		UpdateResBundles();
		finish?.Invoke(CheckBundleResult.Downloaded);
	}

	public IEnumerator DownloadAudioRes(ResBundleInfo remoteInfo, WwiseAudioMgr.AudioLanguageData languageData, Action<CheckBundleResult> finish)
	{
		List<ResBundle> list = new List<ResBundle>();
		CheckBundlesDiff(_info.audio, remoteInfo.audio, null, list, null, null, MonoSingleton<WwiseAudioMgr>.Get().IgnoreUpdateLanguage);
		finish?.Invoke(CheckBundleResult.StartDownload);
		_ = GetLocalBundlePath() + "/ResBundleInfo.json";
		if (list.Count > 0)
		{
			BundleDownloader downloader = new BundleDownloader(_info.Uri, remoteInfo.Uri, list);
			int threadNum = Mathf.Min(list.Count, 10);
			downloader.Start(threadNum, OverwriteResBundle);
			while (!downloader.Update())
			{
				if (!languageData.Updating)
				{
					downloader.Dispose();
					break;
				}
				yield return new WaitForSeconds(0.2f);
			}
		}
		if (languageData.Updating)
		{
			SaveInfo();
		}
		finish?.Invoke(CheckBundleResult.Downloaded);
	}

	public void CheckLocalAudio()
	{
		UnityEngine.Debug.Log("[AssetsManager] CheckLocalBundle...");
		string localAudioPath = GetLocalAudioPath();
		string localBundlePath = GetLocalBundlePath();
		string[] files = Directory.GetFiles(localAudioPath, "*", SearchOption.AllDirectories);
		Dictionary<string, long> dictionary = new Dictionary<string, long>();
		string[] array = files;
		foreach (string obj in array)
		{
			FileInfo fileInfo = new FileInfo(obj);
			string key = obj.Replace("\\", "/").Replace(localBundlePath + "/", "");
			dictionary.Add(key, fileInfo.Length);
		}
		List<ResBundle> list = new List<ResBundle>();
		ResBundle[] audio = _info.audio;
		foreach (ResBundle resBundle in audio)
		{
			if (!resBundle.inPackage && (!dictionary.ContainsKey(resBundle.path) || dictionary.get_Item(resBundle.path) != resBundle.length))
			{
				list.Add(resBundle);
			}
		}
		DeleteResBundle(list);
		SaveInfo();
	}

	public string LoadResBundleForScene(string sceneName)
	{
		ResBundle resBundle = GetResBundle(sceneName.ToLower());
		if (resBundle != null)
		{
			resBundle.Load(includeDeps: true);
			return resBundle.GetFirstScenePath();
		}
		return sceneName;
	}

	public void UnloadResBundleForScene(string sceneName)
	{
		GetResBundle(sceneName.ToLower())?.Unload(unloadAllLoadedObjects: false, includeDeps: true);
	}

	public void UnloadResBundleByResPath(string path)
	{
		if (path.IsNullOrEmpty())
		{
			UnityEngine.Debug.LogError("error UnloadResBundleByResPath");
			return;
		}
		IResAssembly resAssembly = GetResAssembly(path, out var assetName);
		if (assetName.IsNullOrEmpty())
		{
			UnityEngine.Debug.LogError("error UnloadResBundleByResPath assetName");
		}
		else if (resAssembly == null)
		{
			UnityEngine.Debug.LogError("error UnloadResBundleByResPath bundle, assetName = " + assetName);
		}
		else
		{
			resAssembly.UnloadByAssetName(assetName);
		}
	}

	public T Load<T>(string path) where T : UnityEngine.Object
	{
		IResAssembly resAssembly = GetResAssembly(path, out var assetName);
		if (resAssembly == null)
		{
			return null;
		}
		return resAssembly.LoadAsset<T>(assetName);
	}

	public UnityEngine.Object Load(string path, Type type)
	{
		string assetName;
		return GetResAssembly(path, out assetName)?.LoadAsset(assetName, type);
	}

	public void LoadTextureFromWebOrCache(string uri, Action<Texture2D> cb)
	{
		if (string.IsNullOrEmpty(uri))
		{
			return;
		}
		uri = uri.Replace("\\", "/");
		string textureName = uri.Substring(uri.LastIndexOf("/") + 1);
		if (_cacheTexture2Ds.TryGetValue(textureName, out var value))
		{
			cb(value);
			return;
		}
		if (_downloadingCachedFiles.Contains(uri))
		{
			GameMain.RunTask(Task_WaitTextureLoading(textureName, (Texture2D tex) =>
			{
				cb(tex);
			}));
			return;
		}
		GameMain.RunTask(Tast_LoadBufferFromWebOrCache(uri, (byte[] buf) =>
		{
			if (buf != null)
			{
				string text = Path.GetExtension(textureName).ToLower();
				bool linear = QualitySettings.activeColorSpace == ColorSpace.Linear;
				if (text == ".rtex")
				{
					Texture2D texture2D = Misc.RawData2Texture2D(buf, linear);
					if (texture2D != null)
					{
						texture2D.name = textureName;
						_cacheTexture2Ds.Add(textureName, texture2D);
						cb(texture2D);
					}
					else
					{
						UnityEngine.Object.Destroy(texture2D);
						cb(null);
					}
				}
				else
				{
					Texture2D texture2D2 = new Texture2D(0, 0, TextureFormat.ARGB32, 0, linear);
					if (texture2D2.LoadImage(buf))
					{
						texture2D2.name = textureName;
						texture2D2.Apply(updateMipmaps: false, makeNoLongerReadable: true);
						_cacheTexture2Ds.Add(textureName, texture2D2);
						cb(texture2D2);
					}
					else
					{
						UnityEngine.Object.Destroy(texture2D2);
						cb(null);
					}
				}
			}
			else
			{
				cb(null);
			}
		}));
	}

	public void RemoveCacheTexture(string textureName)
	{
		if (!string.IsNullOrEmpty(textureName) && _cacheTexture2Ds.ContainsKey(textureName))
		{
			_cacheTexture2Ds.Remove(textureName);
		}
	}

	public void LoadBufferFromWebOrCache(string uri, Action<byte[]> cb)
	{
		GameMain.RunTask(Tast_LoadBufferFromWebOrCache(uri, cb));
	}

	public void ClearCache()
	{
		string path = Application.temporaryCachePath + "/Cache";
		if (Directory.Exists(path))
		{
			Directory.Delete(path, recursive: true);
			Directory.CreateDirectory(path);
		}
		string localBundlePath = GetLocalBundlePath();
		if (Directory.Exists(localBundlePath))
		{
			Directory.Delete(localBundlePath, recursive: true);
		}
	}

	private void CheckBundlesDiff(ResBundle[] local, ResBundle[] remote, List<ResBundle> deletePool, List<ResBundle> downloadPool, List<ResBundle> localStillPool, List<ResBundle> remotelStillPool, List<string> ignoreList)
	{
		deletePool?.AddRange(local);
		for (int i = 0; i < remote.Length; i++)
		{
			if (ignoreList != null)
			{
				bool flag = false;
				for (int j = 0; j < ignoreList.Count; j++)
				{
					if (remote[i].name.StartsWith(ignoreList.get_Item(j)))
					{
						flag = true;
					}
				}
				if (flag)
				{
					continue;
				}
			}
			bool flag2 = false;
			for (int k = 0; k < local.Length; k++)
			{
				if (local[k].name == remote[i].name)
				{
					flag2 = true;
					deletePool?.Remove(local[k]);
					if (local[k].hash == remote[i].hash && local[k].length == remote[i].length)
					{
						localStillPool?.Add(local[k]);
						remotelStillPool?.Add(remote[i]);
					}
					else
					{
						downloadPool?.Add(remote[i]);
					}
					break;
				}
			}
			if (!flag2)
			{
				downloadPool?.Add(remote[i]);
			}
		}
	}

	private void OverwriteOrAdd(ref ResBundle[] arr, ResBundle rb)
	{
		bool flag = false;
		for (int i = 0; i < arr.Length; i++)
		{
			if (arr[i].name == rb.name)
			{
				flag = true;
				arr[i].path = rb.path;
				arr[i].hash = rb.hash;
				arr[i].deps = rb.deps;
				arr[i].length = rb.length;
				arr[i].inPackage = rb.inPackage;
			}
		}
		if (!flag)
		{
			Misc.ArrayAdd(ref arr, rb);
		}
	}

	private void UpdateResBundles()
	{
		List<ResBundle> list = new List<ResBundle>(_pkgBi.main);
		list.AddRange(_pkgBi.video);
		list.AddRange(_pkgBi.data);
		list.AddRange(_info.main);
		list.AddRange(_info.video);
		list.AddRange(_info.data);
		string packageBundlePath = GetPackageBundlePath();
		for (int i = 0; i < list.Count; i++)
		{
			ResBundle resBundle = list.get_Item(i);
			resBundle.FullPath = (resBundle.inPackage ? packageBundlePath : _info.Uri) + "/" + resBundle.path;
			if (resBundle.name.get_Chars(resBundle.name.Length - 1) == '@')
			{
				string key = resBundle.name.Substring(0, resBundle.name.Length - 1);
				_multiFilesBundles.set_Item(key, resBundle);
			}
			else
			{
				_soloFileBundles.set_Item(resBundle.name, resBundle);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			ResBundle resBundle2 = list.get_Item(j);
			for (int k = 0; k < resBundle2.deps.Length; k++)
			{
				resBundle2.AddDependency(GetResBundle(resBundle2.deps[k]));
			}
		}
		_multiFilesBundleKeys = _multiFilesBundles.Keys.ToList();
		_multiFilesBundleKeys.Sort();
	}

	private ResBundleInfo GetLocalBundleInfo()
	{
		string localBundlePath = GetLocalBundlePath();
		if (!Directory.Exists(localBundlePath))
		{
			Directory.CreateDirectory(localBundlePath);
		}
		ResBundleInfo resBundleInfo = new ResBundleInfo
		{
			version = string.Empty,
			gameVer = string.Empty,
			main = new ResBundle[0],
			video = new ResBundle[0],
			audio = new ResBundle[0],
			data = new ResBundle[0],
			dhao = new ResBundle[0]
		};
		string path = localBundlePath + "/ResBundleInfo.json";
		if (File.Exists(path))
		{
			try
			{
				JsonUtility.FromJsonOverwrite(File.ReadAllText(path), resBundleInfo);
			}
			catch (Exception)
			{
				Debug.LogError("Read local ResBundleInfo error");
			}
		}
		resBundleInfo.Uri = localBundlePath;
		return resBundleInfo;
	}

	private IResAssembly GetResAssembly(string path, out string assetName)
	{
		assetName = path.Replace("\\", "/").ToLower();
		string text = assetName.Replace('/', '_');
		if (!_soloFileBundles.TryGetValue(text, out var value))
		{
			for (int num = _multiFilesBundleKeys.Count - 1; num >= 0; num--)
			{
				string text2 = _multiFilesBundleKeys.get_Item(num);
				if (text.IndexOf(text2, StringComparison.Ordinal) == 0)
				{
					value = _multiFilesBundles.get_Item(text2);
					break;
				}
			}
		}
		IResAssembly resAssembly = value;
		return resAssembly ?? _resDefault;
	}

	private ResBundle GetResBundle(string bundleName)
	{
		ResBundle value;
		if (bundleName.get_Chars(bundleName.Length - 1) == '@')
		{
			bundleName = bundleName.Substring(0, bundleName.Length - 1);
			_multiFilesBundles.TryGetValue(bundleName, out value);
		}
		else
		{
			_soloFileBundles.TryGetValue(bundleName, out value);
		}
		return value;
	}

	private void SaveBufferToFile(string path, byte[] buf)
	{
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		File.WriteAllBytes(path, buf);
	}

	public int CompareVersionString(string leftVer, string rightVer)
	{
		Version.TryParse(leftVer, out var result);
		if (result == null)
		{
			result = new Version(0, 0, 0);
		}
		Version.TryParse(rightVer, out var result2);
		if (result2 == null)
		{
			result2 = new Version(0, 0, 0);
		}
		if (!(result > result2))
		{
			if (!(result < result2))
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	private int CompareBundleVersionString(string leftBundleVer, string rightBundleVer)
	{
		return string.Compare(leftBundleVer, rightBundleVer);
	}

	private string GetPackageBundlePath()
	{
		return Application.streamingAssetsPath + "/Bundle";
	}

	private string GetLocalCachePath()
	{
		return Application.temporaryCachePath + "/Cache";
	}

	private string GetLocalCachePathByUri(string uri)
	{
		return Application.temporaryCachePath + "/Cache" + new Uri(uri).AbsolutePath;
	}

	private void SafeDelete(string path)
	{
		if (Directory.Exists(path))
		{
			Directory.Delete(path, recursive: true);
		}
	}

	private void CheckAndClearLocalCache()
	{
		string localCachePath = GetLocalCachePath();
		if (GetDirectoryLength(localCachePath) >= 104857600)
		{
			Directory.Delete(localCachePath, recursive: true);
		}
	}

	private long GetDirectoryLength(string dirPath)
	{
		if (!Directory.Exists(dirPath))
		{
			return 0L;
		}
		long num = 0L;
		DirectoryInfo directoryInfo = new DirectoryInfo(dirPath);
		FileInfo[] files = directoryInfo.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			num += fileInfo.Length;
		}
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		if (directories.Length != 0)
		{
			for (int j = 0; j < directories.Length; j++)
			{
				num += GetDirectoryLength(directories[j].FullName);
			}
		}
		return num;
	}

	private IEnumerator Task_ExtractTextFromPackage(string srcPath, Action<string> result)
	{
		string text = Application.streamingAssetsPath + "/" + srcPath;
		string obj = string.Empty;
		if (text.Contains("://") || text.Contains(":///"))
		{
			using UnityWebRequest uwr = UnityWebRequest.Get(text);
			yield return uwr.SendWebRequest();
			obj = uwr.downloadHandler.text;
		}
		else if (File.Exists(text))
		{
			obj = File.ReadAllText(text);
		}
		result?.Invoke(obj);
	}

	private IEnumerator Task_DownloadTextFromWeb(string uri, Action<string> result)
	{
		using UnityWebRequest uwr = UnityWebRequest.Get(uri);
		yield return uwr.SendWebRequest();
		if (uwr.result != UnityWebRequest.Result.ProtocolError && uwr.result != UnityWebRequest.Result.ConnectionError)
		{
			result?.Invoke(uwr.downloadHandler.text);
		}
		else
		{
			result?.Invoke(null);
		}
		uwr.Dispose();
	}

	public IEnumerator Task_DownloadFileFromWeb(string uri, string destPath, Action<long> update, Action<bool> result)
	{
		using UnityWebRequest uwr = UnityWebRequest.Get(uri);
		DownloadHandlerFile dhf = (DownloadHandlerFile)(uwr.downloadHandler = new DownloadHandlerFile(destPath));
		uwr.SendWebRequest();
		while (!uwr.isDone)
		{
			update?.Invoke((long)uwr.downloadedBytes);
			yield return new WaitForSeconds(0.1f);
		}
		update?.Invoke((long)uwr.downloadedBytes);
		if (uwr.result != UnityWebRequest.Result.ProtocolError && uwr.result != UnityWebRequest.Result.ConnectionError)
		{
			result?.Invoke(obj: true);
		}
		else
		{
			result?.Invoke(obj: false);
		}
		dhf.Dispose();
	}

	private IEnumerator Tast_LoadBufferFromWebOrCache(string uri, Action<byte[]> result)
	{
		string localPath = GetLocalCachePathByUri(uri);
		byte[] buf = null;
		if (File.Exists(localPath))
		{
			buf = File.ReadAllBytes(localPath);
		}
		else
		{
			using UnityWebRequest uwr = UnityWebRequest.Get(uri);
			_downloadingCachedFiles.Add(uri);
			yield return uwr.SendWebRequest();
			if (uwr.result != UnityWebRequest.Result.ProtocolError && uwr.result != UnityWebRequest.Result.ConnectionError)
			{
				buf = uwr.downloadHandler.data;
				if (buf != null && buf.Length != 0)
				{
					SaveBufferToFile(localPath, buf);
				}
			}
			_downloadingCachedFiles.Remove(uri);
		}
		result?.Invoke(buf);
	}

	private IEnumerator Task_WaitTextureLoading(string uri, Action<Texture2D> result)
	{
		Texture2D value;
		while (!_cacheTexture2Ds.TryGetValue(uri, out value))
		{
			yield return null;
		}
		result(value);
	}
}
