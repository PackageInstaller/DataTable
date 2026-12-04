using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class MonoSubpackageProgress : UIMonoBase
{
	public GameObject goDownloadStatus;

	public UITextMeshPro txtDownload;

	public UIButton btnDownload;

	public UIButton btnDownArrow;

	public UIButton btnDownPause;

	public GameObject goLoading;

	private List<string> _subTagList;

	private string curTagName;

	public bool HasTag(string tagName)
	{
		return _subTagList.Contains(tagName);
	}

	public void OnOpen()
	{
		Signals.Get<OnLobbyAssetRecycle>().AddListener(OnLobbyAssetRecycle);
		UpdateProgressUI();
	}

	public void OnClose()
	{
		Signals.Get<OnLobbyAssetRecycle>().RemoveListener(OnLobbyAssetRecycle);
		SendIsDownloading(isDownloading: false);
	}

	public void OnEnable()
	{
		_subTagList = CollectionPool<List<string>, string>.Get();
		CleanSubTagList();
		SubpackageProgressViewManager.Instance.Register(this);
	}

	public void OnDisable()
	{
		CleanSubTagList();
		CollectionPool<List<string>, string>.Release(_subTagList);
		_subTagList = null;
		SubpackageProgressViewManager.Instance.Remove(this);
	}

	public void Awake()
	{
		btnDownload.onClick.AddListener(OnBtnDownloadTagClick);
		btnDownArrow.onClick.AddListener(OnBtnDownloadTagClick);
		btnDownPause.onClick.AddListener(OnBtnDownloadTagClick);
	}

	public void OnDestroy()
	{
		btnDownload.onClick.RemoveListener(OnBtnDownloadTagClick);
		btnDownArrow.onClick.RemoveListener(OnBtnDownloadTagClick);
		btnDownPause.onClick.RemoveListener(OnBtnDownloadTagClick);
	}

	private void OnLobbyAssetRecycle(string subTag)
	{
		if (_subTagList != null && _subTagList.Remove(subTag) && _subTagList.Count == 0)
		{
			SetActive(isActive: false);
		}
	}

	private void OnBtnDownloadTagClick()
	{
		if (AssetBundleManager.assetManagerSetting != null && !AssetBundleManager.assetManagerSetting.IsUseSubpackage())
		{
			return;
		}
		if (_subTagList.Count == 0)
		{
			goDownloadStatus.SetActive(value: false);
			return;
		}
		foreach (string subTag in _subTagList)
		{
			SubpackageDownloadUnit subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(subTag);
			if (subpackageDownloadUnit != null)
			{
				if (subpackageDownloadUnit.GetSubpackageDownloadUnitState() == SubpackageDownloadUnitState.Start)
				{
					SubpackageDownloadUnitManager.Instance.Pause(subTag);
				}
				else
				{
					SubpackageDownloadUnitManager.Instance.DownloadTag(subTag);
				}
			}
		}
	}

	public void SetActive(bool isActive)
	{
		goDownloadStatus.SetActive(isActive);
	}

	public void ChangeDownloadTag(string targetTagName)
	{
		if (!string.IsNullOrEmpty(targetTagName))
		{
			curTagName = targetTagName;
			_subTagList.Add(targetTagName);
		}
		if (AssetBundleManager.assetManagerSetting != null && !AssetBundleManager.assetManagerSetting.IsUseSubpackage())
		{
			return;
		}
		if (_subTagList.Count == 0)
		{
			goDownloadStatus.SetActive(value: false);
			return;
		}
		bool flag = false;
		foreach (string subTag in _subTagList)
		{
			if (!SubpackageDownloadUnitManager.Instance.CheckUnitDownload(subTag))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			UpdateProgressUI();
			{
				foreach (string subTag2 in _subTagList)
				{
					if (!SubpackageDownloadUnitManager.Instance.CheckUnitDownload(subTag2))
					{
						SubpackageDownloadUnitManager.Instance.DownloadTag(subTag2);
					}
				}
				return;
			}
		}
		UIUtils.SetActive(goDownloadStatus, flag: false);
	}

	public void UpdateProgressUI()
	{
		if (AssetBundleManager.assetManagerSetting != null && !AssetBundleManager.assetManagerSetting.IsUseSubpackage())
		{
			return;
		}
		if (_subTagList.Count == 0)
		{
			goDownloadStatus.SetActive(value: false);
			return;
		}
		float num = 0f;
		float num2 = 0f;
		bool flag = true;
		bool flag2 = false;
		bool flag3 = false;
		foreach (string subTag in _subTagList)
		{
			SubpackageDownloadUnit subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(subTag);
			if (subpackageDownloadUnit == null)
			{
				flag = false;
				continue;
			}
			SubpackageDownloadUnitState subpackageDownloadUnitState = subpackageDownloadUnit.GetSubpackageDownloadUnitState();
			num += subpackageDownloadUnit.GetDownloadedSize();
			num2 += subpackageDownloadUnit.GetTotalSize();
			if (subpackageDownloadUnitState != SubpackageDownloadUnitState.Done)
			{
				flag = false;
			}
			switch (subpackageDownloadUnitState)
			{
			case SubpackageDownloadUnitState.Start:
				flag2 = true;
				break;
			case SubpackageDownloadUnitState.Pause:
				flag3 = true;
				break;
			}
		}
		if (flag)
		{
			CleanSubTagList();
			UIUtils.SetActive(goDownloadStatus, flag: false);
			SendIsDownloading(isDownloading: false);
			return;
		}
		UIUtils.SetActive(goDownloadStatus, flag: true);
		string text = SubpackageUtils.AutoConvertSize(num);
		string text2 = SubpackageUtils.AutoConvertSize(num2);
		if (flag2)
		{
			bool flag4 = Mathf.Approximately(num, num2);
			SendIsDownloading(isDownloading: true);
			UIUtils.SetActive(btnDownload.gameObject, flag: false);
			UIUtils.SetActive(btnDownPause.gameObject, !flag4);
			UIUtils.SetActive(btnDownArrow.gameObject, flag: false);
			UIUtils.SetActive(goLoading, flag4);
			txtDownload.gameObject.SetActive(value: true);
			if (flag4)
			{
				txtDownload.SetTBText(3543);
			}
			else
			{
				txtDownload.text = "<color=#FFF65E>" + text + "</color> / " + text2;
			}
		}
		else if (flag3)
		{
			SendIsDownloading(isDownloading: true);
			UIUtils.SetActive(btnDownload.gameObject, flag: false);
			UIUtils.SetActive(btnDownPause.gameObject, flag: false);
			UIUtils.SetActive(btnDownArrow.gameObject, flag: true);
			UIUtils.SetActive(goLoading, flag: false);
			txtDownload.gameObject.SetActive(value: true);
			txtDownload.text = "<color=#FFF65E>" + text + "</color> / " + text2;
		}
		else
		{
			SendIsDownloading(isDownloading: false);
			UIUtils.SetActive(goDownloadStatus, flag: false);
		}
	}

	private void SendIsDownloading(bool isDownloading)
	{
		Signals.Get<OnSubPackageOpen>().Dispatch(null, isDownloading);
	}

	private void CleanSubTagList()
	{
		_subTagList.Clear();
	}
}
