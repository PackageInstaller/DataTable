using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HuanShouChgNameUITask(string p1) : UITask(typeof(HuanShouChgNameUITask).Name)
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

	public static HuanShouChgNameUITask StartUITask(UIIntent p1, SBSectHuanShouPrefabInstance p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(HuanShouChgNameUITask).Name);
		uIIntentReturnable.SetParam("SBSectHuanShouPrefabInstance", p2);
		uIIntentReturnable.SetParam("SBSectHuanShouCrystalPlanInfo", null);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as HuanShouChgNameUITask;
	}

	public static HuanShouChgNameUITask StartUITask(UIIntent p1, SBSectHuanShouCrystalPlanInfo p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(HuanShouChgNameUITask).Name);
		uIIntentReturnable.SetParam("SBSectHuanShouCrystalPlanInfo", p2);
		uIIntentReturnable.SetParam("SBSectHuanShouPrefabInstance", null);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as HuanShouChgNameUITask;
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePanel();
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		Stop();
	}

	private void OnSureBtnCb(UIControllerBase p1)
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

	private void ChgName(string p1)
	{
		if (!HuanShouUtils.CheckPlayerNameValid(p1, out var p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		SectHuanShouPrefabChangeNameNetTask sectHuanShouPrefabChangeNameNetTask = new SectHuanShouPrefabChangeNameNetTask(m_huanShouPrefabIns._0024mic(), p1);
		sectHuanShouPrefabChangeNameNetTask.EventOnStop += (Task task) =>
		{
			SectHuanShouPrefabChangeNameNetTask sectHuanShouPrefabChangeNameNetTask2 = task as SectHuanShouPrefabChangeNameNetTask;
			if (sectHuanShouPrefabChangeNameNetTask2.Result == 0)
			{
				Stop();
				Singleton<EventManager>.Instance._0024bOb(EventID.HuanShou_ChgName);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(sectHuanShouPrefabChangeNameNetTask2.Result);
			}
		};
		sectHuanShouPrefabChangeNameNetTask.Start();
	}

	private void ChgPlateName(string p1)
	{
		if (!HuanShouUtils.CheckPlayerNameValid(p1, out var p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		HuanShouCrystalPlanChangeName huanShouCrystalPlanChangeName = new HuanShouCrystalPlanChangeName(m_huanShouPlate.PlanIdx, p1);
		huanShouCrystalPlanChangeName.EventOnStop += (Task task) =>
		{
			HuanShouCrystalPlanChangeName huanShouCrystalPlanChangeName2 = task as HuanShouCrystalPlanChangeName;
			if (huanShouCrystalPlanChangeName2.Result == 0)
			{
				Stop();
				Singleton<EventManager>.Instance._0024bOb(EventID.HuanShou_ChgPlate);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(huanShouCrystalPlanChangeName2.Result);
			}
		};
		huanShouCrystalPlanChangeName.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_huanShouPrefabIns = uIIntentCustom.GetClassParam<SBSectHuanShouPrefabInstance>("SBSectHuanShouPrefabInstance");
			m_huanShouPlate = uIIntentCustom.GetClassParam<SBSectHuanShouCrystalPlanInfo>("SBSectHuanShouCrystalPlanInfo");
		}
	}
}
