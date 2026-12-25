using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.UI;

public class XuanYuanEventTreasureStoreUITask(string p1) : UITask("XuanYuanEventTreasureStoreUITask")
{
	private XuanYuanEventTreasureStoreUIController m_mainCtrl;

	private List<int> m_treasureItemIds = new List<int>();

	private UIProcess m_tmpProcess;

	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "XuanYuanEventTreasureStoreUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/TreasureExchangePrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrls = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XuanYuanEventTreasureStoreUILayer",
			m_attachPath = "./",
			m_ctrlName = "XuanYuanEventTreasureStoreUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XuanYuanEventTreasureStoreUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrls;

	public static void StartTask(int p1, int p2, int p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, "XuanYuanEventTreasureStoreUITask");
		uIIntentReturnable.SetParam("towerid", p1);
		uIIntentReturnable.SetParam("eventid", p2);
		uIIntentReturnable.SetParam("storeid", p3);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as XuanYuanEventTreasureStoreUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.EventOnBuyTreasure += OnEventBuyTreasure;
	}

	protected override void UpdateView()
	{
		if (m_tmpProcess != null)
		{
			m_tmpProcess.Stop(UIProcess.StopOption.Cancel);
		}
		m_mainCtrl.m_stateCtrl.SetToUIStateExtra("Show");
		UpdateStoreItems();
	}

	private void UpdateStoreItems()
	{
		UIIntentReturnable obj = m_currIntent as UIIntentReturnable;
		int structParam = obj.GetStructParam<int>("storeid");
		int structParam2 = obj.GetStructParam<int>("towerid");
		int structParam3 = obj.GetStructParam<int>("eventid");
		ConfigDataClimbTowerTreasureCardStoreEventInfo configDataClimbTowerTreasureCardStoreEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardStoreEventInfo(structParam);
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(structParam2) : null);
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		m_treasureItemIds.Clear();
		if (climbTowerGame == null || configDataClimbTowerTreasureCardStoreEventInfo == null || currEventInfo == null)
		{
			m_mainCtrl.UpdateItems(structParam2, structParam3, m_treasureItemIds);
			return;
		}
		m_treasureItemIds.AddRange(currEventInfo.TreasureCardStoreItemsForSale);
		m_mainCtrl.UpdateItems(structParam2, structParam3, m_treasureItemIds);
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		CloseTask();
		UIIntentReturnable obj = m_currIntent as UIIntentReturnable;
		int structParam = obj.GetStructParam<int>("towerid");
		int structParam2 = obj.GetStructParam<int>("eventid");
		XuanYuanSwordTowerEvents.SendCommonWaypointEventReq(structParam, structParam2);
	}

	private void OnEventBuyTreasure(int p1)
	{
		UIIntentReturnable obj = m_currIntent as UIIntentReturnable;
		int structParam = obj.GetStructParam<int>("towerid");
		int structParam2 = obj.GetStructParam<int>("eventid");
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int p2 = 0;
			if (!projectUPlayerContext.GamePlayer._0024mpD(structParam, structParam2, p1, out p2))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
				Debug.Log($"buyTreasureFail {structParam},{structParam2},{p1},{p2}");
			}
			else
			{
				ClimbTowerBuyTreasureCardReqNetTask climbTowerBuyTreasureCardReqNetTask = new ClimbTowerBuyTreasureCardReqNetTask(structParam, structParam2, p1);
				climbTowerBuyTreasureCardReqNetTask.EventOnStop += OnBuyTreasureCardReqAck;
				climbTowerBuyTreasureCardReqNetTask.Start();
			}
		}
	}

	private void CloseTask()
	{
		m_tmpProcess = m_mainCtrl.CreateUIProcess();
		PlayUIProcess(m_tmpProcess, p2: true, (UIProcess p1, bool p2) =>
		{
			m_tmpProcess = null;
			if (p2)
			{
				Pause();
			}
		});
	}

	private void OnBuyTreasureCardReqAck(Task p1)
	{
		ClimbTowerBuyTreasureCardReqNetTask climbTowerBuyTreasureCardReqNetTask = p1 as ClimbTowerBuyTreasureCardReqNetTask;
		if (climbTowerBuyTreasureCardReqNetTask.Result == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RechargePaySuccess);
		}
		else
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(climbTowerBuyTreasureCardReqNetTask.Result);
		}
		UpdateStoreItems();
	}
}
