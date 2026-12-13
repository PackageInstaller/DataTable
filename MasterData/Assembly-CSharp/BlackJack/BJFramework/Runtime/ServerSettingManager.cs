using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Tools;
using BlackJack.ProjectU;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

public class ServerSettingManager : Singleton<ServerSettingManager>
{
	protected Dictionary<string, string> m_serverSettingInfoDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private string m_serverSettingContent = "";

	public string VaildAssetBundleDownLoadUrl { get; set; }

	public virtual string ServerSettingUrlKey => "ServerSettingUrl";

	public virtual string LoginAgentUrlKey => "LoginAgent";

	public virtual string AssetBundleDownLoadServerListKey => "AssetBundleDownLoadServerList";

	public virtual string LoginAnnouncementUrlKey => "LoginAnnouncementUrl";

	public virtual string ServerListUrlKey => "ServerListUrl";

	public virtual string SecondaryServerListUrlKey => "SecondaryServerListUrl";

	public virtual string ServerInfoListKey => "ServerInfoList";

	public virtual string UploadLogUrl => "ClientUploadLogUrl";

	public virtual string GMMenuKey => "GMMenu";

	protected virtual string Version => "Version";

	protected virtual string LoadPersistentFirst => "LoadPersistentFirst";

	protected string HotfixInitAll => "HotfixInitAll";

	protected string KeepInitBundlePaths => "KeepInitBundlePaths";

	public bool ServerSettingSuccess { get; set; }

	public IEnumerator InitServerSettingManager()
	{
		yield return LoadGameServerConfig();
		yield return UpdateServerSetting();
	}

	public IEnumerator UpdateAssetBundleDownLoadUrl(Action _1)
	{
		yield return UpdateServerSetting();
		_1?.Invoke();
	}

	private IEnumerator LoadGameServerConfig()
	{
		Debug.Log("ServerSettingManager::LoadGameServerConfig");
		List<string> list = new List<string> { "Config/GameConfig.txt", "Config/GameConfig2.txt" };
		string content = string.Empty;
		foreach (string serverConfigPath in list)
		{
			WWW www = new WWW(Util.GetFileStreamingAssetsPath4WWW(serverConfigPath));
			while (!www.isDone)
			{
				yield return null;
			}
			if (!string.IsNullOrEmpty(www.error) || string.IsNullOrEmpty(www.text))
			{
				Debug.LogError($"ServerSettingManager::LoadGameServerConfig failed = {www.error} or www.text is empty");
			}
			else
			{
				content = www.text;
			}
			if (!string.IsNullOrEmpty(content))
			{
				Debug.Log("ServerSettingManager::LoadGameServerConfig success from path:" + serverConfigPath);
				break;
			}
		}
		Dictionary<string, string> dictionary = ParseGameServerConfig(content);
		SetServerSettingInfoValue(ServerSettingUrlKey, dictionary);
		SetGameServerConfigExtraData(dictionary);
	}

	protected virtual Dictionary<string, string> ParseGameServerConfig(string _1)
	{
		return DefaultParseFileStringContent(_1);
	}

	protected virtual void SetGameServerConfigExtraData(Dictionary<string, string> _1)
	{
		if (_1.ContainsKey(GMMenuKey))
		{
			SetServerSettingInfoValue(GMMenuKey, _1);
		}
		if (_1.ContainsKey(Version))
		{
			SetServerSettingInfoValue(Version, _1);
		}
		if (_1.ContainsKey(LoadPersistentFirst))
		{
			SetServerSettingInfoValue(LoadPersistentFirst, _1);
		}
	}

	protected virtual void SetServerSettingInfoExtra45(Dictionary<string, string> _1)
	{
		if (_1.ContainsKey(HotfixInitAll))
		{
			SetServerSettingInfoValue(HotfixInitAll, _1);
		}
		if (_1.ContainsKey(KeepInitBundlePaths))
		{
			SetServerSettingInfoValue(KeepInitBundlePaths, _1);
		}
	}

	public IEnumerator UpdateServerSetting()
	{
		if (!CheckServerSettingInfo(ServerSettingUrlKey))
		{
			yield break;
		}
		m_serverSettingContent = string.Empty;
		string url = GetServerSettingInfoValue(ServerSettingUrlKey);
		Debug.Log("ServerSettingManager::Start Download ServerSetting from: " + url);
		yield return GetValidServerUrl();
		if (string.IsNullOrEmpty(m_serverSettingContent))
		{
			ServerSettingSuccess = false;
			Debug.LogError($"ServerSettingManager::Download ServerSetting from: {url} failed ");
			yield break;
		}
		Debug.Log($"ServerSettingManager::Download ServerSetting from: {url} success ");
		ServerSettingSuccess = true;
		Dictionary<string, string> dictionary = ParseServerSetting(m_serverSettingContent);
		SetServerSettingInfoValue(LoginAgentUrlKey, dictionary);
		SetServerSettingInfoValue(AssetBundleDownLoadServerListKey, dictionary);
		SetServerSettingInfoValue(LoginAnnouncementUrlKey, dictionary);
		SetServerSettingInfoValue(ServerListUrlKey, dictionary);
		SetServerSettingInfoValue(SecondaryServerListUrlKey, dictionary);
		SetServerSettingInfoValue(UploadLogUrl, dictionary);
		SetServerSettingExtraData(dictionary);
		SetServerSettingInfoExtra45(dictionary);
		if (IsEnableBundleDownLoad())
		{
			yield return UpdateVaildAssetBundleDownLoadUrl();
		}
	}

	private IEnumerator GetValidServerUrl()
	{
		string[] array = GetServerSettingInfoValue(ServerSettingUrlKey).Split(';');
		bool bRet = false;
		string[] array2 = array;
		foreach (string url in array2)
		{
			yield return HttpUtil.DownloadFileFromHttp(url, (bool flag, WWW wWW) =>
			{
				if (flag)
				{
					m_serverSettingContent = wWW.text;
				}
				else
				{
					Debug.LogError("Can't Download SeverSettings: " + url);
				}
				bRet = flag;
			});
			if (bRet)
			{
				m_serverSettingInfoDict.set_Item(ServerSettingUrlKey, url);
				break;
			}
		}
	}

	protected virtual Dictionary<string, string> ParseServerSetting(string _1)
	{
		return DefaultParseFileStringContent(_1);
	}

	protected virtual void SetServerSettingExtraData(Dictionary<string, string> _1)
	{
	}

	protected IEnumerator UpdateVaildAssetBundleDownLoadUrl()
	{
		VaildAssetBundleDownLoadUrl = string.Empty;
		if (!CheckServerSettingInfo(AssetBundleDownLoadServerListKey))
		{
			Debug.LogError("ServerSettingManager::UpdateVaildAssetBundleDownLoadUrl error: AssetBundleDownLoadServerList == null");
			yield break;
		}
		List<string> list = ParseAssetBundleDownLoadList(GetServerSettingInfoValue(AssetBundleDownLoadServerListKey));
		if (list.Count == 0)
		{
			Debug.LogError("ServerSettingManager::UpdateVaildAssetBundleDownLoadUrl error: bundleUrlList.Count == 0");
			yield break;
		}
		if (GameManager.Instance.GameClientSetting.ResourcesSetting.IgnoreServerDownloadBundleUrl)
		{
			list.Clear();
			list.Add(GameManager.Instance.GameClientSetting.ResourcesSetting.AssetBundleDownloadUrlRoot);
		}
		bool isConnectSuccess = false;
		int index = 0;
		foreach (string bundleUrl in list)
		{
			string url = $"{bundleUrl.Trim('/')}/{Util.GetCurrentTargetPlatform()}/{PathHelper.BundleDataVersionFileName}";
			if (!GameManager.Instance.GameClientSetting.DisableUnimportantLog)
			{
				Debug.Log($"ServerSettingManager::UpdateVaildAssetBundleDownLoadUrl: try download from {url} ");
			}
			if (string.IsNullOrEmpty(url))
			{
				continue;
			}
			yield return HttpUtil.DownloadFileFromHttp(url, (bool flag, WWW wWW) =>
			{
				isConnectSuccess = flag;
				Debug.Log($"ServerSettingManager::UpdateVaildAssetBundleDownLoadUrl:  download from {url} {isConnectSuccess}");
			});
			if (isConnectSuccess)
			{
				VaildAssetBundleDownLoadUrl = bundleUrl;
				if (index == 0)
				{
					Singleton<SDKProxy>.Instance.Event(16);
				}
				else
				{
					Singleton<SDKProxy>.Instance.Event(17);
				}
				break;
			}
			index++;
		}
		if (!isConnectSuccess)
		{
			Singleton<SDKProxy>.Instance.Event(18);
			Debug.LogError("ServerSettingManager::UpdateVaildAssetBundleDownLoadUrl error: not reachable url");
		}
	}

	protected virtual List<string> ParseAssetBundleDownLoadList(string _1)
	{
		return DefaultSplitStringContent(_1);
	}

	protected void SetServerSettingInfoValue(string _1, Dictionary<string, string> _1)
	{
		if (!_1.TryGetValue(_1, out var value))
		{
			Debug.LogError($"ServerSettingManager::SetServerSettingInfoValue error key:{_1} not in contextDict");
			return;
		}
		m_serverSettingInfoDict.set_Item(_1, value);
		Debug.Log($"ServerSettingManager::SetServerSettingInfoValue  key:{_1}, value:{value}");
	}

	public string GetServerSettingInfoValue(string _1)
	{
		string value = string.Empty;
		if (!m_serverSettingInfoDict.TryGetValue(_1, out value))
		{
			Debug.Log($"ServerSettingManager::GetServerSettingInfoValue error key:{_1} not exist");
			return string.Empty;
		}
		return value;
	}

	public bool CheckServerSettingInfo(string _1)
	{
		if (string.IsNullOrEmpty(GetServerSettingInfoValue(_1)))
		{
			Debug.LogError($"ServerSettingManager::CheckServerSettingInfo error key {_1} has no value");
			return false;
		}
		return true;
	}

	protected Dictionary<string, string> DefaultParseFileStringContent(string _1)
	{
		List<string> list = new List<string>(_1.Split(new string[2] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries));
		int num = 0;
		while (num < list.Count)
		{
			if (list.get_Item(num).StartsWith("//"))
			{
				list.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string item in list)
		{
			string[] array = item.Split(new string[1] { "=" }, StringSplitOptions.RemoveEmptyEntries);
			if (array != null && array.Length >= 2)
			{
				string key = array[0].Trim();
				string value = array[1].Trim();
				dictionary.set_Item(key, value);
			}
			else
			{
				Debug.LogError("ServerSettingManager::DefaultParseFileStringContent::Content Error: " + item);
			}
		}
		return dictionary;
	}

	protected List<string> DefaultSplitStringContent(string _1)
	{
		List<string> list = new List<string>();
		string[] array = _1.Trim().Split(',');
		if (array != null)
		{
			string[] array2 = array;
			foreach (string text in array2)
			{
				list.Add(text.Trim());
			}
		}
		return list;
	}

	protected bool IsEnableBundleDownLoad()
	{
		return !GameManager.Instance.GameClientSetting.ResourcesSetting.DisableAssetBundleDownload;
	}

	public string GetVersion()
	{
		return GetServerSettingInfoValue(Version);
	}

	public bool GetLoadPersistentFirst()
	{
		string serverSettingInfoValue = GetServerSettingInfoValue(LoadPersistentFirst);
		if (string.IsNullOrEmpty(serverSettingInfoValue))
		{
			return false;
		}
		if (serverSettingInfoValue.ToLower().Equals("true"))
		{
			return true;
		}
		return false;
	}

	public bool GetHotfixInitAll()
	{
		return string.Compare(GetServerSettingInfoValue(HotfixInitAll), "true", StringComparison.OrdinalIgnoreCase) == 0;
	}

	public bool GetKeepInitBundlePaths()
	{
		return string.Compare(GetServerSettingInfoValue(KeepInitBundlePaths), "true", StringComparison.OrdinalIgnoreCase) == 0;
	}
}
