using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouMonsterRefinerGradeUpUITask(string p1) : UITask(typeof(XiYouMonsterRefinerGradeUpUITask).Name)
{
	private const string ParamKeyEventInfo = "ParamKeyEventInfo";

	private XiYouMonsterRefinerGradeUpUIController m_mainCtrl;

	private XiyouChooseEventInfo m_eventInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XiYouMonsterRefinerGradeUp",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouCharacterLevelUpUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouMonsterRefinerGradeUp",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouMonsterRefinerGradeUpUIController"),
			m_ctrlName = "XiYouMonsterRefinerGradeUpUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, XiyouChooseEventInfo p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(XiYouMonsterRefinerGradeUpUITask).Name);
		uIIntentReturnable.SetParam("ParamKeyEventInfo", p2);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as XiYouMonsterRefinerGradeUpUIController;
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnClickClose);
		m_mainCtrl.SetButtonClickListener("m_continueButton", OnClickContinue);
		m_mainCtrl.SetButtonClickListener("m_confirmButton", OnClickConfirm);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_eventInfo);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnResume(p1, p2);
	}

	private void InitFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_eventInfo = uIIntentCustom.GetClassParam<XiyouChooseEventInfo>("ParamKeyEventInfo");
		}
	}

	private void OnClickClose(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnClickContinue(UIControllerBase p1)
	{
		if (m_mainCtrl.m_panelStateCtrl.CheckCurrentUIState("Show"))
		{
			PlayUIProcess(m_mainCtrl.CreateContinueUIProcess());
		}
	}

	private void OnClickConfirm(UIControllerBase p1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEventInfo(m_eventInfo.EventId).XiyouEffectList.IndexOf(m_mainCtrl.CurrentSelectedId);
		if (num < 0)
		{
			return;
		}
		new XiYouWayPointEventCompleteNetTask(num).Send((XiYouWayPointEventCompleteNetTask xiYouWayPointEventCompleteNetTask) =>
		{
			if (xiYouWayPointEventCompleteNetTask.Result == 0)
			{
				OnClickClose(null);
				Singleton<EventManager>.Instance._0024bOb(EventID.XiYouWayPointFinish);
			}
		});
	}
}
