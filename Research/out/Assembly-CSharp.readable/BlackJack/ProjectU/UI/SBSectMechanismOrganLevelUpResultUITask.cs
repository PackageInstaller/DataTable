using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganLevelUpResultUITask(string p1) : UITask(typeof(SBSectMechanismOrganLevelUpResultUITask).Name)
{
	private const string ParamKey_CurOrganLevelId = "CurOrganLevelId";

	private const string ParamKey_PreOrganLevelId = "PreOrganLevelId";

	private int m_curOrganLevelId;

	private int m_preOrganLevelId;

	private SBSectMechanismOrganLevelUpResultUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectMechanismOrganLevelUpResultUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVLevelUpPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectMechanismOrganLevelUpResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectMechanismOrganLevelUpResultUIController"),
			m_ctrlName = "SBSectMechanismOrganLevelUpResultUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectMechanismOrganLevelUpResultUITask StartUITask(UIIntent p1, int p2, int p3)
	{
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganLevelInfo(p2);
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganLevelInfo(p3);
		if (configDataSelfBuildSectOrganLevelInfo.OrganId != configDataSelfBuildSectOrganLevelInfo2.OrganId)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SBSectMechanismOrganLevelUpResultUITask).Name);
		uIIntentReturnable.SetParam("CurOrganLevelId", p2);
		uIIntentReturnable.SetParam("PreOrganLevelId", p3);
		SBSectMechanismOrganLevelUpResultUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as SBSectMechanismOrganLevelUpResultUITask;
		if (obj == null)
		{
			Debug.LogError("start SBSectMechanismOrganLevelUpResultUITask failed.");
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
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
			m_mainCtrl.EventOnContentLinkTextClick -= OnSkillDetailLinkClick;
			m_mainCtrl.EventOnShowSkillDesc -= OnOrganSkillItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SBSectMechanismOrganLevelUpResultUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.EventOnContentLinkTextClick += OnSkillDetailLinkClick;
			m_mainCtrl.EventOnShowSkillDesc += OnOrganSkillItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_curOrganLevelId, m_preOrganLevelId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("SBSectMechanismOrganLevelUpResultUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnSkillDetailLinkClick(string p1, string p2)
	{
		Debug.Log("SBSectMechanismOrganLevelUpResultUITask.OnSkillDetailLinkClick");
		SBSectMechanismUIUtil.ShowSkillDescLink(p1, p2, m_mainCtrl.gameObject);
	}

	private void OnOrganSkillItemClick(int p1, SkillTypeEnum p2)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganSkillItemClick");
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganLevelInfo(m_curOrganLevelId);
		SBSectMechanismOrganSkillUITask.StartUITask(m_currIntent, configDataSelfBuildSectOrganLevelInfo.OrganId, p1, p2);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_curOrganLevelId = uIIntentCustom.GetStructParam<int>("CurOrganLevelId");
			m_preOrganLevelId = uIIntentCustom.GetStructParam<int>("PreOrganLevelId");
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
