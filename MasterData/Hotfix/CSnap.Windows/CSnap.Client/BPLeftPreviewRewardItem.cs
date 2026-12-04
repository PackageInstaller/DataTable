using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class BPLeftPreviewRewardItem : AUIItemView
{
	public enum UIStyle
	{
		Main = 1,
		Shop
	}

	private MonoBPLeftPreviewRewardItem _monoData;

	private ModelBP _modelBP;

	private CarouselIndicatorItem _carouselIndicatorItem;

	private List<BPPreviewRewardData> _previewList = new List<BPPreviewRewardData>();

	private int previewIndex;

	private int _actId;

	private bool _isInit;

	private UIStyle _style;

	protected override void OnOpen()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBPLeftPreviewRewardItem>();
		}
		if (_carouselIndicatorItem == null)
		{
			_carouselIndicatorItem = _monoData.CarouselIndicatorItem.GetComponent<CarouselIndicatorItem>();
		}
		if (_modelBP == null)
		{
			_modelBP = ModelFacade4Lobby.GetModel<ModelBP>();
		}
		_monoData.btnPreView.onClick.AddListener(OnBtnPreViewClick);
		_monoData.btnPreViewLeft.onClick.AddListener(OnBtnPreViewLeftClick);
		_monoData.btnPreViewRight.onClick.AddListener(OnBtnPreViewRightClick);
		_isInit = true;
		if (_actId != 0)
		{
			RefreshUI();
		}
	}

	protected override void OnClose()
	{
		_isInit = false;
		_monoData.btnPreView.onClick.RemoveListener(OnBtnPreViewClick);
		_monoData.btnPreViewLeft.onClick.RemoveListener(OnBtnPreViewLeftClick);
		_monoData.btnPreViewRight.onClick.RemoveListener(OnBtnPreViewRightClick);
		_actId = 0;
	}

	public void SetData(int actId, UIStyle style)
	{
		_actId = actId;
		_style = style;
		if (_isInit)
		{
			RefreshUI();
		}
	}

	private void RefreshUI()
	{
		_previewList.Clear();
		previewIndex = -1;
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
				int bpId = bPData.BpInfos.get_Item(j).BpId;
				BPReward bPReward = PbConfigManager.GetTables().TbBPReward.Get(bpId, i);
				if (bPReward == null || bPReward.Type <= 2)
				{
					continue;
				}
				foreach (KeyValuePair<int, int> item2 in bPReward.Reward)
				{
					BPPreviewRewardData item = new BPPreviewRewardData
					{
						itemId = item2.Key,
						itemNum = item2.Value,
						level = bPReward.Level,
						bpId = bpId
					};
					_previewList.Add(item);
					if (bPReward.Level > bPData.Level && previewIndex < 0)
					{
						previewIndex = _previewList.Count - 1;
					}
				}
			}
		}
		if (previewIndex < 0)
		{
			previewIndex = _previewList.Count - 1;
		}
		RefreshPreviewShow();
	}

	private void RefreshPreviewShow()
	{
		UIUtils.SetActive(_monoData.btnPreViewLeft.gameObject, previewIndex > 0);
		UIUtils.SetActive(_monoData.btnPreViewRight.gameObject, previewIndex < _previewList.Count - 1);
		_carouselIndicatorItem.SetData(previewIndex, _previewList.Count);
		BPPreviewRewardData bPPreviewRewardData = _previewList.get_Item(previewIndex);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(bPPreviewRewardData.itemId);
		if (itemsBase != null)
		{
			_monoData.txtTitle.SetTBText(itemsBase.Name);
			ModelActivity model = ModelFacade4Lobby.GetModel<ModelActivity>();
			ActivityTable actTableInfo = model.GetActTableInfo(_actId);
			if (model != null)
			{
				LocalizationManager.Instance.TryGetLanguage(424uL, out var value);
				LocalizationManager.Instance.TryGetLanguage((ulong)actTableInfo.TitleId, out var value2);
				_monoData.txtRewardInfo.SetText(value2 + string.Format(value, IntToStringCache.ToStringCached(bPPreviewRewardData.level)));
				SetAssetShow(bPPreviewRewardData.itemId);
			}
		}
	}

	private void OnBtnPreViewClick()
	{
		BPPreviewRewardData rewardData = _previewList.get_Item(previewIndex);
		BPPreviewRewardParamData param = new BPPreviewRewardParamData(_actId, rewardData);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BPPreviewRewardWindowController", param);
	}

	private void OnBtnPreViewLeftClick()
	{
		if (previewIndex > 0)
		{
			previewIndex--;
			RefreshPreviewShow();
		}
	}

	private void OnBtnPreViewRightClick()
	{
		if (previewIndex < _previewList.Count - 1)
		{
			previewIndex++;
			RefreshPreviewShow();
		}
	}

	public void SetAssetShow(int id)
	{
		AssetShowItem component = _monoData.AssetShowItem.GetComponent<AssetShowItem>();
		FormationCamera bPCameraData = TbFormationCamera.Instance.GetBPCameraData();
		FormationCamera formationCamera = null;
		FormationCamera lotteryTrailingPosData = TbFormationCamera.Instance.GetLotteryTrailingPosData();
		if (_style == UIStyle.Main)
		{
			formationCamera = TbFormationCamera.Instance.GetBPRoleData();
			component.SetDataAll(id, bPCameraData, formationCamera, TableUtils.WeaponSkinsLocationType.BPLocation, TableUtils.WeaponSkinsLocationType.BPRotary, lotteryTrailingPosData);
		}
		else
		{
			formationCamera = TbFormationCamera.Instance.GetBPShopRoleData();
			component.SetDataAll(id, bPCameraData, formationCamera, TableUtils.WeaponSkinsLocationType.BPShopLocation, TableUtils.WeaponSkinsLocationType.BPShopRotary, lotteryTrailingPosData);
		}
	}
}
