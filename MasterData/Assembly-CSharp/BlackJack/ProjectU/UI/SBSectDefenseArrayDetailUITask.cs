using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectDefenseArrayDetailUITask(string _1) : UITask(typeof(SBSectDefenseArrayDetailUITask).Name)
{
	private SBSectDefenceInfo4Export m_defenseInfo;

	private int m_myCityLevel;

	private SBSectDefenseArrayDetailUIController m_arrayDetailUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ImportDetailUIPrefab",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/ArrayingUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ImportDetailUIPrefab",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectDefenseArrayDetailUIController"),
			m_ctrlName = "SBSectDefenseArrayDetailUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectDefenseArrayDetailUITask StartUITask(int _1, SBSectDefenceInfo4Export _1, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectDefenseArrayDetailUITask).Name);
		uIIntentReturnable.SetParam("SBSectDefenceInfo4Export", _1);
		uIIntentReturnable.SetParam("MyCityLevel", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as SBSectDefenseArrayDetailUITask;
	}

	private void ExtractParam(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_defenseInfo = uIIntentCustom.GetClassParam<SBSectDefenceInfo4Export>("SBSectDefenceInfo4Export");
			m_myCityLevel = uIIntentCustom.GetStructParam<int>("MyCityLevel");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_arrayDetailUICtrl = m_uiCtrlArray[0] as SBSectDefenseArrayDetailUIController;
		if (m_arrayDetailUICtrl != null)
		{
			m_arrayDetailUICtrl.ActionOnEnterOrCancel = OnEnterOrCancel;
		}
	}

	protected override void UpdateView()
	{
		m_arrayDetailUICtrl.Show(m_defenseInfo.CityId, m_myCityLevel, m_defenseInfo);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnEnterOrCancel(bool _1, SBSectCityDefenceSimpleInfo _1)
	{
		m_arrayDetailUICtrl.Close(() =>
		{
			if (_1)
			{
				UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(SBSectPrepareDefenseAttackUITask).Name);
				SBSectFormationUIUtility.StartImportDefendFormation(_1, uITaskBase);
			}
			Stop();
		});
	}
}
