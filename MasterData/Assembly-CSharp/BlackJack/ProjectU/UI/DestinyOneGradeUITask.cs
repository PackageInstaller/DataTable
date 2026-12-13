using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class DestinyOneGradeUITask(string _1) : UITask(typeof(DestinyOneGradeUITask).Name)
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

	public static DestinyOneGradeUITask StartUITask(int _1, CharacterStargazingStepInfo _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(DestinyOneGradeUITask).Name);
		uIIntentCustom.SetParam("CharId", _1);
		uIIntentCustom.SetParam("CharacterStargazingStepInfo", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is DestinyOneGradeUITask result))
		{
			Debug.LogError("start DestinyOneGradeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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
		Singleton<EventManager>.Instance._0024qNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	protected override void ClearAllContextAndRes()
	{
		if ((bool)m_mainCtrl.m_oneKeyCompletionView)
		{
			m_mainCtrl.m_oneKeyCompletionView.EventOneKeyCompletionDone -= OnEventOneKeyCompletionDone;
		}
		Singleton<EventManager>.Instance._0024SNb(EventID.Bag_ItemChange, OnItemChangeCb);
		base.ClearAllContextAndRes();
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void Character_OnPathCb(ItemType _1, int _1, int _1)
	{
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent, _1);
	}

	private void MainCtrlOnOnEquipChg(UIControllerBase _1)
	{
		int curLevel = m_mainCtrl.m_curLevel;
		int _2 = 0;
		if (GameStaticVar.gamePlayer._0024fND(m_charId, m_stepInfo.StepId, curLevel, out _2))
		{
			StartOneGrade(m_mainCtrl.m_curLevel);
		}
		else if (_2 == 3002)
		{
			CharacterUIUtility.ShowLackItem(m_mainCtrl.m_confItems, m_currIntent);
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
	}

	private void StartOneGrade(int _1)
	{
		DestinyOneGradeNetTask destinyOneGradeNetTask = new DestinyOneGradeNetTask(m_charId, m_stepInfo.StepId, _1);
		destinyOneGradeNetTask.EventOnStop += (Task task) =>
		{
			if (task is DestinyOneGradeNetTask { IsNetworkError: false } destinyOneGradeNetTask2)
			{
				if (destinyOneGradeNetTask2.Result == 0)
				{
					Stop();
					Singleton<EventManager>.Instance._0024wNb(EventID.CharacterOneClickDestinyOneGrade, m_charId, m_stepInfo.StepId);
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
		bool flag = false;
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
			flag = true;
		}
		m_mainCtrl.UpdateView(m_charId, m_stepInfo, flag);
	}

	protected override void PostUpdateView()
	{
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
	}

	private void MainCtrlOnEventOnClose(UIControllerBase _1)
	{
		m_mainCtrl.CleanCache();
		Pause();
	}

	private void OnEventOneKeyCompletionDone(OneKeyCompletionView _1, int _1)
	{
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_charId = _1.GetStructParam<int>("CharId");
			m_stepInfo = _1.GetClassParam<CharacterStargazingStepInfo>("CharacterStargazingStepInfo");
		}
	}
}
