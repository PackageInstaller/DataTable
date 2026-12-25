using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouRelicChooseUITask(string p1) : UITask(typeof(XiYouRelicChooseUITask).Name)
{
	private XiYouRelicChooseUIController m_mainCtrl;

	private const string ParamKeyRelicIdList = "ParamKeyRelicIdList";

	private const string ParamKeyRelicInfoList = "ParamKeyRelicInfoList";

	private const string ParamKeyChooseCount = "ParamKeyChooseCount";

	private const string ParamKeyCallBack = "ParamKeyCallBack";

	private const string ParamKeyCanSkip = "ParamKeyCanSkip";

	private List<int> m_relicIdList;

	private List<XiyouRelicInfo> m_relicInfoList;

	private int m_chooseCount;

	private bool m_canSkip;

	private Action<List<int>, bool> m_callBackAction;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XiYouRelicChoose",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouChoiceTreasureUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRelicChoose",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRelicChooseUIController"),
			m_ctrlName = "XiYouRelicChooseUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, List<int> p2, int p3, Action<List<int>, bool> p4, bool p5 = true, Action p6 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(XiYouRelicChooseUITask).Name);
		uIIntentReturnable.SetParam("ParamKeyRelicIdList", p2);
		uIIntentReturnable.SetParam("ParamKeyChooseCount", p3);
		uIIntentReturnable.SetParam("ParamKeyCanSkip", p5);
		uIIntentReturnable.SetParam("ParamKeyCallBack", p4);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p6);
	}

	public static void StartUITask(UIIntent p1, List<XiyouRelicInfo> p2, int p3, Action<List<int>, bool> p4, bool p5 = true, Action p6 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(XiYouRelicChooseUITask).Name);
		uIIntentReturnable.SetParam("ParamKeyRelicInfoList", p2);
		uIIntentReturnable.SetParam("ParamKeyChooseCount", p3);
		uIIntentReturnable.SetParam("ParamKeyCanSkip", p5);
		uIIntentReturnable.SetParam("ParamKeyCallBack", p4);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p6);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as XiYouRelicChooseUIController;
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnClickClose);
		m_mainCtrl.SetButtonClickListener("m_skipButton", OnClickSkip);
		m_mainCtrl.SetButtonClickListener("m_confirmButton", OnClickConfirm);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.ClearCache();
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		if (m_relicIdList != null)
		{
			m_mainCtrl.UpdateView(m_relicIdList, m_chooseCount, m_canSkip);
		}
		else if (m_relicInfoList != null)
		{
			m_mainCtrl.UpdateView(m_relicInfoList, m_chooseCount, m_canSkip);
		}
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
			m_relicIdList = uIIntentCustom.GetClassParam<List<int>>("ParamKeyRelicIdList");
			m_relicInfoList = uIIntentCustom.GetClassParam<List<XiyouRelicInfo>>("ParamKeyRelicInfoList");
			m_chooseCount = uIIntentCustom.GetStructParam<int>("ParamKeyChooseCount");
			m_canSkip = uIIntentCustom.GetStructParam<bool>("ParamKeyCanSkip");
			m_callBackAction = uIIntentCustom.GetClassParam<Action<List<int>, bool>>("ParamKeyCallBack");
		}
	}

	private void OnClickClose(UIControllerBase p1)
	{
		ConfirmAndClose(null, p2: false);
	}

	private void OnClickSkip(UIControllerBase p1)
	{
		m_mainCtrl.ChooseIndexList.Clear();
		ConfirmAndClose(m_mainCtrl.ChooseIndexList, p2: true);
	}

	private void OnClickConfirm(UIControllerBase p1)
	{
		ConfirmAndClose(m_mainCtrl.ChooseIndexList, p2: false);
	}

	private void ConfirmAndClose(List<int> p1, bool p2)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			Action<List<int>, bool> callBackAction = m_callBackAction;
			m_callBackAction = null;
			callBackAction?.Invoke(p1, p2);
			ReturnPrevUITask();
		});
	}
}
