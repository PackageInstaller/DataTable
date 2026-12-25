using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class JiuRuCompanionLevelUpUITask(string p1) : UITask(typeof(JiuRuCompanionLevelUpUITask).Name)
{
	private static string ParamKey_Grade = "Grade";

	private static string ParamKey_ActionOnClose = "ActionOnClose";

	private int m_grade;

	private JiuRuCompanionLevelUpUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JiuRuCompanionLevelUpUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiuRuZhiJing_ABS/JiuRuZhiJingLevelUpUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuCompanionLevelUpUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuCompanionLevelUpUIController"),
			m_ctrlName = "JiuRuCompanionLevelUpUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnClose;

	public static JiuRuCompanionLevelUpUITask StartUITask(UIIntent p1, int p2, Action p3)
	{
		ConfigDataJiuruCompanionGradeInfo configDataJiuruCompanionGradeInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionGradeInfo(p2);
		ConfigDataJiuruCompanionGradeInfo configDataJiuruCompanionGradeInfo2 = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionGradeInfo(p2 - 1);
		if (configDataJiuruCompanionGradeInfo == null || configDataJiuruCompanionGradeInfo2 == null)
		{
			Debug.LogError("start JiuRuCompanionLevelUpUITask failed invalid grade");
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(JiuRuCompanionLevelUpUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_Grade, p2);
		uIIntentReturnable.SetParam(ParamKey_ActionOnClose, p3);
		JiuRuCompanionLevelUpUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as JiuRuCompanionLevelUpUITask;
		if (obj == null)
		{
			Debug.LogError("start JiuRuCompanionLevelUpUITask failed.");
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
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JiuRuCompanionLevelUpUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_grade);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuCompanionLevelUpUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (EventOnClose != null)
			{
				Action action = EventOnClose;
				EventOnClose = null;
				action();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_grade = uIIntentCustom.GetStructParam<int>(ParamKey_Grade);
			EventOnClose = uIIntentCustom.GetClassParam<Action>(ParamKey_ActionOnClose);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
