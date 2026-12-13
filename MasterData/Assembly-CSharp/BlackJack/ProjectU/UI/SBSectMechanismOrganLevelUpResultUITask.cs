using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganLevelUpResultUITask(string _1) : UITask(typeof(SBSectMechanismOrganLevelUpResultUITask).Name)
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

	public static SBSectMechanismOrganLevelUpResultUITask StartUITask(UIIntent _1, int _1, int _1)
	{
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganLevelInfo(_1);
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganLevelInfo(_1);
		if (configDataSelfBuildSectOrganLevelInfo.OrganId != configDataSelfBuildSectOrganLevelInfo2.OrganId)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectMechanismOrganLevelUpResultUITask).Name);
		uIIntentReturnable.SetParam("CurOrganLevelId", _1);
		uIIntentReturnable.SetParam("PreOrganLevelId", _1);
		SBSectMechanismOrganLevelUpResultUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as SBSectMechanismOrganLevelUpResultUITask;
		if (obj == null)
		{
			Debug.LogError("start SBSectMechanismOrganLevelUpResultUITask failed.");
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectMechanismOrganLevelUpResultUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnSkillDetailLinkClick(string _1, string _1)
	{
		Debug.Log("SBSectMechanismOrganLevelUpResultUITask.OnSkillDetailLinkClick");
		SBSectMechanismUIUtil.ShowSkillDescLink(_1, _1, m_mainCtrl.gameObject);
	}

	private void OnOrganSkillItemClick(int _1, SkillTypeEnum _1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganSkillItemClick");
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganLevelInfo(m_curOrganLevelId);
		SBSectMechanismOrganSkillUITask.StartUITask(m_currIntent, configDataSelfBuildSectOrganLevelInfo.OrganId, _1, _1);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
