using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FengShenLearnSkillUITask(string _1) : UITask(_1)
{
	private FengShenRoundInfo m_roundInfo;

	private FengShenLearnSkillUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FengShenLearnSkillUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenSkillListUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenLearnSkillUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenLearnSkillUIController"),
			m_ctrlName = "FengShenLearnSkillUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		if (FengShenGameUtil.CanOpen())
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FengShenLearnSkillUITask).Name);
			UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterNetEvent();
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FengShenLearnSkillUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_targetBtn", OnSetTargetButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmBtn", OnLearnButtonClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_roundInfo = FengShenGameUtil.GetRoundInfo();
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.UpdatePanel(m_roundInfo, flag);
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnSetTargetButtonClick(UIControllerBase _1)
	{
		int curSelectNodeId = m_mainCtrl.CurSelectNodeId;
		if (FengShenGameUtil.GetLocalTargetPracticeNodeId() == curSelectNodeId)
		{
			FengShenGameUtil.UpdateLocalTargetPracticeNodeId(0);
			m_mainCtrl.UpdateDetailPanel();
		}
		else
		{
			FengShenGameUtil.UpdateLocalTargetPracticeNodeId(curSelectNodeId);
			m_mainCtrl.UpdateDetailPanel();
		}
	}

	private void OnLearnButtonClick(UIControllerBase _1)
	{
		int selectNodeId = m_mainCtrl.CurSelectNodeId;
		if (!GameStaticVar.gamePlayer._0024LtD(selectNodeId, out var _2))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
			return;
		}
		FengShenPracticeNetTask fengShenPracticeNetTask = new FengShenPracticeNetTask(selectNodeId);
		fengShenPracticeNetTask.EventOnStop += (Task task) =>
		{
			FengShenPracticeNetTask fengShenPracticeNetTask2 = task as FengShenPracticeNetTask;
			if (fengShenPracticeNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(fengShenPracticeNetTask2.Result);
				StartUpdatePipeLine();
			}
			else
			{
				int localTargetPracticeNodeId = FengShenGameUtil.GetLocalTargetPracticeNodeId();
				if (selectNodeId == localTargetPracticeNodeId)
				{
					FengShenGameUtil.UpdateLocalTargetPracticeNodeId(0);
				}
				m_mainCtrl.PlayActiveState(selectNodeId);
				m_mainCtrl.UpdatePanel(m_roundInfo, _1: false);
				m_mainCtrl.UpdateDetailPanel();
			}
		};
		fengShenPracticeNetTask.Start();
	}

	private void OnExplainButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FengShen);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}
}
