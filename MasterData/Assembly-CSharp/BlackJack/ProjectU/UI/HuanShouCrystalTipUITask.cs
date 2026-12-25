using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalTipUITask(string p1) : UITask(typeof(HuanShouCrystalTipUITask).Name)
{
	private static string ParamKey_TipMode = "TipMode";

	private static string ParamKey_SoulIns = "SoulIns";

	private static string ParamKey_CompSoulIns = "CompSoulIns";

	private static string ParamKey_ObjForPos = "ObjForPos";

	private static string ParamKey_CrystalPlanIdx = "CrystalPlanId";

	private static string ParamKey_CrystalSlotId = "CrystalSlotId";

	private bool m_showExtraPop;

	private HuanShouCrystalTipUIController m_mainCtrl;

	private SBSectHuanShouCrystalInstance m_crystalInfo;

	private SBSectHuanShouCrystalInstance m_compCrystalInfo;

	private int m_crystalPlanIndex;

	private int m_crystalSlotIndex;

	private GameObject m_objForPos;

	private E_HuanShouCrystalTip m_tipMode;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouCrystalTipUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouCrystallizeTipPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouCrystalTipUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouCrystalTipUIController"),
			m_ctrlName = "HuanShouCrystalTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouCrystalTipUITask StartUITask(UIIntent p1, int p2, int p3, SBSectHuanShouCrystalInstance p4, SBSectHuanShouCrystalInstance p5 = null, E_HuanShouCrystalTip p6 = E_HuanShouCrystalTip.Tip, GameObject p7 = null)
	{
		if (p4 == null)
		{
			Debug.LogError("in HuanShouCrystalTipUITask, soulIns is null ");
			return null;
		}
		if (p5 != null && p4._0024vne() == p5._0024vne())
		{
			p5 = null;
		}
		SBSectHuanShouCrystalPlanInfo valueSafely = GameStaticVar.gamePlayer._0024CEe().GetValueSafely(p2);
		if (valueSafely != null && valueSafely.SlotCrystalIdList.IsIndexValid(p3) && valueSafely.SlotCrystalIdList.get_Item(p3) == p4._0024vne())
		{
			if (p5 != null)
			{
				SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = p5;
				p5 = p4;
				p4 = sBSectHuanShouCrystalInstance;
			}
			else if (p6 == E_HuanShouCrystalTip.FromTo)
			{
				p6 = E_HuanShouCrystalTip.ShowBtn;
			}
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(HuanShouCrystalTipUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_CrystalPlanIdx, p2);
		uIIntentReturnable.SetParam(ParamKey_CrystalSlotId, p3);
		uIIntentReturnable.SetParam(ParamKey_SoulIns, p4);
		uIIntentReturnable.SetParam(ParamKey_CompSoulIns, p5);
		uIIntentReturnable.SetParam(ParamKey_TipMode, p6);
		uIIntentReturnable.SetParam(ParamKey_ObjForPos, p7);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as HuanShouCrystalTipUITask;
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

	protected override void OnPause()
	{
		base.OnPause();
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
			m_mainCtrl = m_uiCtrlArray[0] as HuanShouCrystalTipUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.EventOnInstallButtonClick += OnInstallButtonClick;
			m_mainCtrl.EventOnLevelUpButtonClick += OnLevelUpButtonClick;
			m_mainCtrl.EventOnRongLianButtonClick += OnRongLianButtonClick;
			m_mainCtrl.EventOnRemoveButtonClick += OnRemoveButtonClick;
			m_mainCtrl.EventOnLockButtonClick += OnLockButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_showExtraPop = m_crystalSlotIndex == 0 && m_tipMode != E_HuanShouCrystalTip.FromTo;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true, m_tipMode));
		}
		m_mainCtrl.UpdatePanel(m_crystalInfo, m_compCrystalInfo, m_tipMode, m_objForPos, m_showExtraPop);
	}

	private void OnLockButtonClick(SBSectHuanShouCrystalInstance p1)
	{
		Debug.Log("HuanShouCrystalTipUITask.OnLockButtonClick ", p1._0024vne());
		ItemLockNetTask itemLockNetTask = new ItemLockNetTask(p1._0024aNe().InstanceId, !p1._0024aNe().IsLocked);
		itemLockNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemLockNetTask { IsNetworkError: false } itemLockNetTask2)
			{
				TipWindowUITask.ShowTipWindow(p1._0024aNe().IsLocked ? StringTableId.StringTableId_HuanShouCrystalLockTip : StringTableId.StringTableId_HuanShouCrystalUnlockTip);
				if (itemLockNetTask2.Result == 0)
				{
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemLockNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		itemLockNetTask.Start();
	}

	private void OnRongLianButtonClick(SBSectHuanShouCrystalInstance p1)
	{
		Debug.Log("HuanShouCrystalTipUITask.OnRongLianButtonClick", p1._0024vne());
		if (!SBSectHomeUIUtil.IsOnSeason())
		{
			return;
		}
		UIIntentReturnable returnableIntent = m_currIntent as UIIntentReturnable;
		if (returnableIntent != null && returnableIntent.PrevTaskIntent != null)
		{
			if (returnableIntent.PrevTaskIntent.TargetTaskName == typeof(HuanShouCrystalGrowUITask).Name)
			{
				Pause();
				if (returnableIntent.PrevTaskIntent is UIIntentCustom uIIntentCustom)
				{
					uIIntentCustom.SetParam("UITab", HuanShouCrystalGrowUITab.Smelt);
				}
				ReturnPrevUITask();
				return;
			}
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				Pause();
				UIManager.Instance.FindUITaskWithName(returnableIntent.PrevTaskIntent.TargetTaskName)?.Pause();
				HuanShouCrystalGrowUITask.StartTask(returnableIntent.PrevTaskIntent, HuanShouCrystalGrowUITab.Smelt, p1._0024vne(), m_crystalPlanIndex, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouCrystalGrowUITask));
				});
			});
			return;
		}
		Debug.LogError("HuanShouCrystalTipUITask.OnRongLianButtonClick no PrevTaskIntent");
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			Pause();
			HuanShouCrystalGrowUITask.StartTask(null, HuanShouCrystalGrowUITab.Smelt, p1._0024vne(), m_crystalPlanIndex, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouCrystalGrowUITask));
			});
		});
	}

	private void OnLevelUpButtonClick(SBSectHuanShouCrystalInstance p1)
	{
		Debug.Log("HuanShouCrystalTipUITask.OnLevelUpButtonClick", p1._0024vne());
		if (!SBSectHomeUIUtil.IsOnSeason())
		{
			return;
		}
		UIIntentReturnable returnableIntent = m_currIntent as UIIntentReturnable;
		if (returnableIntent != null && returnableIntent.PrevTaskIntent != null)
		{
			if (returnableIntent.PrevTaskIntent.TargetTaskName == typeof(HuanShouCrystalGrowUITask).Name)
			{
				Pause();
				if (returnableIntent.PrevTaskIntent is UIIntentCustom uIIntentCustom)
				{
					uIIntentCustom.SetParam("UITab", HuanShouCrystalGrowUITab.Strengthen);
				}
				ReturnPrevUITask();
				return;
			}
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				Pause();
				UIManager.Instance.FindUITaskWithName(returnableIntent.PrevTaskIntent.TargetTaskName)?.Pause();
				HuanShouCrystalGrowUITask.StartTask(returnableIntent.PrevTaskIntent, HuanShouCrystalGrowUITab.Strengthen, p1._0024vne(), m_crystalPlanIndex, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouCrystalGrowUITask));
				});
			});
			return;
		}
		Debug.LogError("HuanShouCrystalTipUITask.OnLevelUpButtonClick no PrevTaskIntent");
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			Pause();
			HuanShouCrystalGrowUITask.StartTask(null, HuanShouCrystalGrowUITab.Strengthen, p1._0024vne(), m_crystalPlanIndex, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouCrystalGrowUITask));
			});
		});
	}

	private void OnInstallButtonClick(SBSectHuanShouCrystalInstance p1)
	{
		Debug.Log("HuanShouCrystalTipUITask.OnInstallButtonClick", p1._0024vne());
		HuanShouEquipCrystalNetTask huanShouEquipCrystalNetTask = new HuanShouEquipCrystalNetTask(m_crystalPlanIndex, m_crystalSlotIndex, p1._0024vne());
		huanShouEquipCrystalNetTask.EventOnStop += (Task task) =>
		{
			if (task is HuanShouEquipCrystalNetTask { Result: 0 })
			{
				OnBackButtonClick(null);
				Singleton<EventManager>.Instance._0024bOb(EventID.HuanShou_Crystal_Equip);
			}
		};
		huanShouEquipCrystalNetTask.Start();
	}

	private void OnRemoveButtonClick(SBSectHuanShouCrystalInstance p1)
	{
		Debug.Log("HuanShouCrystalTipUITask.OnRemoveButtonClick", p1._0024vne());
		HuanShouUnequipCrystalNetTask huanShouUnequipCrystalNetTask = new HuanShouUnequipCrystalNetTask(m_crystalPlanIndex, m_crystalSlotIndex);
		huanShouUnequipCrystalNetTask.EventOnStop += (Task task) =>
		{
			if (task is HuanShouUnequipCrystalNetTask { Result: 0 })
			{
				OnBackButtonClick(null);
				Singleton<EventManager>.Instance._0024bOb(EventID.HuanShou_Crystal_Unequip);
			}
		};
		huanShouUnequipCrystalNetTask.Start();
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("HuanShouCrystalTipUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false, m_tipMode), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_crystalPlanIndex = uIIntentCustom.GetStructParam<int>(ParamKey_CrystalPlanIdx);
			m_crystalSlotIndex = uIIntentCustom.GetStructParam<int>(ParamKey_CrystalSlotId);
			m_crystalInfo = uIIntentCustom.GetClassParam<SBSectHuanShouCrystalInstance>(ParamKey_SoulIns);
			m_compCrystalInfo = uIIntentCustom.GetClassParam<SBSectHuanShouCrystalInstance>(ParamKey_CompSoulIns);
			m_tipMode = uIIntentCustom.GetStructParam<E_HuanShouCrystalTip>(ParamKey_TipMode);
			m_objForPos = uIIntentCustom.GetClassParam<GameObject>(ParamKey_ObjForPos);
			uIIntentCustom.SetParam(ParamKey_SoulIns, null);
			uIIntentCustom.SetParam(ParamKey_CompSoulIns, null);
			uIIntentCustom.SetParam(ParamKey_ObjForPos, null);
		}
	}
}
