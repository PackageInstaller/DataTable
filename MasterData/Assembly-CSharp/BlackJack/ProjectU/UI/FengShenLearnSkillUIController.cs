using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenLearnSkillUIController : UIControllerBase
{
	private int m_treeId;

	private int m_teamLevel;

	private FengShenLearnSkillDetailUIController m_skillDetail;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./DetailPanel/Margin/RightPanel/Detail/TaskButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_targetBtn;

	[AutoBind("./DetailPanel/Margin/RightPanel/Detail/ButtonGroup/GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./DetailPanel/Margin/RightPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailTrans;

	[AutoBind("./DetailPanel/ExpGroup/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_expSlider;

	[AutoBind("./DetailPanel/ExpGroup/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./DetailPanel/ExpGroup/ExpValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_expValueTxt;

	[AutoBind("./DetailPanel/ExpGroup/ArrowAni", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_expUpState;

	[AutoBind("./DetailPanel/LeftPanel/Scroll", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_bigItemScroll;

	[AutoBind("./DetailPanel/LeftPanel/Scroll/ViewPort/Content/ZhouMu12", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treeParent12;

	[AutoBind("./DetailPanel/LeftPanel/Scroll/ViewPort/Content/ZhouMu3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treeParent3;

	[AutoBind("./Prefab/IconItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_itemPrefab;

	public int CurSelectNodeId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillDetail = GameObjectUtility.AddControllerToGameObject<FengShenLearnSkillDetailUIController>(m_detailTrans);
		m_skillDetail.Init(m_itemPrefab);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(FengShenRoundInfo p1, bool p2)
	{
		UpdateTeamLevelUI(p1.TeamLevel, p1.Exp);
		UpdateLeftTree();
		if (p2)
		{
			SelectNodeAndScroll();
			OnNodeClick(CurSelectNodeId, m_treeId);
		}
	}

	public void UpdateDetailPanel()
	{
		m_skillDetail.UpdateDetail(CurSelectNodeId, m_treeId);
	}

	public void PlayActiveState(int p1)
	{
		GameObject treeParent = GetTreeParent();
		if (!(null == treeParent))
		{
			for (int i = 0; i < treeParent.transform.childCount; i++)
			{
				treeParent.transform.GetChild(i).GetComponent<FengShenLearnSkillBigItemUIController>().PlayActiveState(p1);
			}
			m_skillDetail.m_itemCtrl.PlayActiveState(p1);
			FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
			if (roundInfo.TeamLevel != m_teamLevel)
			{
				m_expUpState.SetToUIStateExtra("Show");
			}
			m_teamLevel = roundInfo.TeamLevel;
		}
	}

	private void UpdateLeftTree()
	{
		ConfigDataFengShenPracticeTree practiceTree = FengShenGameUtil.GetPracticeTree();
		GameObject treeParent = GetTreeParent();
		m_treeParent12.SetActiveSafely(m_treeParent12 == treeParent);
		m_treeParent3.SetActiveSafely(m_treeParent3 == treeParent);
		if (practiceTree == null || null == treeParent)
		{
			return;
		}
		m_treeId = practiceTree.ID;
		int num = Mathf.Min(GetTreeMaxLayer(), treeParent.transform.childCount);
		for (int i = 0; i < num; i++)
		{
			FengShenLearnSkillBigItemUIController fengShenLearnSkillBigItemUIController = treeParent.transform.GetChild(i).GetComponent<FengShenLearnSkillBigItemUIController>();
			if (null == fengShenLearnSkillBigItemUIController)
			{
				fengShenLearnSkillBigItemUIController = GameObjectUtility.AddControllerToGameObject<FengShenLearnSkillBigItemUIController>(treeParent.transform.GetChild(i).gameObject);
				fengShenLearnSkillBigItemUIController.EventOnNodeClick += OnNodeClick;
				fengShenLearnSkillBigItemUIController.Init(m_itemPrefab);
			}
			fengShenLearnSkillBigItemUIController.UpdateBigItem(m_treeId, i + 1);
		}
	}

	private GameObject GetTreeParent()
	{
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null)
		{
			return null;
		}
		if (roundInfo.Round >= 3)
		{
			return m_treeParent3;
		}
		return m_treeParent12;
	}

	private void UpdateTeamLevelUI(int p1, int p2)
	{
		int exp = ConfigDataLoader.Instance.GetConfigDataFengShenLevelInfo(p1).Exp;
		m_teamLevel = p1;
		m_levelTxt.text = p1.ToString();
		m_expValueTxt.text = $"{p2}/{exp}";
		m_expSlider.fillAmount = (float)p2 / (float)exp;
	}

	private void SelectNodeAndScroll()
	{
		GameObject treeParent = GetTreeParent();
		if (null == treeParent)
		{
			return;
		}
		int treeMaxLayer = GetTreeMaxLayer();
		ConfigDataFengShenPracticeTree configDataFengShenPracticeTree = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeTree(m_treeId);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 1;
		for (int i = 1; i <= treeMaxLayer; i++)
		{
			int layerNodeId = GetLayerNodeId(i, CanLearnNode);
			if (layerNodeId > 0)
			{
				num = layerNodeId;
				num3 = i;
				break;
			}
			int layerNodeId2 = GetLayerNodeId(i, HaveLearnNode);
			if (layerNodeId2 > 0)
			{
				num2 = layerNodeId2;
				num4 = i;
			}
		}
		if (num3 > 0)
		{
			num5 = num3;
		}
		else if (num4 > 0)
		{
			num5 = num4;
		}
		if (num > 0)
		{
			CurSelectNodeId = num;
		}
		else if (num2 > 0)
		{
			CurSelectNodeId = num2;
		}
		else
		{
			CurSelectNodeId = configDataFengShenPracticeTree.Line1Nodes.get_Item(0).NodeId;
		}
		float num6 = 0f - ((num5 <= treeParent.transform.childCount) ? treeParent.transform.GetChild(num5 - 1) : treeParent.transform.GetChild(0)).GetComponent<RectTransform>().anchoredPosition.y;
		float height = m_bigItemScroll.content.GetComponent<RectTransform>().rect.height;
		float height2 = m_bigItemScroll.GetComponent<RectTransform>().rect.height;
		float num7 = Mathf.Clamp01((num6 - height2 + 200f) / (height - height2));
		m_bigItemScroll.verticalNormalizedPosition = 1f - num7;
	}

	private int GetLayerNodeId(int p1, Predicate<int> p2)
	{
		ConfigDataFengShenPracticeTree configDataFengShenPracticeTree = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeTree(m_treeId);
		for (int i = 0; i < configDataFengShenPracticeTree.Line1Nodes.Count; i++)
		{
			if (configDataFengShenPracticeTree.Line1Nodes.get_Item(i).Layer == p1 && p2(configDataFengShenPracticeTree.Line1Nodes.get_Item(i).NodeId))
			{
				return configDataFengShenPracticeTree.Line1Nodes.get_Item(i).NodeId;
			}
		}
		for (int j = 0; j < configDataFengShenPracticeTree.Line2Nodes.Count; j++)
		{
			if (configDataFengShenPracticeTree.Line2Nodes.get_Item(j).Layer == p1 && p2(configDataFengShenPracticeTree.Line2Nodes.get_Item(j).NodeId))
			{
				return configDataFengShenPracticeTree.Line2Nodes.get_Item(j).NodeId;
			}
		}
		for (int k = 0; k < configDataFengShenPracticeTree.Line3Nodes.Count; k++)
		{
			if (configDataFengShenPracticeTree.Line3Nodes.get_Item(k).Layer == p1 && p2(configDataFengShenPracticeTree.Line3Nodes.get_Item(k).NodeId))
			{
				return configDataFengShenPracticeTree.Line3Nodes.get_Item(k).NodeId;
			}
		}
		for (int l = 0; l < configDataFengShenPracticeTree.Line4Nodes.Count; l++)
		{
			if (configDataFengShenPracticeTree.Line4Nodes.get_Item(l).Layer == p1 && p2(configDataFengShenPracticeTree.Line4Nodes.get_Item(l).NodeId))
			{
				return configDataFengShenPracticeTree.Line4Nodes.get_Item(l).NodeId;
			}
		}
		for (int m = 0; m < configDataFengShenPracticeTree.Line12Nodes.Count; m++)
		{
			if (configDataFengShenPracticeTree.Line12Nodes.get_Item(m).Layer == p1 && p2(configDataFengShenPracticeTree.Line12Nodes.get_Item(m).NodeId))
			{
				return configDataFengShenPracticeTree.Line12Nodes.get_Item(m).NodeId;
			}
		}
		for (int n = 0; n < configDataFengShenPracticeTree.Line34Nodes.Count; n++)
		{
			if (configDataFengShenPracticeTree.Line34Nodes.get_Item(n).Layer == p1 && p2(configDataFengShenPracticeTree.Line34Nodes.get_Item(n).NodeId))
			{
				return configDataFengShenPracticeTree.Line34Nodes.get_Item(n).NodeId;
			}
		}
		for (int num = 0; num < configDataFengShenPracticeTree.Line1234Nodes.Count; num++)
		{
			if (configDataFengShenPracticeTree.Line1234Nodes.get_Item(num).Layer == p1 && p2(configDataFengShenPracticeTree.Line1234Nodes.get_Item(num).NodeId))
			{
				return configDataFengShenPracticeTree.Line1234Nodes.get_Item(num).NodeId;
			}
		}
		return 0;
	}

	private bool CanLearnNode(int p1)
	{
		return FengShenGameUtil.CanPracticeTargetNode(p1);
	}

	private bool HaveLearnNode(int p1)
	{
		return FengShenGameUtil.IsLearnedPracticeNode(p1);
	}

	private void OnNodeClick(int p1, int p2)
	{
		CurSelectNodeId = p1;
		UpdateDetailPanel();
		UpdateItemSelectState(p1);
	}

	private void UpdateItemSelectState(int p1)
	{
		GameObject treeParent = GetTreeParent();
		if (!(null == treeParent))
		{
			for (int i = 0; i < treeParent.transform.childCount; i++)
			{
				treeParent.transform.GetChild(i).GetComponent<FengShenLearnSkillBigItemUIController>().UpdateItemSelectState(p1);
			}
		}
	}

	private int GetTreeMaxLayer()
	{
		ConfigDataFengShenPracticeTree configDataFengShenPracticeTree = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeTree(m_treeId);
		int num = 0;
		for (int i = 0; i < configDataFengShenPracticeTree.Line1Nodes.Count; i++)
		{
			if (configDataFengShenPracticeTree.Line1Nodes.get_Item(i).Layer > num)
			{
				num = configDataFengShenPracticeTree.Line1Nodes.get_Item(i).Layer;
			}
		}
		for (int j = 0; j < configDataFengShenPracticeTree.Line2Nodes.Count; j++)
		{
			if (configDataFengShenPracticeTree.Line2Nodes.get_Item(j).Layer > num)
			{
				num = configDataFengShenPracticeTree.Line2Nodes.get_Item(j).Layer;
			}
		}
		for (int k = 0; k < configDataFengShenPracticeTree.Line3Nodes.Count; k++)
		{
			if (configDataFengShenPracticeTree.Line3Nodes.get_Item(k).Layer > num)
			{
				num = configDataFengShenPracticeTree.Line3Nodes.get_Item(k).Layer;
			}
		}
		for (int l = 0; l < configDataFengShenPracticeTree.Line4Nodes.Count; l++)
		{
			if (configDataFengShenPracticeTree.Line4Nodes.get_Item(l).Layer > num)
			{
				num = configDataFengShenPracticeTree.Line4Nodes.get_Item(l).Layer;
			}
		}
		for (int m = 0; m < configDataFengShenPracticeTree.Line12Nodes.Count; m++)
		{
			if (configDataFengShenPracticeTree.Line12Nodes.get_Item(m).Layer > num)
			{
				num = configDataFengShenPracticeTree.Line12Nodes.get_Item(m).Layer;
			}
		}
		for (int n = 0; n < configDataFengShenPracticeTree.Line34Nodes.Count; n++)
		{
			if (configDataFengShenPracticeTree.Line34Nodes.get_Item(n).Layer > num)
			{
				num = configDataFengShenPracticeTree.Line34Nodes.get_Item(n).Layer;
			}
		}
		for (int num2 = 0; num2 < configDataFengShenPracticeTree.Line1234Nodes.Count; num2++)
		{
			if (configDataFengShenPracticeTree.Line1234Nodes.get_Item(num2).Layer > num)
			{
				num = configDataFengShenPracticeTree.Line1234Nodes.get_Item(num2).Layer;
			}
		}
		return num;
	}
}
