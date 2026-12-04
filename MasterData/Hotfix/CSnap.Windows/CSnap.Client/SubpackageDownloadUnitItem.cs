using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class SubpackageDownloadUnitItem : MonoBehaviour
{
	private MonoSubpackageDownloadUnitItem monoData;

	private DownloadAverageCalculator _speed;

	private SubpackageDownloadUnit _subpackageDownloadUnit;

	private string _unitName;

	private float _lastTime;

	private float _lastDownloadSize;

	private bool _startCalSpeed;

	private ulong _describeName;

	private SubPackageWindowController _subPackageWindowController;

	public void Awake()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSubpackageDownloadUnitItem>();
		}
		monoData.btnDownload.onClick.AddListener(OnDownloadButtonClicked);
		monoData.BtnArrow.onClick.AddListener(OnDownloadButtonClicked);
		monoData.BtnPause.onClick.AddListener(OnDownloadButtonClicked);
		_speed = new DownloadAverageCalculator(50);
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
		_speed.Clear();
	}

	private void OnDownloadButtonClicked()
	{
		if (_unitName != null)
		{
			if (_subpackageDownloadUnit != null)
			{
				switch (_subpackageDownloadUnit.GetSubpackageDownloadUnitState())
				{
				case SubpackageDownloadUnitState.Start:
					SubpackageDownloadUnitManager.Instance.Pause(_unitName);
					break;
				case SubpackageDownloadUnitState.None:
				case SubpackageDownloadUnitState.Pause:
					SubpackageDownloadUnitManager.Instance.DownloadUnit(_unitName);
					break;
				}
			}
		}
		else
		{
			Debug.LogError("No package data available for download.");
		}
	}

	public void Refresh(string unitName, SubPackageWindowController subPackageWindowController)
	{
		_subPackageWindowController = subPackageWindowController;
		if (string.IsNullOrEmpty(_unitName) || !_unitName.Equals(unitName) || _subpackageDownloadUnit == null)
		{
			_unitName = unitName;
			monoData.btnDownload.gameObject.SetActive(value: true);
			monoData.BtnArrow.gameObject.SetActive(value: false);
			monoData.BtnPause.gameObject.SetActive(value: false);
			_subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(_unitName);
		}
		foreach (SubPackageAssetsGroups data in PbConfigManager.GetTables().TbSubPackageAssetGroups.DataList)
		{
			if (data.GroupName.Equals(_unitName))
			{
				_describeName = (ulong)data.Describe.Value;
				break;
			}
		}
		UpdatePackageUI(_unitName);
	}

	private void OnDownloadCompletedSignal(string unitName)
	{
		UpdatePackageUI(unitName);
		_subPackageWindowController.Refresh();
		if (unitName == _subpackageDownloadUnit.UnitName)
		{
			monoData.pending.SetActive(value: false);
		}
	}

	private void UpdatePackageUI(string packageName)
	{
		if (_subpackageDownloadUnit == null)
		{
			return;
		}
		SubpackageDownloadUnitState tempDownloadState = SubpackageDownloadUnitManager.Instance.GetTempDownloadState(_subpackageDownloadUnit.UnitName);
		monoData.pending.SetActive(SubpackageDownloadUnitManager.Instance.IsInDownloadQueue(_subpackageDownloadUnit.UnitName) && tempDownloadState != SubpackageDownloadUnitState.Start);
		switch (tempDownloadState)
		{
		case SubpackageDownloadUnitState.None:
		{
			_startCalSpeed = false;
			_speed.Clear();
			monoData.btnDownload.gameObject.SetActive(value: true);
			monoData.BtnArrow.gameObject.SetActive(value: false);
			monoData.BtnPause.gameObject.SetActive(value: false);
			string text = SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetTotalSize() - _subpackageDownloadUnit.GetDownloadedSize());
			monoData.txtDownload.text = text;
			monoData.txtPackageName.text = LocalizationManager.Instance.GetLanguage(_describeName);
			monoData.progress.fillAmount = _subpackageDownloadUnit.GetDownloadedSize() / _subpackageDownloadUnit.GetTotalSize();
			break;
		}
		case SubpackageDownloadUnitState.Start:
		{
			monoData.btnDownload.gameObject.SetActive(value: false);
			monoData.BtnArrow.gameObject.SetActive(value: false);
			monoData.BtnPause.gameObject.SetActive(value: true);
			monoData.progress.fillAmount = _subpackageDownloadUnit.GetDownloadedSize() / _subpackageDownloadUnit.GetTotalSize();
			float downloadedSize = _subpackageDownloadUnit.GetDownloadedSize();
			if (!_startCalSpeed)
			{
				_startCalSpeed = true;
				_lastTime = Time.realtimeSinceStartup;
				_lastDownloadSize = downloadedSize;
			}
			else if (Time.realtimeSinceStartup - _lastTime > 0.05f)
			{
				_lastTime = Time.realtimeSinceStartup;
				float value = (downloadedSize - _lastDownloadSize) / 0.05f;
				_speed.AddValue(value);
				_lastDownloadSize = downloadedSize;
			}
			monoData.txtPackageName.text = LocalizationManager.Instance.GetLanguage(_describeName);
			monoData.txtDownload.text = SubpackageUtils.AutoConvertSize(_speed.GetAverage()) + "/S";
			break;
		}
		case SubpackageDownloadUnitState.Pause:
		{
			_startCalSpeed = false;
			monoData.btnDownload.gameObject.SetActive(value: false);
			monoData.BtnArrow.gameObject.SetActive(value: true);
			monoData.BtnPause.gameObject.SetActive(value: false);
			string text = SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetTotalSize() - _subpackageDownloadUnit.GetDownloadedSize());
			float fillAmount = _subpackageDownloadUnit.GetDownloadedSize() / _subpackageDownloadUnit.GetTotalSize();
			monoData.progress.fillAmount = fillAmount;
			monoData.txtPackageName.text = LocalizationManager.Instance.GetLanguage(_describeName);
			monoData.txtDownload.text = text;
			_speed.Clear();
			break;
		}
		case SubpackageDownloadUnitState.Done:
		{
			_startCalSpeed = false;
			monoData.btnDownload.gameObject.SetActive(value: false);
			monoData.BtnArrow.gameObject.SetActive(value: false);
			monoData.BtnPause.gameObject.SetActive(value: false);
			monoData.progress.fillAmount = _subpackageDownloadUnit.GetDownloadedSize() / _subpackageDownloadUnit.GetTotalSize();
			string text = SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetTotalSize());
			monoData.txtPackageName.text = LocalizationManager.Instance.GetLanguage(_describeName);
			monoData.txtDownload.text = text;
			_speed.Clear();
			break;
		}
		case SubpackageDownloadUnitState.Delete:
			break;
		}
	}

	public float GetAverageSpeed()
	{
		return _speed.GetAverage();
	}

	private void UpdateBtnText(string packageName, string text)
	{
		_ = _subpackageDownloadUnit.UnitName == packageName;
	}
}
