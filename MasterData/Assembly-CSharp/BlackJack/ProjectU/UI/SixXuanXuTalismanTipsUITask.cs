using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuTalismanTipsUITask : UITask
{
	public const string ParamKey_TalismanId = "TalismanId";

	public const string ParamKey_Anchor = "Anchor";

	public const string ParamKey_ShowSide = "ShowSide";

	public const string ParamKey_IsFromDeriveTalismanEntry = "IsFromDeriveTalismanEntry";

	private SixXuanXuTalismanTipsUIController m_mainCtrl;

	private GameObject m_anchor;

	private SixXuanXuTalismanTipsShowSide m_showSide;

	private int m_talismanId;

	private bool m_isFromDeriveTalismanEntry;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "SixXuanXuTalismanTipsUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoJiFuTipUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SixXuanXuTalismanTipsUILayer",
			m_attachPath = "./",
			m_ctrlName = "SixXuanXuTalismanTipsUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SixXuanXuTalismanTipsUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SixXuanXuTalismanTipsUITask StartUITask(int _1, GameObject _1, SixXuanXuTalismanTipsShowSide _1, bool _1 = false, Action<bool> _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SixXuanXuTalismanTipsUITask).Name);
		uIIntentCustom.SetParam("TalismanId", _1);
		uIIntentCustom.SetParam("Anchor", _1);
		uIIntentCustom.SetParam("ShowSide", (int)_1);
		uIIntentCustom.SetParam("IsFromDeriveTalismanEntry", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, _1: false, _1: false, null, _1) as SixXuanXuTalismanTipsUITask;
	}

	public SixXuanXuTalismanTipsUITask(string _1)
		: base(_1)
	{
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
		InitPipeLineCtx(_1);
		return base.OnNewIntent(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SixXuanXuTalismanTipsUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackButtonClick);
		}
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", null);
			m_mainCtrl.SetButtonClickListener("m_closeButton", null);
		}
		base.OnStop();
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.UpdateView(m_talismanId, m_isFromDeriveTalismanEntry);
			m_mainCtrl.UpdatePosition(m_anchor, m_showSide);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			}
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_talismanId = uIIntentCustom.GetStructParam<int>("TalismanId");
			m_anchor = uIIntentCustom.GetClassParam<GameObject>("Anchor");
			m_showSide = (SixXuanXuTalismanTipsShowSide)uIIntentCustom.GetStructParam<int>("ShowSide");
			m_isFromDeriveTalismanEntry = uIIntentCustom.GetStructParam<bool>("IsFromDeriveTalismanEntry");
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		if (m_mainCtrl == null)
		{
			Stop();
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Stop();
			}
		});
	}
}
