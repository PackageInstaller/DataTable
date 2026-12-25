using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMessageBoxUITask : UITask
{
	private Action m_cancelCallback;

	private Action m_okCallback;

	private Action<bool> m_onToggleCallback;

	private string m_content;

	private int m_levelId;

	private GuildBattleMessageBoxUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuildBattleMessageBoxUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/CoolDownTipsUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GuildBattleMessageBoxUILayer",
			m_attachPath = "./",
			m_ctrlName = "GuildBattleMessageBoxUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleMessageBoxUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GuildBattleMessageBoxUITask Show(int p1, string p2, Action p3, Action p4, Action<bool> p5)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GuildBattleMessageBoxUITask).Name);
		uIIntentCustom.SetParam("confirm", p3);
		uIIntentCustom.SetParam("cancel", p4);
		uIIntentCustom.SetParam("toggle", p5);
		uIIntentCustom.SetParam("contentStr", p2);
		uIIntentCustom.SetParam("id", p1);
		GuildBattleMessageBoxUITask guildBattleMessageBoxUITask = UIManager.Instance.StartUITask(uIIntentCustom, p2: true) as GuildBattleMessageBoxUITask;
		if (guildBattleMessageBoxUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(GuildBattleMessageBoxUITask).Name);
		}
		return guildBattleMessageBoxUITask;
	}

	public GuildBattleMessageBoxUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
		m_okCallback = null;
		m_cancelCallback = null;
		m_content = string.Empty;
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_okCallback = uIIntentCustom.GetClassParam<Action>("confirm");
			m_cancelCallback = uIIntentCustom.GetClassParam<Action>("cancel");
			m_onToggleCallback = uIIntentCustom.GetClassParam<Action<bool>>("toggle");
			m_content = uIIntentCustom.GetClassParam<string>("contentStr");
			m_levelId = uIIntentCustom.GetStructParam<int>("id");
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as GuildBattleMessageBoxUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_cancelBtn", OnCancelBtnClick);
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnCancelBtnClick);
			m_mainCtrl.SetButtonClickListener("m_okBtn", OnOkBtnClick);
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
		}
		m_mainCtrl.RefreshView(m_levelId, m_content, flag);
	}

	private void OnCancelBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			if (m_cancelCallback != null)
			{
				m_cancelCallback();
			}
		});
	}

	private void OnOkBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			if (m_onToggleCallback != null)
			{
				m_onToggleCallback(m_mainCtrl.IsToggleOn);
			}
			if (m_okCallback != null)
			{
				m_okCallback();
			}
		});
	}

	private void OnToggleChanged(bool p1)
	{
		if (m_onToggleCallback != null)
		{
			m_onToggleCallback(p1);
		}
	}
}
