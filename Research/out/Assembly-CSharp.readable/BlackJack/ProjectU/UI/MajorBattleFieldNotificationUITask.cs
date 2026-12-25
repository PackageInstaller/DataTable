using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldNotificationUITask(string p1) : UITask(p1)
{
	private bool m_completed;

	private Action<bool> m_onEnd;

	private MajorBattleFieldNotificationUIController m_ctrl;

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldNotification",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75SanGuoNotificationUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldNotification",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldNotificationUIController"),
			m_ctrlName = "MajorBattleFieldNotificationUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static void Open(ConfigDataMajorBattleFieldPresentationInfo p1, Action<bool> p2)
	{
		Open(ConfigDataUtils._0024Shb(p1.TextStrKey), p2, p1.SP1);
	}

	public static void Open(string p1, Action<bool> p2, string p3 = "Show")
	{
		MajorBattleFieldLogUtil.LogRelease("[大战场通知][打开] State:" + p3);
		UIIntentCustom uIIntentCustom = new UIIntentCustom("MajorBattleFieldNotificationUITask");
		uIIntentCustom.SetParam("Text", p1);
		uIIntentCustom.SetParam("StateName", p3);
		uIIntentCustom.SetParam("OnEnd", p2);
		if (UIManager.Instance.StartUITask(uIIntentCustom) == null)
		{
			p2?.Invoke(obj: false);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_onEnd = ((UIIntentCustom)p1).GetClassParam<Action<bool>>("OnEnd");
		m_completed = false;
		return base.OnStart(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = (MajorBattleFieldNotificationUIController)m_uiCtrlArray[0];
	}

	protected override void UpdateView()
	{
		UIIntentCustom uIIntentCustom = (UIIntentCustom)m_currIntent;
		PlayUIProcess(m_ctrl.CreateNotification(uIIntentCustom.GetClassParam<string>("Text"), uIIntentCustom.GetClassParam<string>("StateName")));
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		m_completed = true;
		Stop();
	}

	protected override void OnReconnectInitEnd()
	{
		Stop();
	}

	protected override void OnStop()
	{
		Action<bool> onEnd = m_onEnd;
		m_onEnd = null;
		base.OnStop();
		MajorBattleFieldLogUtil.LogRelease("[大战场通知][结束] Completed:" + m_completed);
		onEnd?.Invoke(m_completed);
	}
}
