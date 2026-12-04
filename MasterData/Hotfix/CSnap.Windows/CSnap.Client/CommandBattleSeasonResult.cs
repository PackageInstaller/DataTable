#define LOG_PUBLISH
using System.Threading;
using CSnap.Core;
using Cysharp.Threading.Tasks;
using Model;
using cfg.common;

namespace CSnap.Client;

public class CommandBattleSeasonResult : CommandBase
{
	public enum State
	{
		Init,
		NewSeason,
		PastSeasonResult,
		PastSeasonReward,
		NewSeasonRankInherit,
		NewSeasonRewardPreview,
		Finish
	}

	private State _state;

	private ModelBattleSeason _modelBattleSeason;

	private int _startSettleSeason;

	private CancellationTokenSource _cancellationTokenSource;

	public CommandBase Init()
	{
		_state = State.Init;
		return this;
	}

	public override void OnStart()
	{
		_cancellationTokenSource = new CancellationTokenSource();
		RunAsync(_cancellationTokenSource.Token).Forget();
	}

	private async UniTask RunAsync(CancellationToken token)
	{
		SeasonLoadingPanelController seasonLoadingPanel = null;
		if (_state == State.Init)
		{
			_modelBattleSeason = ModelFacade4All.GetModel<ModelBattleSeason>();
			_startSettleSeason = _modelBattleSeason.StartSettleSeasonId;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BlockRaycastPanelController");
			seasonLoadingPanel = MonoSingleton<UIViewManager>.Instance.OpenScreen("SeasonLoadingPanelController") as SeasonLoadingPanelController;
			_state = State.NewSeason;
			CSnapLogInstance.Publish("[Command][CommandBattleSeasonResult] RunAsync state: " + _state);
		}
		if (_state == State.NewSeason)
		{
			if (seasonLoadingPanel != null)
			{
				await UniTask.WaitUntil(() => seasonLoadingPanel.ReadyToClose, PlayerLoopTiming.Update, token);
			}
			if (_startSettleSeason == 0 || _modelBattleSeason.StartSettleDan == 0)
			{
				_modelBattleSeason.CS_ConfirmSeasonSettlement(_startSettleSeason);
				_state = State.NewSeasonRewardPreview;
			}
			else
			{
				LadderTime ladderTime = PbConfigManager.GetTables().TbLadderTime.Get(_startSettleSeason);
				if (ladderTime != null && ladderTime.IsTest != null && ladderTime.IsTest.Contains(1))
				{
					_modelBattleSeason.CS_ConfirmSeasonSettlement(_startSettleSeason);
					_state = State.NewSeasonRewardPreview;
				}
				else
				{
					_state = State.PastSeasonResult;
				}
			}
			CSnapLogInstance.Publish("[Command][CommandBattleSeasonResult] RunAsync state: " + _state);
		}
		if (_state == State.PastSeasonResult)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SeasonRankShowPanelController");
			Signals.Get<SeasonSettleRewardRefreshSignal>().Dispatch(_startSettleSeason);
			_state = State.PastSeasonReward;
			CSnapLogInstance.Publish("[Command][CommandBattleSeasonResult] RunAsync state: " + _state);
		}
		if (_state == State.PastSeasonReward)
		{
			await UniTask.WaitUntil(() => !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SeasonRankShowPanelController"), PlayerLoopTiming.Update, token);
			_state = State.NewSeasonRankInherit;
			CSnapLogInstance.Publish("[Command][CommandBattleSeasonResult] RunAsync state: " + _state);
		}
		if (_state == State.NewSeasonRankInherit)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SeasonRankShowPanelController");
			Signals.Get<SeasonSettleRewardRefreshSignal>().Dispatch(_modelBattleSeason.EndSettleSeasonId);
			_state = State.NewSeasonRewardPreview;
			CSnapLogInstance.Publish("[Command][CommandBattleSeasonResult] RunAsync state: " + _state);
		}
		if (_state == State.NewSeasonRewardPreview)
		{
			await UniTask.WaitUntil(() => !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SeasonRankShowPanelController"), PlayerLoopTiming.Update, token);
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SeasonRankRewardPanelController");
			_state = State.Finish;
			CSnapLogInstance.Publish("[Command][CommandBattleSeasonResult] RunAsync state: " + _state);
		}
		if (_state == State.Finish)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("BlockRaycastPanelController");
			await UniTask.WaitUntil(() => !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SeasonRankRewardPanelController"), PlayerLoopTiming.Update, token);
			DoFinish();
			CSnapLogInstance.Publish("[Command][CommandBattleSeasonResult] RunAsync finished");
		}
	}

	public override void OnRecycle()
	{
		if (_cancellationTokenSource != null)
		{
			_cancellationTokenSource.Cancel();
			_cancellationTokenSource.Dispose();
			_cancellationTokenSource = null;
		}
		MonoSingleton<UIViewManager>.Instance.CloseScreen("BlockRaycastPanelController");
		MonoSingleton<UIViewManager>.Instance.CloseScreen("SeasonRankRewardPanelController");
		MonoSingleton<UIViewManager>.Instance.CloseScreen("SeasonRankShowPanelController");
		MonoSingleton<UIViewManager>.Instance.CloseScreen("SeasonLoadingPanelController");
		base.OnRecycle();
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandBattleSeasonResult;
	}
}
