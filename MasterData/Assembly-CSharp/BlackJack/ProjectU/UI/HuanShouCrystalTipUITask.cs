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

public class HuanShouCrystalTipUITask(string _1) : UITask(typeof(HuanShouCrystalTipUITask).Name)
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

	public static HuanShouCrystalTipUITask StartUITask(UIIntent _1, int _1, int _1, SBSectHuanShouCrystalInstance _1, SBSectHuanShouCrystalInstance _1 = null, E_HuanShouCrystalTip _1 = E_HuanShouCrystalTip.Tip, GameObject _1 = null)
	{
		if (_1 == null)
		{
			Debug.LogError("in HuanShouCrystalTipUITask, soulIns is null ");
			return null;
		}
		if (_1 != null && _1._0024uFe() == _1._0024uFe())
		{
			_1 = null;
		}
		SBSectHuanShouCrystalPlanInfo valueSafely = GameStaticVar.gamePlayer._0024wXD().GetValueSafely(_1);
		if (valueSafely != null && valueSafely.SlotCrystalIdList.IsIndexValid(_1) && valueSafely.SlotCrystalIdList.get_Item(_1) == _1._0024uFe())
		{
			if (_1 != null)
			{
				SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _1;
				_1 = _1;
				_1 = sBSectHuanShouCrystalInstance;
			}
			else if (_1 == E_HuanShouCrystalTip.FromTo)
			{
				_1 = E_HuanShouCrystalTip.ShowBtn;
			}
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HuanShouCrystalTipUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_CrystalPlanIdx, _1);
		uIIntentReturnable.SetParam(ParamKey_CrystalSlotId, _1);
		uIIntentReturnable.SetParam(ParamKey_SoulIns, _1);
		uIIntentReturnable.SetParam(ParamKey_CompSoulIns, _1);
		uIIntentReturnable.SetParam(ParamKey_TipMode, _1);
		uIIntentReturnable.SetParam(ParamKey_ObjForPos, _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as HuanShouCrystalTipUITask;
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true, m_tipMode));
		}
		m_mainCtrl.UpdatePanel(m_crystalInfo, m_compCrystalInfo, m_tipMode, m_objForPos, m_showExtraPop);
	}

	private void OnLockButtonClick(SBSectHuanShouCrystalInstance _1)
	{
		Debug.Log("HuanShouCrystalTipUITask.OnLockButtonClick ", _1._0024uFe());
		ItemLockNetTask itemLockNetTask = new ItemLockNetTask(_1._0024zFe().InstanceId, !_1._0024zFe().IsLocked);
		itemLockNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemLockNetTask { IsNetworkError: false } itemLockNetTask2)
			{
				TipWindowUITask.ShowTipWindow(_1._0024zFe().IsLocked ? StringTableId.StringTableId_HuanShouCrystalLockTip : StringTableId.StringTableId_HuanShouCrystalUnlockTip);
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

	private void OnRongLianButtonClick(SBSectHuanShouCrystalInstance _1)
	{
		Debug.Log("HuanShouCrystalTipUITask.OnRongLianButtonClick", _1._0024uFe());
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
				HuanShouCrystalGrowUITask.StartTask(returnableIntent.PrevTaskIntent, HuanShouCrystalGrowUITab.Smelt, _1._0024uFe(), m_crystalPlanIndex, () =>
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
			HuanShouCrystalGrowUITask.StartTask(null, HuanShouCrystalGrowUITab.Smelt, _1._0024uFe(), m_crystalPlanIndex, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouCrystalGrowUITask));
			});
		});
	}

	private void OnLevelUpButtonClick(SBSectHuanShouCrystalInstance _1)
	{
		Debug.Log("HuanShouCrystalTipUITask.OnLevelUpButtonClick", _1._0024uFe());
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
				HuanShouCrystalGrowUITask.StartTask(returnableIntent.PrevTaskIntent, HuanShouCrystalGrowUITab.Strengthen, _1._0024uFe(), m_crystalPlanIndex, () =>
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
			HuanShouCrystalGrowUITask.StartTask(null, HuanShouCrystalGrowUITab.Strengthen, _1._0024uFe(), m_crystalPlanIndex, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouCrystalGrowUITask));
			});
		});
	}

	private void OnInstallButtonClick(SBSectHuanShouCrystalInstance _1)
	{
		Debug.Log("HuanShouCrystalTipUITask.OnInstallButtonClick", _1._0024uFe());
		HuanShouEquipCrystalNetTask huanShouEquipCrystalNetTask = new HuanShouEquipCrystalNetTask(m_crystalPlanIndex, m_crystalSlotIndex, _1._0024uFe());
		huanShouEquipCrystalNetTask.EventOnStop += (Task task) =>
		{
			if (task is HuanShouEquipCrystalNetTask { Result: 0 })
			{
				OnBackButtonClick(null);
				Singleton<EventManager>.Instance._0024RNb(EventID.HuanShou_Crystal_Equip);
			}
		};
		huanShouEquipCrystalNetTask.Start();
	}

	private void OnRemoveButtonClick(SBSectHuanShouCrystalInstance _1)
	{
		Debug.Log("HuanShouCrystalTipUITask.OnRemoveButtonClick", _1._0024uFe());
		HuanShouUnequipCrystalNetTask huanShouUnequipCrystalNetTask = new HuanShouUnequipCrystalNetTask(m_crystalPlanIndex, m_crystalSlotIndex);
		huanShouUnequipCrystalNetTask.EventOnStop += (Task task) =>
		{
			if (task is HuanShouUnequipCrystalNetTask { Result: 0 })
			{
				OnBackButtonClick(null);
				Singleton<EventManager>.Instance._0024RNb(EventID.HuanShou_Crystal_Unequip);
			}
		};
		huanShouUnequipCrystalNetTask.Start();
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("HuanShouCrystalTipUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false, m_tipMode), _1: true, delegate
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
