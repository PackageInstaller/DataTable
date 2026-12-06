using System;
using System.Collections.Generic;
using System.IO;
using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace Framework.Resource;

public class BundleDownloader : IDisposable
{
	private string _remoteUri;

	private string _localUri;

	private long _totalLength;

	private long _downloadedLength;

	private readonly List<ResBundle> _notDownloadBundles = new List<ResBundle>();

	private UnityWebRequestAsync[] _webRequests;

	private Action<ResBundle> _callback;

	public BundleDownloader(string localUri, string remoteUri, List<ResBundle> task)
	{
		_localUri = localUri;
		_remoteUri = remoteUri;
		_notDownloadBundles.AddRange(task);
		_downloadedLength = 0L;
		for (int i = 0; i < _notDownloadBundles.Count; i++)
		{
			_totalLength += _notDownloadBundles.get_Item(i).length;
		}
	}

	public void Start(int threadNum, Action<ResBundle> callback)
	{
		_webRequests = new UnityWebRequestAsync[threadNum];
		for (int i = 0; i < threadNum; i++)
		{
			_webRequests[i] = new UnityWebRequestAsync();
		}
		_callback = callback;
	}

	public bool Update()
	{
		bool result = _notDownloadBundles.Count == 0;
		string bundleName = string.Empty;
		long num = _downloadedLength;
		UnityWebRequestAsync[] webRequests = _webRequests;
		foreach (UnityWebRequestAsync unityWebRequestAsync in webRequests)
		{
			if (unityWebRequestAsync.DownLoading)
			{
				result = false;
				num += (long)unityWebRequestAsync.ByteDownloaded;
			}
			else
			{
				if (_notDownloadBundles.Count <= 0)
				{
					continue;
				}
				ResBundle downLoadBundle = _notDownloadBundles.get_Item(0);
				_notDownloadBundles.RemoveAt(0);
				string text = Path.Combine(_remoteUri, downLoadBundle.path);
				string localPath = Path.Combine(_localUri, downLoadBundle.path);
				GameMain.RunTask(unityWebRequestAsync.DownloadAsync(text, localPath, (ulong)downLoadBundle.length, (bool success) =>
				{
					if (success && downLoadBundle.crc != 0)
					{
						if (downLoadBundle.path.EndsWith(".bundle"))
						{
							AssetBundle assetBundle = AssetBundle.LoadFromFile(localPath, downLoadBundle.crc, 0uL);
							if (assetBundle != null)
							{
								assetBundle.Unload(unloadAllLoadedObjects: false);
							}
							else
							{
								success = false;
							}
						}
						else
						{
							success = Crc32.Compute(File.ReadAllBytes(localPath)) == downLoadBundle.crc;
						}
					}
					if (success)
					{
						_downloadedLength += downLoadBundle.length;
						_callback(downLoadBundle);
					}
					else
					{
						UnityEngine.Debug.LogWarning("Bundle crc error: " + downLoadBundle.path + " ... Retry");
						_notDownloadBundles.Insert(0, downLoadBundle);
					}
				}, 0uL));
				bundleName = text;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_AssetBundleDownload>()?.Invoke(bundleName, num, _totalLength);
		return result;
	}

	public void Dispose()
	{
		UnityWebRequestAsync[] webRequests = _webRequests;
		for (int i = 0; i < webRequests.Length; i++)
		{
			webRequests[i].Dispose();
		}
		_webRequests = null;
	}
}
