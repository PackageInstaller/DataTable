using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldSwitchDaysUITask(string p1) : UITask(p1)
{
	private Action<bool> m_onEnd;

	private bool m_completed;

	private MajorBattleFieldSwitchDaysUIController m_ctrl;

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldSwitchDays",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75SanGuoSwitchDaysUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldSwitchDays",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldSwitchDaysUIController"),
			m_ctrlName = "MajorBattleFieldSwitchDaysUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static void Open(int p1, int p2, Action<bool> p3)
	{
		if (p1 < 0 || p2 <= 0 || (p1 > 0 && p2 <= p1))
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] 切日日期无效 PreviousDay:" + p1 + " NextDay:" + p2, LogType.Error);
			p3?.Invoke(obj: false);
			return;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom("MajorBattleFieldSwitchDaysUITask");
		uIIntentCustom.SetParam("PreviousDay", p1);
		uIIntentCustom.SetParam("NextDay", p2);
		uIIntentCustom.SetParam("OnEnd", p3);
		if (UIManager.Instance.StartUITask(uIIntentCustom) == null)
		{
			p3?.Invoke(obj: false);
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
		m_ctrl = (MajorBattleFieldSwitchDaysUIController)m_uiCtrlArray[0];
	}

	protected override void UpdateView()
	{
		UIIntentCustom uIIntentCustom = (UIIntentCustom)m_currIntent;
		m_ctrl.Refresh(uIIntentCustom.GetStructParam<int>("PreviousDay"), uIIntentCustom.GetStructParam<int>("NextDay"));
		PlayUIProcess(m_ctrl.CreateSwitchDaysProcess());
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
		onEnd?.Invoke(m_completed);
	}
}
