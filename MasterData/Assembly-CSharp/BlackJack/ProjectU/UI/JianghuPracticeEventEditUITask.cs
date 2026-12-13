using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEventEditUITask(string _1) : UITask(_1)
{
	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "JianghuPracticeEventEditLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/JiangHuEventEditUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JianghuPracticeEventEditLayer",
			m_attachPath = "./",
			m_ctrlName = "JianghuPracticeEventEditUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JianghuPracticeEventEditUIController")
		}
	};

	private JianghuPracticeEventEditUIController m_mainCtrl;

	private JianghuPracticeDataModel m_model;

	private CliqueChallengeCliqueType m_type;

	private static readonly string typeKey = "cliqueType";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDescArray;

	public static void StartUITask(UIIntent _1, CliqueChallengeCliqueType _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(JianghuPracticeEventEditUITask).Name);
		uIIntentReturnable.SetParam(typeKey, _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, true);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		OnAnalyzeParam(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		OnAnalyzeParam(_1);
		return base.OnResume(_1, _1);
	}

	private void OnAnalyzeParam(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = _1 as UIIntentReturnable;
		m_type = uIIntentReturnable.GetStructParam<CliqueChallengeCliqueType>(typeKey);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return base.IsNeedUpdateDataCache();
	}

	protected override void UpdateDataCache()
	{
		base.UpdateDataCache();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as JianghuPracticeEventEditUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnReturn += OnReturn;
			m_mainCtrl.EventOnSaveEditedResult += OnSavePreference;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_mainCtrl.UnRegisterEvent();
		Singleton<JianghuPracticeDataModel>.DestroyInstance();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnReturn -= OnReturn;
			m_mainCtrl.EventOnSaveEditedResult -= OnSavePreference;
		}
	}

	private void OnReturn()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess("Close"), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnSavePreference(List<JianghuEventParamInfo> _1)
	{
		JianghuPracticeConfirmMultipleEventsNetTask jianghuPracticeConfirmMultipleEventsNetTask = new JianghuPracticeConfirmMultipleEventsNetTask(_1);
		jianghuPracticeConfirmMultipleEventsNetTask.EventOnStop += (Task task) =>
		{
			JianghuPracticeConfirmMultipleEventsNetTask jianghuPracticeConfirmMultipleEventsNetTask2 = task as JianghuPracticeConfirmMultipleEventsNetTask;
			if (jianghuPracticeConfirmMultipleEventsNetTask2.Result == 0)
			{
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(jianghuPracticeConfirmMultipleEventsNetTask2.Result);
			}
		};
		jianghuPracticeConfirmMultipleEventsNetTask.Start();
	}

	protected override void UpdateView()
	{
		m_model = Singleton<JianghuPracticeDataModel>.Instance;
		m_model.RefreshCliqueChallengeReference();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess("Show"));
		}
		m_mainCtrl.UpdateView(m_model, m_type);
	}
}
