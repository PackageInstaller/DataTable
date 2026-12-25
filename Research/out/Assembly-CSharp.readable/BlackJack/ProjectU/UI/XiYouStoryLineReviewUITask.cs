using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using IngameDebugConsole;

namespace BlackJack.ProjectU.UI;

public sealed class XiYouStoryLineReviewUITask(string p1) : UITask(typeof(XiYouStoryLineReviewUITask).Name)
{
	private List<ConfigDataUnrealSeaLineExtInfo> m_allUnrealSeaLineCfgs = new List<ConfigDataUnrealSeaLineExtInfo>();

	private XiYouStoryLineReviewUIController m_mainUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XiYouStoryLineReviewUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouPlotReviewUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouStoryLineReviewUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouStoryLineReviewUIController"),
			m_ctrlName = "XiYouStoryLineReviewUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	[ConsoleMethod("xiyoustoryline", "打开西游剧情回顾UITask", new string[] { })]
	public static XiYouStoryLineReviewUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(XiYouStoryLineReviewUITask).Name);
		if (!(UIManager.Instance.StartUITask(p2, p2: true) is XiYouStoryLineReviewUITask result))
		{
			Debug.LogError("start XiYouStoryLineReviewUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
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
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_allUnrealSeaLineCfgs.Clear();
		Dictionary<int, ConfigDataUnrealSeaLineExtInfo>.ValueCollection values = ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaLineExtInfo().Values;
		ILBOperationalActivityBase activityInfo = XiYouUtils.GetActivityInfo();
		foreach (ConfigDataUnrealSeaLineExtInfo item in values)
		{
			int unrealSeaSettingId = ConfigDataLoader.Instance.GetUnrealSeaSettingId(item.ID);
			ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(unrealSeaSettingId);
			if (configDataUnrealSeaSetting != null && activityInfo != null && configDataUnrealSeaSetting.ActivityID == activityInfo._0024eke())
			{
				m_allUnrealSeaLineCfgs.Add(item);
			}
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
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
		m_mainUICtrl = m_uiCtrlArray[0] as XiYouStoryLineReviewUIController;
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.ActionOnCloseBtnClick = OnCloseUI;
			m_mainUICtrl.ActionOnReviewBtnClick = OnGotoReview;
		}
	}

	protected override void UpdateView()
	{
		bool p = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainUICtrl.ShowUI(m_allUnrealSeaLineCfgs, p);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnCloseUI()
	{
		m_mainUICtrl.CloseUI(Pause);
	}

	private void OnGotoReview(ConfigDataUnrealSeaInfo p1, LineSectionInfo p2)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Xiyou))
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_XiyouStory).FirstOrDefault();
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024Mke())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
		}
		else if (p2.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle)
		{
			if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p2.SectionId) == null)
			{
				Debug.LogError("can't find UnrealSeaBattleSectionInfo: " + p2.SectionId);
			}
			else if (UIManager.Instance.FindUITaskWithName(typeof(XiYouMainUITask).Name) is XiYouMainUITask xiYouMainUITask)
			{
				xiYouMainUITask.StartReviewShow(p1, p2);
				Pause();
			}
		}
		else if (p2.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog && UIManager.Instance.FindUITaskWithName(typeof(XiYouMainUITask).Name) is XiYouMainUITask xiYouMainUITask2)
		{
			xiYouMainUITask2.StartReviewShow(p1, p2);
			Pause();
		}
	}
}
