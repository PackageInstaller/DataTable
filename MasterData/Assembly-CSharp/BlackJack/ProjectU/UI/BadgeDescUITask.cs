using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BadgeDescUITask(string _1) : UITask(typeof(BadgeDescUITask).Name)
{
	private int m_id = -1;

	private GameObject m_attachObj;

	private DateTime m_dateTime;

	private static readonly string s_paramBadgeID = "BadgeID";

	private static readonly string s_paramAttachObj = "AttachObj";

	private static readonly string s_paramDateTime = "DateTime";

	private BadgeDescUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BadgeDescUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab01_ABS/BadgeNamePrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BadgeDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BadgeDescUIController"),
			m_ctrlName = "BadgeDescUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BadgeDescUITask StartUITask(UIIntent _1, int _1, GameObject _1, DateTime _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BadgeDescUITask).Name);
		uIIntentReturnable.SetParam(s_paramBadgeID, _1);
		uIIntentReturnable.SetParam(s_paramAttachObj, _1);
		uIIntentReturnable.SetParam(s_paramDateTime, _1);
		BadgeDescUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as BadgeDescUITask;
		if (obj == null)
		{
			Debug.LogError("start BadgeDescUITaskUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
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
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BadgeDescUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCloseButtonClicked);
		}
	}

	protected override void UpdateView()
	{
		ConfigDataBadgeInfo configDataBadgeInfo = ConfigDataLoader.Instance.GetConfigDataBadgeInfo(m_id);
		m_mainCtrl.UpdateView(configDataBadgeInfo, m_dateTime);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			m_mainCtrl.UpdatePanelPos(m_attachObj, 0);
		}
	}

	private void OnCloseButtonClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			m_mainCtrl.ResetController();
			Stop();
			ReturnPrevUITask();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		m_id = -1;
		m_attachObj = null;
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_id = uIIntentCustom.GetStructParam<int>(s_paramBadgeID);
			m_attachObj = uIIntentCustom.GetClassParam<GameObject>(s_paramAttachObj);
			m_dateTime = uIIntentCustom.GetStructParam<DateTime>(s_paramDateTime);
		}
	}
}
