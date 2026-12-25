using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTalentTreeUITask(string p1) : UITask(p1)
{
	protected enum PipeLineStateMaskType
	{
		UpdateTalentTree,
		UpdateTalentPanel,
		TalentLevelUp
	}

	private int m_climbTowerGameId;

	private int m_curTalentNodeId;

	private Dictionary<int, List<int>> m_talentNodeLayerDic = new Dictionary<int, List<int>>();

	private List<int> m_curTalentList = new List<int>();

	private int m_curTalentId;

	private int m_nextTalentId;

	private XuanYuanSwordTalentTreeUIController m_mainCtrl;

	public static string ParamKey_ClimbTowerGameId = "ClimbTowerGameId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XuanYuanSwordTalentTreeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanGiftUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XuanYuanSwordTalentTreeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XuanYuanSwordTalentTreeUIController"),
			m_ctrlName = "XuanYuanSwordTalentTreeUIController"
		}
	};

	public static string TaskName = "XuanYuanSwordTalentTreeUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UITaskBase StartUITask(UIIntent p1, int p2)
	{
		if (!XuanYuanSwordTalentTreeUIUtil.CanEnterTalentTree(p2))
		{
			Debug.Log("XuanYuanSwordTalentTreeUITask.StartUITask can not enter");
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam(ParamKey_ClimbTowerGameId, p2);
		XuanYuanSwordTalentTreeUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as XuanYuanSwordTalentTreeUITask;
		if (obj == null)
		{
			Debug.LogError("XuanYuanSwordTalentTreeUITask.StartUITask start fail");
		}
		return obj;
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
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_levelUpButton", null);
			m_mainCtrl.EventOnTalentNodeItemClick -= OnTalentNodeItemButtonClick;
			m_mainCtrl.EventOnTalentIconClick -= OnTalentIconClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XuanYuanSwordTalentTreeUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_levelUpButton", OnTalentLevelUpButtonClick);
			m_mainCtrl.EventOnTalentNodeItemClick += OnTalentNodeItemButtonClick;
			m_mainCtrl.EventOnTalentIconClick += OnTalentIconClick;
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
			int num = int.MaxValue;
			m_talentNodeLayerDic.Clear();
			foreach (KeyValuePair<int, ConfigDataClimbTowerTalentTreeNodeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataClimbTowerTalentTreeNodeInfo())
			{
				if (!m_talentNodeLayerDic.ContainsKey(item.Value.UsedTalentPoints))
				{
					m_talentNodeLayerDic.set_Item(item.Value.UsedTalentPoints, new List<int>());
				}
				m_talentNodeLayerDic.get_Item(item.Value.UsedTalentPoints).Add(item.Value.ID);
				if (num > item.Value.UsedTalentPoints)
				{
					num = item.Value.UsedTalentPoints;
				}
			}
			if (m_talentNodeLayerDic.ContainsKey(num))
			{
				m_curTalentNodeId = m_talentNodeLayerDic.get_Item(num).get_Item(0);
			}
			else
			{
				m_curTalentNodeId = 0;
			}
		}
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.UpdateTalentPanel))
		{
			return;
		}
		ConfigDataClimbTowerTalentTreeNodeInfo configDataClimbTowerTalentTreeNodeInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentTreeNodeInfo(m_curTalentNodeId);
		if (configDataClimbTowerTalentTreeNodeInfo != null)
		{
			int num2 = 0;
			foreach (int talentID in configDataClimbTowerTalentTreeNodeInfo.TalentIDList)
			{
				ConfigDataClimbTowerTalentInfo configDataClimbTowerTalentInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentInfo(talentID);
				if (configDataClimbTowerTalentInfo != null && configDataClimbTowerTalentInfo.PreID == 0)
				{
					num2 = talentID;
					break;
				}
			}
			m_curTalentList.Clear();
			while (num2 > 0)
			{
				m_curTalentList.Add(num2);
				num2 = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentInfo(num2)?.NextID ?? 0;
			}
			m_nextTalentId = m_curTalentList.get_Item(0);
			m_curTalentId = 0;
			{
				foreach (int curTalent in m_curTalentList)
				{
					ConfigDataClimbTowerTalentInfo configDataClimbTowerTalentInfo2 = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentInfo(curTalent);
					if (m_playerContext.GamePlayer._0024TVd(curTalent))
					{
						m_curTalentId = curTalent;
						m_nextTalentId = configDataClimbTowerTalentInfo2.NextID;
					}
				}
				return;
			}
		}
		m_curTalentList.Clear();
		m_curTalentId = 0;
		m_nextTalentId = 0;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitTalentTree(m_talentNodeLayerDic);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.UpdateTalentTree))
		{
			m_mainCtrl.UpdateTalentTree(m_talentNodeLayerDic);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.UpdateTalentPanel))
		{
			m_mainCtrl.UpdateTalentPanel(m_curTalentNodeId, m_curTalentId, m_nextTalentId);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TalentLevelUp))
		{
			m_mainCtrl.ShowItemLevelUpAni(m_curTalentNodeId);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("XuanYuanSwordTalentTreeUITask.OnBackButtonClick");
		ReturnPrevUITask();
		Pause();
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("XuanYuanSwordTalentTreeUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_ClimbTowerTalent);
	}

	private void OnTalentNodeItemButtonClick(int p1)
	{
		Debug.Log("XuanYuanSwordTalentTreeUITask.OnTalentNodeItemButtonClick");
		m_curTalentNodeId = p1;
		EnablePipelineStateMask(PipeLineStateMaskType.UpdateTalentPanel);
		StartUpdatePipeLine();
	}

	private void OnTalentLevelUpButtonClick(UIControllerBase p1)
	{
		Debug.Log("XuanYuanSwordTalentTreeUITask.OnTalentLevelUpButtonClick");
		int p2 = 0;
		if (!m_playerContext.GamePlayer._0024QpD(m_nextTalentId, out p2))
		{
			return;
		}
		XuanYuanSwordTalentLevelUpNetTask xuanYuanSwordTalentLevelUpNetTask = new XuanYuanSwordTalentLevelUpNetTask(m_nextTalentId);
		xuanYuanSwordTalentLevelUpNetTask.EventOnStop += (Task task) =>
		{
			if (task is XuanYuanSwordTalentLevelUpNetTask xuanYuanSwordTalentLevelUpNetTask2)
			{
				if (xuanYuanSwordTalentLevelUpNetTask2.IsNetworkError)
				{
					Debug.LogError("XuanYuanSwordTalentTreeUITask.IsNetworkError");
				}
				else if (xuanYuanSwordTalentLevelUpNetTask2.Result == 0)
				{
					EnablePipelineStateMask(PipeLineStateMaskType.UpdateTalentPanel);
					EnablePipelineStateMask(PipeLineStateMaskType.UpdateTalentTree);
					EnablePipelineStateMask(PipeLineStateMaskType.TalentLevelUp);
					StartUpdatePipeLine();
				}
			}
		};
		xuanYuanSwordTalentLevelUpNetTask.Start();
	}

	private void OnTalentIconClick(GameObject p1)
	{
		Debug.Log("XuanYuanSwordTalentTreeUITask.OnTalentIconClick");
		CommonItemIconUIController.ShowDefaultItemClickDesc(ItemType.ItemType_Item, ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ClimbTowerTalentItemID), p1);
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_climbTowerGameId = uIIntentCustom.GetStructParam<int>(ParamKey_ClimbTowerGameId);
		}
		EnablePipelineStateMask(PipeLineStateMaskType.UpdateTalentPanel);
		EnablePipelineStateMask(PipeLineStateMaskType.UpdateTalentTree);
	}
}
