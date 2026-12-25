using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FatigueDamageUITask(string p1) : UITask(typeof(FatigueDamageUITask).Name)
{
	private Action m_onShowEnd;

	private int m_damage;

	private int timerId;

	private FatigueDamageUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FatigueDamageUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodHunFuSanJinPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FatigueDamageUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FatigueDamageUIController"),
			m_ctrlName = "FatigueDamageUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(Action p1, int p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(FatigueDamageUITask).Name);
		uIIntentReturnable.SetParam("onShowEnd", p1);
		uIIntentReturnable.SetParam("damage", p2);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (timerId != 0)
		{
			Singleton<TimerManager>.Instance.Stop(timerId);
		}
		timerId = 0;
		Action onShowEnd = m_onShowEnd;
		m_onShowEnd = null;
		onShowEnd?.Invoke();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as FatigueDamageUIController;
		_ = (bool)m_mainCtrl;
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.RefreshUI(m_damage);
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: true), p2: true, (UIProcess p1, bool p2) =>
		{
			timerId = Singleton<TimerManager>.Instance.Start(2f, OnCloseUI);
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_onShowEnd = uIIntentCustom.GetClassParam<Action>("onShowEnd");
			m_damage = uIIntentCustom.GetStructParam<int>("damage");
		}
	}

	private void OnCloseUI()
	{
		timerId = 0;
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Stop();
		});
	}
}
