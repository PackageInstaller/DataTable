#define LOG_WARNING
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoCsmsg;
using UnityEngine;
using cfg.client;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class SubPackageWindowController : AWindowController
{
	private MonoSubPackageWindowController monoData;

	private List<SubPackageAllAssets> packagesTable;

	public Color normalColor = new Color(199f / 255f, 233f / 255f, 237f / 255f);

	public Color unselectedColor = new Color(194f / 255f, 214f / 255f, 216f / 255f);

	private UIButton currentSelectedButton;

	private List<SubpackageItemLoopCell> _itemLoopCell;

	private void InitSubPackage()
	{
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			Refresh();
		}
		else
		{
			Log.Warning("没有启用分包功能，但打开了下载中心");
		}
	}

	public void Refresh()
	{
		packagesTable = PbConfigManager.GetTables().TbSubPackageAllAssets.DataList.Where((SubPackageAllAssets package) => package.IsEnable && !package.IsNecessary && !SubpackageDownloadUnitManager.Instance.CheckPackageIsDownloaded(package.PackageName)).ToList();
		bool flag = packagesTable == null || packagesTable.Count <= 0;
		RefreshReward(flag);
		monoData.EmptyTip.SetActive(flag);
		monoData.downloadLocked.SetActive(flag);
		monoData.btnAllDownloadChange.gameObject.SetActive(!flag);
		RefreshItems();
		SetAllButtonText();
	}

	private void RefreshItems()
	{
		if (_itemLoopCell == null)
		{
			_itemLoopCell = new List<SubpackageItemLoopCell>();
		}
		int count = _itemLoopCell.Count;
		for (int i = 0; i < packagesTable.Count - count; i++)
		{
			GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("Assets/GameRes/UI/Lobby/Prefab/Dowmload/SubPackageTaskItem.prefab", monoData.Content);
			if (gameObject != null)
			{
				_itemLoopCell.Add(gameObject.GetComponent<SubpackageItemLoopCell>());
			}
		}
		for (int j = 0; j < _itemLoopCell.Count; j++)
		{
			if (j < packagesTable.Count)
			{
				_itemLoopCell.get_Item(j).Refresh(packagesTable.get_Item(j), this);
			}
			else
			{
				_itemLoopCell.get_Item(j).Refresh(null, this);
			}
		}
	}

	private void RefreshReward(bool showLocked)
	{
		bool flag = ModelFacade4All.GetModel<ModelDecoration>().CheckSubpackageReward();
		if (showLocked && !flag)
		{
			monoData.reward.SetActive(value: true);
			monoData.rewardLock.SetActive(value: false);
		}
		else
		{
			monoData.reward.SetActive(value: false);
			monoData.rewardLock.SetActive(value: true);
		}
		List<int> intArray = PbConfigManager.GetTables().TbGameConst.Get(30006).IntArray;
		if (intArray.Count > 1)
		{
			int num = intArray.get_Item(0);
			int num2 = intArray.get_Item(1);
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num);
			string language = LocalizationManager.Instance.GetLanguage((ulong)itemsBase.Name);
			int icon = itemsBase.Icon;
			Sprite sprite = AssetFacade4Lobby.LoadSprite(PbConfigManager.GetTables().TBIcon.Get(icon).SpritePath);
			if (sprite != null)
			{
				monoData.rewardIcon.sprite = sprite;
			}
			else
			{
				CSnapLogInstance.Warning($"Image加载资源失败，请检查, 道具id:{num}");
			}
			if (flag)
			{
				monoData.rewardTxt.text = LocalizationManager.Instance.GetLanguage(3476uL);
				monoData.rewardLockTxt.text = LocalizationManager.Instance.GetLanguage(3476uL);
			}
			else if (showLocked && !flag)
			{
				monoData.rewardTxt.text = string.Format(LocalizationManager.Instance.GetLanguage(3475uL), language, num2);
				monoData.rewardLockTxt.text = string.Format(LocalizationManager.Instance.GetLanguage(3475uL), language, num2);
			}
			else
			{
				monoData.rewardTxt.text = string.Format(LocalizationManager.Instance.GetLanguage(2215uL), language, num2);
				monoData.rewardLockTxt.text = string.Format(LocalizationManager.Instance.GetLanguage(2215uL), language, num2);
			}
		}
	}

	protected override void OnOpen()
	{
		InitSubPackage();
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	private void SetAllButtonText()
	{
		monoData.txtEnterAllDownload.text = LocalizationManager.Instance.GetLanguage((ulong)(SubpackageDownloadUnitManager.Instance.HasSubpackageDownloading() ? 411 : 410));
	}

	private void JumpSetting()
	{
		SettingWindowParameterData param = new SettingWindowParameterData(4, 2);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingWindowController", param);
		Signals.Get<InGameSettingSignal>().Dispatch(arg1: false);
	}

	private void OnReward()
	{
		CS_GainDownloadAllResReward msg = GenericPool<CS_GainDownloadAllResReward>.Get();
		NetManager.Instance.Send(msg);
	}

	private void SetAllButtonChange()
	{
		if (SubpackageDownloadUnitManager.Instance.HasSubpackageDownloading())
		{
			foreach (SubPackageAllAssets item in packagesTable)
			{
				SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnitGroup(item.PackageName)?.Pause();
			}
			return;
		}
		foreach (SubPackageAllAssets item2 in packagesTable)
		{
			SubpackageDownloadUnitManager.Instance.DownloadPackage(item2.PackageName);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSubPackageWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.rewardBtn.onClick.AddListener(OnReward);
		monoData.btnAllDownloadChange.onClick.AddListener(SetAllButtonChange);
		monoData.jumpSettings.onClick.AddListener(JumpSetting);
		Signals.Get<UpdateDownloadPackageSignal>().AddListener(UpdateDownloadPackage);
		Signals.Get<SubpackageUnitCompletedSignal>().AddListener(SubpackageUnitCompletedSignalAction);
	}

	protected override void RemoveListeners()
	{
		monoData.rewardBtn.onClick.RemoveListener(OnReward);
		monoData.btnAllDownloadChange.onClick.RemoveListener(SetAllButtonChange);
		monoData.jumpSettings.onClick.RemoveListener(JumpSetting);
		Signals.Get<UpdateDownloadPackageSignal>().RemoveListener(UpdateDownloadPackage);
		Signals.Get<SubpackageUnitCompletedSignal>().RemoveListener(SubpackageUnitCompletedSignalAction);
	}

	private void SubpackageUnitCompletedSignalAction(string unitName)
	{
		foreach (SubPackageAllAssets item in packagesTable)
		{
			if (item.PackageName.Equals(unitName))
			{
				packagesTable.Remove(item);
				break;
			}
		}
		bool flag = packagesTable == null || packagesTable.Count <= 0;
		monoData.EmptyTip.SetActive(flag);
		monoData.downloadLocked.SetActive(flag);
		monoData.btnAllDownloadChange.gameObject.SetActive(!flag);
		RefreshReward(flag);
	}

	private void UpdateDownloadPackage(string unitName)
	{
		SetAllButtonText();
	}
}
