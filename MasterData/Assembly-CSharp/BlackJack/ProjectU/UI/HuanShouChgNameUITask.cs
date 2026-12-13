using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HuanShouChgNameUITask(string _1) : UITask(typeof(HuanShouChgNameUITask).Name)
{
	private HuanShouChgNameUIController m_mainCtrl;

	public SBSectHuanShouPrefabInstance m_huanShouPrefabIns;

	public SBSectHuanShouCrystalPlanInfo m_huanShouPlate;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouChgNameUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouChangeNameUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouChgNameUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouChgNameUIController"),
			m_ctrlName = "HuanShouChgNameUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouChgNameUITask StartUITask(UIIntent _1, SBSectHuanShouPrefabInstance _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HuanShouChgNameUITask).Name);
		uIIntentReturnable.SetParam("SBSectHuanShouPrefabInstance", _1);
		uIIntentReturnable.SetParam("SBSectHuanShouCrystalPlanInfo", null);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as HuanShouChgNameUITask;
	}

	public static HuanShouChgNameUITask StartUITask(UIIntent _1, SBSectHuanShouCrystalPlanInfo _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HuanShouChgNameUITask).Name);
		uIIntentReturnable.SetParam("SBSectHuanShouCrystalPlanInfo", _1);
		uIIntentReturnable.SetParam("SBSectHuanShouPrefabInstance", null);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as HuanShouChgNameUITask;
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

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HuanShouChgNameUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnConfirmButtonClick);
			m_mainCtrl.SetButtonClickListener("m_changeNameBtn", OnSureBtnCb);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdatePanel();
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		Stop();
	}

	private void OnSureBtnCb(UIControllerBase _1)
	{
		string text = m_mainCtrl.m_changeNameInputField.text;
		text = CommonUtility.FilterEmoji(text);
		text = CommonUtility.FilterUnvalidChar(text);
		if (m_huanShouPrefabIns != null)
		{
			ChgName(text);
		}
		else if (m_huanShouPlate != null)
		{
			ChgPlateName(text);
		}
	}

	private void ChgName(string _1)
	{
		if (!HuanShouUtils.CheckPlayerNameValid(_1, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		SectHuanShouPrefabChangeNameNetTask sectHuanShouPrefabChangeNameNetTask = new SectHuanShouPrefabChangeNameNetTask(m_huanShouPrefabIns._0024YEc(), _1);
		sectHuanShouPrefabChangeNameNetTask.EventOnStop += (Task task) =>
		{
			SectHuanShouPrefabChangeNameNetTask sectHuanShouPrefabChangeNameNetTask2 = task as SectHuanShouPrefabChangeNameNetTask;
			if (sectHuanShouPrefabChangeNameNetTask2.Result == 0)
			{
				Stop();
				Singleton<EventManager>.Instance._0024RNb(EventID.HuanShou_ChgName);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(sectHuanShouPrefabChangeNameNetTask2.Result);
			}
		};
		sectHuanShouPrefabChangeNameNetTask.Start();
	}

	private void ChgPlateName(string _1)
	{
		if (!HuanShouUtils.CheckPlayerNameValid(_1, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		HuanShouCrystalPlanChangeName huanShouCrystalPlanChangeName = new HuanShouCrystalPlanChangeName(m_huanShouPlate.PlanIdx, _1);
		huanShouCrystalPlanChangeName.EventOnStop += (Task task) =>
		{
			HuanShouCrystalPlanChangeName huanShouCrystalPlanChangeName2 = task as HuanShouCrystalPlanChangeName;
			if (huanShouCrystalPlanChangeName2.Result == 0)
			{
				Stop();
				Singleton<EventManager>.Instance._0024RNb(EventID.HuanShou_ChgPlate);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(huanShouCrystalPlanChangeName2.Result);
			}
		};
		huanShouCrystalPlanChangeName.Start();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_huanShouPrefabIns = uIIntentCustom.GetClassParam<SBSectHuanShouPrefabInstance>("SBSectHuanShouPrefabInstance");
			m_huanShouPlate = uIIntentCustom.GetClassParam<SBSectHuanShouCrystalPlanInfo>("SBSectHuanShouCrystalPlanInfo");
		}
	}
}
