#define LOG_PUBLISH
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldShowRightInfoItem : ActivityMouldBase
{
	private MonoActivityMouldShowRightInfoItem _monoData;

	private int _itemId;

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldShowRightInfoItem>();
		}
		_monoData.btnGotoShow.onClick.AddListener(OnBtnGotoShowClick);
	}

	protected override void OnMouldDispose()
	{
		base.OnMouldDispose();
		_monoData.btnGotoShow.onClick.RemoveListener(OnBtnGotoShowClick);
	}

	public override void __RefreshUI()
	{
		ActivityMould activityMould = PbConfigManager.GetTables().TbActivityMould.Get(_actId);
		if (activityMould == null)
		{
			return;
		}
		string text = "#000000";
		switch (FuncIndex)
		{
		case 0:
			_itemId = activityMould.Func1IntParam;
			if (!string.IsNullOrEmpty(text))
			{
				text = activityMould.FunctionColor;
			}
			break;
		case 1:
			_itemId = activityMould.Func2IntParam;
			if (!string.IsNullOrEmpty(text))
			{
				text = activityMould.Function2Color;
			}
			break;
		}
		ColorUtility.TryParseHtmlString(text, out var color);
		_monoData.txtSkinBeLong.color = color;
		_monoData.txtSkinName.color = color;
		_monoData.txtSkinDesc.color = color;
		UIUtils.SetActive(_monoData.btnGotoShow.gameObject, ModelFacade4All.GetModel<ModelItem>().HasPerformaceListByItemId(_itemId));
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error($"这个展示道具在道具表中找不到：ItemId:{_itemId} ");
			return;
		}
		_monoData.txtSkinDesc.SetTBText(itemsBase.Explain);
		_monoData.imgSkinQuality.color = UIUtils.GetQualityColor((EItemQuality)itemsBase.Quality, false);
		switch (itemsBase.Type)
		{
		case 105:
		{
			UIUtils.SetActive(_monoData.txtSkinBeLong.gameObject, flag: true);
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Param1);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSkin.RoleId);
			_monoData.txtSkinBeLong.SetTBText(roleBaseConfig.Name);
			_monoData.txtSkinName.SetTBText(roleSkin.Name);
			break;
		}
		case 106:
		case 110:
		{
			UIUtils.SetActive(_monoData.txtSkinBeLong.gameObject, flag: true);
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase.Param1);
			WeaponBase weaponBase = PbConfigManager.GetTables().TbWeaponBase.Get(weaponSkin.WeaponId);
			_monoData.txtSkinBeLong.SetTBText(weaponBase.Name);
			_monoData.txtSkinName.SetTBText(weaponSkin.Name);
			break;
		}
		default:
			_monoData.txtSkinName.SetTBText(itemsBase.Name);
			UIUtils.SetActive(_monoData.txtSkinBeLong.gameObject, flag: false);
			break;
		}
	}

	private void OnBtnGotoShowClick()
	{
		ModelFacade4All.GetModel<ModelItem>().PerformaceGotoShow(_itemId);
	}
}
