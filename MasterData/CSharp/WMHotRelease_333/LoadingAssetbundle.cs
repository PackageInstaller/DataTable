using System;
using UnityEngine;

public class LoadingAssetbundle : HotBehaviour
{
	private BundleDownloadManager _bundleDownloadManager;

	private string _lang;

	private WMBundleType _bundleType;

	private Action<string> _callbackFinish;

	private Action<float, string> _callbackDownloadProgress;

	private CallBackString _callbackFail;

	private void OnEnable()
	{
		BundleDownloadManager.onProgressChanged = (BundleDownloadManager.OnProgressChanged)Delegate.Combine(BundleDownloadManager.onProgressChanged, new BundleDownloadManager.OnProgressChanged(OnBundleDownloadProgress));
		BundleDownloadManager.onDownloadFinish = (CallBackString)Delegate.Combine(BundleDownloadManager.onDownloadFinish, new CallBackString(OnBundleDownloadFinish));
	}

	private void OnDisable()
	{
		BundleDownloadManager.onProgressChanged = (BundleDownloadManager.OnProgressChanged)Delegate.Remove(BundleDownloadManager.onProgressChanged, new BundleDownloadManager.OnProgressChanged(OnBundleDownloadProgress));
		BundleDownloadManager.onDownloadFinish = (CallBackString)Delegate.Remove(BundleDownloadManager.onDownloadFinish, new CallBackString(OnBundleDownloadFinish));
	}

	private void Start()
	{
	}

	public void Begin(GameObject parent, string lang, int bundleVer, WMBundleType bundleType, string bundleRemoteUrl, Action<string> callbackFinish, Action<float, string> callbackDownloadProgress)
	{
		_bundleDownloadManager = parent.RequireHotComponent<BundleDownloadManager>();
		_lang = lang;
		_callbackFinish = callbackFinish;
		_callbackDownloadProgress = callbackDownloadProgress;
		_bundleType = bundleType;
		_bundleDownloadManager.CheckDownload(bundleVer, bundleType, bundleRemoteUrl);
	}

	private void OnBundleDownloadProgress(float progress, string filename, string speedInfo)
	{
		_callbackDownloadProgress(progress, speedInfo);
	}

	private void OnBundleDownloadFinish(string error)
	{
		if (!string.IsNullOrEmpty(error))
		{
			_callbackFinish(error);
		}
		else
		{
			_callbackFinish(null);
		}
	}
}
