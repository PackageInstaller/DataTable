using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganPreviewUITask(string _1) : UITask(typeof(SBSectMechanismOrganPreviewUITask).Name)
{
	private static string ParamKey_OrganId = "OrganId";

	private int m_selectedFeatureId;

	private int m_organId;

	private List<int> m_featureIdList = new List<int>();

	private Dictionary<int, int> m_featureUnlockLevelDic = new Dictionary<int, int>();

	private SBSectMechanismOrganPreviewUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectMechanismOrganPreviewUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBeastTipPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectMechanismOrganPreviewUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectMechanismOrganPreviewUIController"),
			m_ctrlName = "SBSectMechanismOrganPreviewUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectMechanismOrganPreviewUITask StartUITask(UIIntent _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectMechanismOrganPreviewUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_OrganId, _1);
		SBSectMechanismOrganPreviewUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as SBSectMechanismOrganPreviewUITask;
		if (obj == null)
		{
			Debug.LogError("start SBSectMechanismOrganPreviewUITask failed.");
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
			m_mainCtrl.EventOnFeatureTabItemClick -= OnFeatureItemClick;
			m_mainCtrl.EventOnContentLinkTextClick -= OnSkillDetailLinkClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SBSectMechanismOrganPreviewUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.EventOnFeatureTabItemClick += OnFeatureItemClick;
			m_mainCtrl.EventOnContentLinkTextClick += OnSkillDetailLinkClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		List<ConfigDataSelfBuildSectOrganLevelInfo> organLevelConfigList = SBSectMechanismUIUtil.GetOrganLevelConfigList(m_organId);
		int organLevel = SBSectMechanismUIUtil.GetOrganLevel(m_organId);
		m_featureIdList.Clear();
		m_featureUnlockLevelDic.Clear();
		m_selectedFeatureId = 0;
		foreach (ConfigDataSelfBuildSectOrganLevelInfo item in organLevelConfigList)
		{
			if (item.Feature != 0)
			{
				if (!m_featureIdList.Contains(item.Feature))
				{
					m_featureIdList.Add(item.Feature);
				}
				if (!m_featureUnlockLevelDic.ContainsKey(item.Feature))
				{
					m_featureUnlockLevelDic.set_Item(item.Feature, item.OrganLevel);
				}
				if (item.OrganLevel == organLevel)
				{
					m_selectedFeatureId = item.Feature;
				}
			}
		}
		if (m_selectedFeatureId == 0)
		{
			m_selectedFeatureId = ((m_featureIdList.Count > 0) ? m_featureIdList.get_Item(0) : 0);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_selectedFeatureId, m_featureIdList, SBSectMechanismUIUtil.GetOrganLevel(m_organId), m_featureUnlockLevelDic.get_Item(m_selectedFeatureId));
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectMechanismOrganPreviewUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnFeatureItemClick(int _1)
	{
		Debug.Log("SBSectMechanismOrganPreviewUITask.OnFeatureItemClick");
		if (m_selectedFeatureId != _1)
		{
			m_selectedFeatureId = _1;
			StartUpdatePipeLine();
		}
	}

	private void OnSkillDetailLinkClick(string _1, string _1)
	{
		Debug.Log("SBSectMechanismOrganPreviewUITask.OnSkillDetailLinkClick");
		SBSectMechanismUIUtil.ShowSkillDescLink(_1, _1, m_mainCtrl.gameObject);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_organId = uIIntentCustom.GetStructParam<int>(ParamKey_OrganId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
