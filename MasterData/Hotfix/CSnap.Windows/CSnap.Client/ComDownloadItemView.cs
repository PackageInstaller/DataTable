using System.Collections.Generic;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ComDownloadItemView : AUIItemView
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

	private List<string> _listTags = new List<string>();

	public SubpackageDownloadUnitState State
	{
		get
		{
			if (_listTags.Count == 0)
			{
				return SubpackageDownloadUnitState.Done;
			}
			foreach (string listTag in _listTags)
			{
				if (!SubpackageDownloadUnitManager.Instance.CheckUnitDownload(listTag))
				{
					SubpackageDownloadUnit subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(listTag);
					if (subpackageDownloadUnit != null && subpackageDownloadUnit.GetSubpackageDownloadUnitState() != SubpackageDownloadUnitState.Done)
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
		Signals.Get<SubpackageTagCompletedSignal>().AddListener(OnAssetsTagCompletedSignal);
	}

	protected override void OnClose()
	{
		if (btnDownload != null)
		{
			btnDownload.onClick.RemoveListener(OnButtonDownloadClick);
		}
		Signals.Get<UpdateDownloadPackageSignal>().RemoveListener(UpdatePackageUI);
		Signals.Get<SubpackageTagCompletedSignal>().RemoveListener(OnAssetsTagCompletedSignal);
	}

	private void Refresh()
	{
		foreach (string listTag in _listTags)
		{
			if (!SubpackageDownloadUnitManager.Instance.CheckUnitDownload(listTag) && SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(listTag) == null)
			{
				SubpackageDownloadUnitManager.Instance.DownloadTag(listTag, null, add2DownloadQueue: false);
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
			foreach (string listTag2 in _listTags)
			{
				SubpackageDownloadUnit subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(listTag2);
				if (subpackageDownloadUnit != null)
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
		if (state != SubpackageDownloadUnitState.Pause && state != SubpackageDownloadUnitState.Start)
		{
			return;
		}
		foreach (string listTag3 in _listTags)
		{
			SubpackageDownloadUnit subpackageDownloadUnit2 = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(listTag3);
			if (subpackageDownloadUnit2 != null)
			{
				num += subpackageDownloadUnit2.GetTotalSize();
				num2 += subpackageDownloadUnit2.GetDownloadedSize();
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
		if (_listTags.Count == 0)
		{
			return;
		}
		switch (State)
		{
		case SubpackageDownloadUnitState.None:
		case SubpackageDownloadUnitState.Pause:
		case SubpackageDownloadUnitState.Delete:
			foreach (string listTag in _listTags)
			{
				SubpackageDownloadUnitManager.Instance.DownloadTag(listTag);
			}
			break;
		case SubpackageDownloadUnitState.Start:
			foreach (string listTag2 in _listTags)
			{
				SubpackageDownloadUnitManager.Instance.Pause(listTag2);
			}
			break;
		}
		Refresh();
	}

	private void OnAssetsTagCompletedSignal(string tag)
	{
		if (_listTags.Contains(tag))
		{
			Refresh();
		}
	}

	private void UpdatePackageUI(string tag)
	{
		if (_listTags.Contains(tag))
		{
			Refresh();
		}
	}

	public void Refresh(string[] aryTags)
	{
		_listTags.Clear();
		if (aryTags != null)
		{
			_listTags.AddRange(aryTags);
		}
		Refresh();
	}

	public void Refresh(string tag)
	{
		_listTags.Clear();
		_listTags.Add(tag);
		Refresh();
	}
}
