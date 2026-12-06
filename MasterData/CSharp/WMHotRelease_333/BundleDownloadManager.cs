using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class BundleDownloadManager : HotBehaviour
{
	public delegate void OnProgressChanged(float progress, string filename, string speedInfo);

	private int _curDownloadIndex;

	private List<BundleData> _downloadList;

	private string _newConfigJson;

	public static OnProgressChanged onProgressChanged;

	public static CallBackString onDownloadFinish;

	private string _localConfigPath;

	private string _streamConfigStr;

	private string _localBundleVersionPath;

	private int _streamBundleVer;

	private string _reachUpdateTime;

	private string _updatePatchStartTime;

	private string _updatePatchListStartTime;

	private string _bundleRemoteUrl;

	private WMBundleType _newBundleType;

	private int _newBundleVer;

	private Dictionary<string, object> _bundleRemoteConfig = new Dictionary<string, object>();

	private long _allDownloadSize;

	private long _haveDownLoadSize;

	private float _curSpeed;

	private float startTime;

	private int autoRetryDLPatchListCount;

	private int autoRetryDLPatchCount;

	private Dictionary<string, bool> _dlBundleSituationDic = new Dictionary<string, bool>();

	private int _nextLogTimes = 1;

	private int _nextLogPercent = 5;

	private int _lastTimeTick = -1;

	private int _lastTick = -1;

	private float _lastSpeed = -1f;

	private float _lastTotalSize;

	private float _curTotalSize;

	private static string lastBundleUrl = string.Empty;

	private float endTime;

	private const float PREPARE_MAX_PROGRESS = 0.2f;

	private int _lastTimeCacheTick = WMUtils.Tick;

	private float _lastProcess;

	private int _lastMinites;

	private List<float> _avagMinites = new List<float>();

	private bool isCaluAveage;

	private void Awake()
	{
		_reachUpdateTime = WMUtilTime.TimeUnix().ToString();
		string bundleDownloadDir = WMUtilPath.BundleDownloadDir;
		if (!Directory.Exists(bundleDownloadDir))
		{
			Directory.CreateDirectory(bundleDownloadDir);
		}
		_localConfigPath = bundleDownloadDir + "/bundle_config.json";
		_localBundleVersionPath = bundleDownloadDir + "/bundle_version_v2.txt";
		string fullLocalPath = WMUtilPath.BundleStreamDirWWW + "/bundle_version_v2.txt";
		string text = WMUtilFile.WWWReadText(fullLocalPath, needDecrypt: false, logError: false);
		_streamBundleVer = ((!string.IsNullOrEmpty(text)) ? int.Parse(text) : (-1));
		string fullLocalPath2 = WMUtilPath.BundleStreamDirWWW + "/bundle_config.json";
		_streamConfigStr = WMUtilFile.WWWReadText(fullLocalPath2, needDecrypt: false, logError: false);
	}

	private void ShowErrorBox(bool needReDownloadAll, int code, string errmsg = "")
	{
		if (needReDownloadAll)
		{
			string text = "code:" + code + " " + WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.netShutFatal);
			Debug.LogError("严重错误提示：" + errmsg + ", " + text);
			AlertManager.ShowModalWithOnlyOk(text, () =>
			{
				WMUtilFile.DeleteDir(WMUtilPath.BundleDownloadDir);
				if (onDownloadFinish != null)
				{
					onDownloadFinish("error code:" + code);
				}
			}, string.Empty);
		}
		else
		{
			string text2 = WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.netShut) + "\ncode:" + code;
			Debug.LogError("严重错误提示：" + errmsg + ", " + text2);
			AlertManager.ShowModalWithOnlyOk(text2, () =>
			{
				CheckDownload(_newBundleVer, _newBundleType, _bundleRemoteUrl);
			}, string.Empty);
		}
	}

	private void ShowErrorBoxAndRetryDownloadMulti(int code, string errmsg = "")
	{
		AlertManager.ShowModalWithOnlyOk(errmsg, () =>
		{
			autoRetryDLPatchCount = 1;
			if (onDownloadFinish != null)
			{
				onDownloadFinish("error code:" + code);
			}
		}, WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.confirm));
	}

	public static BundleDataConfig LoadStreamConfig(string localStreamPath)
	{
		string json = WMUtilFile.WWWReadText(localStreamPath);
		return BundleDataConfig.FromJson(json);
	}

	private void Reset()
	{
		_curDownloadIndex = 0;
		_lastTick = -1;
		_lastTotalSize = 0f;
		_lastSpeed = -1f;
	}

	public void CheckDownload(int bundleVersion, WMBundleType bundleType, string bundleRemoteUrl)
	{
		Reset();
		_newBundleVer = bundleVersion;
		_newBundleType = bundleType;
		_bundleRemoteUrl = bundleRemoteUrl;
		PrintLog("最新下载远程文件记录的地址：" + _bundleRemoteUrl);
		if (bundleType == WMBundleType.Full || bundleType == WMBundleType.AssetDatabase)
		{
			PrintLog("完整包，不下载分包资源");
			DownloadFinish(needSaveVersion: false);
			return;
		}
		string text = null;
		try
		{
			text = WMUtilFile.IOReadUTF8(_localBundleVersionPath);
		}
		catch (Exception ex)
		{
			Debug.LogError("ab版本配置读取失败：" + _localBundleVersionPath + "，ex：" + ex.ToString());
		}
		int num = ((!string.IsNullOrEmpty(text)) ? int.Parse(text) : (-1));
		if (num == -1)
		{
		}
		PrintLog("localBundleVer:" + num + ", streamBundleVer:" + _streamBundleVer + ", newBundleVer:" + _newBundleVer);
		if (_newBundleVer == 0)
		{
			if (_streamBundleVer == -1)
			{
				ShowErrorBox(needReDownloadAll: true, 2003, "ERROR REMOTE BUNDLE VERSION");
				return;
			}
			PrintLog("BundleDownloadDir:开始清空下载路径。");
			WMUtilFile.ResetDir(WMUtilPath.BundleDownloadDir);
			DownloadFinish(needSaveVersion: false);
		}
		else
		{
			CheckVerWhenSvrExistBundleCfg(num);
		}
	}

	private void CheckVerWhenSvrExistBundleCfg(int localBundleVer)
	{
		if (localBundleVer == _newBundleVer)
		{
			PrintLog("download目录的版本与服务器配置一致，下载完成");
			if (localBundleVer != -1 && !CheckABs())
			{
				Debug.LogError("完整性校验失败，重新下载资源！");
				WMUtilFile.ResetDir(WMUtilPath.BundleDownloadDir);
				localBundleVer = -1;
				PrintLog("download目录的文件异常已经被清理，重新校验下载。");
				ConfirmDownload();
			}
			else
			{
				DownloadFinish(needSaveVersion: false);
			}
		}
		else
		{
			PrintLog("download目录的版本不等于stream目录的版本，直接开始下载");
			ConfirmDownload();
		}
	}

	private void SetPrepareProgress(float progress)
	{
		if (onProgressChanged != null)
		{
			string loadedString = WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.bundlePreparing);
			progress *= 0.2f;
			onProgressChanged(progress, string.Empty, loadedString);
		}
	}

	private bool CheckABs()
	{
		string text = WMUtilFile.IOReadUTF8(_localConfigPath);
		if (text == null)
		{
			Debug.LogError("没有本地ab配置");
			return false;
		}
		Dictionary<string, long> diffToStream = BundleDataConfig.GetDiffToStream(text);
		Debug.Log("校验变化的文件个数：" + diffToStream.Count);
		foreach (KeyValuePair<string, long> item in diffToStream)
		{
			string text2 = WMUtilPath.BundleDownloadDir + "/" + item.Key;
			long value = item.Value;
			FileInfo fileInfo = new FileInfo(text2);
			if (!fileInfo.Exists)
			{
				Debug.LogError("文件被删除: " + text2);
				return false;
			}
			if (fileInfo.Length != value)
			{
				Debug.LogError("文件长度不正确: " + text2 + ",fileInfo.Length: " + fileInfo.Length + ",size: " + value);
				return false;
			}
		}
		return true;
	}

	private void ConfirmDownload()
	{
		long beginTimeMs = WMUtilTime.TickMS();
		PrintLog("开始下载最新分包配置");
		GetConfigJson((string text) =>
		{
			_newConfigJson = text;
			BundleDataConfig bundleDataConfig = BundleDataConfig.FromJson(text);
			string abPlatform = bundleDataConfig.abPlatform;
			if (!string.IsNullOrEmpty(abPlatform))
			{
				string bundlePlatform = WMUtilPath.GetBundlePlatform(isForBuild: false);
				if (abPlatform != bundlePlatform)
				{
					Debug.LogError("请求版本信息失败，服务器ab包配置错误，服务器指定的ab包平台：" + abPlatform + "，本地期望ab包平台：" + bundlePlatform);
					ShowErrorBox(needReDownloadAll: true, 3001, "ERROR_AB_PLATFORM:" + abPlatform);
					return;
				}
			}
			string text2 = WMUtilFile.IOReadUTF8(_localConfigPath);
			if (text2 == null)
			{
				if (_streamConfigStr != null)
				{
					BundleDataConfig bundleDataConfig2 = BundleDataConfig.FromJson(_streamConfigStr);
					_downloadList = BundleDataConfig.GetModified(bundleDataConfig2.BundleDatas, bundleDataConfig.BundleDatas);
				}
				else
				{
					_downloadList = bundleDataConfig.ToList();
				}
				PrintLog("本地无配置，需要更新的数量：" + _downloadList.Count);
			}
			else
			{
				string json = BundleDataConfig.MergeFromStreamToLocal(text2);
				BundleDataConfig bundleDataConfig3 = BundleDataConfig.FromJson(json);
				_downloadList = BundleDataConfig.GetModified(bundleDataConfig3.BundleDatas, bundleDataConfig.BundleDatas);
				PrintLog("需要更新的文件数量：" + _downloadList.Count);
				List<string> list = new List<string>();
				foreach (BundleData download in _downloadList)
				{
					list.Add(download.bundleName);
				}
				NeteaseLog.SendCompareABMessage(_downloadList.Count, list);
			}
			if (_downloadList.Count > 0)
			{
				_allDownloadSize = 0L;
				_dlBundleSituationDic = new Dictionary<string, bool>();
				for (int i = 0; i < _downloadList.Count; i++)
				{
					_allDownloadSize += _downloadList.get_Item(i).bundleSize;
					_dlBundleSituationDic.Add(_downloadList.get_Item(i).bundleName, value: false);
				}
				_haveDownLoadSize = (long)PlayerPrefs.GetFloat("HaveDownLoadSizeCache", 0f);
				long num = _allDownloadSize - _haveDownLoadSize;
				NeteaseLog.SendCheckLoadMessage(num, _allDownloadSize, WMUtilTime.TickMS() - beginTimeMs);
				if (num / 1024 / 1024 > 2)
				{
					AlertManager.ShowModal(string.Format(HotBehaviour.LANG("395"), ((float)num / 1024f / 1024f).ToString("#0.00")), () =>
					{
						if (WMUtilPlatform.IsEditor || Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
						{
							AlertManager.ShowModal(HotBehaviour.LANG("563"), () =>
							{
								JudgeAndDownload();
							}, () =>
							{
								WMUtils.QuitGame();
							}, string.Empty, string.Empty);
						}
						else
						{
							JudgeAndDownload();
						}
					}, () =>
					{
						WMUtils.QuitGame();
					}, string.Empty, string.Empty);
				}
				else
				{
					JudgeAndDownload();
				}
			}
			else
			{
				PrintLog("需要更新的文件数量为0，完成更新！");
				DownloadFinish(needSaveVersion: false, _newBundleVer, _newConfigJson);
			}
		});
	}

	private void JudgeAndDownload(bool isAutoRetry = false)
	{
		startTime = Time.realtimeSinceStartup;
		DownloadCurrent();
	}

	private bool IsHttpUrl(string url)
	{
		return url.StartsWith("http") || url.StartsWith("https");
	}

	private IEnumerator GetConfigJsonDelay(CallBackString callback)
	{
		yield return new WaitForSeconds(2f);
		GetConfigJson(callback);
	}

	private void GetConfigJson(CallBackString callback)
	{
		HotDownloader.inst.WWWGetText(_bundleRemoteUrl, 10f, (string remoteUrltext, string remoteError) =>
		{
			if (!string.IsNullOrEmpty(remoteError))
			{
				ShowErrorBox(needReDownloadAll: false, 1002, remoteError);
			}
			else
			{
				Dictionary<string, object> dictionary = WMJson.Deserialize(remoteUrltext) as Dictionary<string, object>;
				_bundleRemoteConfig = dictionary;
				string text = dictionary.get_Item("bundle_config.json").ToString() + "bundle_config.json";
				if (dictionary.ContainsKey("ROOT_URL"))
				{
					text = dictionary.get_Item("ROOT_URL").ToString() + dictionary.get_Item("bundle_config.json").ToString() + "bundle_config.json";
				}
				if (string.IsNullOrEmpty(text) || !text.EndsWith("bundle_config.json"))
				{
					ShowErrorBox(needReDownloadAll: false, 1003, "bundleRemoteURl异常！");
				}
				else if (!IsHttpUrl(text))
				{
					string text2 = WMUtilFile.IOReadUTF8(text);
					if (text2 == null)
					{
						ShowErrorBox(needReDownloadAll: false, 1001, "未找到测试用的ab配置文件：" + text);
					}
					else
					{
						callback(text2);
					}
				}
				else
				{
					HotDownloader.inst.WWWGetText(text, 10f, (string newbundleConfigText, string error) =>
					{
						if (!string.IsNullOrEmpty(error))
						{
							ShowErrorBox(needReDownloadAll: false, 1002, error);
						}
						else
						{
							callback(newbundleConfigText);
						}
					});
				}
			}
		});
	}

	private string getFileRemoteUrlByName(string bundleName)
	{
		if (!_bundleRemoteConfig.ContainsKey(bundleName))
		{
			ShowErrorBox(needReDownloadAll: false, 1006, "bundleName remote key not find" + bundleName);
			return string.Empty;
		}
		string text = null;
		text = ((!_bundleRemoteConfig.ContainsKey("ROOT_URL")) ? (_bundleRemoteConfig.get_Item(bundleName).ToString() + bundleName) : string.Concat(_bundleRemoteConfig.get_Item("ROOT_URL"), _bundleRemoteConfig.get_Item(bundleName).ToString(), bundleName));
		if (string.IsNullOrEmpty(text))
		{
			ShowErrorBox(needReDownloadAll: false, 1005, "bundleName remote url lost，bundleName:" + bundleName);
			return string.Empty;
		}
		return text;
	}

	private void DownloadCurrent()
	{
		try
		{
			BundleData bundleData = _downloadList.get_Item(_curDownloadIndex);
			if (_curDownloadIndex == 0)
			{
				_haveDownLoadSize = 0L;
				NeteaseLog.SendLoadingABMessage(_downloadList.Count, 0f, 0f, 0, string.Empty);
			}
			string text = WMUtilPath.BundleDownloadDir + "/" + bundleData.bundleName;
			if (File.Exists(text))
			{
				long length = new FileInfo(text).Length;
				if (bundleData.bundleSize == length)
				{
					_haveDownLoadSize += length;
					UpdateProgress(bundleData.bundleName, 1f);
					StartCoroutine(DownloadNext());
					return;
				}
				File.Delete(text);
			}
			PlayerPrefs.SetFloat("HaveDownLoadSizeCache", _haveDownLoadSize);
			PlayerPrefs.Save();
			string remoteFullPath = getFileRemoteUrlByName(bundleData.bundleName);
			float lastProgress = 0f;
			if (!IsHttpUrl(remoteFullPath))
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				File.Copy(remoteFullPath, text);
				StartCoroutine(DownloadNext());
				return;
			}
			HotDownloader.inst.WWWDownloadFile(remoteFullPath, 2.1474836E+09f, text, needSaveEncrypt: false, (byte[] bytes, string error) =>
			{
				if (!string.IsNullOrEmpty(error))
				{
					NeteaseLog.SendLoadingABMessage(_downloadList.Count, _curSpeed, _haveDownLoadSize, 3, remoteFullPath);
					ShowErrorBox(needReDownloadAll: false, 2001, error);
				}
				else
				{
					_haveDownLoadSize += bundleData.bundleSize;
					PlayerPrefs.SetFloat("HaveDownLoadSizeCache", _haveDownLoadSize);
					PlayerPrefs.Save();
					int num = (int)Math.Floor((decimal)_downloadList.Count / 5m);
					if (_curDownloadIndex != 0 && _curDownloadIndex % num == 0)
					{
						NeteaseLog.SendLoadingABMessage(_downloadList.Count, _curSpeed, _haveDownLoadSize, 1, remoteFullPath);
					}
					StartCoroutine(DownloadNext());
				}
			}, (float progress) =>
			{
				float num = CalculateSpeed(bundleData.bundleSize, progress, lastProgress);
				_curSpeed = num;
				lastProgress = progress;
				UpdateProgress(bundleData.bundleName, progress, num);
			});
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			ShowErrorBox(needReDownloadAll: true, 2002, ex.Message);
		}
	}

	private void InitTrigger(float totalProgress = 0f)
	{
		_nextLogTimes = 1;
		_nextLogPercent = 5;
	}

	private void NtLogDlMsg(long downloadSize, float progress, int fileNum)
	{
		if ((double)downloadSize / 1024.0 / 1024.0 < 100.0)
		{
			if (!(progress > 0f) || !(progress <= 1f))
			{
				return;
			}
			double num = (double)downloadSize * (double)progress / 1024.0 / 1024.0;
			if (num / 10.0 >= (double)_nextLogTimes)
			{
				int tick = WMUtils.Tick;
				if (_lastTimeTick == -1)
				{
					_lastTimeTick = tick;
				}
				float downloaded_speed = 10f / (((float)tick - _lastSpeed) / 1000f);
				NeteaseLog.SendDownloadMessage((long)((float)downloadSize * progress), _newBundleVer, _bundleRemoteUrl, downloadSize, fileNum, downloaded_speed);
				_nextLogTimes++;
				_lastTimeTick = tick;
			}
		}
		else if (progress > 0f && progress <= 1f && progress * 100f >= (float)_nextLogPercent)
		{
			int tick2 = WMUtils.Tick;
			if (_lastTimeTick == -1)
			{
				_lastTimeTick = tick2;
			}
			float downloaded_speed2 = (float)(downloadSize / 1024 / 1024 / 10) / (((float)tick2 - _lastSpeed) / 1000f);
			NeteaseLog.SendDownloadMessage((long)((float)downloadSize * progress), _newBundleVer, _bundleRemoteUrl, downloadSize, fileNum, downloaded_speed2);
			_nextLogPercent += 5;
			_lastTimeTick = tick2;
		}
	}

	private float CalculateSpeed(long curBundleSize, float curProgress, float lastProgress)
	{
		int tick = WMUtils.Tick;
		if (_lastTick == -1)
		{
			_lastTick = tick;
		}
		float num = (float)curBundleSize * (curProgress - lastProgress);
		_curTotalSize += num;
		if (tick - _lastTick > 1000)
		{
			_lastSpeed = (_curTotalSize - _lastTotalSize) / 1024f / ((float)(tick - _lastTick) / 1000f);
			_lastTotalSize = _curTotalSize;
			_lastTick = tick;
		}
		return _lastSpeed;
	}

	private int CalculateSpeed(long sizeByte, long timeMS)
	{
		if (timeMS == 0)
		{
			return 0;
		}
		return (int)((float)(sizeByte / 1024) / ((float)timeMS / 1000f));
	}

	private IEnumerator DownloadNext()
	{
		_curDownloadIndex++;
		if (_curDownloadIndex < _downloadList.Count)
		{
			yield return 0;
			DownloadCurrent();
		}
		else
		{
			DownloadFinish(needSaveVersion: true, _newBundleVer, _newConfigJson);
		}
	}

	private void DownloadFinish(bool needSaveVersion, int newBundleVer = 0, string newConfigJson = null)
	{
		endTime = Time.realtimeSinceStartup;
		PrintLog("下载全部AB所需的时间:" + $"{endTime - startTime}");
		if (needSaveVersion)
		{
			if (newBundleVer == 0 || string.IsNullOrEmpty(newConfigJson))
			{
				throw new Exception("error finish params, newBundleVer:" + newBundleVer + ", newConfigJson:" + newConfigJson);
			}
			PrintLog("下载完成，更新分包配置与最新分包版本！");
			NeteaseLog.SendLoadingABMessage(_downloadList.Count, _curSpeed, _haveDownLoadSize, 2, string.Empty);
			WMUtilFile.IOWriteUTF8(_localConfigPath, newConfigJson);
			WMUtilFile.IOWriteUTF8(_localBundleVersionPath, newBundleVer + string.Empty);
			PlayerPrefs.SetFloat("HaveDownLoadSizeCache", 0f);
		}
		if (_newBundleType != WMBundleType.Full && _newBundleType != WMBundleType.AssetDatabase)
		{
			string text = WMUtilFile.IOReadUTF8(_localConfigPath);
			Dictionary<string, long> dictionary = null;
			if (text != null)
			{
				dictionary = BundleDataConfig.GetDiffToStream(text);
				WMResources.SetUpdated(dictionary);
				Debug.LogError("localConfigStr不为空");
			}
			else
			{
				WMResources.SetUpdated(new Dictionary<string, long>());
				Debug.LogError("localConfigStr是空的");
			}
			string text2 = BundleDataConfig.MergeFromStreamToLocal(text);
			if (text2 != null)
			{
				BundleDataConfig bundleDataConfig = BundleDataConfig.FromJson(text2);
				Dictionary<string, List<string>> dictionary2 = new Dictionary<string, List<string>>();
				foreach (KeyValuePair<string, BundleData> bundleData in bundleDataConfig.BundleDatas)
				{
					dictionary2.set_Item(bundleData.Key, bundleData.Value.dependencies);
				}
				WMResources.SetDependencies(dictionary2);
			}
			else
			{
				WMResources.SetDependencies(new Dictionary<string, List<string>>());
			}
		}
		if (onDownloadFinish != null)
		{
			onDownloadFinish(null);
		}
	}

	private void UpdateProgress(string filename, float progress, float speed = -1f)
	{
		int count = _downloadList.Count;
		string arg = progress.ToString("#00.0%");
		string text = string.Format(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.staticDownloadFiles), _curDownloadIndex + 1 + "/" + count, arg);
		if (speed >= 0f)
		{
			text = ((!(speed > 1024f)) ? (text + speed.ToString("#0.0 KB/S")) : (text + (speed / 1024f).ToString("#0.0 MB/S")));
		}
		if (onProgressChanged != null)
		{
			float num = (float)_curDownloadIndex / (float)count + progress * (1f / (float)count);
			num = 0.2f + 0.8f * num;
			onProgressChanged(num, filename, text);
		}
	}

	private void UpdateProgressNew(float progress, long totalSize)
	{
		string empty = string.Empty;
		int tick = WMUtils.Tick;
		int num = tick - _lastTimeCacheTick;
		int num2 = 1000;
		if (num > num2 || num > 10000)
		{
			int num3 = 0;
			float num4 = progress - _lastProcess;
			int num5 = 0;
			if (num4 > 0f)
			{
				num3 = (int)Math.Round((1f - progress) / num4 * (float)num / 1000f);
				_lastProcess = progress;
				_lastTimeCacheTick = tick;
				num5 = (int)Math.Round((decimal)num3 / 60m);
				if (!isCaluAveage)
				{
					_lastMinites = num5;
				}
				_avagMinites.Add(num5);
			}
			int count = _avagMinites.Count;
			if (count >= 5)
			{
				float num6 = 0f;
				for (int i = 1; i < count; i++)
				{
					num6 += _avagMinites.get_Item(i);
				}
				_lastMinites = (int)Math.Round(num6 / (float)(count - 1));
				_avagMinites.Clear();
				_avagMinites.Add(_lastMinites);
				num2 += 500;
				isCaluAveage = true;
			}
		}
		empty = ((totalSize <= 1048576) ? (((float)totalSize * progress / 1024f).ToString("#0.00") + "/" + ((float)totalSize / 1024f).ToString("#0.00KB")) : (((float)totalSize * progress / 1024f / 1024f).ToString("#0.00") + "/" + ((float)totalSize / 1024f / 1024f).ToString("#0.00MB")));
		if (progress > 0f)
		{
			PlayerPrefs.SetFloat("HaveDownLoadSizeCache", (float)totalSize * progress);
			PlayerPrefs.Save();
		}
		string speedInfo = string.Format(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.staticDownloadFilesMulti), empty, _lastMinites);
		if (_avagMinites.Count == 0)
		{
			speedInfo = string.Format(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.staticDownloadFilesOld), empty);
		}
		if (onProgressChanged != null)
		{
			float progress2 = 0.2f + 0.8f * progress;
			onProgressChanged(progress2, string.Empty, speedInfo);
		}
	}

	private void PrintLog(string log)
	{
		Debug.Log("AB下载管理日志：" + log);
	}
}
