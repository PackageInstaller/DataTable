using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenLearnSkillItemUIController : UIControllerBase
{
	private int m_treeId;

	private int m_nodeId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectBtn;

	[AutoBind("./PosState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_posCtrl;

	[AutoBind("./ActiveState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activeCtrl;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectCtrl;

	[AutoBind("./TypeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeCtrl;

	[AutoBind("./Num/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./Icon/Normal", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_normalIcon;

	[AutoBind("./Icon/Gray", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_grayIcon;

	[AutoBind("./BattleAsssitIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bigIcon;

	public event Action<int, int> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_selectBtn.onClick.AddListener(OnClick);
	}

	public void UpdateItem(int p1, int p2)
	{
		m_nodeId = p1;
		m_treeId = p2;
		int addTeamExp = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(m_nodeId).AddTeamExp;
		m_numText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_FengShenTip4), "+" + addTeamExp);
		m_typeCtrl.SetToUIStateExtra("LeftPanel");
		UpdateIconInfo();
		if (FengShenGameUtil.CanPracticeTargetNode(p1))
		{
			m_stateCtrl.SetToUIStateExtra("CanGet");
		}
		else if (FengShenGameUtil.IsLearnedPracticeNode(p1))
		{
			m_stateCtrl.SetToUIStateExtra("Gotten");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Normal");
		}
	}

	public void UpdateSidePanelItem(int p1, int p2)
	{
		m_nodeId = p1;
		m_treeId = p2;
		ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(m_nodeId);
		m_numText.text = ConfigDataUtils._0024Shb(configDataFengShenPracticeNodeInfo.NameStrKey);
		m_typeCtrl.SetToUIStateExtra("RightPanel");
		UpdateIconInfo();
		if (FengShenGameUtil.IsLearnedPracticeNode(p1))
		{
			m_stateCtrl.SetToUIStateExtra("Gotten");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Normal");
		}
	}

	public void UpdateItemSelectState(int p1)
	{
		if (gameObject.activeSelf)
		{
			m_selectCtrl.SetToUIStateExtra((m_nodeId == p1) ? "Select" : "Normal");
		}
	}

	public void PlayActiveState(int p1)
	{
		if (gameObject.activeSelf && m_nodeId == p1)
		{
			m_activeCtrl.SetToUIStateExtra("Get");
		}
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_nodeId, m_treeId);
		}
	}

	private void UpdateIconInfo()
	{
		ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(m_nodeId);
		m_posCtrl.SetToUIStateExtra(IsCenterNode(m_nodeId, m_treeId) ? "Centre" : "Normal");
		Sprite sprite = AssetUtility.GetSprite(configDataFengShenPracticeNodeInfo.NodeNormalIconResPath);
		Sprite sprite2 = AssetUtility.GetSprite(configDataFengShenPracticeNodeInfo.NodeGrayIconResPath);
		if (sprite != null)
		{
			m_normalIcon.sprite = sprite;
		}
		if (sprite2 != null)
		{
			m_grayIcon.sprite = sprite2;
		}
		if (sprite != null)
		{
			m_bigIcon.sprite = sprite;
		}
		if (!FengShenGameUtil.IsLearnedPracticeNode(m_nodeId) && sprite2 != null)
		{
			m_bigIcon.sprite = sprite2;
		}
	}

	private bool IsCenterNode(int p1, int p2)
	{
		ConfigDataFengShenPracticeTree configDataFengShenPracticeTree = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeTree(p2);
		if (configDataFengShenPracticeTree == null)
		{
			return false;
		}
		for (int i = 0; i < configDataFengShenPracticeTree.Line12Nodes.Count; i++)
		{
			if (configDataFengShenPracticeTree.Line12Nodes.get_Item(i).NodeId == p1)
			{
				return true;
			}
		}
		for (int j = 0; j < configDataFengShenPracticeTree.Line34Nodes.Count; j++)
		{
			if (configDataFengShenPracticeTree.Line34Nodes.get_Item(j).NodeId == p1)
			{
				return true;
			}
		}
		for (int k = 0; k < configDataFengShenPracticeTree.Line1234Nodes.Count; k++)
		{
			if (configDataFengShenPracticeTree.Line1234Nodes.get_Item(k).NodeId == p1)
			{
				return true;
			}
		}
		return false;
	}
}
