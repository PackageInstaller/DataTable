using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YiJianLuLevelGraphUICtrl : UIControllerBase
{
	public static bool EnableShowDebugInfo;

	private string m_prefabName;

	[AutoBind("./Detail/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_layout;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/ItemBig", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabNodeGroup;

	public List<YiJianLuLevelNodeViewGroup> m_groups { get; private set; }

	public YiJianLuLevelNodeManager m_levelNodeManager { get; private set; }

	public event Action<YiJianLuLevelNodeView> EventOnNodeViewClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_prefabName = m_prefabNodeGroup.name;
		m_groups = new List<YiJianLuLevelNodeViewGroup>();
	}

	public void Init(YiJianLuLevelNodeManager p1)
	{
		m_levelNodeManager = p1;
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[YiJianLuLevelGraphUICtrl] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[YiJianLuLevelGraphUICtrl] {p1}");
		}
	}

	public YiJianLuLevelNodeViewGroup CreateGroup()
	{
		YiJianLuLevelNodeViewGroup yiJianLuLevelNodeViewGroup = GameObjectUtility.AddControllerToGameObject<YiJianLuLevelNodeViewGroup>(GameObjectInstanteUtil.Instantiate(m_prefabNodeGroup, m_layout.transform));
		yiJianLuLevelNodeViewGroup.Initlize("YiJianLuLevelNodeViewGroup", p2: true);
		m_groups.Add(yiJianLuLevelNodeViewGroup);
		return yiJianLuLevelNodeViewGroup;
	}

	public void ShowGroups(int p1, bool p2)
	{
		List<YiJianLuLevelNodeGroupVO> levelNodeGroupVOs = m_levelNodeManager.GetLevelNodeGroupVOs();
		int num = levelNodeGroupVOs?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			YiJianLuLevelNodeGroupVO p3 = levelNodeGroupVOs.get_Item(i);
			YiJianLuLevelNodeViewGroup yiJianLuLevelNodeViewGroup = (m_groups.IsIndexValid(i) ? m_groups.get_Item(i) : CreateGroup());
			yiJianLuLevelNodeViewGroup.name = $"{m_prefabName}_{i}";
			yiJianLuLevelNodeViewGroup.SetActive(p1: true);
			yiJianLuLevelNodeViewGroup.ShowNodeViews(p3, m_levelNodeManager, p1, OnNodeViewClicked);
		}
		for (int j = num; j < m_groups.Count; j++)
		{
			m_groups.get_Item(j).SetActive(p1: false);
		}
		if (p2)
		{
			ScrollToNodeViewGroupByLevelId(p1);
		}
	}

	public void HideAllGroups()
	{
		if (m_groups == null)
		{
			return;
		}
		foreach (YiJianLuLevelNodeViewGroup group in m_groups)
		{
			group.SetActive(p1: false);
		}
	}

	public void SelectOneNodeView(int p1, bool p2)
	{
		if (m_groups == null)
		{
			return;
		}
		foreach (YiJianLuLevelNodeViewGroup group in m_groups)
		{
			if (group.gameObject.activeSelf)
			{
				group.SelectOneNodeView(p1);
			}
		}
		if (p2)
		{
			ScrollToNodeViewGroupByLevelId(p1);
		}
	}

	public bool ScrollToNodeViewGroupByLevelId(int p1)
	{
		int p2 = m_levelNodeManager.FindGroupByLevelId(p1);
		return ScrollToNodeViewGroupByGroup(p2);
	}

	public bool ScrollToNodeViewGroupByGroup(int p1)
	{
		if (p1 < 0)
		{
			return false;
		}
		foreach (YiJianLuLevelNodeViewGroup group in m_groups)
		{
			if (group.gameObject.activeSelf && group.GroupVO != null && group.GroupVO.Group == p1)
			{
				float p2 = 0f - (group.transform as RectTransform).anchoredPosition.y - 60f;
				ScrollToTargetAnchoredPosY(p2);
				return true;
			}
		}
		return false;
	}

	public void ScrollToTargetAnchoredPosY(float p1)
	{
		RectTransform obj = m_layout.transform as RectTransform;
		float y = obj.sizeDelta.y;
		p1 = Mathf.Clamp(p1, 0f, y);
		m_scrollRect.StopMovement();
		obj.SetAnchoredPositionY(p1);
	}

	public void ScrollToTop()
	{
		m_scrollRect.StopMovement();
		m_scrollRect.ScrollToTop();
	}

	public void RefreshDebugInfo()
	{
		if (m_groups == null)
		{
			return;
		}
		foreach (YiJianLuLevelNodeViewGroup group in m_groups)
		{
			if (!group.gameObject.activeSelf || group.m_nodeViews == null)
			{
				continue;
			}
			foreach (YiJianLuLevelNodeView nodeView in group.m_nodeViews)
			{
				if (nodeView.gameObject.activeSelf)
				{
					nodeView.RefreshDebugText();
				}
			}
		}
	}

	public void ToggleDebugInfo()
	{
		EnableShowDebugInfo = !EnableShowDebugInfo;
		Log(EnableShowDebugInfo ? "显示调试信息" : "隐藏调试信息");
		RefreshDebugInfo();
	}

	private void OnNodeViewClicked(UIControllerBase p1)
	{
		YiJianLuLevelNodeView obj = p1 as YiJianLuLevelNodeView;
		if (EventOnNodeViewClicked != null)
		{
			EventOnNodeViewClicked(obj);
		}
	}
}
