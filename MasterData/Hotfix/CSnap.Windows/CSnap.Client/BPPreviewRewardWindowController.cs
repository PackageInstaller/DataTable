#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class BPPreviewRewardWindowController : AWindowController
{
	private MonoBPPreviewRewardWindowController monoData;

	private ModelBP _modelBP;

	private ModelShop _modelShop;

	private int _actId;

	private AssetShowItem _assetShowItem;

	private BPPreviewRewardData _selCellIndex;

	private List<BPPreviewRewardData> _freeRewardList = new List<BPPreviewRewardData>();

	private List<BPPreviewRewardData> _deluxeRewardList = new List<BPPreviewRewardData>();

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelBP == null)
		{
			_modelBP = ModelFacade4Lobby.GetModel<ModelBP>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_assetShowItem == null)
		{
			_assetShowItem = monoData.AssetShowItem.GetComponent<AssetShowItem>();
		}
		if (Data != null)
		{
			BPPreviewRewardParamData bPPreviewRewardParamData = Data as BPPreviewRewardParamData;
			_actId = bPPreviewRewardParamData.actId;
			_selCellIndex = bPPreviewRewardParamData.RewardData;
		}
		Signals.Get<BPPreviewRewardCellSignal>().AddListener(OnBPPreviewRewardCellSignal);
		InitReward();
		RefreshBtn();
		UIUtils.DoCamera(TbFormationCamera.Instance.GetBPPreviewCameraData());
	}

	protected override void OnClose()
	{
		Signals.Get<BPPreviewRewardCellSignal>().RemoveListener(OnBPPreviewRewardCellSignal);
	}

	protected override void OnReset()
	{
		base.OnReset();
		RefreshList();
	}

	private void InitReward()
	{
		_freeRewardList.Clear();
		_deluxeRewardList.Clear();
		BPLevel bPLevelConfig = _modelBP.GetBPLevelConfig(_actId);
		if (bPLevelConfig == null)
		{
			return;
		}
		int levelUplimit = bPLevelConfig.LevelUplimit;
		ActivityBpInfos bPData = _modelBP.GetBPData(_actId);
		for (int i = 1; i <= levelUplimit; i++)
		{
			for (int j = 0; j < bPData.BpInfos.Count; j++)
			{
				List<BPPreviewRewardData> list = null;
				list = ((j != 0) ? _deluxeRewardList : _freeRewardList);
				int bpId = bPData.BpInfos.get_Item(j).BpId;
				BPReward bPReward = PbConfigManager.GetTables().TbBPReward.Get(bpId, i);
				if (bPReward == null || bPReward.Type <= 1)
				{
					continue;
				}
				foreach (KeyValuePair<int, int> item in bPReward.Reward)
				{
					list.Add(new BPPreviewRewardData
					{
						itemId = item.Key,
						itemNum = item.Value,
						level = bPReward.Level,
						bpId = bpId
					});
				}
			}
		}
	}

	private void RefreshList()
	{
		if (_freeRewardList.Count > 0)
		{
			monoData.scrollPremiumItem.UpdateScrollView(_freeRewardList);
		}
		if (_deluxeRewardList.Count > 0)
		{
			monoData.scrollDeluxeItem.UpdateScrollView(_deluxeRewardList);
		}
		Signals.Get<BPPreviewRewardCellSignal>().Dispatch(_selCellIndex.bpId, _selCellIndex.level, _selCellIndex.itemId);
	}

	private void OnBPPreviewRewardCellSignal(int bpId, int level, int itemId)
	{
		_selCellIndex = new BPPreviewRewardData
		{
			itemId = itemId,
			level = level,
			bpId = bpId
		};
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase != null)
		{
			monoData.txtDes.SetTBText(itemsBase.Explain);
			UIUtils.SetImageQuality(monoData.imgQuality, itemsBase.Quality);
			LocalizationManager.Instance.TryGetLanguage(110114uL, out var value);
			monoData.txtDesc.SetText(string.Format(value, IntToStringCache.ToStringCached(level)));
			UIUtils.SetActive(monoData.btnGotoShow.gameObject, ModelFacade4All.GetModel<ModelItem>().HasPerformaceListByItemId(itemId));
			switch (itemsBase.Type)
			{
			case 105:
			{
				cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Param1);
				RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSkin.RoleId);
				monoData.txtRewardDesc.SetTBText(roleSkin.Name);
				UIUtils.SetActive(monoData.goRoleName.gameObject, flag: true);
				monoData.txtRewardName.SetTBText(roleBaseConfig.Name);
				break;
			}
			case 106:
			case 110:
			{
				cfg.common.WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase.Param1);
				WeaponBase weaponBase = PbConfigManager.GetTables().TbWeaponBase.Get(weaponSkin.WeaponId);
				monoData.txtRewardDesc.SetTBText(weaponSkin.Name);
				UIUtils.SetActive(monoData.goRoleName.gameObject, flag: true);
				monoData.txtRewardName.SetTBText(weaponBase.Name);
				break;
			}
			default:
				UIUtils.SetActive(monoData.goRoleName.gameObject, flag: false);
				monoData.txtRewardDesc.SetTBText(itemsBase.Name);
				break;
			}
			SetAssetShow(itemId);
		}
	}

	private void RefreshBtn()
	{
		int activityShopId = _modelShop.GetActivityShopId(_actId, ShopUIStyle.Bp);
		if (!_modelShop.TryGetShopData(activityShopId, out var _) || !_modelShop.TryGetProductList(activityShopId, out var data2))
		{
			return;
		}
		if (data2.Count != 3)
		{
			CSnapLogInstance.Error("bp商店配置错误 商品数量必须为" + 3);
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 9;
		for (int i = 0; i < data2.Count; i++)
		{
			ProductList productList = PbConfigManager.GetTables().TbProductList.Get(data2.get_Item(i));
			bool flag = true;
			foreach (KeyValuePair<int, int> item in productList.ItemId)
			{
				if (item.Key == num4 && productList.ItemId.Count == 1)
				{
					num = data2.get_Item(i);
					flag = false;
					break;
				}
				if (item.Key == num4 && productList.ItemId.Count > 1)
				{
					num2 = data2.get_Item(i);
					flag = false;
					break;
				}
			}
			if (flag)
			{
				num3 = data2.get_Item(i);
			}
		}
		if (num == 0 || num2 == 0 || num3 == 0)
		{
			CSnapLogInstance.Error("bp商店配置错误 没有找到对应商品");
		}
		else
		{
			if (!_modelShop.TryGetProductData(num2, out var data3))
			{
				return;
			}
			if (data3.Times != 0)
			{
				UIUtils.SetActive(monoData.btnBuyDeluxe.gameObject, flag: false);
			}
			else
			{
				if (!_modelShop.TryGetProductData(num, out data3))
				{
					return;
				}
				if (data3.Times == 0)
				{
					monoData.txtDeluxeBtn.SetTBText(428);
					UIUtils.SetActive(monoData.btnBuyDeluxe.gameObject, flag: true);
				}
				else if (_modelShop.TryGetProductData(num3, out data3))
				{
					if (data3.Times == 0)
					{
						monoData.txtDeluxeBtn.SetTBText(8015);
						UIUtils.SetActive(monoData.btnBuyDeluxe.gameObject, flag: true);
					}
					else
					{
						UIUtils.SetActive(monoData.btnBuyDeluxe.gameObject, flag: false);
					}
				}
			}
		}
	}

	public void SetAssetShow(int id)
	{
		AssetShowItem component = monoData.AssetShowItem.GetComponent<AssetShowItem>();
		FormationCamera bPPreviewCameraData = TbFormationCamera.Instance.GetBPPreviewCameraData();
		FormationCamera bPPreviewRoleData = TbFormationCamera.Instance.GetBPPreviewRoleData();
		FormationCamera lotteryTrailingPosData = TbFormationCamera.Instance.GetLotteryTrailingPosData();
		component.SetDataAll(id, bPPreviewCameraData, bPPreviewRoleData, TableUtils.WeaponSkinsLocationType.BPPreviewLocation, TableUtils.WeaponSkinsLocationType.BPPreviewRotary, lotteryTrailingPosData);
	}

	private void OnBtnDeluxeClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BPPurchaseWindowController", new ActivityParamData(_actId));
	}

	private void OnGotoShowBtn()
	{
		ModelFacade4All.GetModel<ModelItem>().PerformaceGotoShow(_selCellIndex.itemId);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBPPreviewRewardWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBuyDeluxe.onClick.AddListener(OnBtnDeluxeClick);
		monoData.btnGotoShow.onClick.AddListener(OnGotoShowBtn);
	}

	protected override void RemoveListeners()
	{
		monoData.btnGotoShow.onClick.RemoveListener(OnGotoShowBtn);
		monoData.btnBuyDeluxe.onClick.RemoveListener(OnBtnDeluxeClick);
	}
}
