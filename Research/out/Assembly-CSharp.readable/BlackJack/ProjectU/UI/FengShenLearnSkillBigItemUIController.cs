using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FengShenLearnSkillBigItemUIController : UIControllerBase
{
	private int m_itemNum;

	private GameObjectPool<FengShenLearnSkillItemUIController> m_itemPool = new GameObjectPool<FengShenLearnSkillItemUIController>();

	private GameObject m_skillItemPrefab;

	[AutoBind("./Line1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_linelCtrl;

	[AutoBind("./Line2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_line2Ctrl;

	[AutoBind("./Line3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_line3Ctrl;

	[AutoBind("./Line4", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_line4Ctrl;

	[AutoBind("./Line12", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_line12Ctrl;

	[AutoBind("./Line34", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_line34Ctrl;

	[AutoBind("./IconDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_item1Ctrl;

	[AutoBind("./IconDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_item2Ctrl;

	[AutoBind("./IconDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_item3Ctrl;

	[AutoBind("./IconDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_item4Ctrl;

	[AutoBind("./CentreDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_item12Ctrl;

	[AutoBind("./CentreDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_item34Ctrl;

	[AutoBind("./CentreBig", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemBigCtrl;

	public event Action<int, int> EventOnNodeClick;

	public void Init(GameObject p1)
	{
		m_skillItemPrefab = p1;
		m_itemPool.Setup(m_skillItemPrefab, gameObject);
	}

	public void UpdateBigItem(int p1, int p2)
	{
		m_itemNum = 0;
		UpdateItem(m_item1Ctrl, p1, p2, 1);
		UpdateItem(m_item2Ctrl, p1, p2, 2);
		UpdateItem(m_item3Ctrl, p1, p2, 3);
		UpdateItem(m_item4Ctrl, p1, p2, 4);
		UpdateItem(m_item12Ctrl, p1, p2, 12);
		UpdateItem(m_item34Ctrl, p1, p2, 34);
		UpdateItem(m_itemBigCtrl, p1, p2, 1234);
		m_itemPool.DeactiveFrom(m_itemNum);
		UpdateLine(p1, p2);
	}

	public void UpdateItemSelectState(int p1)
	{
		List<FengShenLearnSkillItemUIController> list = m_itemPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).UpdateItemSelectState(p1);
		}
	}

	public void PlayActiveState(int p1)
	{
		List<FengShenLearnSkillItemUIController> list = m_itemPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).PlayActiveState(p1);
		}
	}

	private void UpdateItem(Transform p1, int p2, int p3, int p4)
	{
		int nodeId = GetNodeId(p2, p3, p4);
		if (nodeId > 0)
		{
			p1.SetActiveSafely(p2: true);
			Transform transform = p1.transform.Find("IconItem");
			FengShenLearnSkillItemUIController fengShenLearnSkillItemUIController = m_itemPool.Refresh(m_itemNum, out var p5, transform.gameObject);
			if (p5)
			{
				fengShenLearnSkillItemUIController.EventOnClick += OnItemClick;
			}
			fengShenLearnSkillItemUIController.UpdateItem(nodeId, p2);
		}
		m_itemNum += ((nodeId > 0) ? 1 : 0);
	}

	private void UpdateLine(int p1, int p2)
	{
		int nodeId = GetNodeId(p1, p2, 1);
		int nodeId2 = GetNodeId(p1, p2, 2);
		int nodeId3 = GetNodeId(p1, p2, 3);
		int nodeId4 = GetNodeId(p1, p2, 4);
		int nodeId5 = GetNodeId(p1, p2, 12);
		int nodeId6 = GetNodeId(p1, p2, 34);
		int nodeId7 = GetNodeId(p1, p2, 1234);
		int p3 = p2 + 1;
		int nodeId8 = GetNodeId(p1, p3, 1);
		int nodeId9 = GetNodeId(p1, p3, 2);
		int nodeId10 = GetNodeId(p1, p3, 3);
		int nodeId11 = GetNodeId(p1, p3, 4);
		int nodeId12 = GetNodeId(p1, p3, 12);
		int nodeId13 = GetNodeId(p1, p3, 34);
		int nodeId14 = GetNodeId(p1, p3, 1234);
		if (nodeId > 0 || nodeId8 > 0)
		{
			bool flag = FengShenGameUtil.IsLearnedPracticeNode(nodeId8) || FengShenGameUtil.IsLearnedPracticeNode(nodeId12) || FengShenGameUtil.IsLearnedPracticeNode(nodeId14);
			m_linelCtrl.SetToUIStateExtra(flag ? "Light" : "Normal");
		}
		if (nodeId2 > 0 || nodeId9 > 0)
		{
			bool flag2 = FengShenGameUtil.IsLearnedPracticeNode(nodeId9) || FengShenGameUtil.IsLearnedPracticeNode(nodeId12) || FengShenGameUtil.IsLearnedPracticeNode(nodeId14);
			m_line2Ctrl.SetToUIStateExtra(flag2 ? "Light" : "Normal");
		}
		if (nodeId3 > 0 || nodeId10 > 0)
		{
			bool flag3 = FengShenGameUtil.IsLearnedPracticeNode(nodeId10) || FengShenGameUtil.IsLearnedPracticeNode(nodeId13) || FengShenGameUtil.IsLearnedPracticeNode(nodeId14);
			m_line3Ctrl.SetToUIStateExtra(flag3 ? "Light" : "Normal");
		}
		if (nodeId4 > 0 || nodeId11 > 0)
		{
			bool flag4 = FengShenGameUtil.IsLearnedPracticeNode(nodeId11) || FengShenGameUtil.IsLearnedPracticeNode(nodeId13) || FengShenGameUtil.IsLearnedPracticeNode(nodeId14);
			m_line4Ctrl.SetToUIStateExtra(flag4 ? "Light" : "Normal");
		}
		if ((nodeId5 > 0 || nodeId7 > 0) && (nodeId12 > 0 || nodeId14 > 0))
		{
			bool flag5 = FengShenGameUtil.IsLearnedPracticeNode(nodeId12) || FengShenGameUtil.IsLearnedPracticeNode(nodeId14);
			m_line12Ctrl.SetToUIStateExtra(flag5 ? "Light" : "Normal");
		}
		if ((nodeId6 > 0 || nodeId7 > 0) && (nodeId13 > 0 || nodeId14 > 0))
		{
			bool flag6 = FengShenGameUtil.IsLearnedPracticeNode(nodeId13) || FengShenGameUtil.IsLearnedPracticeNode(nodeId14);
			m_line34Ctrl.SetToUIStateExtra(flag6 ? "Light" : "Normal");
		}
		if (nodeId7 > 0 && nodeId14 > 0)
		{
			FengShenGameUtil.IsLearnedPracticeNode(nodeId14);
		}
	}

	private void OnItemClick(int p1, int p2)
	{
		if (EventOnNodeClick != null)
		{
			EventOnNodeClick(p1, p2);
		}
	}

	private int GetNodeId(int p1, int p2, int p3)
	{
		ConfigDataFengShenPracticeTree configDataFengShenPracticeTree = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeTree(p1);
		List<FengShenPracticeTreeNode> list = null;
		switch (p3)
		{
		case 1:
			list = configDataFengShenPracticeTree.Line1Nodes;
			break;
		case 2:
			list = configDataFengShenPracticeTree.Line2Nodes;
			break;
		case 3:
			list = configDataFengShenPracticeTree.Line3Nodes;
			break;
		case 4:
			list = configDataFengShenPracticeTree.Line4Nodes;
			break;
		case 12:
			list = configDataFengShenPracticeTree.Line12Nodes;
			break;
		case 34:
			list = configDataFengShenPracticeTree.Line34Nodes;
			break;
		case 1234:
			list = configDataFengShenPracticeTree.Line1234Nodes;
			break;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).Layer == p2)
			{
				return list.get_Item(i).NodeId;
			}
		}
		return 0;
	}
}
