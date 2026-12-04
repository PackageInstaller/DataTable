#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ActivityShowItem : AUIItemView
{
	private MonoActivityShowItem _monoData;

	private AssetShowItem _assetShowItem;

	private CarouselIndicatorItem _carouselIndicatorItem;

	private List<int> _showList;

	private int _index;

	protected override void OnOpen()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityShowItem>();
		}
		if (_assetShowItem == null)
		{
			_assetShowItem = _monoData.AssetShowItem.GetComponent<AssetShowItem>();
		}
		if (_carouselIndicatorItem == null)
		{
			_carouselIndicatorItem = _monoData.CarouselIndicatorItem.GetComponent<CarouselIndicatorItem>();
		}
		RefreshUI();
		_monoData.btnGotoShow.onClick.AddListener(OnBtnGotoShowClick);
		_monoData.btnPreViewLeft.onClick.AddListener(OnBtnPreViewLeftClick);
		_monoData.btnPreViewRight.onClick.AddListener(OnBtnPreViewRightClick);
	}

	protected override void OnClose()
	{
		_showList = null;
		_monoData.btnGotoShow.onClick.RemoveListener(OnBtnGotoShowClick);
		_monoData.btnPreViewLeft.onClick.RemoveListener(OnBtnPreViewLeftClick);
		_monoData.btnPreViewRight.onClick.RemoveListener(OnBtnPreViewRightClick);
	}

	public void RefreshShow(List<int> list, int index = 0)
	{
		_index = index;
		_showList = list;
		RefreshUI();
	}

	public int GetIndex()
	{
		return _index;
	}

	private void RefreshUI()
	{
		if (_monoData == null || _showList == null || _showList.Count == 0)
		{
			return;
		}
		_index = Mathf.Clamp(_index, 0, _showList.Count - 1);
		_carouselIndicatorItem.SetData(_index, _showList.Count);
		UIUtils.SetActive(_monoData.btnPreViewLeft.gameObject, _showList.Count > 1);
		UIUtils.SetActive(_monoData.btnPreViewRight.gameObject, _showList.Count > 1);
		int num = _showList.get_Item(_index);
		SetDataByShop(num);
		UIUtils.SetActive(_monoData.btnGotoShow.gameObject, ModelFacade4All.GetModel<ModelItem>().HasPerformaceListByItemId(num));
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error($"这个展示道具在道具表中找不到：ItemId:{num} ");
			return;
		}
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

	public void SetDataByShop(int id)
	{
		FormationCamera activityCameraPos = TbFormationCamera.Instance.GetActivityCameraPos();
		FormationCamera activityRolePos = TbFormationCamera.Instance.GetActivityRolePos();
		FormationCamera activityRolePos2 = TbFormationCamera.Instance.GetActivityRolePos();
		AssetShowParam dataAll = new AssetShowParam(id, activityCameraPos, activityRolePos, TableUtils.WeaponSkinsLocationType.ActivityLocation, TableUtils.WeaponSkinsLocationType.ActivityRotary, activityRolePos2, isTimeLineShow: false);
		_assetShowItem.SetDataAll(dataAll);
	}

	private void RefreshAddIndex(int diff)
	{
		int num = _index + diff;
		if (num > _showList.Count - 1)
		{
			num -= _showList.Count;
		}
		if (num < 0)
		{
			num += _showList.Count;
		}
		_index = Mathf.Clamp(num, 0, _showList.Count - 1);
		RefreshUI();
	}

	private void OnBtnPreViewRightClick()
	{
		RefreshAddIndex(1);
	}

	private void OnBtnPreViewLeftClick()
	{
		RefreshAddIndex(-1);
	}

	private void OnBtnGotoShowClick()
	{
		if (_showList.Count != 0)
		{
			ModelFacade4All.GetModel<ModelItem>().PerformaceGotoShow(_showList.get_Item(_index));
		}
	}
}
