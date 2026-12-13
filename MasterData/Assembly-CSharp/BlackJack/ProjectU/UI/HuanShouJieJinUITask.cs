using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HuanShouJieJinUITask(string _1) : UITask(typeof(HuanShouJieJinUITask).Name)
{
	public enum E_JieJinUIType
	{
		JinPan,
		Bag
	}

	public enum E_JieJinFunType
	{
		JieJIn,
		Battle
	}

	public enum PipeLineStateMaskType
	{
		CryChg
	}

	protected bool m_planActive;

	private HuanShouJieJinUIController m_mainCtrl;

	private E_JieJinUIType m_uiType;

	private HuanShouListUITask.E_HuanShouType m_huanShouType;

	private int m_prefabIdx = -1;

	private int m_plateIdx;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouJieJinUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouCrystalPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouJieJinUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouJieJinUIController"),
			m_ctrlName = "HuanShouJieJinUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouJieJinUITask StartUITask(UIIntent _1, E_JieJinUIType _1 = E_JieJinUIType.JinPan, int _1 = 0, HuanShouListUITask.E_HuanShouType _1 = HuanShouListUITask.E_HuanShouType.List, int _1 = -1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HuanShouJieJinUITask).Name);
		uIIntentReturnable.SetParam("E_JieJinUIType", _1);
		uIIntentReturnable.SetParam("PlatIdx", _1);
		uIIntentReturnable.SetParam("E_HuanShouType", _1);
		uIIntentReturnable.SetParam("PrefabIdx", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as HuanShouJieJinUITask;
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
			m_mainCtrl = m_uiCtrlArray[0] as HuanShouJieJinUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnConfirmButtonClick);
			m_mainCtrl.m_jieJinCenterCtrl.SetButtonClickListener("m_paintButton", OnChangeNameCb);
			m_mainCtrl.m_jieJinCenterCtrl.SetButtonClickListener("m_regroupButton", OnRegroupCb);
			m_mainCtrl.m_leftCtrl.EventOnJieJinItemClick += LeftCtrlOnEventOnJieJinItemClick;
			m_mainCtrl.m_leftCtrl.EventOnItemClick += LeftCtrlOnEventOnItemClick;
			m_mainCtrl.m_leftCtrl.EventOnToggleClick += LeftCtrlOnEventOnToggleClick;
			m_mainCtrl.m_jieJinCenterCtrl.SetButtonClickListener("m_switchButton", OnSwitchCb);
			m_mainCtrl.m_jieJinCenterCtrl.EventOnPlateIndexClick += JieJinCenterCtrlOnEventOnPlateIndexClick;
			m_mainCtrl.m_jieJinCenterCtrl.SetBelongTask(this);
			m_mainCtrl.SetButtonClickListener("m_turnButton", OnPlanChg);
		}
		Singleton<EventManager>.Instance._0024MNb(EventID.HuanShou_ChgPlate, OnCommonChg);
		Singleton<EventManager>.Instance._0024MNb(EventID.HuanShou_Crystal_Equip, OnCryChg);
		Singleton<EventManager>.Instance._0024MNb(EventID.HuanShou_Crystal_Unequip, OnCryChg);
		Singleton<EventManager>.Instance._0024NNb<int, int>(EventID.HuanShou_PlateChooseChg, OnPlateChg);
	}

	private void OnPlanChg(UIControllerBase _1)
	{
		SBSectHuanShouPrefabChangeCrystalPlanNetTask sBSectHuanShouPrefabChangeCrystalPlanNetTask = new SBSectHuanShouPrefabChangeCrystalPlanNetTask(m_prefabIdx, m_mainCtrl.CurHuanShouPlanInfo.PlanIdx);
		sBSectHuanShouPrefabChangeCrystalPlanNetTask.EventOnStop += (Task task) =>
		{
			SBSectHuanShouPrefabChangeCrystalPlanNetTask sBSectHuanShouPrefabChangeCrystalPlanNetTask2 = task as SBSectHuanShouPrefabChangeCrystalPlanNetTask;
			if (sBSectHuanShouPrefabChangeCrystalPlanNetTask2.Result == 0)
			{
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(sBSectHuanShouPrefabChangeCrystalPlanNetTask2.Result);
			}
		};
		sBSectHuanShouPrefabChangeCrystalPlanNetTask.Start();
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.m_leftCtrl.EventOnJieJinItemClick -= LeftCtrlOnEventOnJieJinItemClick;
			m_mainCtrl.m_leftCtrl.EventOnItemClick -= LeftCtrlOnEventOnItemClick;
			m_mainCtrl.m_leftCtrl.EventOnToggleClick -= LeftCtrlOnEventOnToggleClick;
			m_mainCtrl.m_jieJinCenterCtrl.EventOnPlateIndexClick -= JieJinCenterCtrlOnEventOnPlateIndexClick;
		}
		Singleton<EventManager>.Instance._0024pNb(EventID.HuanShou_ChgPlate, OnCommonChg);
		Singleton<EventManager>.Instance._0024pNb(EventID.HuanShou_Crystal_Equip, OnCryChg);
		Singleton<EventManager>.Instance._0024pNb(EventID.HuanShou_Crystal_Unequip, OnCryChg);
		Singleton<EventManager>.Instance._0024qNb<int, int>(EventID.HuanShou_PlateChooseChg, OnPlateChg);
		base.ClearAllContextAndRes();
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
		m_mainCtrl.UpdatePanel(m_uiType, m_plateIdx, m_huanShouType, m_prefabIdx);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.CryChg))
		{
			m_mainCtrl.m_jieJinCenterCtrl.ShowPlateActiveAni(m_planActive);
		}
		m_planActive = HuanShouUtils.IsCrystalPlateActive(m_mainCtrl.CurHuanShouPlanInfo);
		ResetPipeLineCtx();
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void JieJinCenterCtrlOnEventOnPlateIndexClick(SBSectHuanShouCrystalPlanInfo _1, int _1)
	{
		m_uiType = E_JieJinUIType.Bag;
		StartUpdatePipeLine();
	}

	private void OnChangeNameCb(UIControllerBase _1)
	{
		HuanShouChgNameUITask.StartUITask(m_currIntent, m_mainCtrl.CurHuanShouPlanInfo);
	}

	private void OnRegroupCb(UIControllerBase _1)
	{
		MessageBox.Show(StringTableId.StringTableId_HuanShouTip1, OnResetConfirm, null);
	}

	private void OnSwitchCb(UIControllerBase _1)
	{
		HuanShouJieJinPanChooseUITask.StartTask(m_currIntent, m_mainCtrl.CurHuanShouPlanInfo.PlanIdx);
	}

	private void OnResetConfirm()
	{
		SBSectHuanShouCrystalPlanInfo curHuanShouPlanInfo = m_mainCtrl.CurHuanShouPlanInfo;
		int planIdx = curHuanShouPlanInfo.PlanIdx;
		SBSectHuanShouCrystalPlanClearNetTask sBSectHuanShouCrystalPlanClearNetTask = new SBSectHuanShouCrystalPlanClearNetTask(curHuanShouPlanInfo.PlanIdx);
		sBSectHuanShouCrystalPlanClearNetTask.EventOnStop += (Task task) =>
		{
			SBSectHuanShouCrystalPlanClearNetTask sBSectHuanShouCrystalPlanClearNetTask2 = task as SBSectHuanShouCrystalPlanClearNetTask;
			if (sBSectHuanShouCrystalPlanClearNetTask2.Result == 0)
			{
				int plateIdx = 0;
				List<SBSectHuanShouCrystalPlanInfo> list = GameStaticVar.gamePlayer._0024wXD();
				for (int num = list.Count - 1; num >= 0; num--)
				{
					SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = list.get_Item(num);
					if (sBSectHuanShouCrystalPlanInfo != null && sBSectHuanShouCrystalPlanInfo._0024vlb())
					{
						plateIdx = sBSectHuanShouCrystalPlanInfo.PlanIdx;
						if (sBSectHuanShouCrystalPlanInfo.PlanIdx < planIdx)
						{
							break;
						}
					}
				}
				m_plateIdx = plateIdx;
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(sBSectHuanShouCrystalPlanClearNetTask2.Result);
			}
		};
		sBSectHuanShouCrystalPlanClearNetTask.Start();
	}

	private void OnCommonChg()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnCryChg()
	{
		if (State == TaskState.Running)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.CryChg);
			StartUpdatePipeLine();
		}
	}

	private void OnPlateChg(int _1, int _1)
	{
		if (State == TaskState.Running)
		{
			m_plateIdx = _1;
			StartUpdatePipeLine();
		}
	}

	private void LeftCtrlOnEventOnToggleClick(E_JieJinUIType _1)
	{
		m_uiType = _1;
	}

	private void LeftCtrlOnEventOnItemClick(HuanShouJieJinLeftCrtItemCtrl _1)
	{
		if (_1.m_huanShouCryStalInfo == null)
		{
			ItemGetApproachUITask.StartUITask(ItemType.ItemType_HuanShouCrystal, HuanShouUtils.HuanShouTipIConId, m_currIntent, 0, () =>
			{
				Pause();
			});
			return;
		}
		SBSectHuanShouCrystalPlanInfo curHuanShouPlanInfo = m_mainCtrl.CurHuanShouPlanInfo;
		int planIdx = curHuanShouPlanInfo.PlanIdx;
		SBSectHuanShouCrystalInstance huanShouCryStalInfo = _1.m_huanShouCryStalInfo;
		int index = m_mainCtrl.m_jieJinCenterCtrl.Index;
		long valueSafely = curHuanShouPlanInfo.SlotCrystalIdList.GetValueSafely(index, 0L);
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = GameStaticVar.gamePlayer._0024RXD(valueSafely);
		E_HuanShouCrystalTip e_HuanShouCrystalTip = E_HuanShouCrystalTip.FromTo;
		GameObject gameObject = _1.gameObject;
		gameObject = m_mainCtrl.m_leftCtrl.m_pattern2.gameObject;
		HuanShouCrystalTipUITask.StartUITask(m_currIntent, planIdx, index, huanShouCryStalInfo, sBSectHuanShouCrystalInstance, e_HuanShouCrystalTip, gameObject);
	}

	private void LeftCtrlOnEventOnJieJinItemClick(HuanShouJieJinItemUIController _1)
	{
		if (_1.m_planInfo == null || _1.m_planInfo.PlateId == 0)
		{
			HuanShouJieJinPanChooseUITask.StartTask(m_currIntent, _1.Index);
			return;
		}
		m_plateIdx = _1.Index;
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_uiType = uIIntentCustom.GetStructParam<E_JieJinUIType>("E_JieJinUIType");
			m_plateIdx = uIIntentCustom.GetStructParam<int>("PlatIdx");
			m_huanShouType = uIIntentCustom.GetStructParam<HuanShouListUITask.E_HuanShouType>("E_HuanShouType");
			m_prefabIdx = uIIntentCustom.GetStructParam<int>("PrefabIdx");
		}
	}

	private void ResetPipeLineCtx()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("E_JieJinUIType", m_uiType);
			uIIntentCustom.SetParam("PlatIdx", m_plateIdx);
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}
}
