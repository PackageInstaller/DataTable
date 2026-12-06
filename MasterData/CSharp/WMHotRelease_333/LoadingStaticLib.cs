using System;
using System.Collections;
using System.IO;
using UnityEngine;

public class LoadingStaticLib : HotBehaviour
{
	private string _lang;

	private CallBackVoid _callbackResult;

	private CallBackFloat _callbackProgress;

	private int _staticLibVersion = -1;

	private string[] _staticDownloadUrls;

	private const string DOWNLOAD_STATIC_DIRNAME = "StaticLibDownload";

	private const string STREAM_STATIC_DIRNAME = "StaticLibDir";

	private const string EDITOR_SQLITE_TEMP_DIRNAME = "EditorSqliteTempDir";

	private int autoRetryCount;

	private int countTry;

	private void Start()
	{
	}

	public void Begin(string lang, int staticLibVersion, string[] staticDownloadUrls, CallBackVoid callbackResult, CallBackFloat callbackProgress)
	{
		_lang = lang;
		_callbackResult = callbackResult;
		_callbackProgress = callbackProgress;
		_staticLibVersion = staticLibVersion;
		_staticDownloadUrls = staticDownloadUrls;
		StartCoroutine(TryInit(needDelay: false));
	}

	private IEnumerator TryInit(bool needDelay)
	{
		if (needDelay)
		{
			yield return new WaitForSeconds(2f);
		}
		int staticLibVersion = _staticLibVersion;
		string[] staticDownloadUrls = _staticDownloadUrls;
		if (staticDownloadUrls.Length == 0)
		{
			Debug.LogError("服务器暂未配置静态库版本号或下载地址，2秒后重试");
			StartCoroutine(TryInit(needDelay: true));
			yield break;
		}
		string staticDownloadUrl = staticDownloadUrls[countTry++ % staticDownloadUrls.Length];
		if (staticLibVersion == 0 || staticDownloadUrl == string.Empty)
		{
			Debug.LogError("服务器暂未配置静态库版本号或下载地址，2秒后重试");
			StartCoroutine(TryInit(needDelay: true));
			yield break;
		}
		string fileName = Path.GetFileName(staticDownloadUrl);
		string downloadStaticDir = Path.Combine(WMUtilPath.GetDownloadDir(), "StaticLibDownload");
		string downloadStaticPath = Path.Combine(downloadStaticDir, fileName);
		bool isIdentical = File.Exists(downloadStaticPath);
		Debug.Log("本地目录中的静态库版本与服务器版本是否一致：" + isIdentical);
		if (isIdentical)
		{
			Debug.Log("本地版本和服务器一致，直接开始加载静态数据");
			OnStaticDataDownloaded(staticLibVersion, downloadStaticDir, downloadStaticPath);
			yield break;
		}
		WMSqlite.inst.Destroy();
		WMUtilFile.ResetDir(downloadStaticDir);
		string streamCfgPath = WMUtilPath.GetStreamAssetsPathWWW() + "/StaticLibDir/config_staticlib.txt";
		string cfgText = WMUtilFile.WWWReadText(streamCfgPath, needDecrypt: false, logError: false);
		if (cfgText != null)
		{
			int num = int.Parse(cfgText.Split('`')[0]);
			string text = cfgText.Split('`')[1];
			Debug.Log("stream中的静态库版本：" + num + "，路径：" + text);
			if (num == staticLibVersion && text != string.Empty)
			{
				Debug.Log("stream中的静态库版本和服务器一致，复制到下载目录后，直接开始加载静态数据");
				string fullLocalPath = WMUtilPath.GetStreamAssetsPathWWW() + text;
				byte[] bytes = WMUtilFile.WWWReadBytes(fullLocalPath);
				File.WriteAllBytes(downloadStaticPath, bytes);
				OnStaticDataDownloaded(staticLibVersion, downloadStaticDir, downloadStaticPath);
				yield break;
			}
		}
		HotDownloader.inst.WWWDownloadFile(staticDownloadUrl, 1200f, downloadStaticPath, needSaveEncrypt: false, (byte[] byteDownloaded, string error) =>
		{
			if (!string.IsNullOrEmpty(error))
			{
				Debug.LogError("下载静态库失败，2秒后重试加载静态库，此次错误信息：" + error);
				StartCoroutine(TryInit(needDelay: true));
			}
			else
			{
				EditorCopyStaticLibToStreamDir(staticLibVersion, downloadStaticPath);
				OnStaticDataDownloaded(staticLibVersion, downloadStaticDir, downloadStaticPath);
			}
		}, (float progress) =>
		{
			_callbackProgress(progress);
		});
	}

	private void EditorCopyStaticLibToStreamDir(int staticLibVersion, string downloadStaticPath)
	{
		if (WMUtilPlatform.IsEditor)
		{
			string text = "/StaticLibDir/staticlib.wmbundle";
			string path = WMUtilPath.GetStreamAssetsPathIO() + text;
			string directoryName = Path.GetDirectoryName(path);
			WMUtilFile.ResetDir(directoryName);
			File.WriteAllBytes(path, WMUtilFile.IOReadBytes(downloadStaticPath));
			string fullLocalPath = Path.Combine(directoryName, "config_staticlib.txt");
			string text2 = staticLibVersion + "`" + text;
			WMUtilFile.IOWriteUTF8(fullLocalPath, text2);
			WMUtilPlatform.EditorRefreshAssetDatabase();
		}
	}

	private void OnStaticDataDownloaded(int libVersion, string downloadStaticDir, string downloadStaticPath = null)
	{
		_callbackProgress(0.99f);
		if (!string.IsNullOrEmpty(downloadStaticPath))
		{
			string directoryName = Path.GetDirectoryName(downloadStaticPath);
			if (!UncompressStaticLibBundle.UncompressWMBundle(downloadStaticPath, directoryName))
			{
				Debug.LogError("文件解析失败，2秒后重试");
				StartCoroutine(TryInit(needDelay: true));
				return;
			}
		}
		try
		{
			WMLanguageJsonManager.Init(WMClientLanguage.CurrentLanguage.ToString(), StaticJsonManager.GetTableData("t_language_client"));
			LogicCache.Init();
		}
		catch (Exception ex)
		{
			SaveStaticLibCookie(0);
			Debug.LogError("加载静态库失败，2秒后重试下载静态库，此次错误信息：" + ex.ToString());
			try
			{
				WMUtilFile.ResetDir(downloadStaticDir);
			}
			catch (Exception ex2)
			{
				Debug.LogError("删除文件失败：" + ex2.ToString());
			}
			StartCoroutine(TryInit(needDelay: true));
			return;
		}
		SaveStaticLibCookie(libVersion);
		_callbackProgress(1f);
		_callbackResult();
	}

	private string editorCreateTempSqliteFile(string sqliteLocalPath)
	{
		if (!WMUtilPlatform.IsEditor)
		{
			WMUtils.Assert(false);
		}
		string text = Path.Combine(WMUtilPath.GetDownloadDir(), "EditorSqliteTempDir");
		try
		{
			WMUtilFile.ResetDir(text);
		}
		catch (Exception ex)
		{
			Debug.LogError("提示：editor下临时sqlite删除失败，但是不影响游戏正常运行，可以忽略此错误。 错误信息：" + ex.ToString());
		}
		string text2 = Path.Combine(text, WMUtils.UUID());
		WMUtilFile.IOWriteBytes(text2, WMUtilFile.IOReadBytes(sqliteLocalPath));
		return text2;
	}

	private void SaveStaticLibCookie(int libVersion)
	{
		SetHotCookie("STATIC_LIB_VERSION", libVersion + string.Empty);
	}

	private void SetHotCookie(string key, string value)
	{
		PlayerPrefs.SetString(key, value);
		PlayerPrefs.Save();
	}

	private string GetHotCookie(string key, string defaultValue = null)
	{
		return PlayerPrefs.GetString(key, defaultValue);
	}
}
