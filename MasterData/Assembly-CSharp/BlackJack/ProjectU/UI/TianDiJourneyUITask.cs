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

	public static bool CanOpen(bool _1 = false)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int _2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_TiandiJourneyMilestone, out _2))
		{
			if (_1)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
			}
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_TiandiJourney, _1))
		{
			return false;
		}
		return true;
	}

	public static void StartTask(UIIntent _1, Action _1 = null)
	{
		if (CanOpen(_1: true))
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(TianDiJourneyUITask).Name);
			UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, null, _1: true, null, _1);
		}
	}

	public TianDiJourneyUITask(string _1)
		: base("TianDiJourneyUITask")
	{
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		TianDiJourneyMilestoneRankingQueryNetwork tianDiJourneyMilestoneRankingQueryNetwork = new TianDiJourneyMilestoneRankingQueryNetwork();
		tianDiJourneyMilestoneRankingQueryNetwork.EventOnStop += (Task task) =>
		{
			TianDiJourneyMilestoneRankingQueryNetwork tianDiJourneyMilestoneRankingQueryNetwork2 = task as TianDiJourneyMilestoneRankingQueryNetwork;
			if (tianDiJourneyMilestoneRankingQueryNetwork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(tianDiJourneyMilestoneRankingQueryNetwork2.Result);
			}
			if (_1 != null)
			{
				_1(tianDiJourneyMilestoneRankingQueryNetwork2.Result == 0);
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
		m_mainCtrl.SetButtonClickListener("m_mainButton", delegate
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

	private void OnBackBtnClick(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_TiandiJourneyMilestone);
	}

	private void OnTrophyBtnClick(UIControllerBase _1)
	{
		TianDiJourneyTrophyUITask.StartTask(m_currIntent, () =>
		{
			Pause();
			UIManager.Instance.FindUITaskWithName(typeof(TianDiJourneyTrophyUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		});
	}
}
