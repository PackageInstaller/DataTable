using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class JiuRuCompanionLevelUpUITask(string _1) : UITask(typeof(JiuRuCompanionLevelUpUITask).Name)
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

	public static JiuRuCompanionLevelUpUITask StartUITask(UIIntent _1, int _1, Action _1)
	{
		ConfigDataJiuruCompanionGradeInfo configDataJiuruCompanionGradeInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionGradeInfo(_1);
		ConfigDataJiuruCompanionGradeInfo configDataJiuruCompanionGradeInfo2 = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionGradeInfo(_1 - 1);
		if (configDataJiuruCompanionGradeInfo == null || configDataJiuruCompanionGradeInfo2 == null)
		{
			Debug.LogError("start JiuRuCompanionLevelUpUITask failed invalid grade");
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(JiuRuCompanionLevelUpUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_Grade, _1);
		uIIntentReturnable.SetParam(ParamKey_ActionOnClose, _1);
		JiuRuCompanionLevelUpUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as JiuRuCompanionLevelUpUITask;
		if (obj == null)
		{
			Debug.LogError("start JiuRuCompanionLevelUpUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuCompanionLevelUpUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
