using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TurnTableOB0UITask(string _1) : UITask(_1)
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

	public static void StartTask(ulong _1, UIIntent _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(TurnTableOB0UITask).Name);
		uIIntentReturnable.SetParam("keyInstance", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		GetPipeLineCtx();
		InitPipeline(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		return base.OnResume(_1, _1);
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

	private void InitPipeline(UIIntent _1)
	{
		if (_1 != null && _1 is UIIntentCustom uIIntentCustom)
		{
			m_instanceId = uIIntentCustom.GetStructParam<ulong>("keyInstance");
		}
	}

	private void ConfirmBtnClick(UIControllerBase _1)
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
			ILBOperationalActivityBase iLBOperationalActivityBase = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024vYD(m_instanceId);
			OperationalTurntableReqNetTask operationalTurntableReqNetTask = new OperationalTurntableReqNetTask(iLBOperationalActivityBase._0024PIe(), iLBOperationalActivityBase._0024pIe());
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
		if (!(projectUPlayerContext.GamePlayer._0024vYD(m_instanceId) is ILBTurntableOperationalActivityBase iLBTurntableOperationalActivityBase))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(6908);
			return false;
		}
		int  = 0;
		if (!projectUPlayerContext.GamePlayer._0024BzD(iLBTurntableOperationalActivityBase._0024pIe(), out ))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial();
			if ( == 2008)
			{
				ConfigDataFateTurntableLotteryCostInfo configDataFateTurntableLotteryCostInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableLotteryCostInfo(iLBTurntableOperationalActivityBase._0024aje() + 1);
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, configDataFateTurntableLotteryCostInfo.CurrencyType, m_currIntent);
			}
			return false;
		}
		return true;
	}

	private void OnTurnGetRewardAck(Task _1)
	{
		if (_1 != null && _1 is OperationalTurntableReqNetTask operationalTurntableReqNetTask)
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
		if (!(projectUPlayerContext.GamePlayer._0024vYD(m_instanceId) is ILBTurntableOperationalActivityBase iLBTurntableOperationalActivityBase))
		{
			return int.MaxValue;
		}
		return ConfigDataLoader.Instance.GetConfigDataFateTurntableLotteryCostInfo(iLBTurntableOperationalActivityBase._0024aje() + 1)?.Cost ?? int.MaxValue;
	}

	private void ExplainBtnClick(UIControllerBase _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = projectUPlayerContext.GamePlayer._0024vYD(m_instanceId);
			if (iLBOperationalActivityBase != null)
			{
				FunctionDescUITask.StartTask(ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(iLBOperationalActivityBase._0024pIe()));
			}
		}
	}

	private void OpenAnimation()
	{
		PlayUIProcess(m_uiDetailCtrl.CreateUIProcess("Show"), _1: true, delegate
		{
		});
	}

	private void ClosePanel(UIControllerBase _1)
	{
		if (!m_uiTimelineCtrl.isPlaying)
		{
			PlayUIProcess(m_uiDetailCtrl.CreateUIProcess("Close"), _1: true, delegate
			{
				Pause();
				OperateActivityUITask.UpdateTask(m_instanceId);
			});
		}
	}
}
