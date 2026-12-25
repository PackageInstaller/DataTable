using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class BotGamePrizePoolUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGamePrizePoolUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuJiangChiUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGamePrizePoolUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGamePrizePoolUICtrl"),
			m_ctrlName = "BotGamePrizePoolUICtrl"
		}
	};

	private BotGamePrizePoolUICtrl m_mainCtrl;

	private int m_totalBonus;

	private bool m_isNotBot = true;

	private Action<int> m_actionOnNetUpdate;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BotGamePrizePoolUITask StartTask(UIIntent p1 = null)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, "BotGamePrizePoolUITask");
		return UIManager.Instance.StartUITask(p2, p2: true) as BotGamePrizePoolUITask;
	}

	public static bool UpdateRedPoint()
	{
		int num = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		if (botGameGSEntryInfo?.Conf.BattleRewardInfo != null)
		{
			int currMaxScore = GameStaticVar.gamePlayer._0024Dvd();
			int p = botGameGSEntryInfo.Conf.BattleRewardInfo.OrderByDescending((BotBattleRewardInfo botBattleRewardInfo) => botBattleRewardInfo.Score).FirstOrDefault((BotBattleRewardInfo botBattleRewardInfo) => currMaxScore >= botBattleRewardInfo.Score)?.Score ?? 0;
			if (GameStaticVar.gamePlayer._0024aLD(p, out var _))
			{
				num = 1;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_BotGame_Prize_Reward_Battle_Damage, num);
		return num > 0;
	}

	public BotGamePrizePoolUITask(string p1)
		: base("BotGamePrizePoolUITask")
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		ManualSimpleSceneTask.StopTask("BotGameMainEntryBattleSceneTask");
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_totalBonus = 0;
		m_isNotBot = true;
		new BotGamePreviewBotNetTask().Send((BotGamePreviewBotNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				foreach (BotGamePreviewBotItemInfo previewInfo in p1.PreviewInfos)
				{
					m_totalBonus += previewInfo.GetBotBonus;
				}
				if (p1.PreviewInfos != null && p1.PreviewInfos.Count > 0)
				{
					m_isNotBot = false;
				}
				m_actionOnNetUpdate?.Invoke(m_totalBonus);
			}
		});
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BotGamePrizePoolUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_shopButton", OnShopClick);
			m_mainCtrl.SetButtonClickListener("m_zhangBenButton", OnZhangBenClick);
			m_mainCtrl.SetButtonClickListener("m_tongGuanButton", OnRewardClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainClick);
			m_mainCtrl.SetButtonClickListener("m_myBonusButton", OnMyBonusClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		bool isInit = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (isInit)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_totalBonus);
		m_actionOnNetUpdate = (int p2) =>
		{
			m_mainCtrl.UpdateView(p2);
			m_actionOnNetUpdate = null;
		};
		Action<bool> p = (bool flag) =>
		{
			if (flag)
			{
				ManualSimpleSceneTask task = ManualSimpleSceneTask.GetTask("BotGameMainEntryBattleSceneTask");
				BotGameMainSceneBattleUIController orAddCtrl = task.GetOrAddCtrl<BotGameMainSceneBattleUIController>("Environment");
				orAddCtrl.UpdatePoolView(isInit);
				if (isInit)
				{
					task.SetCameraToSameHorizontal(27f, 27f);
					orAddCtrl.EventOnMissionClick = null;
				}
			}
		};
		ManualSimpleSceneTask.UpdateTask("BotGameMainEntryBattleSceneTask", BotGameMainEntryUITask.m_sceneBattlePaths.get_Item(0), p);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.OnTick();
		}
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				ReturnPrevUITask();
				Pause();
			}
		});
	}

	private void OnZhangBenClick(UIControllerBase p1)
	{
		BotGameBetRankUITask.StartUITask(m_currIntent, GameStaticVar.gamePlayer._0024TlD(), null, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnShopClick(UIControllerBase p1)
	{
		List<ILBOperationalActivityBase> list = m_playerContext.GamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_BotGame).ToList();
		if (list.Count == 0)
		{
			Debug.LogError("in OnShopCb,, OperationalActivityType_BaoQingTian isnull ");
			return;
		}
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(list.get_Item(0)._0024eke());
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("ActivityStoreExchangeUITask storeId is null !");
			return;
		}
		ActivityStoreExchangeUITask.StartTask(recycleStoreInstanceId.Value, m_currIntent);
		Pause();
	}

	private void OnRewardClick(UIControllerBase p1)
	{
		new BotGameGetMyBotNetTask().Send((BotGameGetMyBotNetTask botGameGetMyBotNetTask) =>
		{
			if (botGameGetMyBotNetTask.Result != 0 && botGameGetMyBotNetTask.Result != 15420)
			{
				TipWindowUITask.ShowTipWindow(botGameGetMyBotNetTask.Result, TipWindowUITask.TipType.Normal);
			}
			else
			{
				BotGameBattleDamageRewardUITask.StartUITask(p1: false, botGameGetMyBotNetTask.BottedInfo, CurrentIntent, OnRewardUIOpenEnd);
			}
		});
	}

	private void OnRewardUIOpenEnd(bool p1)
	{
		int currMaxScore = GameStaticVar.gamePlayer._0024Dvd();
		int p2 = GameStaticVar.gamePlayer._0024WlD().Conf.BattleRewardInfo.OrderByDescending((BotBattleRewardInfo botBattleRewardInfo) => botBattleRewardInfo.Score).FirstOrDefault((BotBattleRewardInfo botBattleRewardInfo) => currMaxScore >= botBattleRewardInfo.Score)?.Score ?? 0;
		if (!GameStaticVar.gamePlayer._0024aLD(p2, out var _))
		{
			return;
		}
		new BotGameBattleRewardNetTask(p2).Send((BotGameBattleRewardNetTask botGameBattleRewardNetTask) =>
		{
			if (botGameBattleRewardNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(botGameBattleRewardNetTask.BattleRewards);
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_BotGame_Prize_Reward_Battle_Damage, 0);
			}
		});
	}

	private void OnExplainClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGame_PrizePool);
	}

	private void OnMyBonusClick(UIControllerBase p1)
	{
		if (!m_isNotBot)
		{
			BotGameMyBonusUITask.StartUITask();
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HavenotBetBefore);
		}
	}
}
