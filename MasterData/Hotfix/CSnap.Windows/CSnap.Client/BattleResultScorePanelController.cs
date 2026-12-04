#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class BattleResultScorePanelController : APanelController
{
	private enum Lan
	{
		StoreRefresh_Increse = 18181,
		StoreRefresh_Reset = 18182,
		StoreRefresh_Max = 18183,
		StoreBuyTimes_Increse = 18184,
		StoreBuyTimes_Reset = 18185,
		StoreBuyTimes_Max = 18186,
		RoleBD = 29002,
		NormalBD = 29001
	}

	private MonoBattleResultScorePanelController monoData;

	private uint currentWinTeamId;

	private int currentRound;

	private int numOfVictoryRound;

	private int selfTeamCount;

	private int enemyTeamCount;

	private int _localPlayerTeamId = -1;

	private uint timerId;

	private IMessageSystem messageService;

	private const string txtInAni = "Ani_BattleResultScorePanelController_Txt_in";

	private static string RoundEndAudio = "play_ui_occupy_roundfinish";

	private int LocalPlayerTeamId
	{
		get
		{
			if (_localPlayerTeamId < 0)
			{
				World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
				if (LevelUtils.ChecKWorldValid(world))
				{
					Entity entity = PawnUtil.LocalRoleEntity(world);
					if (entity != null)
					{
						_localPlayerTeamId = (int)TeamUtils.GetTeamGroupId(world, entity);
					}
				}
				else
				{
					CSnapLogInstance.Error("[OccupyModeBarPanelController] world is null");
				}
			}
			return _localPlayerTeamId;
		}
	}

	protected override void OnOpen()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (messageService == null)
		{
			messageService = world.GetService<IMessageSystem>("MessageService");
		}
		messageService?.AddListenerCB<EGameMatchPhase, EGameMatchPhase>(3011u, CloseSelf);
		GameStateComponent singletonComponent = MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<GameStateComponent>();
		currentWinTeamId = singletonComponent.CurrentRoundWinGroupID;
		currentRound = singletonComponent.CurrentRound;
		bool flag = currentWinTeamId == 999;
		numOfVictoryRound = singletonComponent.NumVictoryRounds;
		LocalizationManager.Instance.TryGetLanguage(18147uL, out var value);
		monoData.txtTitle.text = string.Format(value, currentRound);
		selfTeamCount = singletonComponent.VictoryRoundsCountList.get_Item(LocalPlayerTeamId - 1);
		int num = ((LocalPlayerTeamId != 1) ? 1 : 2);
		enemyTeamCount = singletonComponent.VictoryRoundsCountList.get_Item(num - 1);
		bool flag2 = flag || selfTeamCount >= numOfVictoryRound || enemyTeamCount >= numOfVictoryRound;
		UIUtils.SetActive(monoData.goBlueWin, !flag && currentWinTeamId == LocalPlayerTeamId);
		UIUtils.SetActive(monoData.goRedWin, !flag && currentWinTeamId != LocalPlayerTeamId);
		UIUtils.SetActive(monoData.imgBgGlowWinB.gameObject, !flag && currentWinTeamId == LocalPlayerTeamId);
		UIUtils.SetActive(monoData.imgBgGlowWinR.gameObject, !flag && currentWinTeamId != LocalPlayerTeamId);
		UIUtils.SetActive(monoData.fxGlowB.gameObject, !flag && currentWinTeamId == LocalPlayerTeamId);
		UIUtils.SetActive(monoData.fxGlowR.gameObject, !flag && currentWinTeamId != LocalPlayerTeamId);
		UIUtils.SetActive(monoData.goFxB.gameObject, !flag && currentWinTeamId == LocalPlayerTeamId);
		UIUtils.SetActive(monoData.goFxR.gameObject, !flag && currentWinTeamId != LocalPlayerTeamId);
		int num2;
		if (flag)
		{
			num2 = selfTeamCount;
		}
		else
		{
			num2 = ((currentWinTeamId == LocalPlayerTeamId) ? (selfTeamCount - 1) : selfTeamCount);
		}
		int num3;
		if (flag)
		{
			num3 = enemyTeamCount;
		}
		else
		{
			num3 = ((currentWinTeamId == LocalPlayerTeamId) ? enemyTeamCount : (enemyTeamCount - 1));
		}
		monoData.txtBlueScore.text = num2.ToString();
		monoData.txtRedScore.text = num3.ToString();
		SetAddCoin(singletonComponent, flag2);
		UIUtils.SetActive(monoData.grpRoundHint.gameObject, !flag2 && currentRound < singletonComponent.NumTotalRounds);
		monoData.listBlueScoreItem.IdleAll();
		monoData.listRedScoreItem.IdleAll();
		for (int i = 0; i < num2; i++)
		{
			monoData.listBlueScoreItem.AddListItem();
		}
		for (int j = 0; j < num3; j++)
		{
			monoData.listRedScoreItem.AddListItem();
		}
		if (timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerId);
		}
		if (!flag)
		{
			timerId = MonoSingleton<TimerManager>.Instance.AddTimer(DelayShowWinner, 0.2f);
		}
		AudioManager.Instance.PostVFXEvent(RoundEndAudio);
		monoData.Root.GetComponent<Animation>().Play("Ani_BattleResultScorePanelController_In");
		SetRoundStoreData(monoData.txtHintDesc1, monoData.txtHintDesc2, monoData.txtHintDesc3);
		monoData.uilistHintText.GetComponent<StaticLayoutGroup>().RefreshLayout();
	}

	private void SetAddCoin(GameStateComponent gameStateComponent, bool someOneWinOrDraw)
	{
		bool flag = someOneWinOrDraw || currentRound >= gameStateComponent.NumTotalRounds;
		UIUtils.SetActive(monoData.goRedReward, !flag);
		UIUtils.SetActive(monoData.goBlueReward, !flag);
		if (flag)
		{
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		int num = 0;
		EGameMode gameMode = LevelUtils.GetGameMode(world);
		GameModeConst gameModeConst = PbConfigManager.GetTables().TbGameModeConst.Get((int)gameMode);
		if (gameModeConst != null)
		{
			if (gameModeConst.RoundVictoryAddCoin.Count >= currentRound)
			{
				num = gameModeConst.RoundVictoryAddCoin.get_Item(currentRound - 1);
				Log.Publish($"[SettlementEconomicSystem] 胜利方经济结算 模式:{gameMode} 回合:{currentRound} 经济:{num}");
			}
			else
			{
				Log.Error($"[SettlementEconomicSystem] 回合结算胜利经济少配置，已取最后一位处理，请策划尽快配置 模式:{gameMode} 回合:{currentRound}");
				List<int> roundVictoryAddCoin = gameModeConst.RoundVictoryAddCoin;
				num = roundVictoryAddCoin.get_Item(roundVictoryAddCoin.Count - 1);
			}
			int num2 = 0;
			if (gameModeConst.RoundFailureAddCoin.Count >= currentRound)
			{
				num2 = gameModeConst.RoundFailureAddCoin.get_Item(currentRound - 1);
				Log.Publish($"[SettlementEconomicSystem] 失败方经济结算 模式:{gameMode} 回合:{currentRound} 经济:{num2}");
			}
			else
			{
				Log.Error($"[SettlementEconomicSystem] 回合结算失败经济少配置，已取最后一位处理，请策划尽快配置 模式:{gameMode} 回合:{currentRound}");
				List<int> roundFailureAddCoin = gameModeConst.RoundFailureAddCoin;
				num2 = roundFailureAddCoin.get_Item(roundFailureAddCoin.Count - 1);
			}
			bool flag2 = gameStateComponent.CurrentRoundWinGroupID == LocalPlayerTeamId;
			monoData.txtBlueScoreNum.text = (flag2 ? num : num2).ToString();
			monoData.txtRedScoreNum.text = (flag2 ? num2 : num).ToString();
		}
	}

	private void DelayShowWinner()
	{
		if (currentWinTeamId == LocalPlayerTeamId)
		{
			monoData.listBlueScoreItem.AddListItem();
			monoData.goBlueTeamRoot.GetComponent<Animation>().Play("Ani_BattleResultScorePanelController_Txt_in");
			monoData.txtBlueScore.text = selfTeamCount.ToString();
		}
		else
		{
			monoData.listRedScoreItem.AddListItem();
			monoData.goRedTeamRoot.GetComponent<Animation>().Play("Ani_BattleResultScorePanelController_Txt_in");
			monoData.txtRedScore.text = enemyTeamCount.ToString();
		}
	}

	protected override void OnClose()
	{
		messageService?.RemoveListenerCB<EGameMatchPhase, EGameMatchPhase>(3011u, CloseSelf);
		messageService = null;
		currentWinTeamId = 0u;
		currentRound = 0;
		numOfVictoryRound = 0;
		selfTeamCount = 0;
		enemyTeamCount = 0;
		_localPlayerTeamId = -1;
		monoData.listBlueScoreItem.Clear();
		monoData.listRedScoreItem.Clear();
		if (timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerId);
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void CloseSelf(EGameMatchPhase oldValue, EGameMatchPhase newValue)
	{
		if (newValue != EGameMatchPhase.kMatchPhase12)
		{
			Close();
		}
	}

	private void SetRoundStoreData(UITextMeshPro txt_refresh, UITextMeshPro txt_roleTimes, UITextMeshPro txt_normalTimes, bool hideEmpty = true)
	{
		GameStateComponent singletonComponent = MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<GameStateComponent>();
		GameStoreMode gameStoreMode = PbConfigManager.GetTables().TbGameStoreMode.Get((int)singletonComponent.GameMode);
		short roundResetType = gameStoreMode.RoundResetType;
		if ((uint)(roundResetType - 1) <= 1u)
		{
			int num = 0;
			if (gameStoreMode.RefreshArr != null && gameStoreMode.RefreshArr.Count > currentRound)
			{
				num = gameStoreMode.RefreshArr.get_Item(currentRound);
			}
			if (num > 0)
			{
				UIUtils.SetActive(txt_refresh.gameObject, flag: true);
				if (gameStoreMode.RoundResetType == 1)
				{
					txt_refresh.SetText(18181uL, $"{num}");
				}
				else
				{
					txt_refresh.SetText(18182uL, $"{num}");
				}
			}
			else if (num < 0)
			{
				UIUtils.SetActive(txt_refresh.gameObject, flag: true);
				txt_refresh.SetText(18183uL);
			}
			else
			{
				SetTxtEmpty(txt_refresh, hideEmpty);
			}
		}
		else
		{
			SetTxtEmpty(txt_refresh, hideEmpty);
		}
		TbGameStoreGroup tbGameStoreGroup = PbConfigManager.GetTables().TbGameStoreGroup;
		foreach (int groupId in gameStoreMode.GroupIds)
		{
			GameStoreGroup gameStoreGroup = tbGameStoreGroup.Get(groupId);
			if (gameStoreGroup == null)
			{
				continue;
			}
			foreach (int item in gameStoreGroup.ItemType)
			{
				switch ((InGameGoodsType)(ushort)item)
				{
				case InGameGoodsType.SpBD:
					SetStoreGrpBuyTimes(txt_roleTimes, gameStoreGroup, hideEmpty);
					break;
				case InGameGoodsType.NmlBD:
					SetStoreGrpBuyTimes(txt_normalTimes, gameStoreGroup, hideEmpty);
					break;
				}
			}
		}
	}

	private void SetTxtEmpty(UITextMeshPro text, bool hideEmpty = true)
	{
		if (hideEmpty)
		{
			UIUtils.SetActive(text.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(text.gameObject, flag: true);
		text.text = string.Empty;
	}

	private void SetStoreGrpBuyTimes(UITextMeshPro text, GameStoreGroup groupCfg, bool hideEmpty = true)
	{
		Lan lan = ((groupCfg.ItemType.get_Item(0) == 1) ? Lan.RoleBD : Lan.NormalBD);
		short roundResetType = groupCfg.RoundResetType;
		if ((uint)(roundResetType - 1) <= 1u)
		{
			int num = 0;
			if (groupCfg.BuyLimitArr.Count > currentRound)
			{
				num = groupCfg.BuyLimitArr.get_Item(currentRound);
			}
			if (num > 0)
			{
				UIUtils.SetActive(text.gameObject, flag: true);
				LocalizationManager.Instance.TryGetLanguage((ulong)lan, out var value);
				if (groupCfg.RoundResetType == 1)
				{
					text.SetText(18184uL, value, $"{num}");
				}
				else
				{
					text.SetText(18185uL, value, $"{num}");
				}
			}
			else if (num < 0)
			{
				UIUtils.SetActive(text.gameObject, flag: true);
				text.SetText(18186uL, (ulong)lan);
			}
			else
			{
				SetTxtEmpty(text, hideEmpty);
			}
		}
		else
		{
			SetTxtEmpty(text, hideEmpty);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResultScorePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
