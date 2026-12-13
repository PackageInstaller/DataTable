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

	public static BotGamePrizePoolUITask StartTask(UIIntent _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "BotGamePrizePoolUITask");
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as BotGamePrizePoolUITask;
	}

	public static bool UpdateRedPoint()
	{
		int num = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024UkD();
		if (botGameGSEntryInfo?.Conf.BattleRewardInfo != null)
		{
			int currMaxScore = GameStaticVar.gamePlayer._0024Bud();
			int num2 = botGameGSEntryInfo.Conf.BattleRewardInfo.OrderByDescending((BotBattleRewardInfo botBattleRewardInfo) => botBattleRewardInfo.Score).FirstOrDefault((BotBattleRewardInfo botBattleRewardInfo) => currMaxScore >= botBattleRewardInfo.Score)?.Score ?? 0;
			if (GameStaticVar.gamePlayer._0024ykD(num2, out var _))
			{
				num = 1;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_BotGame_Prize_Reward_Battle_Damage, num);
		return num > 0;
	}

	public BotGamePrizePoolUITask(string _1)
		: base("BotGamePrizePoolUITask")
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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
		new BotGamePreviewBotNetTask().Send((BotGamePreviewBotNetTask botGamePreviewBotNetTask) =>
		{
			if (botGamePreviewBotNetTask.Result == 0)
			{
				foreach (BotGamePreviewBotItemInfo previewInfo in botGamePreviewBotNetTask.PreviewInfos)
				{
					m_totalBonus += previewInfo.GetBotBonus;
				}
				if (botGamePreviewBotNetTask.PreviewInfos != null && botGamePreviewBotNetTask.PreviewInfos.Count > 0)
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_totalBonus);
		m_actionOnNetUpdate = (int num) =>
		{
			m_mainCtrl.UpdateView(num);
			m_actionOnNetUpdate = null;
		};
		Action<bool> action = (bool flag) =>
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
		ManualSimpleSceneTask.UpdateTask("BotGameMainEntryBattleSceneTask", BotGameMainEntryUITask.m_sceneBattlePaths.get_Item(0), action);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.OnTick();
		}
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				ReturnPrevUITask();
				Pause();
			}
		});
	}

	private void OnZhangBenClick(UIControllerBase _1)
	{
		BotGameBetRankUITask.StartUITask(m_currIntent, GameStaticVar.gamePlayer._0024RkD(), null, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnShopClick(UIControllerBase _1)
	{
		List<ILBOperationalActivityBase> list = m_playerContext.GamePlayer._0024TYD(OperationalActivityType.OperationalActivityType_BotGame).ToList();
		if (list.Count == 0)
		{
			Debug.LogError("in OnShopCb,, OperationalActivityType_BaoQingTian isnull ");
			return;
		}
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(list.get_Item(0)._0024pIe());
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("ActivityStoreExchangeUITask storeId is null !");
			return;
		}
		ActivityStoreExchangeUITask.StartTask(recycleStoreInstanceId.Value, m_currIntent);
		Pause();
	}

	private void OnRewardClick(UIControllerBase _1)
	{
		new BotGameGetMyBotNetTask().Send((BotGameGetMyBotNetTask botGameGetMyBotNetTask) =>
		{
			if (botGameGetMyBotNetTask.Result != 0 && botGameGetMyBotNetTask.Result != 15420)
			{
				TipWindowUITask.ShowTipWindow(botGameGetMyBotNetTask.Result, TipWindowUITask.TipType.Normal);
			}
			else
			{
				BotGameBattleDamageRewardUITask.StartUITask(_1: false, botGameGetMyBotNetTask.BottedInfo, CurrentIntent, OnRewardUIOpenEnd);
			}
		});
	}

	private void OnRewardUIOpenEnd(bool _1)
	{
		int currMaxScore = GameStaticVar.gamePlayer._0024Bud();
		int num = GameStaticVar.gamePlayer._0024UkD().Conf.BattleRewardInfo.OrderByDescending((BotBattleRewardInfo botBattleRewardInfo) => botBattleRewardInfo.Score).FirstOrDefault((BotBattleRewardInfo botBattleRewardInfo) => currMaxScore >= botBattleRewardInfo.Score)?.Score ?? 0;
		if (!GameStaticVar.gamePlayer._0024ykD(num, out var _))
		{
			return;
		}
		new BotGameBattleRewardNetTask(num).Send((BotGameBattleRewardNetTask botGameBattleRewardNetTask) =>
		{
			if (botGameBattleRewardNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(botGameBattleRewardNetTask.BattleRewards);
				Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_BotGame_Prize_Reward_Battle_Damage, 0);
			}
		});
	}

	private void OnExplainClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGame_PrizePool);
	}

	private void OnMyBonusClick(UIControllerBase _1)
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
