using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismUITask(string p1) : UITask(p1)
{
	protected enum PipeLineStateMaskType
	{
		SwitchMode,
		RefreshPanel
	}

	private int m_unlockOrganCount;

	private int m_maxOrganCount;

	private HashSet<int> m_costItemIdSet = new HashSet<int>();

	private Dictionary<int, int> m_organSkillUnlockInfo = new Dictionary<int, int>();

	private Dictionary<int, List<int>> m_organSurgeryCategoryDic = new Dictionary<int, List<int>>();

	private List<int> m_organIdList = new List<int>();

	private int m_selectedOrganId;

	private SBSectMechanismUIController m_mainCtrl;

	private SBSectMechanismOrganUIController m_organPanelCtrl;

	private SBSectMechanismOrganSurgeryUIController m_organSurgeryPanelCtrl;

	public const string m_organSurgeryModeName = "OrganSurgery";

	public const string m_organModeName = "Organ";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectMechanismUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/OrganListUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectMechanismUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectMechanismUIController"),
			m_ctrlName = "SBSectMechanismUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectMechanismUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectMechanismOrganUIController"),
			m_ctrlName = "SBSectMechanismOrganUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectMechanismUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectMechanismOrganSurgeryUIController"),
			m_ctrlName = "SBSectMechanismOrganSurgeryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectMechanismUITask StartUITask(UIIntent p1)
	{
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_SelfBuildSectOrgan, out p2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SelfBuildSectOrgan);
			return null;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SBSectMechanism, p2: false))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SBSectMechanismUITask).Name);
		uIIntentReturnable.TargetMode = "Organ";
		SBSectMechanismUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as SBSectMechanismUITask;
		if (obj == null)
		{
			Debug.LogError("start SBSectMechanismUITask failed.");
		}
		return obj;
	}

	public override void InitlizeBeforeManagerStartIt()
	{
		base.InitlizeBeforeManagerStartIt();
		RegisterModesDefine("OrganSurgery", "Organ");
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
			m_mainCtrl.SetButtonClickListener("m_organSurgeryTabButton", null);
			m_mainCtrl.SetButtonClickListener("m_organTabButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.EventOnCostItemClick -= OnCostItemClick;
		}
		if (m_organPanelCtrl != null)
		{
			m_organPanelCtrl.SetButtonClickListener("m_levelUpButton", null);
			m_organPanelCtrl.SetButtonClickListener("m_featurePreviewButton", null);
			m_organPanelCtrl.EventOnOrganItemClick -= OnOrganItemClick;
			m_organPanelCtrl.EventOnOrganSkillItemClick -= OnOrganSkillItemClick;
			m_organPanelCtrl.m_scrollRect.onValueChanged.RemoveListener(TriggerWheel);
			m_organPanelCtrl.EventOnContentLinkTextClick -= OnSkillDetailLinkClick;
			m_organPanelCtrl.EventOnRequestItemClick -= OnCostItemClick;
		}
		if (m_organSurgeryPanelCtrl != null)
		{
			m_organSurgeryPanelCtrl.EventOnOrganSurgeryItemClick -= OnOrganSurgeryItemClick;
			m_organSurgeryPanelCtrl.m_scrollRect.onValueChanged.RemoveListener(TriggerWheel);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SBSectMechanismUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_organSurgeryTabButton", OnOrganSurgeryTabClick);
			m_mainCtrl.SetButtonClickListener("m_organTabButton", OnOrganTabClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.EventOnCostItemClick += OnCostItemClick;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_organPanelCtrl = m_uiCtrlArray[1] as SBSectMechanismOrganUIController;
		}
		if (m_organPanelCtrl != null)
		{
			m_organPanelCtrl.SetButtonClickListener("m_levelUpButton", OnOrganLevelUpButtonClick);
			m_organPanelCtrl.SetButtonClickListener("m_featurePreviewButton", OnOrganItemFeaturePreviewButtonClick);
			m_organPanelCtrl.EventOnOrganItemClick += OnOrganItemClick;
			m_organPanelCtrl.EventOnOrganSkillItemClick += OnOrganSkillItemClick;
			m_organPanelCtrl.m_scrollRect.onValueChanged.AddListener(TriggerWheel);
			m_organPanelCtrl.EventOnContentLinkTextClick += OnSkillDetailLinkClick;
			m_organPanelCtrl.EventOnRequestItemClick += OnCostItemClick;
		}
		if (m_uiCtrlArray.Length > 2)
		{
			m_organSurgeryPanelCtrl = m_uiCtrlArray[2] as SBSectMechanismOrganSurgeryUIController;
		}
		if (m_organSurgeryPanelCtrl != null)
		{
			m_organSurgeryPanelCtrl.EventOnOrganSurgeryItemClick += OnOrganSurgeryItemClick;
			m_organSurgeryPanelCtrl.m_scrollRect.onValueChanged.AddListener(TriggerWheel);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_maxOrganCount = ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganInfo().Keys.Count;
			m_costItemIdSet.Clear();
			foreach (ConfigDataSelfBuildSectOrganSurgeryInfo value in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganSurgeryInfo().Values)
			{
				foreach (ItemInfo item in value.StudyCost)
				{
					m_costItemIdSet.Add(item.ItemId);
				}
			}
			foreach (ConfigDataSelfBuildSectOrganLevelInfo value2 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganLevelInfo().Values)
			{
				foreach (ItemInfo item2 in value2.UpgradationCost)
				{
					m_costItemIdSet.Add(item2.ItemId);
				}
			}
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchMode) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshPanel))
		{
			if (m_currMode == "Organ")
			{
				m_organIdList.Clear();
				m_organIdList.AddRange(ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganInfo().Keys);
				m_organIdList.Sort((int p1, int p2) =>
				{
					bool flag = SBSectMechanismUIUtil.IsOrganUnlock(p1);
					bool flag2 = SBSectMechanismUIUtil.IsOrganUnlock(p2);
					return (flag ^ flag2) ? ((!flag) ? 1 : (-1)) : (p1 - p2);
				});
				if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshPanel) || !m_organIdList.Contains(m_selectedOrganId))
				{
					m_selectedOrganId = m_organIdList.get_Item(0);
				}
				m_organSkillUnlockInfo.Clear();
				foreach (ConfigDataSelfBuildSectOrganLevelInfo organLevelConfig in SBSectMechanismUIUtil.GetOrganLevelConfigList(m_selectedOrganId))
				{
					foreach (int skillId in organLevelConfig.SkillIdList)
					{
						if (!m_organSkillUnlockInfo.ContainsKey(skillId))
						{
							m_organSkillUnlockInfo.set_Item(skillId, organLevelConfig.OrganLevel);
						}
					}
				}
			}
			else if (m_currMode == "OrganSurgery")
			{
				m_organSurgeryCategoryDic.Clear();
				foreach (ConfigDataSelfBuildSectOrganSurgeryInfo value3 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganSurgeryInfo().Values)
				{
					if (GameStaticVar.gamePlayer._0024ree(value3.ID) != SBSectOrganSurgeryState.SBSectOrganSurgeryState_Hide)
					{
						if (!m_organSurgeryCategoryDic.ContainsKey(value3.CategoryID))
						{
							m_organSurgeryCategoryDic.set_Item(value3.CategoryID, new List<int>());
						}
						m_organSurgeryCategoryDic.get_Item(value3.CategoryID).Add(value3.ID);
					}
				}
				foreach (int key in m_organSurgeryCategoryDic.Keys)
				{
					m_organSurgeryCategoryDic.get_Item(key).Sort((int p1, int p2) =>
					{
						SBSectOrganSurgeryState sBSectOrganSurgeryState = GameStaticVar.gamePlayer._0024ree(p1);
						SBSectOrganSurgeryState sBSectOrganSurgeryState2 = GameStaticVar.gamePlayer._0024ree(p2);
						return (sBSectOrganSurgeryState != sBSectOrganSurgeryState2) ? (sBSectOrganSurgeryState2 - sBSectOrganSurgeryState) : (p1 - p2);
					});
				}
			}
		}
		m_unlockOrganCount = 0;
		foreach (ConfigDataSelfBuildSectOrganInfo value4 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganInfo().Values)
		{
			if (SBSectMechanismUIUtil.IsOrganUnlock(value4.ID))
			{
				m_unlockOrganCount++;
			}
		}
	}

	protected override void UpdateView()
	{
		SBSectMechanismUIUtil.UpdateRedPoint();
		m_mainCtrl.UpdatePanelInfo(m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume, m_currMode, m_unlockOrganCount, m_maxOrganCount, m_costItemIdSet);
		switch (m_currMode)
		{
		case "Organ":
			m_organPanelCtrl.UpdatePanel(m_selectedOrganId, m_organIdList, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchMode), m_organSkillUnlockInfo);
			break;
		case "OrganSurgery":
			m_organSurgeryPanelCtrl.UpdatePanel(m_organSurgeryCategoryDic);
			break;
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true, m_currMode));
		}
	}

	protected override void OnTick()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateWheel();
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("SBSectMechanismUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnOrganSurgeryTabClick(UIControllerBase p1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganSurgeryTabClick");
		SwitchMode("OrganSurgery");
	}

	private void OnOrganTabClick(UIControllerBase p1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganTabClick");
		SwitchMode("Organ");
	}

	private void OnOrganItemClick(int p1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganItemClick");
		if (p1 != m_selectedOrganId)
		{
			m_selectedOrganId = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshPanel);
			StartUpdatePipeLine();
		}
	}

	private void OnOrganLevelUpButtonClick(UIControllerBase p1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganLevelUpButtonClick");
		ConfigDataSelfBuildSectOrganLevelInfo preOrganLevelConfig = SelfBuildSectHelper._0024dmb(m_selectedOrganId, SBSectMechanismUIUtil.GetOrganLevel(m_selectedOrganId));
		SBSectMechanismOrganUpgradeNetTask sBSectMechanismOrganUpgradeNetTask = new SBSectMechanismOrganUpgradeNetTask(m_selectedOrganId);
		sBSectMechanismOrganUpgradeNetTask.EventOnStop += (Task task) =>
		{
			if (task is SBSectMechanismOrganUpgradeNetTask { Result: 0 })
			{
				ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024dmb(m_selectedOrganId, SBSectMechanismUIUtil.GetOrganLevel(m_selectedOrganId));
				SBSectMechanismOrganLevelUpResultUITask.StartUITask(m_currIntent, configDataSelfBuildSectOrganLevelInfo?.ID ?? 0, (preOrganLevelConfig != null) ? preOrganLevelConfig.ID : 0);
				EnablePipelineStateMask(PipeLineStateMaskType.RefreshPanel);
				StartUpdatePipeLine();
			}
		};
		sBSectMechanismOrganUpgradeNetTask.Start();
	}

	private void OnOrganItemFeaturePreviewButtonClick(UIControllerBase p1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganItemFeaturePreviewButtonClick");
		SBSectMechanismOrganPreviewUITask.StartUITask(m_currIntent, m_selectedOrganId);
	}

	private void OnOrganSurgeryItemClick(int p1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganSurgeryItemClick");
		SBSectMechanismOrganSurgeryDetailUITask.StartUITask(m_currIntent, p1);
	}

	private void OnOrganSkillItemClick(int p1, SkillTypeEnum p2)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganSkillItemClick");
		SBSectMechanismOrganSkillUITask.StartUITask(m_currIntent, m_selectedOrganId, p1, p2);
	}

	private void OnSkillDetailLinkClick(string p1, string p2)
	{
		Debug.Log("SBSectMechanismUITask.OnSkillDetailLinkClick");
		SBSectMechanismUIUtil.ShowSkillDescLink(p1, p2, m_mainCtrl.gameObject);
	}

	private void OnCostItemClick(int p1, GameObject p2)
	{
		Debug.Log("SBSectMechanismUITask.OnCostItemClick");
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo != null)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(configDataItemInfo.ItemType, configDataItemInfo.ID, p2);
		}
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("SBSectMechanismUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectOrgan);
	}

	private void OnOrganSurgeryLearnAck(int p1, int p2)
	{
		if (p1 == 0 && State == TaskState.Running && !m_currPipeLineCtx.m_isRuning && m_currMode == "OrganSurgery")
		{
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshPanel);
			StartUpdatePipeLine();
		}
	}

	private void TriggerWheel(Vector2 p1)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.TriggerWheelGroup((m_currMode == "OrganSurgery") ? m_organSurgeryPanelCtrl.m_scrollRect.velocity : m_organPanelCtrl.m_scrollRect.velocity);
		}
	}

	private void SwitchMode(string p1)
	{
		if (!(m_currMode == p1))
		{
			m_currMode = p1;
			m_currIntent.TargetMode = m_currMode;
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnSBSectOrganSurgeryStudyAck += OnOrganSurgeryLearnAck;
	}

	private void UnRegisterNetEvent()
	{
		m_playerContext.EventOnSBSectOrganSurgeryStudyAck -= OnOrganSurgeryLearnAck;
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
