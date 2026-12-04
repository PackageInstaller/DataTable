using System.Collections.Generic;
using CSnap.Client;
using CSnap.Math;
using UnityEngine;
using cfg.client;

public class SubpackageItemLoopCell : MonoBehaviour
{
	private const ulong WaitingDownload = 2216uL;

	private const ulong PausedDownload = 933uL;

	private const ulong Download = 180004uL;

	public MonoSubPackageItem monoData;

	private string _packageName;

	private SubpackageDownloadUnitGroup _subpackageDownloadUnit;

	private float _lastTime;

	private float _lastDownloadSize;

	private bool _startCalSpeed;

	private bool _expand = true;

	private GameObject unitItemsParent;

	private List<SubpackageDownloadUnitItem> _downloadUnitItems;

	private const string speedFormat = "({0}/S) {1}";

	private SubPackageWindowController _subPackageWindowController;

	private float delayPercent = 0.05f;

	private float delayPercentTotalTime = 2f;

	private float delayPercentCurrentTime;

	public void Awake()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSubPackageItem>();
		}
		monoData.btnDownload.onClick.AddListener(OnDownloadButtonClicked);
		monoData.BtnArrow.onClick.AddListener(OnDownloadButtonClicked);
		monoData.BtnPause.onClick.AddListener(OnDownloadButtonClicked);
		monoData.btnExpand.onClick.AddListener(OnExpandClicked);
	}

	public void OnEnable()
	{
		Signals.Get<UpdateDownloadPackageSignal>().AddListener(UpdatePackageUI);
		Signals.Get<SubpackageUnitCompletedSignal>().AddListener(OnDownloadCompletedSignal);
		Signals.Get<UpdateBtnTextSignal>().AddListener(UpdateBtnText);
	}

	public void OnDisable()
	{
		Signals.Get<UpdateDownloadPackageSignal>().RemoveListener(UpdatePackageUI);
		Signals.Get<SubpackageUnitCompletedSignal>().RemoveListener(OnDownloadCompletedSignal);
		Signals.Get<UpdateBtnTextSignal>().RemoveListener(UpdateBtnText);
	}

	public void OnDestroy()
	{
		monoData.btnDownload.onClick.RemoveListener(OnDownloadButtonClicked);
		monoData.BtnArrow.onClick.RemoveListener(OnDownloadButtonClicked);
		monoData.BtnPause.onClick.RemoveListener(OnDownloadButtonClicked);
		monoData.btnExpand.onClick.RemoveListener(OnExpandClicked);
	}

	public float GetAverageSpeed()
	{
		float num = 0f;
		if (_downloadUnitItems != null)
		{
			foreach (SubpackageDownloadUnitItem downloadUnitItem in _downloadUnitItems)
			{
				num += downloadUnitItem.GetAverageSpeed();
			}
		}
		return num;
	}

	public void Refresh(SubPackageAllAssets data, SubPackageWindowController subPackageWindowController)
	{
		_subPackageWindowController = subPackageWindowController;
		if (data != null)
		{
			gameObject.SetActive(value: true);
			LocalizationManager.Instance.TryGetLanguage((ulong)data.PackageShowName, out var value);
			monoData.txtPackageName.text = value;
			_packageName = data.PackageName;
			_subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnitGroup(data.PackageName);
			if (_subpackageDownloadUnit == null)
			{
				monoData.btnDownload.gameObject.SetActive(value: true);
				monoData.BtnArrow.gameObject.SetActive(value: false);
				monoData.BtnPause.gameObject.SetActive(value: false);
				_subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.CreateDownloadPackage(data.PackageName);
				monoData.txtDownload.text = SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetDownloadedSize()) + " / " + SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetTotalSize());
				monoData.progress.fillAmount = _subpackageDownloadUnit.GetDownloadedSize() / _subpackageDownloadUnit.GetTotalSize();
			}
			UpdatePackageUI(_packageName);
			RefreshItems();
			return;
		}
		gameObject.SetActive(value: false);
		if (_downloadUnitItems != null)
		{
			for (int i = 0; i < _downloadUnitItems.Count; i++)
			{
				_downloadUnitItems.get_Item(i).gameObject.SetActive(value: false);
			}
		}
	}

	public void RefreshItems()
	{
		monoData.expandOff.SetActive(!_expand);
		monoData.expandOn.SetActive(_expand);
		if (_expand)
		{
			if (unitItemsParent == null)
			{
				unitItemsParent = AssetFacade4Lobby.InstantiateGameObject("Assets/GameRes/UI/Lobby/Prefab/Dowmload/SubpackageTaskParentItems.prefab", transform.parent);
			}
			else
			{
				unitItemsParent.gameObject.SetActive(value: true);
			}
			unitItemsParent.transform.SetSiblingIndex(transform.GetSiblingIndex() + 1);
			if (_downloadUnitItems == null)
			{
				_downloadUnitItems = new List<SubpackageDownloadUnitItem>();
			}
			int count = _downloadUnitItems.Count;
			List<string> allAsset2Group = SubpackageDownloadUnitManager.Instance.GetAllAsset2Group(_packageName);
			if (allAsset2Group == null)
			{
				return;
			}
			for (int i = 0; i < allAsset2Group.Count - count; i++)
			{
				GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("Assets/GameRes/UI/Lobby/Prefab/Dowmload/SubpackageDownloadUnitItem.prefab", unitItemsParent.transform);
				if (gameObject != null)
				{
					_downloadUnitItems.Add(gameObject.GetComponent<SubpackageDownloadUnitItem>());
				}
			}
			for (int j = 0; j < _downloadUnitItems.Count; j++)
			{
				if (j < allAsset2Group.Count)
				{
					string text = allAsset2Group.get_Item(allAsset2Group.Count - j - 1);
					if (!SubpackageDownloadUnitManager.Instance.CheckGroupIsDownloaded(text))
					{
						_downloadUnitItems.get_Item(j).Refresh(text, _subPackageWindowController);
						_downloadUnitItems.get_Item(j).gameObject.SetActive(value: true);
					}
					else
					{
						_downloadUnitItems.get_Item(j).gameObject.SetActive(value: false);
					}
				}
				else
				{
					_downloadUnitItems.get_Item(j).gameObject.SetActive(value: false);
				}
			}
		}
		else if (unitItemsParent != null)
		{
			unitItemsParent.gameObject.SetActive(value: false);
		}
	}

	private void OnExpandClicked()
	{
		_expand = !_expand;
		RefreshItems();
	}

	private void OnDownloadButtonClicked()
	{
		if (_packageName != null)
		{
			if (_subpackageDownloadUnit == null)
			{
				return;
			}
			if (_subpackageDownloadUnit == null)
			{
				SubpackageDownloadUnitManager.Instance.DownloadPackage(_packageName);
				return;
			}
			switch (_subpackageDownloadUnit.GetSubpackageDownloadUnitState())
			{
			case SubpackageDownloadUnitState.Start:
				_subpackageDownloadUnit.Pause();
				break;
			case SubpackageDownloadUnitState.None:
			case SubpackageDownloadUnitState.Pause:
				SubpackageDownloadUnitManager.Instance.DownloadPackage(_packageName);
				break;
			}
		}
		else
		{
			Debug.LogError("No package data available for download.");
		}
	}

	private void OnDownloadCompletedSignal(string unitName)
	{
		UpdatePackageUI(unitName);
		_subPackageWindowController.Refresh();
		if (unitName == _packageName)
		{
			monoData.btnDownloadDesc.gameObject.SetActive(value: false);
			monoData.btnArrowDesc.gameObject.SetActive(value: false);
			monoData.btnPauseDesc.gameObject.SetActive(value: false);
		}
	}

	private void UpdatePackageUI(string packageName)
	{
		switch (_subpackageDownloadUnit.GetSubpackageDownloadUnitState())
		{
		case SubpackageDownloadUnitState.None:
			_startCalSpeed = false;
			monoData.btnDownload.gameObject.SetActive(value: true);
			monoData.BtnArrow.gameObject.SetActive(value: false);
			monoData.BtnPause.gameObject.SetActive(value: false);
			monoData.progress.fillAmount = _subpackageDownloadUnit.GetDownloadedSize() / _subpackageDownloadUnit.GetTotalSize();
			monoData.txtDownload.text = SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetTotalSize() - _subpackageDownloadUnit.GetDownloadedSize());
			if (_subpackageDownloadUnit.IsInDownloadQueue())
			{
				monoData.btnDownloadDesc.text = LocalizationManager.Instance.GetLanguage(2216uL);
			}
			else
			{
				monoData.btnDownloadDesc.text = LocalizationManager.Instance.GetLanguage(180004uL);
			}
			break;
		case SubpackageDownloadUnitState.Start:
		{
			monoData.btnDownload.gameObject.SetActive(value: false);
			monoData.BtnArrow.gameObject.SetActive(value: false);
			monoData.BtnPause.gameObject.SetActive(value: true);
			float num = _subpackageDownloadUnit.GetDownloadedSize() / _subpackageDownloadUnit.GetTotalSize();
			float num2 = 0f;
			if (num < 1f)
			{
				num2 = num * (1f - delayPercent);
				delayPercentCurrentTime = Time.realtimeSinceStartup;
			}
			else
			{
				num2 = math.min(1f, num * (1f - delayPercent) + delayPercent * (Time.realtimeSinceStartup - delayPercentCurrentTime) / delayPercentTotalTime);
			}
			monoData.progress.fillAmount = num2;
			monoData.btnPauseDesc.text = $"{num * 100f:F2}%";
			_subpackageDownloadUnit.GetDownloadedSize();
			monoData.txtDownload.text = $"({SubpackageUtils.AutoConvertSize(GetAverageSpeed())}/S) {SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetTotalSize() - _subpackageDownloadUnit.GetDownloadedSize())}";
			break;
		}
		case SubpackageDownloadUnitState.Pause:
		{
			_startCalSpeed = false;
			monoData.btnDownload.gameObject.SetActive(value: false);
			monoData.BtnArrow.gameObject.SetActive(value: true);
			monoData.BtnPause.gameObject.SetActive(value: false);
			monoData.txtDownload.text = SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetTotalSize() - _subpackageDownloadUnit.GetDownloadedSize());
			if (_subpackageDownloadUnit.IsInDownloadQueue())
			{
				monoData.btnArrowDesc.text = LocalizationManager.Instance.GetLanguage(2216uL);
			}
			else
			{
				monoData.btnArrowDesc.text = LocalizationManager.Instance.GetLanguage(933uL);
			}
			float fillAmount = _subpackageDownloadUnit.GetDownloadedSize() / _subpackageDownloadUnit.GetTotalSize();
			monoData.progress.fillAmount = fillAmount;
			break;
		}
		case SubpackageDownloadUnitState.Done:
			_startCalSpeed = false;
			monoData.btnDownload.gameObject.SetActive(value: false);
			monoData.BtnArrow.gameObject.SetActive(value: false);
			monoData.BtnPause.gameObject.SetActive(value: false);
			monoData.txtDownload.text = "";
			monoData.progress.fillAmount = _subpackageDownloadUnit.GetDownloadedSize() / _subpackageDownloadUnit.GetTotalSize();
			break;
		case SubpackageDownloadUnitState.Delete:
			break;
		}
	}

	private void UpdateBtnText(string packageName, string text)
	{
		if (!(_subpackageDownloadUnit.UnitName == packageName))
		{
			monoData.txtDownload.text = text;
		}
	}
}
