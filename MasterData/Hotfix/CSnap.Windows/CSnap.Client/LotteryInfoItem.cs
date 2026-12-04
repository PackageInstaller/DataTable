#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class LotteryInfoItem : AUIItemView
{
	private MonoLotteryInfoItem _monoData;

	private int _id;

	private int _index;

	private int _itemId;

	private int _itemNum;

	protected override void OnOpen()
	{
		base.OnOpen();
		BindUI();
		_monoData.btnPreView.onClick.AddListener(OnButtonClick);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_monoData.btnPreView.onClick.RemoveListener(OnButtonClick);
	}

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLotteryInfoItem>();
		}
	}

	public void SetData(int id, int index)
	{
		_id = id;
		_index = index;
		RefreshUI();
	}

	private void RefreshUI()
	{
		BindUI();
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_id);
		if (lotteryTable.RewardPool.Length < _index + 1)
		{
			CSnapLogInstance.Error($"配置和数量不一样，id:{_id}  index;{_index}");
			return;
		}
		int[] array = lotteryTable.RewardPool[_index];
		_itemId = array[0];
		_itemNum = array[1];
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("配置访问不到 id:" + _itemId);
			return;
		}
		if (_itemNum <= 1)
		{
			_monoData.txtRewardName.SetTBText(itemsBase.Name);
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
			string text = value + "×" + IntToStringCache.ToStringCached(_itemNum);
			_monoData.txtRewardName.SetText(text);
		}
		GameObject go = _monoData.btnPreView.gameObject;
		int type = itemsBase.Type;
		UIUtils.SetActive(go, type == 105 || type == 106 || type == 110);
		Color32 qualityColor = UIUtils.GetQualityColor((EItemQuality)itemsBase.Quality, false);
		_monoData.imgQuality.color = qualityColor;
		_monoData.imgQuality1.color = qualityColor;
		_monoData.imgQuality2.color = qualityColor;
		qualityColor.a = 38;
		_monoData.imgRewardName.color = qualityColor;
		RefreshPerformance();
	}

	private void RefreshPerformance()
	{
		_monoData.listPerformance.IdleAll();
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("配置访问不到 id:" + _itemId);
			return;
		}
		if (itemsBase.Type == 105)
		{
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Param1);
			for (int i = 0; i < roleSkin.Property.Count; i++)
			{
				MonoSkinPerformanceIconIitem component = _monoData.listPerformance.AddListItem().GetComponent<MonoSkinPerformanceIconIitem>();
				UIUtils.SetImageAsync(PbConfigManager.GetTables().TbGameConst.Get(roleSkin.Property.get_Item(i)).IntArray.get_Item(1), component.imgIcon);
			}
			return;
		}
		int type = itemsBase.Type;
		if (type == 106 || type == 110)
		{
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase.Param1);
			for (int j = 0; j < weaponSkin.Property.Count; j++)
			{
				MonoSkinPerformanceIconIitem component2 = _monoData.listPerformance.AddListItem().GetComponent<MonoSkinPerformanceIconIitem>();
				UIUtils.SetImageAsync(PbConfigManager.GetTables().TbGameConst.Get(weaponSkin.Property.get_Item(j)).IntArray.get_Item(1), component2.imgIcon);
			}
		}
	}

	private void OnButtonClick()
	{
		int itemId = _itemId;
		int itemNum = _itemNum;
		if (itemId <= 0)
		{
			CSnapLogInstance.Error("!!! 大奖没找到");
		}
		Tables tables = PbConfigManager.GetTables();
		ItemsBase itemsBase = tables.TbItemsBase.Get(itemId);
		if (itemsBase.Type == 118)
		{
			itemsBase = tables.TbItemsBase.Get(itemsBase.Param1);
		}
		int type = itemsBase.Type;
		if (type != 105 && type != 106)
		{
			return;
		}
		UISkinData uISkinData = new UISkinData();
		uISkinData.skinId = itemsBase.Param1;
		if (itemsBase.Type == 105)
		{
			uISkinData.uiType = 0;
			RoleSkin roleSkin = tables.TbRoleSkin.Get(itemsBase.Param1);
			if (roleSkin == null)
			{
				CSnapLogInstance.Error($"RoleSkin not found for Param1: {itemsBase.Param1}");
				return;
			}
			uISkinData.roleId = roleSkin.RoleId;
		}
		else if (itemsBase.Type == 106)
		{
			uISkinData.uiType = 1;
			WeaponSkin weaponSkin = tables.TbWeaponSkin.Get(itemsBase.Param1);
			if (weaponSkin == null)
			{
				CSnapLogInstance.Error($"WeaponSkin not found for Param1: {itemsBase.Param1}");
				return;
			}
			int weaponId = weaponSkin.WeaponId;
			foreach (RoleBaseConfig data in tables.TbRoleBase.DataList)
			{
				if (data.InitEquip.get_Item(0) == weaponId)
				{
					uISkinData.roleId = data.Id;
					break;
				}
			}
		}
		else
		{
			ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(itemId, itemNum, transform);
		}
		uISkinData.entry = 1;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SkinOtherJumpWindowController", uISkinData);
	}
}
