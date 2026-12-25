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

public class HuanShouListUITask(string p1) : UITask(typeof(HuanShouListUITask).Name)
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

	public static HuanShouListUITask StartUITask(UIIntent p1, E_HuanShouType p2 = E_HuanShouType.List, Action p3 = null, int p4 = -1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(HuanShouListUITask).Name);
		uIIntentReturnable.SetParam("E_HuanShouType", p2);
		uIIntentReturnable.SetParam("selectIndex", p4);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) as HuanShouListUITask;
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
		Singleton<EventManager>.Instance._0024wob(EventID.HuanShou_ChgName, OnNameChg);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.HuanShou_PrefabChangeBase, OnHuanShouChg);
		Singleton<EventManager>.Instance._0024xob<int, int>(EventID.HuanShou_PlateChooseChg, OnPlateChg);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnEmptyItemClick -= MainCtrlOnEventOnEmptyItemClick;
			m_mainCtrl.EventOnplateClickl -= MainCtrlOnEventOnplateClickl;
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.HuanShou_ChgName, OnNameChg);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.HuanShou_PrefabChangeBase, OnHuanShouChg);
		Singleton<EventManager>.Instance._0024Zob<int, int>(EventID.HuanShou_PlateChooseChg, OnPlateChg);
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
		List<SBSectHuanShouPrefabInstance> list = GameStaticVar.gamePlayer._0024dEe();
		if (m_uiType == E_HuanShouType.List)
		{
			m_prefabInstances.AddRange(list);
		}
		else
		{
			foreach (SBSectHuanShouPrefabInstance item2 in list)
			{
				if (item2 != null && item2._0024Mic())
				{
					m_prefabInstances.Add(item2);
				}
			}
		}
		m_planInfos.Clear();
		List<SBSectHuanShouCrystalPlanInfo> list2 = GameStaticVar.gamePlayer._0024CEe();
		m_planInfos = list2.FindAll((SBSectHuanShouCrystalPlanInfo p1) => p1?._0024Emb() ?? false);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePanel(m_uiType, m_prefabInstances, m_planInfos, m_selectPrefabIndex);
		m_selectPrefabIndex = -1;
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		if (m_uiType == E_HuanShouType.Battle)
		{
			ResetIntent();
			Pause();
			Singleton<EventManager>.Instance._0024bOb(EventID.HuanShou_CloseInBattle);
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

	private void MainCtrlOnEventOnplateClickl(SBSectHuanShouCrystalPlanInfo p1, int p2)
	{
		if (m_uiType == E_HuanShouType.Save)
		{
			return;
		}
		SBSectHuanShouPrefabInstance huanShouInfo = m_mainCtrl.m_curItem.m_huanShouInfo;
		int idx = m_mainCtrl.m_curItem.m_huanShouInfo._0024FNe();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			HuanShouJieJinUITask.StartUITask(m_currIntent, HuanShouJieJinUITask.E_JieJinUIType.JinPan, idx, m_uiType, huanShouInfo._0024mic(), () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouJieJinUITask));
			});
			Pause();
		});
	}

	private void OnAddCb(UIControllerBase p1)
	{
		if (m_uiType == E_HuanShouType.Save)
		{
			return;
		}
		if (m_mainCtrl.HuanShouPrefabIns == null || m_mainCtrl.HuanShouPrefabIns._0024gNe() == 0)
		{
			int p2 = ((m_mainCtrl.m_curItem.m_huanShouInfo._0024FNe() >= 0) ? m_mainCtrl.m_curItem.m_huanShouInfo._0024FNe() : 0);
			HuanShouJieJinPanChooseUITask.StartTask(m_currIntent, p2);
			return;
		}
		SBSectHuanShouPrefabInstance huanShouInfo = m_mainCtrl.m_curItem.m_huanShouInfo;
		int idx = huanShouInfo._0024FNe();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			HuanShouJieJinUITask.StartUITask(m_currIntent, HuanShouJieJinUITask.E_JieJinUIType.JinPan, idx, m_uiType, huanShouInfo._0024mic(), () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouJieJinUITask));
			});
			Pause();
		});
	}

	private void OnChgNameClick(UIControllerBase p1)
	{
		HuanShouChgNameUITask.StartUITask(m_currIntent, m_mainCtrl.HuanShouPrefabIns);
	}

	private void OnRegroupCb(UIControllerBase p1)
	{
		MessageBox.Show(StringTableId.StringTableId_HuanShouTip1, OnResetConfirm, null);
	}

	private void OnGrowCb(UIControllerBase p1)
	{
		HuanShouListHeadItemUIController curItem = m_mainCtrl.m_curItem;
		if (p1 == null || curItem.m_huanShouInfo == null)
		{
			Debug.LogError("In OnGrowCb, curCtrl error !!");
		}
		else
		{
			HuanShouGrowUpUITask.StartUITask(m_currIntent, curItem.m_huanShouInfo._0024fNe());
		}
	}

	private void OnResetConfirm()
	{
		SectHuanShouPrefabClearNetTask sectHuanShouPrefabClearNetTask = new SectHuanShouPrefabClearNetTask(m_mainCtrl.m_curItem.m_index);
		sectHuanShouPrefabClearNetTask.EventOnStop += (Task p1) =>
		{
			SectHuanShouPrefabClearNetTask sectHuanShouPrefabClearNetTask2 = p1 as SectHuanShouPrefabClearNetTask;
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

	private void OnChooseBtn(UIControllerBase p1)
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.HuanShou_SaveChoose, m_mainCtrl.m_curItem.m_huanShouInfo);
		Pause();
	}

	private void OnInfoCb(UIControllerBase p1)
	{
		HuanShouInfoUITask.StartUITask(m_currIntent, m_mainCtrl.m_curItem.m_huanShouInfo);
	}

	private void OnSwitchCb(UIControllerBase p1)
	{
		HuanShouInfoUITask.StartUITask(m_currIntent, m_mainCtrl.m_curItem.m_huanShouInfo._0024mic());
	}

	private void OnLeftCb(UIControllerBase p1)
	{
		OnNextPlateChg(p1: false);
	}

	private void OnRightCb(UIControllerBase p1)
	{
		OnNextPlateChg(p1: true);
	}

	private void OnNextPlateChg(bool p1)
	{
		int p2 = m_mainCtrl.HuanShouPrefabIns._0024mic();
		int planIdx = m_mainCtrl.HuanShouPrefabIns._0024FNe();
		int num = m_planInfos.FindIndex((SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo) => sBSectHuanShouCrystalPlanInfo.PlanIdx == planIdx);
		num = ((!p1) ? (--num) : (++num));
		if (num < 0 || num >= m_planInfos.Count)
		{
			Debug.LogError("On OnNextPlateChg get conf error !!");
			return;
		}
		int planIdx2 = m_planInfos.get_Item(num).PlanIdx;
		ChgSelectPlate(planIdx2, p2);
	}

	private void ChgSelectPlate(int p1, int p2)
	{
		SBSectHuanShouPrefabChangeCrystalPlanNetTask netTask = new SBSectHuanShouPrefabChangeCrystalPlanNetTask(p2, p1);
		netTask.EventOnStop += (Task task) =>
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

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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

	private void OnHuanShouChg(int p1)
	{
		if (State == TaskState.Running)
		{
			m_selectPrefabIndex = p1;
			StartUpdatePipeLine();
		}
	}

	private void ChgCryPlan(SBSectHuanShouPrefabInstance p1, int p2)
	{
		if (HuanShouUtils.GetValidPrefabLst().Count > 1)
		{
			Debug.LogError("~~ChgCryPlan, index is not zero!!!");
			return;
		}
		int prefabIdx = p1._0024mic();
		SBSectHuanShouPrefabChangeCrystalPlanNetTask sBSectHuanShouPrefabChangeCrystalPlanNetTask = new SBSectHuanShouPrefabChangeCrystalPlanNetTask(p1._0024mic(), HuanShouUtils.GetValidPlanIdx());
		p1._0024gNe();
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

	private void OnPlateChg(int p1, int p2)
	{
		if (State == TaskState.Running)
		{
			ChgCryPlan(m_mainCtrl.HuanShouPrefabIns, p1);
		}
	}

	private void MainCtrlOnEventOnEmptyItemClick(SBSectHuanShouPrefabInstance p1, int p2)
	{
		HuanShouInfoUITask.StartUITask(m_currIntent, p2);
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}
}
