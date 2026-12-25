using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TurnTableOB0UITask(string p1) : UITask(p1)
{
	protected const string m_keyInstance = "keyInstance";

	protected ulong m_instanceId;

	protected TurnTableOB0UIController m_uiDetailCtrl;

	protected TurnTableAllRewardUIController m_uiAllrewardsCtrl;

	protected ITurnTableTimelineUIController m_uiTimelineCtrl;

	private readonly LayerDesc[] m_layerDescs = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TurnTableDetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab_ABS/WishPanel_OB.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_ctrlDess = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TurnTableDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TurnTableOB0UIController"),
			m_ctrlName = "TurnTableOB0UIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescs;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDess;

	public static void StartTask(ulong p1, UIIntent p2 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(TurnTableOB0UITask).Name);
		uIIntentReturnable.SetParam("keyInstance", p1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		GetPipeLineCtx();
		InitPipeline(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeline(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		InitMainCtrl();
		InitOtherCtrls();
	}

	protected virtual void InitMainCtrl()
	{
		m_uiDetailCtrl = m_uiCtrlArray[0] as TurnTableOB0UIController;
		m_uiDetailCtrl.SetButtonClickListener("m_bgBtn", ClosePanel);
		m_uiDetailCtrl.SetButtonClickListener("m_closeBtn", ClosePanel);
		m_uiDetailCtrl.SetButtonClickListener("m_confirmBtn", ConfirmBtnClick);
		m_uiDetailCtrl.SetButtonClickListener("m_explainButton", ExplainBtnClick);
	}

	protected virtual void InitOtherCtrls()
	{
		m_uiTimelineCtrl = MainLayer.LayerPrefabRoot.gameObject.AddComponent<TurnTableTimelineUIController>();
		m_uiAllrewardsCtrl = MainLayer.LayerPrefabRoot.gameObject.AddComponent<TurnTableAllRewardUIController>();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			OpenAnimation();
		}
		m_uiDetailCtrl.UpdateValueText(GetNeedMoney());
		m_uiAllrewardsCtrl.ShowTurnPoolRewards(m_uiDetailCtrl.m_itemGroup, m_instanceId);
	}

	private void InitPipeline(UIIntent p1)
	{
		if (p1 != null && p1 is UIIntentCustom uIIntentCustom)
		{
			m_instanceId = uIIntentCustom.GetStructParam<ulong>("keyInstance");
		}
	}

	private void ConfirmBtnClick(UIControllerBase p1)
	{
		if (m_uiTimelineCtrl.isPlaying)
		{
			m_uiTimelineCtrl.AnimationEnd();
		}
		else
		{
			SendTurntableReq();
		}
	}

	private void SendTurntableReq()
	{
		if (CanSendTurntableReq())
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024xZD(m_instanceId);
			OperationalTurntableReqNetTask operationalTurntableReqNetTask = new OperationalTurntableReqNetTask(iLBOperationalActivityBase._0024Eke(), iLBOperationalActivityBase._0024eke());
			operationalTurntableReqNetTask.EventOnStop += OnTurnGetRewardAck;
			operationalTurntableReqNetTask.Start();
		}
	}

	private bool CanSendTurntableReq()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (!(projectUPlayerContext.GamePlayer._0024xZD(m_instanceId) is ILBTurntableOperationalActivityBase iLBTurntableOperationalActivityBase))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(6908);
			return false;
		}
		int p = 0;
		if (!projectUPlayerContext.GamePlayer._0024Dae(iLBTurntableOperationalActivityBase._0024eke(), out p))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p);
			if (p == 2008)
			{
				ConfigDataFateTurntableLotteryCostInfo configDataFateTurntableLotteryCostInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableLotteryCostInfo(iLBTurntableOperationalActivityBase._0024pke() + 1);
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, configDataFateTurntableLotteryCostInfo.CurrencyType, m_currIntent);
			}
			return false;
		}
		return true;
	}

	private void OnTurnGetRewardAck(Task p1)
	{
		if (p1 != null && p1 is OperationalTurntableReqNetTask operationalTurntableReqNetTask)
		{
			if (operationalTurntableReqNetTask.Result == 0)
			{
				ConfigDataFateTurntableRewardInfo configDataFateTurntableRewardInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableRewardInfo(operationalTurntableReqNetTask.m_rewardId);
				m_uiTimelineCtrl.GetReward(operationalTurntableReqNetTask.m_rewardList, configDataFateTurntableRewardInfo, OnActionEnd);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(operationalTurntableReqNetTask.Result);
				StartUpdatePipeLine();
			}
		}
	}

	private void OnActionEnd()
	{
		StartUpdatePipeLine();
	}

	private int GetNeedMoney()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return int.MaxValue;
		}
		if (!(projectUPlayerContext.GamePlayer._0024xZD(m_instanceId) is ILBTurntableOperationalActivityBase iLBTurntableOperationalActivityBase))
		{
			return int.MaxValue;
		}
		return ConfigDataLoader.Instance.GetConfigDataFateTurntableLotteryCostInfo(iLBTurntableOperationalActivityBase._0024pke() + 1)?.Cost ?? int.MaxValue;
	}

	private void ExplainBtnClick(UIControllerBase p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = projectUPlayerContext.GamePlayer._0024xZD(m_instanceId);
			if (iLBOperationalActivityBase != null)
			{
				FunctionDescUITask.StartTask(ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(iLBOperationalActivityBase._0024eke()));
			}
		}
	}

	private void OpenAnimation()
	{
		PlayUIProcess(m_uiDetailCtrl.CreateUIProcess("Show"), p2: true, (UIProcess p1, bool p2) =>
		{
		});
	}

	private void ClosePanel(UIControllerBase p1)
	{
		if (!m_uiTimelineCtrl.isPlaying)
		{
			PlayUIProcess(m_uiDetailCtrl.CreateUIProcess("Close"), p2: true, (UIProcess uIProcess, bool flag) =>
			{
				Pause();
				OperateActivityUITask.UpdateTask(m_instanceId);
			});
		}
	}
}
