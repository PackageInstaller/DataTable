using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CrosswordRewardUITask(string p1) : UITask(typeof(CrosswordRewardUITask).Name)
{
	private CrosswordRewardUIController m_mainCtrl;

	private ConfigDataProgressRewardInfo m_progressRewardInfo;

	private int m_compCount;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CrosswordRewardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TianZiPrefab_ABS/BaoXiaUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CrosswordRewardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CrosswordRewardUIController"),
			m_ctrlName = "CrosswordRewardUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CrosswordRewardUITask StartUITask(UIIntent p1, Action<bool> p2)
	{
		if (CrosswordUtil.GetProgressRewardInfo() == null)
		{
			return null;
		}
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(CrosswordRewardUITask).Name);
		CrosswordRewardUITask obj = UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) as CrosswordRewardUITask;
		if (obj == null)
		{
			Debug.LogError("start CrosswordRewardUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.EventOnRewardItemClick -= OnRewardItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CrosswordRewardUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.EventOnRewardItemClick += OnRewardItemClick;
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
			m_compCount = GameStaticVar.gamePlayer._0024mwd();
			m_progressRewardInfo = CrosswordUtil.GetProgressRewardInfo();
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_progressRewardInfo, m_compCount);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordRewardUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordRewardUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Crossword);
	}

	private void OnRewardItemClick(int p1, GameObject p2)
	{
		Debug.Log("CrosswordRewardUITask.OnRewardItemClick");
		int p3 = m_progressRewardInfo.Progress.get_Item(p1);
		int p4 = 0;
		if (!GameStaticVar.gamePlayer._0024nde(m_progressRewardInfo.ID, p3, out p4))
		{
			int p5 = ((m_progressRewardInfo.Rewards.Count > p1) ? m_progressRewardInfo.Rewards.get_Item(p1) : 0);
			List<ItemInfo> list = new List<ItemInfo>();
			UIUtility.AddItemInfoToListByDropGroup(p5, list);
			if (list.Count == 1)
			{
				CommonUITask.Instance.ShowItemDescView(list.get_Item(0).ItemType, list.get_Item(0).ItemId, p2);
				return;
			}
			CommonLogicUtil.ConvertDropIdToBagItemBase(p5, out var p6);
			PreviewRewardUITask.StartUITask(null, p6);
			return;
		}
		ProcessRewardReceiveNetTask processRewardReceiveNetTask = new ProcessRewardReceiveNetTask(m_progressRewardInfo.ID, p3);
		processRewardReceiveNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ProcessRewardReceiveNetTask processRewardReceiveNetTask2))
			{
				Debug.LogError($"CrosswordRewardUITask networkError {task.GetType().Name}");
			}
			else if (processRewardReceiveNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(processRewardReceiveNetTask2.RewardItems);
				StartUpdatePipeLine();
			}
		};
		processRewardReceiveNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
