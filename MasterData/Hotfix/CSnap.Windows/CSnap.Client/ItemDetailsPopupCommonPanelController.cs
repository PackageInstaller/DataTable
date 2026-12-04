#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class ItemDetailsPopupCommonPanelController : APanelController
{
	private enum UIStyle
	{
		Details = 1,
		Owned
	}

	private enum LanguageID
	{
		Use = 140,
		CurBuyUse = 529,
		Tips = 711,
		buyTipsContent = 599,
		Sell = 559
	}

	private MonoItemDetailsPopupCommonPanelController _monoData;

	private ModelItem _modelItem;

	private QuantitySelectorItem _quantitySelectorItem;

	private ComReturnBtnItem _returnBtnItem;

	private SimpleReturnBtnItem _returnBgBtnItem;

	private const ulong Title_ItemDetails = 251uL;

	private const ulong Title_AcquisitionMethod = 137uL;

	private int _itemId;

	private long _itemCount;

	private ItemInfo _itemInfo;

	private int _selectCount;

	private Stack<int> itemStack = new Stack<int>();

	private UIStyle _uiStyle;

	private Dictionary<int, RewardData> _rewardDataStack = new Dictionary<int, RewardData>();

	private Dictionary<int, ItemInfo> _ItemInfoStack = new Dictionary<int, ItemInfo>();

	private Dictionary<int, KeyValuePair<int, long>> _itemKVStack = new Dictionary<int, KeyValuePair<int, long>>();

	private void ResetData()
	{
		_itemId = 0;
		_itemCount = 0L;
		_selectCount = 0;
		_itemInfo = null;
	}

	protected override void OnOpen()
	{
		if (Data != null)
		{
			ClearStack();
		}
		_returnBtnItem.Refresh(OnClickClose, 0uL);
		_returnBgBtnItem.Refresh(OnClickClose);
		Signals.Get<ShowItemDetailPopupSignal>().AddListener(OnShowItemDetailPopupSignal);
		Signals.Get<ShowRewardPreviewPopupSignal>().AddListener(OnShowRewardPreviewPopupSignal);
		Signals.Get<ShowRewardSimplePopupSignal>().AddListener(OnShowRewardSimplePopupSignal);
		Signals.Get<OnItemDataRefresh>().AddListener(OnRefreshItemDetail);
		_monoData.transItemDes.GetComponent<ScrollView>().verticalNormalizedPosition = 1f;
	}

	protected override void OnClose()
	{
		Signals.Get<ShowItemDetailPopupSignal>().RemoveListener(OnShowItemDetailPopupSignal);
		Signals.Get<ShowRewardPreviewPopupSignal>().RemoveListener(OnShowRewardPreviewPopupSignal);
		Signals.Get<ShowRewardSimplePopupSignal>().RemoveListener(OnShowRewardSimplePopupSignal);
		Signals.Get<OnItemDataRefresh>().RemoveListener(OnRefreshItemDetail);
	}

	private void OnShowItemDetailPopupSignal(ItemInfo itemInfo)
	{
		SaveStack(itemInfo);
		ShowItemDetail(itemInfo);
	}

	private void ShowItemDetail(ItemInfo itemInfo)
	{
		ResetData();
		_itemInfo = itemInfo;
		_uiStyle = UIStyle.Owned;
		_itemId = (int)itemInfo.id;
		_itemCount = 0L;
		RefreshTitle();
		RefreshBaseData();
		RefreshData();
		RefreshFunction();
	}

	private void OnShowRewardPreviewPopupSignal(RewardData rewardData)
	{
		SaveStack(rewardData);
		ShowItemDetail(rewardData);
	}

	private void ShowItemDetail(RewardData rewardData)
	{
		ResetData();
		_uiStyle = UIStyle.Details;
		_itemId = (int)rewardData.id;
		_itemCount = rewardData.count;
		RefreshTitle();
		RefreshBaseData();
		RefreshData();
		RefreshFunction();
	}

	private void OnShowRewardSimplePopupSignal(int itemId, long count)
	{
		SaveStack(itemId, count);
		ShowItemDetail(itemId, count);
	}

	private void ShowItemDetail(int itemId, long count)
	{
		ResetData();
		_uiStyle = UIStyle.Details;
		_itemId = itemId;
		_itemCount = count;
		RefreshTitle();
		RefreshBaseData();
		RefreshData();
		RefreshFunction();
	}

	private void OnRefreshItemDetail()
	{
		if (_itemInfo != null && _itemInfo.count != 0L && _uiStyle == UIStyle.Owned)
		{
			ShowItemDetail(_itemInfo);
		}
	}

	private int GetSaveKey()
	{
		int count = itemStack.Count;
		itemStack.Push(count);
		return count;
	}

	private int SaveStack(RewardData data)
	{
		int saveKey = GetSaveKey();
		_rewardDataStack.Add(saveKey, data);
		return saveKey;
	}

	private int SaveStack(ItemInfo data)
	{
		int saveKey = GetSaveKey();
		_ItemInfoStack.Add(saveKey, data);
		return saveKey;
	}

	private int SaveStack(int id, long num)
	{
		int saveKey = GetSaveKey();
		_itemKVStack.Add(saveKey, new KeyValuePair<int, long>(id, num));
		return saveKey;
	}

	private void TryStackLoad()
	{
		if (itemStack.Count <= 1)
		{
			CloseUI();
			return;
		}
		int key = itemStack.Pop();
		_itemKVStack.Remove(key);
		_rewardDataStack.Remove(key);
		_ItemInfoStack.Remove(key);
		int key2 = itemStack.Peek();
		if (_itemKVStack.ContainsKey(key2))
		{
			KeyValuePair<int, long> keyValuePair = _itemKVStack.get_Item(key2);
			ShowItemDetail(keyValuePair.Key, keyValuePair.Value);
		}
		else if (_rewardDataStack.ContainsKey(key2))
		{
			ShowItemDetail(_rewardDataStack.get_Item(key2));
		}
		else if (_ItemInfoStack.ContainsKey(key2))
		{
			ShowItemDetail(_ItemInfoStack.get_Item(key2));
		}
		else
		{
			CSnapLogInstance.Error("!!! 未知错误，关闭界面");
			CloseUI();
		}
	}

	private void ClearStack()
	{
		_rewardDataStack.Clear();
		_ItemInfoStack.Clear();
		_itemKVStack.Clear();
		itemStack.Clear();
	}

	private void RefreshTitle()
	{
		ulong text = 251uL;
		_monoData.txtTitle.SetText(text);
	}

	private void RefreshBaseData()
	{
		if (_itemId <= 0)
		{
			Debug.LogError("itemId is null in RefreshBaseData");
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase == null)
		{
			Debug.LogError("ItemBase is null in RefreshBaseData");
			return;
		}
		_monoData.txtItemDes.SetTBText(itemsBase.Explain);
		Color32 qualityColor = UIUtils.GetQualityColor((EItemQuality)itemsBase.Quality, false);
		_monoData.imgQualityLine.color = qualityColor;
	}

	private void RefreshData()
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
		if (_itemCount > 0)
		{
			_monoData.txtItemName.SetText(value + "×" + _itemCount);
		}
		else
		{
			_monoData.txtItemName.SetText(value);
		}
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("当前id查找不到配置  id:" + _itemId);
		}
		int type = itemsBase.Type;
		if (type == 906 || type == 104 || type == 108)
		{
			UIUtils.SetActive(_monoData.rawimgRawimgBox.gameObject, flag: false);
			UIUtils.SetActive(_monoData.goItem.gameObject, flag: true);
			UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgItem);
			UIUtils.GetQualitySprite(_monoData.imgQualityBg, itemsBase.Quality);
		}
		else
		{
			UIUtils.SetActive(_monoData.rawimgRawimgBox.gameObject, flag: false);
			UIUtils.SetActive(_monoData.goItem.gameObject, flag: true);
			UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgItem);
			UIUtils.GetQualitySprite(_monoData.imgQualityBg, itemsBase.Quality);
		}
		if (PbConfigManager.GetTables().TbItemType.Get(itemsBase.Type).NumShow != 1)
		{
			UIUtils.SetActive(_monoData.goDesc.gameObject, flag: false);
		}
		else
		{
			UIUtils.SetActive(_monoData.goDesc.gameObject, flag: true);
			long itemCount = _modelItem.GetItemCount(_itemId);
			LocalizationManager.Instance.TryGetLanguage(8023uL, out var value2);
			_monoData.txtNumber.text = "<color=#c2d6d8>" + value2 + "</color>" + UIUtils.GetNumText(itemCount);
		}
		type = itemsBase.Type;
		if (type == 105 || type == 106)
		{
			UIUtils.SetActive(_monoData.btnGotoShow.gameObject, flag: true);
		}
		else if (itemsBase.Type == 118)
		{
			type = PbConfigManager.GetTables().TbItemsBase.Get(itemsBase.Param1).Type;
			if (type == 105 || type == 106)
			{
				UIUtils.SetActive(_monoData.btnGotoShow.gameObject, flag: true);
			}
			else
			{
				UIUtils.SetActive(_monoData.btnGotoShow.gameObject, flag: false);
			}
		}
		else
		{
			UIUtils.SetActive(_monoData.btnGotoShow.gameObject, flag: false);
		}
		_monoData.txtWorking.gameObject.SetActive(itemsBase.Type == 132);
		RefreshLockBtn();
	}

	private void RefreshFunction()
	{
		UIUtils.SetActive(_monoData.goItemList, flag: false);
		UIUtils.SetActive(_monoData.goQuantitySelectorItem, flag: false);
		UIUtils.SetActive(_monoData.goBtn, flag: false);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		_monoData.transItemDetailsSourceItem.GetComponent<ItemDetailsSourceItem>().SetData(_itemId);
		if (_uiStyle != UIStyle.Details && _uiStyle == UIStyle.Owned)
		{
			if (itemsBase == null)
			{
				return;
			}
			long num = 0L;
			num = ((_itemInfo == null || _itemInfo.id != _itemId) ? _modelItem.GetItemCount(_itemId) : _itemInfo.count);
			_quantitySelectorItem.ForceMaxLimit = (int)num;
			_quantitySelectorItem.SetData(1, 1, (int)num);
			if (itemsBase.Use != 0)
			{
				UIUtils.SetActive(_monoData.goBtn, flag: true);
				if (itemsBase.Use == 2 && itemsBase.Type != 906)
				{
					UIUtils.SetActive(_monoData.goQuantitySelectorItem, flag: true);
				}
				if (itemsBase.Type == 118 && _modelItem.HasOriginResource(_itemId))
				{
					_monoData.txtEnter.SetText(Util.EnumValue(LanguageID.Sell));
				}
				else
				{
					_monoData.txtEnter.SetText(Util.EnumValue(LanguageID.Use));
				}
			}
		}
		if (itemsBase.ItemsShow.Length != 0)
		{
			UIUtils.SetActive(_monoData.goItemList, flag: true);
			List<RewardData> dataList = UIUtils.ItemsShow2RewardDataList(itemsBase.ItemsShow, itemsBase.Type);
			_monoData.scrollChestItem.UpdateScrollView(dataList);
		}
	}

	private void RefreshLockBtn()
	{
		if (_uiStyle != UIStyle.Owned || _itemInfo == null)
		{
			UIUtils.SetActive(_monoData.btnLock.gameObject, flag: false);
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase == null || !itemsBase.Lock)
		{
			UIUtils.SetActive(_monoData.btnLock.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(_monoData.btnLock.gameObject, flag: true);
		string path = ((!_itemInfo.isLock) ? ("Assets/GameRes/UI/Common/Atlas/home/" + "com_icon_suo_2" + ".png") : ("Assets/GameRes/UI/Common/Atlas/home/" + "com_icon_suo_1" + ".png"));
		_monoData.imgLock.sprite = AssetFacadeAdapter.LoadSprite(path);
	}

	public new void CloseUI()
	{
		ClearStack();
		base.CloseUI();
	}

	private void OnClickClose()
	{
		TryStackLoad();
	}

	private void OnQuantitySelectorValueChanged(int res)
	{
		_selectCount = res;
	}

	private void OnClickLock()
	{
		_modelItem.Req_LockOrUnlockItem(_itemInfo.id, !_itemInfo.isLock);
	}

	private void OnClickbtnUse()
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		switch (itemsBase.Type)
		{
		case 906:
		{
			if (itemsBase.ItemsShow.Length == 0)
			{
				break;
			}
			int[] array = itemsBase.ItemsShow.First();
			int type = PbConfigManager.GetTables().TbItemsBase.Get(array[0]).Type;
			if (type == 100 || type == 105)
			{
				ItemBoxSkinPackOptional param = new ItemBoxSkinPackOptional(_itemInfo, ItemBoxSkinCheckEnum.Use);
				MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleSkinGetOptionalPanelController", param);
				CloseUI();
				break;
			}
			if (_itemInfo.id == 90152 && _itemInfo.id == 90125)
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("LaunchActivityExchangeCardPanelController");
			}
			else
			{
				ItemPackOptional param2 = new ItemPackOptional(_itemInfo, ItemBoxSkinCheckEnum.Use);
				MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemPackOptionalPanelController", param2);
			}
			CloseUI();
			break;
		}
		case 118:
		{
			ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(itemsBase.Param1);
			if (itemsBase2 == null)
			{
				break;
			}
			bool flag = false;
			int num2 = 0;
			_ = string.Empty;
			RoleInfo role;
			if (itemsBase2.Type == 105)
			{
				RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase2.Param1);
				if (roleSkin == null)
				{
					break;
				}
				num2 = roleSkin.RoleId;
				bool flag2 = ModelFacade4All.GetModel<ModelRole>().TryGetRole(num2, out role);
				flag = !(ModelFacade4All.GetModel<ModelSkin>().HasRoleSkin(itemsBase2.Param1, num2) | flag2);
			}
			else if (itemsBase2.Type == 106)
			{
				num2 = ModelFacade4All.GetModel<ModelSkin>().GetRoleIDByWeaponSkin(itemsBase2.Param1);
				if (num2 <= 0)
				{
					break;
				}
				bool flag3 = ModelFacade4All.GetModel<ModelRole>().TryGetRole(num2, out role);
				flag = !(ModelFacade4All.GetModel<ModelSkin>().HasWeaponSkin(itemsBase2.Param1, num2) | flag3);
			}
			else if (itemsBase2.Type == 100)
			{
				flag = false;
			}
			if (!flag)
			{
				_modelItem.Req_UseItems(_itemInfo.guid, (ulong)_selectCount);
				CloseUI();
				break;
			}
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.buyTipsContent), out var value3);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(num2);
			LocalizationManager.Instance.TryGetLanguage((ulong)roleBaseConfig.Name.Value, out var value4);
			LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value5);
			value3 = string.Format(value3, value4, value5);
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.Tips), out var value6);
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(value3, value6, 0, () =>
			{
				_modelItem.Req_UseItems(_itemInfo.guid, (ulong)_selectCount);
				CloseUI();
			});
			break;
		}
		case 909:
		{
			MonoSingleton<UIViewManager>.Instance.CloseAllFunctionPanels();
			UIUserInfoParamData uIUserInfoParamData = new UIUserInfoParamData();
			uIUserInfoParamData.tabIndex = 0;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserInfoWindowController", uIUserInfoParamData);
			MonoSingleton<UIViewManager>.Instance.OpenScreen("ChangeNamePanelController");
			break;
		}
		case 124:
			ModelFacade4Lobby.GetModel<ModelStoreLottery>().Req_CS_GachaBoxDrawItem(_itemId, _selectCount);
			CloseUI();
			break;
		case 133:
		{
			long num = _modelItem.GetItemCount(7011) + _modelItem.GetItemCount(7013);
			if (num > 0)
			{
				string value = string.Empty;
				string value2 = string.Empty;
				LocalizationManager.Instance.TryGetLanguage(12544uL, out value2);
				LocalizationManager.Instance.TryGetLanguage(104uL, out value);
				string message = string.Format(value2, num);
				MonoSingleton<UIViewManager>.Instance.ShowMessageBox(message, value, 1, () =>
				{
					_modelItem.Req_UseItems(_itemInfo.guid, (ulong)_selectCount);
					CloseUI();
				});
			}
			else
			{
				_modelItem.Req_UseItems(_itemInfo.guid, (ulong)_selectCount);
				CloseUI();
			}
			break;
		}
		default:
			_modelItem.Req_UseItems(_itemInfo.guid, (ulong)_selectCount);
			CloseUI();
			break;
		}
	}

	private void onBtnGotoShowClick()
	{
		Tables tables = PbConfigManager.GetTables();
		ItemsBase itemsBase = tables.TbItemsBase.Get(_itemId);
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
		uISkinData.entry = 1;
		MonoSingleton<UIViewManager>.Instance.CloseAllFunctionPanels();
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SkinOtherJumpWindowController", uISkinData);
	}

	protected override void AddMonoData()
	{
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoItemDetailsPopupCommonPanelController>();
		}
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (_quantitySelectorItem == null)
		{
			_quantitySelectorItem = _monoData.QuantitySelectorItem.GetComponent<QuantitySelectorItem>();
		}
		if (_returnBtnItem == null)
		{
			_returnBtnItem = _monoData.ComReturnBtnItem.GetComponent<ComReturnBtnItem>();
		}
		if (_returnBgBtnItem == null)
		{
			_returnBgBtnItem = _monoData.SimpleReturnBgBtnItem.GetComponent<SimpleReturnBtnItem>();
		}
	}

	protected override void AddListeners()
	{
		_monoData.btnLock.onClick.AddListener(OnClickLock);
		_monoData.btnUse.onClick.AddListener(OnClickbtnUse);
		_monoData.btnGotoShow.onClick.AddListener(onBtnGotoShowClick);
		_quantitySelectorItem.OnValueChanged = OnQuantitySelectorValueChanged;
	}

	protected override void RemoveListeners()
	{
		_monoData.btnLock.onClick.RemoveListener(OnClickLock);
		_monoData.btnUse.onClick.RemoveListener(OnClickbtnUse);
		_monoData.btnGotoShow.onClick.RemoveListener(onBtnGotoShowClick);
		_quantitySelectorItem.OnValueChanged = null;
	}
}
