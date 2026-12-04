using System.Collections;
using CSnap.Client;
using UnityEngine;
using cfg.common;

public class SubpackageModeItemLoopCell : AUILoopCell
{
	private const ulong WaitingDownload = 934uL;

	private const ulong PausedDownload = 933uL;

	public MonoSubpackageModeItemLoopCell monoData;

	private string _packageName;

	private SubpackageDownloadUnit _subpackageDownloadUnit;

	public override void OnInitCell()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSubpackageModeItemLoopCell>();
		}
		monoData.btnDownload.onClick.AddListener(OnDownloadButtonClicked);
		monoData.BtnArrow.onClick.AddListener(OnDownloadButtonClicked);
		monoData.BtnPause.onClick.AddListener(OnDownloadButtonClicked);
		Signals.Get<UpdateDownloadPackageSignal>().AddListener(UpdatePackageUI);
		Signals.Get<SubpackageUnitCompletedSignal>().AddListener(OnDownloadCompletedSignal);
		Signals.Get<UpdateBtnTextSignal>().AddListener(UpdateBtnText);
	}

	public override void OnReleaseCell()
	{
		monoData.btnDownload.onClick.RemoveListener(OnDownloadButtonClicked);
		monoData.BtnArrow.onClick.RemoveListener(OnDownloadButtonClicked);
		monoData.BtnPause.onClick.RemoveListener(OnDownloadButtonClicked);
		Signals.Get<UpdateDownloadPackageSignal>().RemoveListener(UpdatePackageUI);
		Signals.Get<SubpackageUnitCompletedSignal>().RemoveListener(OnDownloadCompletedSignal);
		Signals.Get<UpdateBtnTextSignal>().RemoveListener(UpdateBtnText);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		if (dataList.get_Item(index) is int num)
		{
			SceneGameModeConfig sceneGameModeConfig = PbConfigManager.GetTables().TbGameModesConfig.Get(num);
			LocalizationManager.Instance.TryGetLanguage((ulong)PbConfigManager.GetTables().TbBaseSceneConfig.Get(sceneGameModeConfig.IdScene).Name.Value, out var value);
			monoData.txtPackageName.text = value;
			_packageName = SubpackageDownloadUnitManager.Instance.GetTagBySceneId(num);
			_subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(_packageName);
			if (_subpackageDownloadUnit == null)
			{
				monoData.btnDownload.gameObject.SetActive(value: true);
				monoData.BtnArrow.gameObject.SetActive(value: false);
				monoData.BtnPause.gameObject.SetActive(value: false);
				_subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.DownloadTag(_packageName, null, add2DownloadQueue: false);
				monoData.txtDownload.text = "<color=#FFF65E>" + SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetDownloadedSize()) + "</color> / " + SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetTotalSize());
			}
			UpdatePackageUI(_packageName);
		}
	}

	private void OnDownloadButtonClicked()
	{
		if (_packageName != null)
		{
			SubpackageDownloadUnit subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(_packageName);
			if (subpackageDownloadUnit == null)
			{
				SubpackageDownloadUnitManager.Instance.DownloadTag(_packageName);
			}
			else if (subpackageDownloadUnit.GetSubpackageDownloadUnitState() == SubpackageDownloadUnitState.Start)
			{
				SubpackageDownloadUnitManager.Instance.Pause(_packageName);
			}
			else if (subpackageDownloadUnit.GetSubpackageDownloadUnitState() == SubpackageDownloadUnitState.None || subpackageDownloadUnit.GetSubpackageDownloadUnitState() == SubpackageDownloadUnitState.Pause)
			{
				SubpackageDownloadUnitManager.Instance.DownloadTag(_packageName);
			}
		}
		else
		{
			Debug.LogError("No package data available for download.");
		}
	}

	private void OnDownloadCompletedSignal(string packageName)
	{
		if (packageName == _packageName)
		{
			monoData.btnDownload.gameObject.SetActive(value: false);
			monoData.BtnArrow.gameObject.SetActive(value: false);
			monoData.BtnPause.gameObject.SetActive(value: false);
			monoData.txtDownload.text = "";
			monoData.btnDownload.interactable = false;
		}
	}

	private void UpdatePackageUI(string packageName)
	{
		if (!(packageName != _subpackageDownloadUnit.UnitName) || _subpackageDownloadUnit.IsContainTag(packageName))
		{
			switch (_subpackageDownloadUnit.GetSubpackageDownloadUnitState())
			{
			case SubpackageDownloadUnitState.None:
			{
				monoData.btnDownload.gameObject.SetActive(value: true);
				monoData.BtnArrow.gameObject.SetActive(value: false);
				monoData.BtnPause.gameObject.SetActive(value: false);
				string text = SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetDownloadedSize());
				string text2 = SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetTotalSize());
				monoData.txtDownload.text = "<color=#FFF65E>" + text + "</color> / " + text2;
				break;
			}
			case SubpackageDownloadUnitState.Start:
			{
				monoData.btnDownload.gameObject.SetActive(value: false);
				monoData.BtnArrow.gameObject.SetActive(value: false);
				monoData.BtnPause.gameObject.SetActive(value: true);
				string text = SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetDownloadedSize());
				string text2 = SubpackageUtils.AutoConvertSize(_subpackageDownloadUnit.GetTotalSize());
				monoData.txtDownload.text = "<color=#FFF65E>" + text + "</color> / " + text2;
				break;
			}
			case SubpackageDownloadUnitState.Pause:
				monoData.btnDownload.gameObject.SetActive(value: false);
				monoData.BtnArrow.gameObject.SetActive(value: true);
				monoData.BtnPause.gameObject.SetActive(value: false);
				monoData.txtDownload.text = LocalizationManager.Instance.GetLanguage(933uL);
				_ = _subpackageDownloadUnit.GetDownloadedSize() / _subpackageDownloadUnit.GetTotalSize();
				break;
			case SubpackageDownloadUnitState.Done:
				monoData.btnDownload.gameObject.SetActive(value: false);
				monoData.BtnArrow.gameObject.SetActive(value: false);
				monoData.BtnPause.gameObject.SetActive(value: false);
				monoData.txtDownload.text = "";
				break;
			case SubpackageDownloadUnitState.Delete:
				break;
			}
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
