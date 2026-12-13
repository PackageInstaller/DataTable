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

public class CrosswordRewardUITask(string _1) : UITask(typeof(CrosswordRewardUITask).Name)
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

	public static CrosswordRewardUITask StartUITask(UIIntent _1, Action<bool> _1)
	{
		if (CrosswordUtil.GetProgressRewardInfo() == null)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CrosswordRewardUITask).Name);
		CrosswordRewardUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as CrosswordRewardUITask;
		if (obj == null)
		{
			Debug.LogError("start CrosswordRewardUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
			m_compCount = GameStaticVar.gamePlayer._0024gQd();
			m_progressRewardInfo = CrosswordUtil.GetProgressRewardInfo();
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_progressRewardInfo, m_compCount);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("CrosswordRewardUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("CrosswordRewardUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Crossword);
	}

	private void OnRewardItemClick(int _1, GameObject _1)
	{
		Debug.Log("CrosswordRewardUITask.OnRewardItemClick");
		int num = m_progressRewardInfo.Progress.get_Item(_1);
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024TWD(m_progressRewardInfo.ID, num, out _2))
		{
			int num2 = ((m_progressRewardInfo.Rewards.Count > _1) ? m_progressRewardInfo.Rewards.get_Item(_1) : 0);
			List<ItemInfo> list = new List<ItemInfo>();
			UIUtility.AddItemInfoToListByDropGroup(num2, list);
			if (list.Count == 1)
			{
				CommonUITask.Instance.ShowItemDescView(list.get_Item(0).ItemType, list.get_Item(0).ItemId, _1);
				return;
			}
			CommonLogicUtil.ConvertDropIdToBagItemBase(num2, out var _3);
			PreviewRewardUITask.StartUITask(null, _3);
			return;
		}
		ProcessRewardReceiveNetTask processRewardReceiveNetTask = new ProcessRewardReceiveNetTask(m_progressRewardInfo.ID, num);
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
