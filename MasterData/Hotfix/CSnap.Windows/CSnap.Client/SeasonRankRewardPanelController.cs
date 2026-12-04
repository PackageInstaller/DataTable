using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class SeasonRankRewardPanelController : APanelController
{
	private MonoSeasonRankRewardPanelController monoData;

	private ModelBattleSeason _modelBS;

	protected override void OnOpen()
	{
		_modelBS = ModelFacade4All.GetModel<ModelBattleSeason>();
		monoData.listReward.IdleAll();
		Tables tables = PbConfigManager.GetTables();
		LadderTime ladderTime = tables.TbLadderTime.Get(_modelBS.CurSeasonId);
		if (ladderTime == null)
		{
			return;
		}
		UIUtils.SetImageLocalization(ladderTime.RewardImageLocal, monoData.rawimgRankNum);
		if (ladderTime.RewardShow == null || ladderTime.RewardShow.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < ladderTime.RewardShow.Count; i++)
		{
			ItemsBase itemsBase = tables.TbItemsBase.Get(ladderTime.RewardShow.get_Item(i));
			if (itemsBase != null)
			{
				MonoSeasonRankRewardItem component = monoData.listReward.AddListItem().GetComponent<MonoSeasonRankRewardItem>();
				if (component != null)
				{
					component.txtName.SetTBText(itemsBase.Name);
					component.txtNum.SetText((i + 1).ToString("D2"));
					UIUtils.SetImageAsync(itemsBase.Icon, component.imgIcon);
				}
			}
		}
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

	private void OnBtnCloseClick()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("SeasonRankRewardPanelController");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSeasonRankRewardPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
	}
}
