#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class StoreLotteryView : StoreViewBase
{
	private enum LanguageID
	{
		Tips = 8221,
		MoreTips = 194412
	}

	private MonoStoreLotteryView _monoData;

	private ModelStoreLottery _modelStoreLottery;

	private uint _timerId;

	private int _curId;

	private List<int> _lotteryList = new List<int>();

	private List<RewardData> _rewardList = new List<RewardData>();

	private AssetShowItem _assetShowItem;

	[SerializeField]
	private ItemLabelItemView _labelItem;

	private int _curSelectIndex;

	protected override void OnViewInit()
	{
		base.OnViewInit();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoStoreLotteryView>();
		}
		if (_assetShowItem == null)
		{
			_assetShowItem = _monoData.AssetShowItem.GetComponent<AssetShowItem>();
		}
		if (_modelStoreLottery == null)
		{
			_modelStoreLottery = ModelFacade4Lobby.GetModel<ModelStoreLottery>();
		}
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimerUpdate, 0f, -1, 1f);
		_monoData.btnHint.onClick.AddListener(OnBtnHintClick);
		_monoData.btnGotoShop.onClick.AddListener(OnBtnGotoShopClick);
		_monoData.btnRewardPreview.onClick.AddListener(OnBtnRewardPreviewClick);
		_monoData.btnDrawOne.onClick.AddListener(OnBtnDrawOneClick);
		_monoData.btnGotoShow.onClick.AddListener(OnBtnGotoShowClick);
		_monoData.btnDrawMore.onClick.AddListener(OnBtnDrawMoreClick);
		Signals.Get<UpdateStoreLotterySignal>().AddListener(OnUpdateStoreLotterySignal);
	}

	protected override void OnViewDispose()
	{
		base.OnViewDispose();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
		_monoData.btnGotoShop.onClick.RemoveListener(OnBtnGotoShopClick);
		_monoData.btnRewardPreview.onClick.RemoveListener(OnBtnRewardPreviewClick);
		_monoData.btnGotoShow.onClick.RemoveListener(OnBtnGotoShowClick);
		_monoData.btnDrawOne.onClick.RemoveListener(OnBtnDrawOneClick);
		_monoData.btnDrawMore.onClick.RemoveListener(OnBtnDrawMoreClick);
		Signals.Get<UpdateStoreLotterySignal>().RemoveListener(OnUpdateStoreLotterySignal);
	}

	protected override void OnRefreshUI()
	{
		base.OnRefreshUI();
		RefreshLottery();
	}

	protected override void SetWindowBg()
	{
		Signals.Get<ChangeStoreWindowBgSignal>().Dispatch(StoreWindowBgState.None, string.Empty);
		FormationCamera skinWeaponCameraData = TbFormationCamera.Instance.GetSkinWeaponCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(skinWeaponCameraData, 0f);
	}

	private void RefreshLottery()
	{
		_lotteryList = _modelStoreLottery.GetLotteryList();
		int num = 0;
		if (_lotteryList.Count > 1)
		{
			for (int i = 0; i < _lotteryList.Count; i++)
			{
				if (newProductId == _lotteryList.get_Item(i))
				{
					num = i;
					break;
				}
			}
			UIUtils.SetActive(_monoData.scrollList.gameObject, flag: true);
			_monoData.scrollList.SetSelectChangeCallback(OnLotterySelectChangeCallback);
			_monoData.scrollList.UpdateScrollView(_lotteryList, num);
			_monoData.scrollList.SetSelect(num);
		}
		else
		{
			UIUtils.SetActive(_monoData.scrollList.gameObject, flag: false);
		}
		OnLotterySelectChangeCallback(0, num);
	}

	private void OnLotterySelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && _lotteryList.Count > 0)
		{
			_curId = _lotteryList.get_Item(newIndex);
			newProductId = _lotteryList.get_Item(newIndex);
			RefreshCurLottery();
		}
	}

	private void RefreshCurLottery()
	{
		GachaBox gachaBox = PbConfigManager.GetTables().TbGachaBox.Get(_curId);
		if (gachaBox == null)
		{
			return;
		}
		_monoData.txtTitle.SetTBText(gachaBox.Title);
		LanguageID enumValue = ((gachaBox.MainReward.Count > 1) ? LanguageID.MoreTips : LanguageID.Tips);
		LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(enumValue), out var value);
		int num = 0;
		if (_modelStoreLottery.TryGetLotterySCInfo(_curId, out var info))
		{
			num = info.DrawCount;
		}
		int num2 = 0;
		if (gachaBox.MainReward.Count > 0)
		{
			num2 = gachaBox.MainReward.First();
		}
		int[] array = gachaBox.RewardPool[num2];
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(array[0]);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("配置不存在" + array[0]);
			return;
		}
		LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value2);
		string arg = $"<color=#ff8400>{gachaBox.Times - num}</color>";
		value = string.Format(value, arg, "<color=#ff8400>" + value2 + "</color>");
		_monoData.txtTips.SetText(value);
		OnTimerUpdate();
		_rewardList.Clear();
		for (int i = 0; i < gachaBox.RewardPool.Length; i++)
		{
			int[] array2 = gachaBox.RewardPool[i];
			_rewardList.Add(new RewardData((uint)array2[0], array2[1]));
		}
		int num3 = 0;
		_monoData.scrollRewardList.SetSelectChangeCallback(OnRewardSelectChangeCallback);
		_monoData.scrollRewardList.UpdateScrollView(_rewardList, num3);
		_monoData.scrollRewardList.SetSelect(num3);
		OnRewardSelectChangeCallback(0, num3);
	}

	private void OnRewardSelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			_curSelectIndex = newIndex;
			RefreshCurReward(_rewardList.get_Item(newIndex));
			RefreshSkinDescItem(_rewardList.get_Item(newIndex));
		}
	}

	private void RefreshCurReward(RewardData data)
	{
		RefreshBtn();
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)data.id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("配置不存在" + data.id);
			return;
		}
		_monoData.imgSkinQuality.color = UIUtils.GetQualityColor((EItemQuality)itemsBase.Quality, false);
		switch (itemsBase.Type)
		{
		case 105:
		{
			UIUtils.SetActive(_monoData.txtSkinBeLong.gameObject, flag: false);
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Param1);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSkin.RoleId);
			_monoData.txtSkinName.SetTBText(roleSkin.Name);
			_monoData.txtSkinBeLong.SetTBText(roleBaseConfig.Name);
			break;
		}
		case 106:
		{
			UIUtils.SetActive(_monoData.txtSkinBeLong.gameObject, flag: false);
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase.Param1);
			WeaponBase weaponBase = PbConfigManager.GetTables().TbWeaponBase.Get(weaponSkin.WeaponId);
			_monoData.txtSkinName.SetTBText(weaponSkin.Name);
			_monoData.txtSkinBeLong.SetTBText(weaponBase.Name);
			break;
		}
		default:
			_monoData.txtSkinName.SetTBText(itemsBase.Name);
			UIUtils.SetActive(_monoData.txtSkinBeLong.gameObject, flag: false);
			break;
		}
		SetQualityColor((EItemQuality)itemsBase.Quality);
		SetDataByShop(itemsBase.Id);
	}

	public void SetDataByShop(int id)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + id);
			return;
		}
		int num = itemsBase.Type;
		int id2 = id;
		if (itemsBase.Type == 118)
		{
			ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(itemsBase.Param1);
			id2 = itemsBase.Param1;
			num = itemsBase2.Type;
		}
		switch (num)
		{
		case 130:
		{
			FormationCamera tECameraData = TbFormationCamera.Instance.GetTECameraData();
			FormationCamera shopRoleSkinPosData4 = TbFormationCamera.Instance.GetShopRoleSkinPosData();
			FormationCamera tERolePos = TbFormationCamera.Instance.GetTERolePos();
			_assetShowItem.SetDataAll(id2, tECameraData, shopRoleSkinPosData4, TableUtils.WeaponSkinsLocationType.DefaultLocation, TableUtils.WeaponSkinsLocationType.DefaultRotary, tERolePos);
			break;
		}
		case 105:
		{
			FormationCamera shopSkinCameraPosData = TbFormationCamera.Instance.GetShopSkinCameraPosData();
			FormationCamera shopRoleSkinPosData2 = TbFormationCamera.Instance.GetShopRoleSkinPosData();
			FormationCamera shopRoleSkinPosData3 = TbFormationCamera.Instance.GetShopRoleSkinPosData();
			_assetShowItem.SetDataAll(id2, shopSkinCameraPosData, shopRoleSkinPosData2, TableUtils.WeaponSkinsLocationType.ShopLocation, TableUtils.WeaponSkinsLocationType.ShopRotary, shopRoleSkinPosData3);
			break;
		}
		default:
		{
			FormationCamera skinWeaponCameraData = TbFormationCamera.Instance.GetSkinWeaponCameraData();
			FormationCamera shopRoleSkinPosData = TbFormationCamera.Instance.GetShopRoleSkinPosData();
			FormationCamera lotteryTrailingPosData = TbFormationCamera.Instance.GetLotteryTrailingPosData();
			_assetShowItem.SetDataAll(id2, skinWeaponCameraData, shopRoleSkinPosData, TableUtils.WeaponSkinsLocationType.DefaultLocation, TableUtils.WeaponSkinsLocationType.DefaultRotary, lotteryTrailingPosData);
			break;
		}
		}
	}

	private void RefreshBtn()
	{
		GachaBox gachaBox = PbConfigManager.GetTables().TbGachaBox.Get(_curId);
		_modelShop.TryGetProductList(gachaBox.ShopId, out var data);
		if (data.Count > 0)
		{
			ProductList productList = PbConfigManager.GetTables().TbProductList.Get(data.get_Item(0));
			_monoData.txtExchangeNum.text = _modelItem.GetItemCount(productList.PriceCount[0][0]).ToString();
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(gachaBox.TicketID);
		UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgCostIcon);
		UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgCostIconOne);
		if (CheckCostIsEnough())
		{
			_monoData.txtCostOnce.color = Color.white;
		}
		else
		{
			_monoData.txtCostOnce.color = Color.red;
		}
		UITextMeshPro txtCostOnce = _monoData.txtCostOnce;
		int ticketISingleCost = gachaBox.TicketISingleCost;
		txtCostOnce.text = ticketISingleCost.ToString();
		if (CheckCostIsEnough(10))
		{
			_monoData.txtCostTen.color = Color.white;
		}
		else
		{
			_monoData.txtCostTen.color = Color.red;
		}
		UITextMeshPro txtCostTen = _monoData.txtCostTen;
		ticketISingleCost = gachaBox.TicketTenCost;
		txtCostTen.text = ticketISingleCost.ToString();
		_monoData.txtOriginalPrice.text = gachaBox.TicketCostPrice[1][0].ToString();
		if (100 - gachaBox.TicketCostPrice[1][1] / 100 <= 0)
		{
			_monoData.goProductDiscountItem.SetActive(value: false);
			_monoData.goOriginal.SetActive(value: false);
		}
		else
		{
			_monoData.goProductDiscountItem.SetActive(value: true);
			_monoData.goOriginal.SetActive(value: true);
		}
		_monoData.txtDiscount.text = $"-{(100 - gachaBox.TicketCostPrice[1][1] / 100).ToString()}%";
	}

	private void RefreshSkinDescItem(RewardData data)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)data.id);
		ResourceItem resourceItem = null;
		switch (itemsBase.Type)
		{
		case 105:
		{
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Param1);
			UIUtils.SetActive(_monoData.btnGotoShow.gameObject, _modelItem.HasPerformaceListByItemId((int)data.id));
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSkin.RoleId);
			UIUtils.SetActive(_monoData.txtRoleName.gameObject, flag: true);
			_monoData.txtRoleName.SetTBText(roleBaseConfig.Name);
			resourceItem = new ResourceItem(itemsBase.Param1, EResourceItemType.RoleSkin);
			if (_labelItem != null)
			{
				_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
			}
			break;
		}
		case 106:
		{
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase.Param1);
			UIUtils.SetActive(_monoData.btnGotoShow.gameObject, _modelItem.HasPerformaceListByItemId((int)data.id));
			WeaponBase weaponBase = PbConfigManager.GetTables().TbWeaponBase.Get(weaponSkin.WeaponId);
			UIUtils.SetActive(_monoData.txtRoleName.gameObject, flag: true);
			_monoData.txtRoleName.SetTBText(weaponBase.Name);
			resourceItem = new ResourceItem(itemsBase.Param1, EResourceItemType.WeaponSkin);
			if (_labelItem != null)
			{
				_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
			}
			break;
		}
		case 119:
			resourceItem = new ResourceItem(itemsBase.Param1, EResourceItemType.AvatarDecoration);
			if (_labelItem != null)
			{
				_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
			}
			break;
		case 130:
			resourceItem = new ResourceItem(itemsBase.Param1, EResourceItemType.TrailingEffect);
			if (_labelItem != null)
			{
				_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
			}
			break;
		case 102:
		case 103:
		case 120:
		case 121:
		case 126:
		case 127:
		case 128:
		case 129:
			resourceItem = new ResourceItem(itemsBase.Param1, EResourceItemType.Decoration);
			if (_labelItem != null)
			{
				_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
			}
			UIUtils.SetActive(_monoData.txtRoleName.gameObject, flag: false);
			break;
		default:
			UIUtils.SetActive(_monoData.btnGotoShow.gameObject, flag: false);
			UIUtils.SetActive(_monoData.txtRoleName.gameObject, flag: false);
			break;
		}
	}

	private void OnTimerUpdate()
	{
		_monoData.txtTime.SetText(_modelStoreLottery.GetLotteryEndTimeStr(_curId));
	}

	private void OnBtnHintClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("StoreLotteryRulePanelController", new StoreLotteryParamData(_curId));
	}

	private void OnBtnGotoShopClick()
	{
		GachaBox gachaBox = PbConfigManager.GetTables().TbGachaBox.Get(_curId);
		if (gachaBox != null)
		{
			NavigateController.Instance.DoNavigateByCustom(ENavigate.ShopMain, gachaBox.ShopId, 0);
		}
	}

	private void OnBtnRewardPreviewClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("StoreLotteryRewardPreviewPanelController", new StoreLotteryParamData(_curId));
	}

	private void OnBtnDrawOneClick()
	{
		if (CheckCostIsEnough(1, needShow: true))
		{
			_modelStoreLottery.Req_CS_GachaBoxDraw(_curId, isSingle: true);
			_monoData.btnDrawOne.transform.GetChild(0).GetChild(0).gameObject.SetActive(value: true);
			_monoData.btnDrawOne.transform.GetChild(0).GetChild(0).gameObject.GetComponent<ParticleSystem>().Play();
		}
	}

	private void OnBtnDrawMoreClick()
	{
		if (CheckCostIsEnough(10, needShow: true))
		{
			_modelStoreLottery.Req_CS_GachaBoxDraw(_curId, isSingle: false);
			_monoData.btnDrawMore.transform.GetChild(0).GetChild(0).gameObject.SetActive(value: true);
			_monoData.btnDrawMore.transform.GetChild(0).GetChild(0).gameObject.GetComponent<ParticleSystem>().Play();
		}
	}

	private bool CheckCostIsEnough(int timers = 1, bool needShow = false)
	{
		GachaBox gachaBox = PbConfigManager.GetTables().TbGachaBox.Get(_curId);
		int ticketID = gachaBox.TicketID;
		PbConfigManager.GetTables().TbItemsBase.Get(ticketID);
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		int num = ((timers == 1) ? gachaBox.TicketISingleCost : gachaBox.TicketTenCost);
		int num2 = (int)model.GetItemCount(ticketID) - num;
		Transform item = _monoData.btnDrawOne.transform;
		if (timers != 1)
		{
			item = _monoData.btnDrawMore.transform;
		}
		if (num2 >= 0)
		{
			return true;
		}
		if (needShow && !model.TrySimpleExchangeItem(ticketID, -num2))
		{
			model.ShowItemDetailsTips(ticketID, 0L, item);
		}
		return false;
	}

	private void OnUpdateStoreLotterySignal()
	{
		RefreshCurLottery();
	}

	private void OnBtnGotoShowClick()
	{
		int id = (int)_rewardList.get_Item(_curSelectIndex).id;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		int num = 0;
		if (itemsBase.Type == 105)
		{
			num = 0;
		}
		else
		{
			if (itemsBase.Type != 106)
			{
				return;
			}
			num = 1;
		}
		ModelFacade4All.GetModel<ModelSkin>().ShowSkinShowWindow(itemsBase.Param1, num);
	}
}
