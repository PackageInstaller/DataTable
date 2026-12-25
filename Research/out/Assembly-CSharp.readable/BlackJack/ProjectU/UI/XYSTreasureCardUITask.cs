using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class XYSTreasureCardUITask(string p1) : UITask(typeof(XYSTreasureCardUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		TabItemInit,
		TabItemChange,
		TabItemLocation
	}

	private new ProjectUPlayerContext m_playerContext;

	private XYSTreasureCardUIController m_mainController;

	private TreasureToggleType m_currentToggleType;

	public XYSTreasureItem m_currentTreasureItem;

	private readonly List<XYSTreasureItem> m_showTreasureItemList = new List<XYSTreasureItem>();

	private bool m_isSortBtnUp;

	private readonly List<string> m_treasureIconResList = new List<string>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XYSTreasureCardUILayer",
			m_layerResPath = ConstDefine.m_XYSTreasureCardUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XYSTreasureCardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XYSTreasureCardUIController"),
			m_ctrlName = "XYSTreasureCardUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static XYSTreasureCardUITask StartUITask(UIIntentReturnable p1, Action p2 = null)
	{
		if (!(UIManager.Instance.StartUITask(p1, p2: true, p3: false, p2) is XYSTreasureCardUITask result))
		{
			Debug.LogError("start XYSTreasureCardUITask Error!");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemInit) && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemChange))
		{
			return IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemLocation);
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemInit) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemChange) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemLocation))
		{
			InitTreasureCache();
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemInit) && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemChange))
		{
			return IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemLocation);
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_treasureIconResList.Clear();
		foreach (XYSTreasureItem showTreasureItem in m_showTreasureItemList)
		{
			if (showTreasureItem.m_treasureConfig == null)
			{
				int treasureItemConfigId = showTreasureItem.m_treasureItemConfigId;
				Debug.LogError("法宝图鉴配置为空：" + treasureItemConfigId);
			}
			else
			{
				m_treasureIconResList.Add(showTreasureItem.m_treasureConfig.Icon);
			}
		}
		return m_treasureIconResList;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void UpdateView()
	{
		m_mainController.UpdateView(m_currentToggleType, m_showTreasureItemList, m_isSortBtnUp, m_currentTreasureItem);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemChange))
		{
			m_mainController.ResetScrollViewToTop();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		m_currentToggleType = TreasureToggleType.AllTreasure;
		m_isSortBtnUp = false;
		m_currPipeLineCtx.AddUpdateMask(0);
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainController = m_uiCtrlArray[0] as XYSTreasureCardUIController;
			if (m_mainController == null)
			{
				Debug.LogError("XYSTreasureCardUIController is Null!");
				return;
			}
			m_mainController.m_treasureCardUITask = this;
			RegisterListener();
			_ = ConfigDataLoader.Instance.GetAllConfigDataClimbTowerTreasureCardInfo().Count;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		UnRegisterListener();
	}

	private void RegisterListener()
	{
		m_mainController.SetButtonClickListener("m_backButton", OnBackButtonClick);
		m_mainController.SetButtonClickListener("m_orderButton", OnOrderButtonClick);
		m_mainController.SetButtonClickListener("m_explainButton", OnExplainButtonClick);
		m_mainController.SetToggleValueChangedListener("m_allTreasureToggle", (UIControllerBase p1, bool p2) =>
		{
			OnToggleClick(TreasureToggleType.AllTreasure, p2);
		});
		m_mainController.SetToggleValueChangedListener("m_ownedTreasureToggle", (UIControllerBase p1, bool p2) =>
		{
			OnToggleClick(TreasureToggleType.OwnedTreasure, p2);
		});
		m_mainController.SetToggleValueChangedListener("m_unOwnTreasureToggle", (UIControllerBase p1, bool p2) =>
		{
			OnToggleClick(TreasureToggleType.UnOwnTreasure, p2);
		});
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void UnRegisterListener()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.TabItemChange);
			StartUpdatePipeLine();
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			OnBackBtnClickInternal();
		});
	}

	private void OnOrderButtonClick(UIControllerBase p1)
	{
		m_isSortBtnUp = !m_isSortBtnUp;
		m_currentTreasureItem = default;
		StartUpdatePipeLine();
		if (m_isSortBtnUp)
		{
			PlayUIProcess(m_mainController.CreateOrderBtnUpUIProcess());
		}
		else
		{
			PlayUIProcess(m_mainController.CreateOrderBtnDownUIProcess());
		}
	}

	private void OnExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_ClimbTowerHeadbook);
	}

	private void OnToggleClick(TreasureToggleType p1, bool p2)
	{
		if (p2 && p1 != m_currentToggleType)
		{
			m_currentToggleType = p1;
			m_currentTreasureItem = default;
			EnablePipelineStateMask(PipeLineStateMaskType.TabItemChange);
			StartUpdatePipeLine();
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}

	private void InitTreasureCache()
	{
		m_showTreasureItemList.Clear();
		Dictionary<int, ConfigDataClimbTowerTreasureCardInfo> allConfigDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetAllConfigDataClimbTowerTreasureCardInfo();
		switch (m_currentToggleType)
		{
		case TreasureToggleType.AllTreasure:
		{
			foreach (ConfigDataClimbTowerTreasureCardInfo value in allConfigDataClimbTowerTreasureCardInfo.Values)
			{
				if (CheckIsThisActivityTreasureCard(value.ID))
				{
					bool p = m_playerContext.GamePlayer._0024gpD(value.ID);
					m_showTreasureItemList.Add(new XYSTreasureItem(value.ID, p));
				}
			}
			break;
		}
		case TreasureToggleType.OwnedTreasure:
		{
			foreach (int item in m_playerContext.GamePlayer._0024FpD())
			{
				if (CheckIsThisActivityTreasureCard(item))
				{
					m_showTreasureItemList.Add(new XYSTreasureItem(item, p2: true));
				}
			}
			break;
		}
		case TreasureToggleType.UnOwnTreasure:
		{
			foreach (int key in allConfigDataClimbTowerTreasureCardInfo.Keys)
			{
				if (CheckIsThisActivityTreasureCard(key) && !m_playerContext.GamePlayer._0024gpD(key))
				{
					m_showTreasureItemList.Add(new XYSTreasureItem(key, p2: false));
				}
			}
			break;
		}
		}
	}

	private bool CheckIsThisActivityTreasureCard(int p1)
	{
		int towerId = XuanYuanSwordTowerClimbData.Instance.TowerId;
		ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(p1);
		if (configDataClimbTowerTreasureCardInfo == null)
		{
			return false;
		}
		return configDataClimbTowerTreasureCardInfo.ActivityId == towerId;
	}

	private void OnBackBtnClickInternal()
	{
		m_showTreasureItemList.Clear();
		m_currentToggleType = TreasureToggleType.AllTreasure;
		m_currentTreasureItem = default;
		m_mainController.Clear();
		m_treasureIconResList.Clear();
		Pause();
		ReturnPrevUITask();
	}
}
