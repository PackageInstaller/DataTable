using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class DestinyOneGradeUITask(string p1) : UITask(typeof(DestinyOneGradeUITask).Name)
{
	private int m_charId;

	private CharacterStargazingStepInfo m_stepInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "DestinyOneGradeUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Fetters_ABS/OneClickUpResoundPanel.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DestinyOneGradeUI",
			m_attachPath = "/",
			m_ctrlName = "DestinyOneGradeUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DestinyOneGradeUIController")
		}
	};

	private DestinyOneGradeUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static DestinyOneGradeUITask StartUITask(int p1, CharacterStargazingStepInfo p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(DestinyOneGradeUITask).Name);
		uIIntentCustom.SetParam("CharId", p1);
		uIIntentCustom.SetParam("CharacterStargazingStepInfo", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is DestinyOneGradeUITask result))
		{
			Debug.LogError("start DestinyOneGradeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length == 0)
		{
			return;
		}
		m_mainCtrl = m_uiCtrlArray[0] as DestinyOneGradeUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", MainCtrlOnEventOnClose);
			m_mainCtrl.OnItemPath += Character_OnPathCb;
			m_mainCtrl.SetButtonClickListener("m_confirmButton", MainCtrlOnOnEquipChg);
			if ((bool)m_mainCtrl.m_oneKeyCompletionView)
			{
				m_mainCtrl.m_oneKeyCompletionView.SetBelongTask(this);
				m_mainCtrl.m_oneKeyCompletionView.EventOneKeyCompletionDone += OnEventOneKeyCompletionDone;
			}
		}
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	protected override void ClearAllContextAndRes()
	{
		if ((bool)m_mainCtrl.m_oneKeyCompletionView)
		{
			m_mainCtrl.m_oneKeyCompletionView.EventOneKeyCompletionDone -= OnEventOneKeyCompletionDone;
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
		base.ClearAllContextAndRes();
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void Character_OnPathCb(ItemType p1, int p2, int p3)
	{
		ItemGetApproachUITask.StartUITask(p1, p2, m_currIntent, p3);
	}

	private void MainCtrlOnOnEquipChg(UIControllerBase p1)
	{
		int curLevel = m_mainCtrl.m_curLevel;
		int p2 = 0;
		if (GameStaticVar.gamePlayer._0024hOD(m_charId, m_stepInfo.StepId, curLevel, out p2))
		{
			StartOneGrade(m_mainCtrl.m_curLevel);
		}
		else if (p2 == 3002)
		{
			CharacterUIUtility.ShowLackItem(m_mainCtrl.m_confItems, m_currIntent);
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
		}
	}

	private void StartOneGrade(int p1)
	{
		DestinyOneGradeNetTask destinyOneGradeNetTask = new DestinyOneGradeNetTask(m_charId, m_stepInfo.StepId, p1);
		destinyOneGradeNetTask.EventOnStop += (Task task) =>
		{
			if (task is DestinyOneGradeNetTask { IsNetworkError: false } destinyOneGradeNetTask2)
			{
				if (destinyOneGradeNetTask2.Result == 0)
				{
					Stop();
					Singleton<EventManager>.Instance._0024cOb(EventID.CharacterOneClickDestinyOneGrade, m_charId, m_stepInfo.StepId);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(destinyOneGradeNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("DestinyOneGradeNetTask is null or error !");
			}
		};
		destinyOneGradeNetTask.Start();
	}

	protected override void UpdateView()
	{
		bool p = false;
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
			p = true;
		}
		m_mainCtrl.UpdateView(m_charId, m_stepInfo, p);
	}

	protected override void PostUpdateView()
	{
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
	}

	private void MainCtrlOnEventOnClose(UIControllerBase p1)
	{
		m_mainCtrl.CleanCache();
		Pause();
	}

	private void OnEventOneKeyCompletionDone(OneKeyCompletionView p1, int p2)
	{
	}

	private void InitIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_charId = p1.GetStructParam<int>("CharId");
			m_stepInfo = p1.GetClassParam<CharacterStargazingStepInfo>("CharacterStargazingStepInfo");
		}
	}
}
