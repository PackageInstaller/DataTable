#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class ItemDetailsSourceCellItem : AUIItemView
{
	private enum UIBtnStyle
	{
		Default,
		Lottery,
		Skin
	}

	private MonoItemDetailsSourceCellItem _monoData;

	private int _id;

	private int _skinId;

	private UIButton _btn;

	private UIBtnStyle _uiBtnStyle;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoItemDetailsSourceCellItem>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
		_btn.onClick.AddListener(OnBtnClick);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_btn.onClick.RemoveListener(OnBtnClick);
	}

	public void SetData(int id)
	{
		_uiBtnStyle = UIBtnStyle.Default;
		_id = id;
		_skinId = 0;
		Navigate navigate = PbConfigManager.GetTables().TbNavigate.Get(_id);
		if (navigate == null)
		{
			CSnapLogInstance.Error("查询不到id" + _id);
			return;
		}
		_monoData.txtSourceDesc.SetTBText(navigate.Name);
		UIUtils.SetActive(_monoData.goSynthesis.gameObject, flag: false);
		UIUtils.SetActive(_monoData.txtNum.gameObject, flag: false);
		UIUtils.SetActive(_monoData.goGoto.gameObject, !MonoSingleton<UIViewManager>.Instance.IsInResultState());
		UIUtils.SetActive(_monoData.goLock.gameObject, flag: false);
	}

	public void SetLotteryType(bool isReceive, int lotteryid)
	{
		_uiBtnStyle = UIBtnStyle.Lottery;
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(lotteryid);
		_monoData.txtSourceDesc.SetTBText(lotteryTable.SubTittle);
		UIUtils.SetActive(_monoData.goLock.gameObject, flag: false);
		UIUtils.SetActive(_monoData.goGoto.gameObject, !isReceive);
		UIUtils.SetActive(_monoData.goComplete.gameObject, isReceive);
		UIUtils.SetActive(_monoData.goSynthesis.gameObject, flag: false);
		UIUtils.SetActive(_monoData.txtNum.gameObject, flag: false);
		string text = "LotteryMainWindowController";
		foreach (KeyValuePair<int, Navigate> item in PbConfigManager.GetTables().TbNavigate.DataMap)
		{
			if (item.Value.SParam1 == text && item.Value.IParam1 == lotteryid)
			{
				_id = item.Key;
				break;
			}
		}
	}

	public void SetWeaponSkinSynthesis(int skinId)
	{
		_uiBtnStyle = UIBtnStyle.Skin;
		_skinId = skinId;
		Tables tables = PbConfigManager.GetTables();
		WeaponSkin weaponSkin = tables.TbWeaponSkin.Get(skinId);
		if (weaponSkin != null && weaponSkin.Splinter != null && weaponSkin.Splinter.Count >= 2)
		{
			int num = weaponSkin.Splinter.get_Item(0);
			int costNum = weaponSkin.Splinter.get_Item(1);
			ItemsBase itemsBase = tables.TbItemsBase.Get(num);
			UIUtils.SetActive(_monoData.goSynthesis.gameObject, flag: true);
			UIUtils.SetActive(_monoData.txtNum.gameObject, flag: true);
			UIUtils.SetActive(_monoData.goGoto, flag: false);
			UIUtils.SetActive(_monoData.goLock, flag: false);
			if (itemsBase != null)
			{
				_monoData.txtSourceDesc.SetText(996uL);
				ModelFacade4All.GetModel<ModelItem>().GetItemCount(itemsBase.Id);
				_monoData.txtNum.SetText(UIUtils.GetTextCostTwoShow(num, costNum));
				UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgSynthesisIcon);
			}
		}
	}

	private void OnBtnClick()
	{
		if (MonoSingleton<GuideManager>.Instance.Guiding)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen(_window.ScreenId);
			return;
		}
		switch (_uiBtnStyle)
		{
		case UIBtnStyle.Default:
		case UIBtnStyle.Lottery:
			MonoSingleton<UIViewManager>.Instance.CloseScreen(_window.ScreenId);
			MonoSingleton<UIViewManager>.Instance.CloseAllFunctionPanels();
			NavigateController.Instance.DoActivityNavigateByNavId(_id);
			break;
		case UIBtnStyle.Skin:
		{
			Tables tables = PbConfigManager.GetTables();
			WeaponSkin weaponSkin = tables.TbWeaponSkin.Get(_skinId);
			if (weaponSkin == null || weaponSkin.Splinter == null || weaponSkin.Splinter.Count < 2)
			{
				break;
			}
			int num = weaponSkin.Splinter.get_Item(0);
			int num2 = weaponSkin.Splinter.get_Item(1);
			ItemsBase itemsBase = tables.TbItemsBase.Get(num);
			ModelSkin modelSkin = ModelFacade4All.GetModel<ModelSkin>();
			if (itemsBase == null)
			{
				CSnapLogInstance.Error($"找不到ItemsBase：{num}");
			}
			else if (ModelFacade4All.GetModel<ModelItem>().GetItemCount(num) >= num2)
			{
				LocalizationManager.Instance.TryGetLanguage(791uL, out var value);
				LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value2);
				value = string.Format(value, num2, value2);
				MonoSingleton<UIViewManager>.Instance.ShowMessageBox(value, LocalizationManager.Instance.GetLanguage(711uL), 0, () =>
				{
					modelSkin.On_CS_WeaponSkinSynthesis(_skinId);
				});
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7200uL, (ulong)itemsBase.Name);
			}
			break;
		}
		}
	}
}
