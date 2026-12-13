using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HuanShouListUITask(string _1) : UITask(typeof(HuanShouListUITask).Name)
{
	public enum E_HuanShouType
	{
		List,
		Save,
		Battle
	}

	private enum PipeLineStateMaskType
	{

	}

	private HuanShouListUIController m_mainCtrl;

	private List<ConfigDataSBSectHuanShouCrystalPlateInfo> m_platConf = new List<ConfigDataSBSectHuanShouCrystalPlateInfo>();

	private int m_selectPrefabIndex = -1;

	private E_HuanShouType m_uiType;

	private List<SBSectHuanShouPrefabInstance> m_prefabInstances = new List<SBSectHuanShouPrefabInstance>();

	private List<SBSectHuanShouCrystalPlanInfo> m_planInfos = new List<SBSectHuanShouCrystalPlanInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouListUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouCallPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouListUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouListUIController"),
			m_ctrlName = "HuanShouListUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouListUITask StartUITask(UIIntent _1, E_HuanShouType _1 = E_HuanShouType.List, Action _1 = null, int _1 = -1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HuanShouListUITask).Name);
		uIIntentReturnable.SetParam("E_HuanShouType", _1);
		uIIntentReturnable.SetParam("selectIndex", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as HuanShouListUITask;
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
			m_mainCtrl = m_uiCtrlArray[0] as HuanShouListUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnConfirmButtonClick);
			m_mainCtrl.SetButtonClickListener("m_chooseButton", OnChooseBtn);
			m_mainCtrl.SetButtonClickListener("m_paintButton", OnChgNameClick);
			m_mainCtrl.SetButtonClickListener("m_regroupButton", OnRegroupCb);
			m_mainCtrl.SetButtonClickListener("m_growButton", OnGrowCb);
			m_mainCtrl.SetButtonClickListener("m_rightButton", OnRightCb);
			m_mainCtrl.SetButtonClickListener("m_leftButton", OnLeftCb);
			m_mainCtrl.SetButtonClickListener("m_addGroup", OnAddCb);
			m_mainCtrl.SetButtonClickListener("m_checkButton", OnInfoCb);
			m_mainCtrl.SetButtonClickListener("m_switchButton", OnSwitchCb);
			m_mainCtrl.EventOnEmptyItemClick += MainCtrlOnEventOnEmptyItemClick;
			m_mainCtrl.EventOnplateClickl += MainCtrlOnEventOnplateClickl;
		}
		Singleton<EventManager>.Instance._0024MNb(EventID.HuanShou_ChgName, OnNameChg);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.HuanShou_PrefabChangeBase, OnHuanShouChg);
		Singleton<EventManager>.Instance._0024NNb<int, int>(EventID.HuanShou_PlateChooseChg, OnPlateChg);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnEmptyItemClick -= MainCtrlOnEventOnEmptyItemClick;
			m_mainCtrl.EventOnplateClickl -= MainCtrlOnEventOnplateClickl;
		}
		Singleton<EventManager>.Instance._0024pNb(EventID.HuanShou_ChgName, OnNameChg);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.HuanShou_PrefabChangeBase, OnHuanShouChg);
		Singleton<EventManager>.Instance._0024qNb<int, int>(EventID.HuanShou_PlateChooseChg, OnPlateChg);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		int curSeasonID = SBSectHomeUIUtil.GetCurSeasonID();
		Dictionary<int, ConfigDataSBSectHuanShouCrystalPlateInfo> allConfigDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalPlateInfo();
		m_platConf.Clear();
		foreach (KeyValuePair<int, ConfigDataSBSectHuanShouCrystalPlateInfo> item in allConfigDataSBSectHuanShouCrystalPlateInfo)
		{
			if (item.Value.SeasonId == curSeasonID)
			{
				m_platConf.Add(item.Value);
			}
		}
		m_prefabInstances.Clear();
		List<SBSectHuanShouPrefabInstance> list = GameStaticVar.gamePlayer._0024WXD();
		if (m_uiType == E_HuanShouType.List)
		{
			m_prefabInstances.AddRange(list);
		}
		else
		{
			foreach (SBSectHuanShouPrefabInstance item2 in list)
			{
				if (item2 != null && item2._0024zEc())
				{
					m_prefabInstances.Add(item2);
				}
			}
		}
		m_planInfos.Clear();
		List<SBSectHuanShouCrystalPlanInfo> list2 = GameStaticVar.gamePlayer._0024wXD();
		m_planInfos = list2.FindAll((SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo) => sBSectHuanShouCrystalPlanInfo?._0024vlb() ?? false);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdatePanel(m_uiType, m_prefabInstances, m_planInfos, m_selectPrefabIndex);
		m_selectPrefabIndex = -1;
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		if (m_uiType == E_HuanShouType.Battle)
		{
			ResetIntent();
			Pause();
			Singleton<EventManager>.Instance._0024RNb(EventID.HuanShou_CloseInBattle);
		}
		else if (HuanShouUtils.GetEmptyPlateNum() > 0)
		{
			MessageBox.Show(StringTableId.StringTableId_HuanShouTip13, Hide, null);
		}
		else
		{
			Hide();
		}
	}

	private void Hide()
	{
		ResetIntent();
		m_mainCtrl.CleanCache();
		Pause();
		ReturnPrevUITask();
	}

	private void MainCtrlOnEventOnplateClickl(SBSectHuanShouCrystalPlanInfo _1, int _1)
	{
		if (m_uiType == E_HuanShouType.Save)
		{
			return;
		}
		SBSectHuanShouPrefabInstance huanShouInfo = m_mainCtrl.m_curItem.m_huanShouInfo;
		int idx = m_mainCtrl.m_curItem.m_huanShouInfo._0024Ege();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			HuanShouJieJinUITask.StartUITask(m_currIntent, HuanShouJieJinUITask.E_JieJinUIType.JinPan, idx, m_uiType, huanShouInfo._0024YEc(), () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouJieJinUITask));
			});
			Pause();
		});
	}

	private void OnAddCb(UIControllerBase _1)
	{
		if (m_uiType == E_HuanShouType.Save)
		{
			return;
		}
		if (m_mainCtrl.HuanShouPrefabIns == null || m_mainCtrl.HuanShouPrefabIns._0024fge() == 0)
		{
			int num = ((m_mainCtrl.m_curItem.m_huanShouInfo._0024Ege() >= 0) ? m_mainCtrl.m_curItem.m_huanShouInfo._0024Ege() : 0);
			HuanShouJieJinPanChooseUITask.StartTask(m_currIntent, num);
			return;
		}
		SBSectHuanShouPrefabInstance huanShouInfo = m_mainCtrl.m_curItem.m_huanShouInfo;
		int idx = huanShouInfo._0024Ege();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			HuanShouJieJinUITask.StartUITask(m_currIntent, HuanShouJieJinUITask.E_JieJinUIType.JinPan, idx, m_uiType, huanShouInfo._0024YEc(), () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouJieJinUITask));
			});
			Pause();
		});
	}

	private void OnChgNameClick(UIControllerBase _1)
	{
		HuanShouChgNameUITask.StartUITask(m_currIntent, m_mainCtrl.HuanShouPrefabIns);
	}

	private void OnRegroupCb(UIControllerBase _1)
	{
		MessageBox.Show(StringTableId.StringTableId_HuanShouTip1, OnResetConfirm, null);
	}

	private void OnGrowCb(UIControllerBase _1)
	{
		HuanShouListHeadItemUIController curItem = m_mainCtrl.m_curItem;
		if (_1 == null || curItem.m_huanShouInfo == null)
		{
			Debug.LogError("In OnGrowCb, curCtrl error !!");
		}
		else
		{
			HuanShouGrowUpUITask.StartUITask(m_currIntent, curItem.m_huanShouInfo._0024ege());
		}
	}

	private void OnResetConfirm()
	{
		SectHuanShouPrefabClearNetTask sectHuanShouPrefabClearNetTask = new SectHuanShouPrefabClearNetTask(m_mainCtrl.m_curItem.m_index);
		sectHuanShouPrefabClearNetTask.EventOnStop += (Task task) =>
		{
			SectHuanShouPrefabClearNetTask sectHuanShouPrefabClearNetTask2 = task as SectHuanShouPrefabClearNetTask;
			if (sectHuanShouPrefabClearNetTask2.Result == 0)
			{
				m_mainCtrl.m_curItem = null;
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(sectHuanShouPrefabClearNetTask2.Result);
			}
		};
		sectHuanShouPrefabClearNetTask.Start();
	}

	private void OnChooseBtn(UIControllerBase _1)
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.HuanShou_SaveChoose, m_mainCtrl.m_curItem.m_huanShouInfo);
		Pause();
	}

	private void OnInfoCb(UIControllerBase _1)
	{
		HuanShouInfoUITask.StartUITask(m_currIntent, m_mainCtrl.m_curItem.m_huanShouInfo);
	}

	private void OnSwitchCb(UIControllerBase _1)
	{
		HuanShouInfoUITask.StartUITask(m_currIntent, m_mainCtrl.m_curItem.m_huanShouInfo._0024YEc());
	}

	private void OnLeftCb(UIControllerBase _1)
	{
		OnNextPlateChg(_1: false);
	}

	private void OnRightCb(UIControllerBase _1)
	{
		OnNextPlateChg(_1: true);
	}

	private void OnNextPlateChg(bool _1)
	{
		int num = m_mainCtrl.HuanShouPrefabIns._0024YEc();
		int planIdx = m_mainCtrl.HuanShouPrefabIns._0024Ege();
		int num2 = m_planInfos.FindIndex((SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo) => sBSectHuanShouCrystalPlanInfo.PlanIdx == planIdx);
		num2 = ((!_1) ? (--num2) : (++num2));
		if (num2 < 0 || num2 >= m_planInfos.Count)
		{
			Debug.LogError("On OnNextPlateChg get conf error !!");
			return;
		}
		int planIdx2 = m_planInfos.get_Item(num2).PlanIdx;
		ChgSelectPlate(planIdx2, num);
	}

	private void ChgSelectPlate(int _1, int _1)
	{
		SBSectHuanShouPrefabChangeCrystalPlanNetTask netTask = new SBSectHuanShouPrefabChangeCrystalPlanNetTask(_1, _1);
		netTask.EventOnStop += delegate
		{
			if (netTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(netTask.Result);
			}
			else
			{
				StartUpdatePipeLine();
			}
		};
		netTask.Start();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_uiType = uIIntentCustom.GetStructParam<E_HuanShouType>("E_HuanShouType");
			m_selectPrefabIndex = uIIntentCustom.GetStructParam<int>("selectIndex");
		}
	}

	private void ResetIntent()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("E_HuanShouType", E_HuanShouType.List);
			uIIntentCustom.SetParam("selectIndex", -1);
		}
	}

	private void OnNameChg()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnHuanShouChg(int _1)
	{
		if (State == TaskState.Running)
		{
			m_selectPrefabIndex = _1;
			StartUpdatePipeLine();
		}
	}

	private void ChgCryPlan(SBSectHuanShouPrefabInstance _1, int _1)
	{
		if (HuanShouUtils.GetValidPrefabLst().Count > 1)
		{
			Debug.LogError("~~ChgCryPlan, index is not zero!!!");
			return;
		}
		int prefabIdx = _1._0024YEc();
		SBSectHuanShouPrefabChangeCrystalPlanNetTask sBSectHuanShouPrefabChangeCrystalPlanNetTask = new SBSectHuanShouPrefabChangeCrystalPlanNetTask(_1._0024YEc(), HuanShouUtils.GetValidPlanIdx());
		_1._0024fge();
		sBSectHuanShouPrefabChangeCrystalPlanNetTask.EventOnStop += (Task task) =>
		{
			SBSectHuanShouPrefabChangeCrystalPlanNetTask sBSectHuanShouPrefabChangeCrystalPlanNetTask2 = task as SBSectHuanShouPrefabChangeCrystalPlanNetTask;
			if (sBSectHuanShouPrefabChangeCrystalPlanNetTask2.Result == 0)
			{
				HuanShouJieJinUITask.StartUITask(m_currIntent, HuanShouJieJinUITask.E_JieJinUIType.JinPan, 0, m_uiType, prefabIdx);
				Pause();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(sBSectHuanShouPrefabChangeCrystalPlanNetTask2.Result);
			}
		};
		sBSectHuanShouPrefabChangeCrystalPlanNetTask.Start();
	}

	private void OnPlateChg(int _1, int _1)
	{
		if (State == TaskState.Running)
		{
			ChgCryPlan(m_mainCtrl.HuanShouPrefabIns, _1);
		}
	}

	private void MainCtrlOnEventOnEmptyItemClick(SBSectHuanShouPrefabInstance _1, int _1)
	{
		HuanShouInfoUITask.StartUITask(m_currIntent, _1);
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
