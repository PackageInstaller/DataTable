using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouMonsterRefinerGradeUpUITask(string _1) : UITask(typeof(XiYouMonsterRefinerGradeUpUITask).Name)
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

	public static void StartUITask(UIIntent _1, XiyouChooseEventInfo _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouMonsterRefinerGradeUpUITask).Name);
		uIIntentReturnable.SetParam("ParamKeyEventInfo", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_eventInfo);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnResume(_1, _1);
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_eventInfo = uIIntentCustom.GetClassParam<XiyouChooseEventInfo>("ParamKeyEventInfo");
		}
	}

	private void OnClickClose(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnClickContinue(UIControllerBase _1)
	{
		if (m_mainCtrl.m_panelStateCtrl.CheckCurrentUIState("Show"))
		{
			PlayUIProcess(m_mainCtrl.CreateContinueUIProcess());
		}
	}

	private void OnClickConfirm(UIControllerBase _1)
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
				Singleton<EventManager>.Instance._0024RNb(EventID.XiYouWayPointFinish);
			}
		});
	}
}
