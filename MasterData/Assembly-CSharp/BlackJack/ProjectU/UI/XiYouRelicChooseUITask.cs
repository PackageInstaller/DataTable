using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouRelicChooseUITask(string _1) : UITask(typeof(XiYouRelicChooseUITask).Name)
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

	public static void StartUITask(UIIntent _1, List<int> _1, int _1, Action<List<int>, bool> _1, bool _1 = true, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouRelicChooseUITask).Name);
		uIIntentReturnable.SetParam("ParamKeyRelicIdList", _1);
		uIIntentReturnable.SetParam("ParamKeyChooseCount", _1);
		uIIntentReturnable.SetParam("ParamKeyCanSkip", _1);
		uIIntentReturnable.SetParam("ParamKeyCallBack", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	public static void StartUITask(UIIntent _1, List<XiyouRelicInfo> _1, int _1, Action<List<int>, bool> _1, bool _1 = true, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouRelicChooseUITask).Name);
		uIIntentReturnable.SetParam("ParamKeyRelicInfoList", _1);
		uIIntentReturnable.SetParam("ParamKeyChooseCount", _1);
		uIIntentReturnable.SetParam("ParamKeyCanSkip", _1);
		uIIntentReturnable.SetParam("ParamKeyCallBack", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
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
			m_relicIdList = uIIntentCustom.GetClassParam<List<int>>("ParamKeyRelicIdList");
			m_relicInfoList = uIIntentCustom.GetClassParam<List<XiyouRelicInfo>>("ParamKeyRelicInfoList");
			m_chooseCount = uIIntentCustom.GetStructParam<int>("ParamKeyChooseCount");
			m_canSkip = uIIntentCustom.GetStructParam<bool>("ParamKeyCanSkip");
			m_callBackAction = uIIntentCustom.GetClassParam<Action<List<int>, bool>>("ParamKeyCallBack");
		}
	}

	private void OnClickClose(UIControllerBase _1)
	{
		ConfirmAndClose(null, _1: false);
	}

	private void OnClickSkip(UIControllerBase _1)
	{
		m_mainCtrl.ChooseIndexList.Clear();
		ConfirmAndClose(m_mainCtrl.ChooseIndexList, _1: true);
	}

	private void OnClickConfirm(UIControllerBase _1)
	{
		ConfirmAndClose(m_mainCtrl.ChooseIndexList, _1: false);
	}

	private void ConfirmAndClose(List<int> _1, bool _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			Action<List<int>, bool> callBackAction = m_callBackAction;
			m_callBackAction = null;
			callBackAction?.Invoke(_1, _1);
			ReturnPrevUITask();
		});
	}
}
