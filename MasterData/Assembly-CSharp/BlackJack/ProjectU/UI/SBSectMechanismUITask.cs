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

public class SBSectMechanismUITask(string _1) : UITask(_1)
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

	public static SBSectMechanismUITask StartUITask(UIIntent _1)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_SelfBuildSectOrgan, out _2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SelfBuildSectOrgan);
			return null;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SBSectMechanism, _1: false))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectMechanismUITask).Name);
		uIIntentReturnable.TargetMode = "Organ";
		SBSectMechanismUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as SBSectMechanismUITask;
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

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
				m_organIdList.Sort((int num, int num2) =>
				{
					bool flag = SBSectMechanismUIUtil.IsOrganUnlock(num);
					bool flag2 = SBSectMechanismUIUtil.IsOrganUnlock(num2);
					return (flag ^ flag2) ? ((!flag) ? 1 : (-1)) : (num - num2);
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
					if (GameStaticVar.gamePlayer._0024KXD(value3.ID) != SBSectOrganSurgeryState.SBSectOrganSurgeryState_Hide)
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
					m_organSurgeryCategoryDic.get_Item(key).Sort((int num, int num2) =>
					{
						SBSectOrganSurgeryState sBSectOrganSurgeryState = GameStaticVar.gamePlayer._0024KXD(num);
						SBSectOrganSurgeryState sBSectOrganSurgeryState2 = GameStaticVar.gamePlayer._0024KXD(num2);
						return (sBSectOrganSurgeryState != sBSectOrganSurgeryState2) ? (sBSectOrganSurgeryState2 - sBSectOrganSurgeryState) : (num - num2);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true, m_currMode));
		}
	}

	protected override void OnTick()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateWheel();
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectMechanismUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnOrganSurgeryTabClick(UIControllerBase _1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganSurgeryTabClick");
		SwitchMode("OrganSurgery");
	}

	private void OnOrganTabClick(UIControllerBase _1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganTabClick");
		SwitchMode("Organ");
	}

	private void OnOrganItemClick(int _1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganItemClick");
		if (_1 != m_selectedOrganId)
		{
			m_selectedOrganId = _1;
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshPanel);
			StartUpdatePipeLine();
		}
	}

	private void OnOrganLevelUpButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganLevelUpButtonClick");
		ConfigDataSelfBuildSectOrganLevelInfo preOrganLevelConfig = SelfBuildSectHelper._0024Tlb(m_selectedOrganId, SBSectMechanismUIUtil.GetOrganLevel(m_selectedOrganId));
		SBSectMechanismOrganUpgradeNetTask sBSectMechanismOrganUpgradeNetTask = new SBSectMechanismOrganUpgradeNetTask(m_selectedOrganId);
		sBSectMechanismOrganUpgradeNetTask.EventOnStop += (Task task) =>
		{
			if (task is SBSectMechanismOrganUpgradeNetTask { Result: 0 })
			{
				ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024Tlb(m_selectedOrganId, SBSectMechanismUIUtil.GetOrganLevel(m_selectedOrganId));
				SBSectMechanismOrganLevelUpResultUITask.StartUITask(m_currIntent, configDataSelfBuildSectOrganLevelInfo?.ID ?? 0, (preOrganLevelConfig != null) ? preOrganLevelConfig.ID : 0);
				EnablePipelineStateMask(PipeLineStateMaskType.RefreshPanel);
				StartUpdatePipeLine();
			}
		};
		sBSectMechanismOrganUpgradeNetTask.Start();
	}

	private void OnOrganItemFeaturePreviewButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganItemFeaturePreviewButtonClick");
		SBSectMechanismOrganPreviewUITask.StartUITask(m_currIntent, m_selectedOrganId);
	}

	private void OnOrganSurgeryItemClick(int _1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganSurgeryItemClick");
		SBSectMechanismOrganSurgeryDetailUITask.StartUITask(m_currIntent, _1);
	}

	private void OnOrganSkillItemClick(int _1, SkillTypeEnum _1)
	{
		Debug.Log("SBSectMechanismUITask.OnOrganSkillItemClick");
		SBSectMechanismOrganSkillUITask.StartUITask(m_currIntent, m_selectedOrganId, _1, _1);
	}

	private void OnSkillDetailLinkClick(string _1, string _1)
	{
		Debug.Log("SBSectMechanismUITask.OnSkillDetailLinkClick");
		SBSectMechanismUIUtil.ShowSkillDescLink(_1, _1, m_mainCtrl.gameObject);
	}

	private void OnCostItemClick(int _1, GameObject _1)
	{
		Debug.Log("SBSectMechanismUITask.OnCostItemClick");
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(configDataItemInfo.ItemType, configDataItemInfo.ID, _1);
		}
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectMechanismUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectOrgan);
	}

	private void OnOrganSurgeryLearnAck(int _1, int _1)
	{
		if (_1 == 0 && State == TaskState.Running && !m_currPipeLineCtx.m_isRuning && m_currMode == "OrganSurgery")
		{
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshPanel);
			StartUpdatePipeLine();
		}
	}

	private void TriggerWheel(Vector2 _1)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.TriggerWheelGroup((m_currMode == "OrganSurgery") ? m_organSurgeryPanelCtrl.m_scrollRect.velocity : m_organPanelCtrl.m_scrollRect.velocity);
		}
	}

	private void SwitchMode(string _1)
	{
		if (!(m_currMode == _1))
		{
			m_currMode = _1;
			m_currIntent.TargetMode = m_currMode;
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnSBSectOrganSurgeryStudyAck += OnOrganSurgeryLearnAck;
	}

	private void UnRegisterNetEvent()
	{
		m_playerContext.EventOnSBSectOrganSurgeryStudyAck -= OnOrganSurgeryLearnAck;
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}
}
