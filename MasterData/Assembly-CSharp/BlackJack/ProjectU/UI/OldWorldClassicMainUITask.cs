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

	public static OldWorldClassicMainUITask StartTask(UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "OldWorldClassicMainUITask");
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as OldWorldClassicMainUITask;
	}

	public OldWorldClassicMainUITask(string _1)
		: base("OldWorldClassicMainUITask")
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView();
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, PlayCloseAniEnd);
	}

	private void PlayCloseAniEnd(UIProcess _1, bool _1)
	{
		if (_1)
		{
			ReturnPrevUITask((Action<bool>)delegate
			{
				Pause();
			});
		}
	}

	private void OnDescClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_OldWorldClassicTruly);
	}

	private void OnShopClick(UIControllerBase _1)
	{
		WindowJump.JumpToStore(StoreId.StoreId_OldWorldClassic, 0, m_currIntent);
	}

	private void OnRewardClick(UIControllerBase _1)
	{
		IGamePlayer gamePlayer = m_playerContext.GamePlayer;
		gamePlayer._0024kCe(out var _, out var _3, out var _);
		int num = gamePlayer._0024YiD();
		int _5;
		if (_3 > num)
		{
			BuyEnergyUITask.StartUITask(_3 - num);
		}
		else if (gamePlayer._0024lCe(out _5))
		{
			new OldWorldClassicWeeklyCurrencyGetNetTask().Send(GetWeeklyCurrencyEnd);
		}
	}

	private void GetWeeklyCurrencyEnd(OldWorldClassicWeeklyCurrencyGetNetTask _1)
	{
		if (_1.Result == 0)
		{
			ShowRewardUITask.StartUITask(_1.Reward, _1: false, UpdateView);
		}
	}

	private void OnItemRewardClick(GameFunctionType _1)
	{
		if (_1 == GameFunctionType.GameFunctionType_Mountain)
		{
			CaveRaidSweepTipUITask.StartTask((int)_1, null, CaveRaidSweepTipUITask.Mode.Reward, SendNetGetReward);
		}
		else
		{
			SendNetGetReward((int)_1);
		}
	}

	private void SendNetGetReward(int _1)
	{
		new OldWorldClassicWeeklyTreasureBoxGetNetTask((GameFunctionType)_1).Send(GetWeeklyRewardEnd);
	}

	private void GetWeeklyRewardEnd(OldWorldClassicWeeklyTreasureBoxGetNetTask _1)
	{
		if (_1.Result == 0)
		{
			ShowRewardUITask.StartUITask(_1.Reward, _1: false, UpdateView);
		}
	}

	private void OnItemClick(GameFunctionType _1)
	{
		switch (_1)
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
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent
		{
			m_prevIntent = CurrentIntent
		};
		WindowJump.JumpTo(_1, windowJumpIntent, _1: false, Pause);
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
