using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class OldWorldClassicMainUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "OldWorldClassicMainUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/StorePrefab_ABS/OldWorldStoreUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "OldWorldClassicMainUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.OldWorldClassicMainUICtrl"),
			m_ctrlName = "OldWorldClassicMainUICtrl"
		}
	};

	private OldWorldClassicMainUICtrl m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static OldWorldClassicMainUITask StartTask(UIIntent p1 = null, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, "OldWorldClassicMainUITask");
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as OldWorldClassicMainUITask;
	}

	public OldWorldClassicMainUITask(string p1)
		: base("OldWorldClassicMainUITask")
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

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as OldWorldClassicMainUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnDescClick);
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_storeButton", OnShopClick);
			m_mainCtrl.SetButtonClickListener("m_rewardBtn", OnRewardClick);
			m_mainCtrl.ActionOnClick = OnItemClick;
			m_mainCtrl.ActionOnRewardClick = OnItemRewardClick;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_explainButton", null);
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_storeButton", null);
			m_mainCtrl.SetButtonClickListener("m_rewardBtn", null);
			m_mainCtrl.ActionOnClick = null;
			m_mainCtrl.ActionOnRewardClick = null;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView();
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, PlayCloseAniEnd);
	}

	private void PlayCloseAniEnd(UIProcess p1, bool p2)
	{
		if (p2)
		{
			ReturnPrevUITask((bool flag) =>
			{
				Pause();
			});
		}
	}

	private void OnDescClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_OldWorldClassicTruly);
	}

	private void OnShopClick(UIControllerBase p1)
	{
		WindowJump.JumpToStore(StoreId.StoreId_OldWorldClassic, 0, m_currIntent);
	}

	private void OnRewardClick(UIControllerBase p1)
	{
		IGamePlayer gamePlayer = m_playerContext.GamePlayer;
		gamePlayer._0024SDe(out var _, out var p3, out var _);
		int num = gamePlayer._0024AJD();
		int p5;
		if (p3 > num)
		{
			BuyEnergyUITask.StartUITask(p3 - num);
		}
		else if (gamePlayer._0024TDe(out p5))
		{
			new OldWorldClassicWeeklyCurrencyGetNetTask().Send(GetWeeklyCurrencyEnd);
		}
	}

	private void GetWeeklyCurrencyEnd(OldWorldClassicWeeklyCurrencyGetNetTask p1)
	{
		if (p1.Result == 0)
		{
			ShowRewardUITask.StartUITask(p1.Reward, p2: false, UpdateView);
		}
	}

	private void OnItemRewardClick(GameFunctionType p1)
	{
		if (p1 == GameFunctionType.GameFunctionType_Mountain)
		{
			CaveRaidSweepTipUITask.StartTask((int)p1, null, CaveRaidSweepTipUITask.Mode.Reward, SendNetGetReward);
		}
		else
		{
			SendNetGetReward((int)p1);
		}
	}

	private void SendNetGetReward(int p1)
	{
		new OldWorldClassicWeeklyTreasureBoxGetNetTask((GameFunctionType)p1).Send(GetWeeklyRewardEnd);
	}

	private void GetWeeklyRewardEnd(OldWorldClassicWeeklyTreasureBoxGetNetTask p1)
	{
		if (p1.Result == 0)
		{
			ShowRewardUITask.StartUITask(p1.Reward, p2: false, UpdateView);
		}
	}

	private void OnItemClick(GameFunctionType p1)
	{
		switch (p1)
		{
		case GameFunctionType.GameFunctionType_WorldMapFortuitous:
			OnFortuitousClick();
			return;
		case GameFunctionType.GameFunctionType_Home:
			OnHomeClick();
			return;
		case GameFunctionType.GameFunctionType_HomeAuto:
			OnHomeAutoClick();
			return;
		}
		WindowJumpIntent p2 = new WindowJumpIntent
		{
			m_prevIntent = CurrentIntent
		};
		WindowJump.JumpTo(p1, p2, p3: false, Pause);
	}

	private void OnFortuitousClick()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_OldWorldClassicFortuitousTip);
	}

	private void OnHomeClick()
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Home))
		{
			return;
		}
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, () =>
		{
			WorldMapTask.StopTask();
			CampMapTask.StopTask();
			CommonUITask.Instance.StartUnLoadUnUseAssetWithoutBundle(() =>
			{
				HomeMainUITask.StartUITask(() =>
				{
					Pause();
					LoadingUITask.StopLoadingUITask();
					UIUtility.UITaskLoadAllResCompleted(typeof(HomeMainUITask));
				});
			});
		});
	}

	private void OnHomeAutoClick()
	{
		HomeXianLinMainUITask.StartUITask(m_currIntent);
		Pause();
	}
}
