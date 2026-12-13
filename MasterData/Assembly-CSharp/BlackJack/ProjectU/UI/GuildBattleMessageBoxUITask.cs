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

	public static GuildBattleMessageBoxUITask Show(int _1, string _1, Action _1, Action _1, Action<bool> _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GuildBattleMessageBoxUITask).Name);
		uIIntentCustom.SetParam("confirm", _1);
		uIIntentCustom.SetParam("cancel", _1);
		uIIntentCustom.SetParam("toggle", _1);
		uIIntentCustom.SetParam("contentStr", _1);
		uIIntentCustom.SetParam("id", _1);
		GuildBattleMessageBoxUITask guildBattleMessageBoxUITask = UIManager.Instance.StartUITask(uIIntentCustom, true) as GuildBattleMessageBoxUITask;
		if (guildBattleMessageBoxUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(GuildBattleMessageBoxUITask).Name);
		}
		return guildBattleMessageBoxUITask;
	}

	public GuildBattleMessageBoxUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
	{
		m_okCallback = null;
		m_cancelCallback = null;
		m_content = string.Empty;
		if (_1 is UIIntentCustom uIIntentCustom)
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
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
		}
		m_mainCtrl.RefreshView(m_levelId, m_content, flag);
	}

	private void OnCancelBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			Stop();
			if (m_cancelCallback != null)
			{
				m_cancelCallback();
			}
		});
	}

	private void OnOkBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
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

	private void OnToggleChanged(bool _1)
	{
		if (m_onToggleCallback != null)
		{
			m_onToggleCallback(_1);
		}
	}
}
