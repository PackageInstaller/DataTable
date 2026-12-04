using CSnap.Client;
using CSnap.Core;
using UnityEngine;
using cfg.common;

namespace Model;

public class ModelStoreScore : ModelBase
{
	private const string CACHE_KEY_POSTFIX = "ScoreShowTime";

	private const long SHOW_GAP_TIME = 86400000L;

	private int curShowType = -1;

	protected override void OnReset()
	{
	}

	public void ShowMVPScoreView()
	{
		ModelBattleSettle model = ModelFacade4All.GetModel<ModelBattleSettle>();
		if (MonoSingleton<GuideManager>.Instance.IsGuideTargetMode(model.CurBattleData.modeLobbyId))
		{
			return;
		}
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(model.CurBattleData.modeLobbyId);
		if (gameModeLobby == null || gameModeLobby.ModeLabel.Contains(1) || model == null || model.CurBattleData.userDatas == null)
		{
			return;
		}
		foreach (BattleUserData userData in model.CurBattleData.userDatas)
		{
			if (userData.isOwner)
			{
				if (userData.isMvp && model.CurBattleData.battleResult == eBattleResult.Victory)
				{
					TryRegisterShowScoreView(0);
				}
				break;
			}
		}
	}

	public bool TryRegisterShowScoreView(int type)
	{
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
		string text = PlayerPrefs.GetString(userId + "ScoreShowTime", "");
		if (string.IsNullOrEmpty(text) || !long.TryParse(text, out var result) || serverTimeStampMs - result >= 86400000)
		{
			ModelCommand model = ModelFacade4All.GetModel<ModelCommand>();
			if (model != null && model.TryAddSingleCommand(CommandConst.CommandPriority.StoreScore, 1))
			{
				CommandOpenScreenUntilClose command = CommandPool.Instance.GetCommand<CommandOpenScreenUntilClose>();
				command.Init("StoreScorePanelController", null, new StoreScoreParamData(type));
				ModelCommand.AddEasyCommand(command, CommandConst.CommandPriority.StoreScore);
				return true;
			}
		}
		return false;
	}

	public void SaveShowScoreViewTime()
	{
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
		PlayerPrefs.SetString(userId + "ScoreShowTime", serverTimeStampMs.ToString());
	}
}
