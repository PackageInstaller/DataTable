using CSnap.UIFramework;
using Model;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class SeasonRankShowPanelController : APanelController
{
	private MonoSeasonRankShowPanelController monoData;

	private ModelBattleSeason _modelBS;

	private int _seasonId;

	protected override void OnOpen()
	{
		_modelBS = ModelFacade4All.GetModel<ModelBattleSeason>();
		Signals.Get<SeasonSettleRewardRefreshSignal>().AddListener(OnSeasonSettleRewardRefreshSignal);
		Signals.Get<ConfirmSeasonSettlementSignal>().AddListener(OnConfirmSeasonSettlementSignal);
	}

	protected override void OnClose()
	{
		Signals.Get<SeasonSettleRewardRefreshSignal>().RemoveListener(OnSeasonSettleRewardRefreshSignal);
		Signals.Get<ConfirmSeasonSettlementSignal>().RemoveListener(OnConfirmSeasonSettlementSignal);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnSeasonSettleRewardRefreshSignal(int seasonId)
	{
		_seasonId = seasonId;
		Tables tables = PbConfigManager.GetTables();
		LadderTime ladderTime = tables.TbLadderTime.Get(seasonId);
		if (ladderTime != null && ladderTime != null)
		{
			monoData.txtTitle.SetText($"S{ladderTime.YearID}");
		}
		int key = ((_seasonId == _modelBS.EndSettleSeasonId) ? _modelBS.EndSettleDan : _modelBS.StartSettleDan);
		LadderTier ladderTier = tables.TbLadderTier.Get(key);
		if (ladderTier != null)
		{
			TierRes tbTierRes = ladderTier.GetTbTierRes();
			if (tbTierRes != null)
			{
				monoData.txtRank.SetText((ulong)tbTierRes.TierName);
				UIUtils.SetImageAsync(tbTierRes.TierIcon, monoData.rawImgRankIcon);
			}
		}
		monoData.txtDesc.SetTBText((_seasonId == _modelBS.EndSettleSeasonId) ? 11503 : 11502);
		monoData.listSeasonTime.IdleAll();
		for (int i = 0; i < 4; i++)
		{
			SeasonRankShowTextItem component = monoData.listSeasonTime.AddListItem().GetComponent<SeasonRankShowTextItem>();
			if (component != null)
			{
				component.Refresh(_seasonId, i);
			}
		}
	}

	private void OnConfirmSeasonSettlementSignal()
	{
		CloseUI();
	}

	private void OnBtnCloseClick()
	{
		if (_seasonId == _modelBS.StartSettleSeasonId)
		{
			_modelBS.CS_ConfirmSeasonSettlement(_seasonId);
		}
		else
		{
			CloseUI();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSeasonRankShowPanelController>();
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
