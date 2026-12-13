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

	public void Init(GameObject _1)
	{
		m_skillItemPrefab = _1;
		m_itemPool.Setup(m_skillItemPrefab, gameObject);
	}

	public void UpdateBigItem(int _1, int _1)
	{
		m_itemNum = 0;
		UpdateItem(m_item1Ctrl, _1, _1, 1);
		UpdateItem(m_item2Ctrl, _1, _1, 2);
		UpdateItem(m_item3Ctrl, _1, _1, 3);
		UpdateItem(m_item4Ctrl, _1, _1, 4);
		UpdateItem(m_item12Ctrl, _1, _1, 12);
		UpdateItem(m_item34Ctrl, _1, _1, 34);
		UpdateItem(m_itemBigCtrl, _1, _1, 1234);
		m_itemPool.DeactiveFrom(m_itemNum);
		UpdateLine(_1, _1);
	}

	public void UpdateItemSelectState(int _1)
	{
		List<FengShenLearnSkillItemUIController> list = m_itemPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).UpdateItemSelectState(_1);
		}
	}

	public void PlayActiveState(int _1)
	{
		List<FengShenLearnSkillItemUIController> list = m_itemPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).PlayActiveState(_1);
		}
	}

	private void UpdateItem(Transform _1, int _1, int _1, int _1)
	{
		int nodeId = GetNodeId(_1, _1, _1);
		if (nodeId > 0)
		{
			_1.SetActiveSafely(_1: true);
			Transform transform = _1.transform.Find("IconItem");
			FengShenLearnSkillItemUIController fengShenLearnSkillItemUIController = m_itemPool.Refresh(m_itemNum, out var _2, transform.gameObject);
			if (_2)
			{
				fengShenLearnSkillItemUIController.EventOnClick += OnItemClick;
			}
			fengShenLearnSkillItemUIController.UpdateItem(nodeId, _1);
		}
		m_itemNum += ((nodeId > 0) ? 1 : 0);
	}

	private void UpdateLine(int _1, int _1)
	{
		int nodeId = GetNodeId(_1, _1, 1);
		int nodeId2 = GetNodeId(_1, _1, 2);
		int nodeId3 = GetNodeId(_1, _1, 3);
		int nodeId4 = GetNodeId(_1, _1, 4);
		int nodeId5 = GetNodeId(_1, _1, 12);
		int nodeId6 = GetNodeId(_1, _1, 34);
		int nodeId7 = GetNodeId(_1, _1, 1234);
		int num = _1 + 1;
		int nodeId8 = GetNodeId(_1, num, 1);
		int nodeId9 = GetNodeId(_1, num, 2);
		int nodeId10 = GetNodeId(_1, num, 3);
		int nodeId11 = GetNodeId(_1, num, 4);
		int nodeId12 = GetNodeId(_1, num, 12);
		int nodeId13 = GetNodeId(_1, num, 34);
		int nodeId14 = GetNodeId(_1, num, 1234);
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

	private void OnItemClick(int _1, int _1)
	{
		if (EventOnNodeClick != null)
		{
			EventOnNodeClick(_1, _1);
		}
	}

	private int GetNodeId(int _1, int _1, int _1)
	{
		ConfigDataFengShenPracticeTree configDataFengShenPracticeTree = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeTree(_1);
		List<FengShenPracticeTreeNode> list = null;
		switch (_1)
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
			if (list.get_Item(i).Layer == _1)
			{
				return list.get_Item(i).NodeId;
			}
		}
		return 0;
	}
}
