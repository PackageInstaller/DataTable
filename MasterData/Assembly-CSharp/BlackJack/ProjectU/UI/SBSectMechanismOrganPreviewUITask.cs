using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganPreviewUITask(string p1) : UITask(typeof(SBSectMechanismOrganPreviewUITask).Name)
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

	public static SBSectMechanismOrganPreviewUITask StartUITask(UIIntent p1, int p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SBSectMechanismOrganPreviewUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_OrganId, p2);
		SBSectMechanismOrganPreviewUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as SBSectMechanismOrganPreviewUITask;
		if (obj == null)
		{
			Debug.LogError("start SBSectMechanismOrganPreviewUITask failed.");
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("SBSectMechanismOrganPreviewUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnFeatureItemClick(int p1)
	{
		Debug.Log("SBSectMechanismOrganPreviewUITask.OnFeatureItemClick");
		if (m_selectedFeatureId != p1)
		{
			m_selectedFeatureId = p1;
			StartUpdatePipeLine();
		}
	}

	private void OnSkillDetailLinkClick(string p1, string p2)
	{
		Debug.Log("SBSectMechanismOrganPreviewUITask.OnSkillDetailLinkClick");
		SBSectMechanismUIUtil.ShowSkillDescLink(p1, p2, m_mainCtrl.gameObject);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
