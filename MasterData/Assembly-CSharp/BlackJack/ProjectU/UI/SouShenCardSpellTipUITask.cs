using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardSpellTipUITask(string p1) : UITask(typeof(SouShenCardSpellTipUITask).Name)
{
	private static string ParamKey_Param = "Param";

	private static string ParamKey_IsRight = "IsRight";

	private static string ParamKey_ModeName = "ModeName";

	private int m_param;

	private bool m_isRight;

	private SouShenCardSpellTipUIController m_mainCtrl;

	private const string m_refinerModeName = "Refiner";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SouShenCardSpellTipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampBattleCommon_ABS/SearchGodFormationActorInfoPrefab_03.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenCardSpellTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenCardSpellTipUIController"),
			m_ctrlName = "SouShenCardSpellTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SouShenCardSpellTipUITask StartRefinerUITask(int p1, bool p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SouShenCardSpellTipUITask).Name);
		uIIntentCustom.SetParam(ParamKey_Param, p1);
		uIIntentCustom.SetParam(ParamKey_IsRight, p2);
		uIIntentCustom.SetParam(ParamKey_ModeName, "Refiner");
		SouShenCardSpellTipUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as SouShenCardSpellTipUITask;
		if (obj == null)
		{
			Debug.LogError("start SouShenCardSpellTipUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnCloseButtonClick -= OnBackButtonClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SouShenCardSpellTipUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnCloseButtonClick += OnBackButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_isRight);
		if (m_currMode == "Refiner")
		{
			m_mainCtrl.UpdateRefinerPanel(m_param);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick()
	{
		Debug.Log("SouShenCardSpellTipUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_param = uIIntentCustom.GetStructParam<int>(ParamKey_Param);
			m_isRight = uIIntentCustom.GetStructParam<bool>(ParamKey_IsRight);
			m_currMode = uIIntentCustom.GetClassParam<string>(ParamKey_ModeName);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
