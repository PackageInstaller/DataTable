using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyUITask : UITask
{
	private TianDiJourneyUIController m_mainCtrl;

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "TianDiJourneyUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BadgePrefab_ABS/BadgeMainUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TianDiJourneyUILayer",
			m_attachPath = "./",
			m_ctrlName = "TianDiJourneyUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TianDiJourneyUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static bool CanOpen(bool p1 = false)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int p2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_TiandiJourneyMilestone, out p2))
		{
			if (p1)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
			}
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_TiandiJourney, p1))
		{
			return false;
		}
		return true;
	}

	public static void StartTask(UIIntent p1, Action p2 = null)
	{
		if (CanOpen(p1: true))
		{
			UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(TianDiJourneyUITask).Name);
			UIManager.Instance.StartUITaskWithPrepare(p3, null, p3: true, null, p2);
		}
	}

	public TianDiJourneyUITask(string p1)
		: base("TianDiJourneyUITask")
	{
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		TianDiJourneyMilestoneRankingQueryNetwork tianDiJourneyMilestoneRankingQueryNetwork = new TianDiJourneyMilestoneRankingQueryNetwork();
		tianDiJourneyMilestoneRankingQueryNetwork.EventOnStop += (Task task) =>
		{
			TianDiJourneyMilestoneRankingQueryNetwork tianDiJourneyMilestoneRankingQueryNetwork2 = task as TianDiJourneyMilestoneRankingQueryNetwork;
			if (tianDiJourneyMilestoneRankingQueryNetwork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(tianDiJourneyMilestoneRankingQueryNetwork2.Result);
			}
			if (p2 != null)
			{
				p2(tianDiJourneyMilestoneRankingQueryNetwork2.Result == 0);
			}
		};
		tianDiJourneyMilestoneRankingQueryNetwork.Start();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as TianDiJourneyUIController;
		m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackBtnClick);
		m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
		m_mainCtrl.SetButtonClickListener("m_trophyBtn", OnTrophyBtnClick);
		m_mainCtrl.SetButtonClickListener("m_mainButton", (UIControllerBase p1) =>
		{
			QuickEnterUITask.SetBelongUITask(this);
		});
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine;
		if (flag)
		{
			TianDiJourneyTrophyUITask.HaveRedMark();
			PlayUIProcess(m_mainCtrl.CreateEffect("Show"));
		}
		m_mainCtrl.UpdateView(flag);
	}

	private void OnBackBtnClick(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_TiandiJourneyMilestone);
	}

	private void OnTrophyBtnClick(UIControllerBase p1)
	{
		TianDiJourneyTrophyUITask.StartTask(m_currIntent, () =>
		{
			Pause();
			UIManager.Instance.FindUITaskWithName(typeof(TianDiJourneyTrophyUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		});
	}
}
