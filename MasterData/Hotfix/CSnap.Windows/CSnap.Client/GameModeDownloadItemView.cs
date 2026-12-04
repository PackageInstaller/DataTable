using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class GameModeDownloadItemView : AUIItemView
{
	[SerializeField]
	public GameObject goDownloadRoot;

	[SerializeField]
	public UIButton btnDownload;

	[SerializeField]
	public GameObject goPause;

	[SerializeField]
	public GameObject goArrow;

	[SerializeField]
	public GameObject goDownload;

	[SerializeField]
	public UITextMeshPro txtNum;

	[SerializeField]
	public Image imgProgress;

	private int _lobbyGameModeId;

	private List<string> _listAllTag = new List<string>();

	private List<string> _listDownloadTag = new List<string>();

	public SubpackageDownloadUnitState State
	{
		get
		{
			if (_lobbyGameModeId == 0)
			{
				return SubpackageDownloadUnitState.Done;
			}
			foreach (string item in _listDownloadTag)
			{
				if (!SubpackageDownloadUnitManager.Instance.CheckUnitDownload(item))
				{
					SubpackageDownloadUnit subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(item);
					if (subpackageDownloadUnit != null)
					{
						return subpackageDownloadUnit.GetSubpackageDownloadUnitState();
					}
				}
			}
			return SubpackageDownloadUnitState.Done;
		}
	}

	protected override void OnOpen()
	{
		if (btnDownload != null)
		{
			btnDownload.onClick.AddListener(OnButtonDownloadClick);
		}
		Signals.Get<UpdateDownloadPackageSignal>().AddListener(UpdatePackageUI);
		Signals.Get<SubpackageUnitCompletedSignal>().AddListener(OnAssetsTagCompletedSignal);
	}

	protected override void OnClose()
	{
		if (btnDownload != null)
		{
			btnDownload.onClick.RemoveListener(OnButtonDownloadClick);
		}
		Signals.Get<UpdateDownloadPackageSignal>().RemoveListener(UpdatePackageUI);
		Signals.Get<SubpackageUnitCompletedSignal>().RemoveListener(OnAssetsTagCompletedSignal);
	}

	private void Refresh()
	{
		SubpackageDownloadUnit subpackageDownloadUnit = null;
		foreach (string item in _listAllTag)
		{
			subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(item);
			if (subpackageDownloadUnit == null)
			{
				SubpackageDownloadUnitManager.Instance.DownloadTag(item, null, add2DownloadQueue: false);
			}
		}
		SubpackageDownloadUnitState state = State;
		float num = 0f;
		float num2 = 0f;
		switch (state)
		{
		case SubpackageDownloadUnitState.None:
		case SubpackageDownloadUnitState.Delete:
			UIUtils.SetActive(goDownloadRoot, flag: true);
			UIUtils.SetActive(goPause, flag: false);
			UIUtils.SetActive(goArrow, flag: false);
			UIUtils.SetActive(goDownload, flag: true);
			if (!(txtNum != null))
			{
				break;
			}
			foreach (string item2 in _listAllTag)
			{
				subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(item2);
				if (subpackageDownloadUnit != null && subpackageDownloadUnit.GetSubpackageDownloadUnitState() != SubpackageDownloadUnitState.Done)
				{
					num += subpackageDownloadUnit.GetTotalSize();
				}
			}
			txtNum.SetText(SubpackageUtils.AutoConvertSize(num));
			break;
		case SubpackageDownloadUnitState.Pause:
			UIUtils.SetActive(goDownloadRoot, flag: true);
			UIUtils.SetActive(goPause, flag: false);
			UIUtils.SetActive(goArrow, flag: true);
			UIUtils.SetActive(goDownload, flag: false);
			break;
		case SubpackageDownloadUnitState.Start:
			UIUtils.SetActive(goDownloadRoot, flag: true);
			UIUtils.SetActive(goPause, flag: true);
			UIUtils.SetActive(goArrow, flag: false);
			UIUtils.SetActive(goDownload, flag: false);
			break;
		case SubpackageDownloadUnitState.Done:
			UIUtils.SetActive(goDownloadRoot, flag: false);
			if (txtNum != null)
			{
				txtNum.SetText("");
			}
			break;
		}
		if (state != SubpackageDownloadUnitState.Start && state != SubpackageDownloadUnitState.Pause)
		{
			return;
		}
		foreach (string item3 in _listDownloadTag)
		{
			subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(item3);
			if (subpackageDownloadUnit != null)
			{
				num2 += subpackageDownloadUnit.GetDownloadedSize();
			}
		}
		foreach (string item4 in _listAllTag)
		{
			subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(item4);
			if (subpackageDownloadUnit != null)
			{
				num += subpackageDownloadUnit.GetTotalSize();
			}
		}
		if (txtNum != null)
		{
			txtNum.SetText(SubpackageUtils.AutoConvertSize(num2) + "/" + SubpackageUtils.AutoConvertSize(num));
		}
		if (imgProgress != null)
		{
			imgProgress.fillAmount = ((num == 0f) ? 1f : (num2 * 100f / num * 0.01f));
		}
	}

	private void OnButtonDownloadClick()
	{
		if (_lobbyGameModeId == 0)
		{
			return;
		}
		switch (State)
		{
		case SubpackageDownloadUnitState.None:
		case SubpackageDownloadUnitState.Pause:
		case SubpackageDownloadUnitState.Delete:
			foreach (string item in _listDownloadTag)
			{
				SubpackageDownloadUnitManager.Instance.DownloadTag(item);
			}
			break;
		case SubpackageDownloadUnitState.Start:
			foreach (string item2 in _listDownloadTag)
			{
				SubpackageDownloadUnitManager.Instance.Pause(item2);
			}
			break;
		}
		Refresh();
	}

	private void UpdatePackageUI(string tag)
	{
		if (_listDownloadTag.Contains(tag))
		{
			Refresh();
		}
	}

	private void OnAssetsTagCompletedSignal(string tag)
	{
		if (!_listDownloadTag.Contains(tag))
		{
			return;
		}
		Refresh();
		if (State != SubpackageDownloadUnitState.Done || _listDownloadTag.Count == _listAllTag.Count)
		{
			return;
		}
		string language = LocalizationManager.Instance.GetLanguage(166705uL);
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(_lobbyGameModeId);
		if (gameModeLobby == null)
		{
			return;
		}
		language = string.Format(language, LocalizationManager.Instance.GetLanguage((ulong)gameModeLobby.GameModeName.Value));
		MonoSingleton<UIViewManager>.Instance.ShowMessageBox(language, LocalizationManager.Instance.GetLanguage(711uL), 4, () =>
		{
			foreach (string item in _listAllTag)
			{
				SubpackageDownloadUnitManager.Instance.DownloadTag(item);
			}
		}, null, null, (bool isOn) =>
		{
			if (isOn)
			{
				PlayerPrefsManager.SetTodayNoTips("SubpackageModeDownTip");
			}
		}, "", 0, null, "SubpackageModeDownTip");
	}

	public void Refresh(int lobbyGameModeId)
	{
		if (_lobbyGameModeId != lobbyGameModeId)
		{
			_lobbyGameModeId = lobbyGameModeId;
			_listAllTag.Clear();
			_listDownloadTag.Clear();
			GameModeLobby tbGML = PbConfigManager.GetTables().TbGameModeLobby.Get(_lobbyGameModeId);
			ModelConfig model = ModelFacade4All.GetModel<ModelConfig>();
			model.GetGameModeAllDownLoadTag(tbGML, ref _listAllTag);
			model.GetGameModeDownLoadTag(tbGML, ref _listDownloadTag);
			Refresh();
		}
	}
}
