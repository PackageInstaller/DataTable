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

	public void Init(YiJianLuLevelNodeManager _1)
	{
		m_levelNodeManager = _1;
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[YiJianLuLevelGraphUICtrl] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[YiJianLuLevelGraphUICtrl] {_1}");
		}
	}

	public YiJianLuLevelNodeViewGroup CreateGroup()
	{
		YiJianLuLevelNodeViewGroup yiJianLuLevelNodeViewGroup = GameObjectUtility.AddControllerToGameObject<YiJianLuLevelNodeViewGroup>(GameObjectInstanteUtil.Instantiate(m_prefabNodeGroup, m_layout.transform));
		yiJianLuLevelNodeViewGroup.Initlize("YiJianLuLevelNodeViewGroup", _1: true);
		m_groups.Add(yiJianLuLevelNodeViewGroup);
		return yiJianLuLevelNodeViewGroup;
	}

	public void ShowGroups(int _1, bool _1)
	{
		List<YiJianLuLevelNodeGroupVO> levelNodeGroupVOs = m_levelNodeManager.GetLevelNodeGroupVOs();
		int num = levelNodeGroupVOs?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			YiJianLuLevelNodeGroupVO yiJianLuLevelNodeGroupVO = levelNodeGroupVOs.get_Item(i);
			YiJianLuLevelNodeViewGroup yiJianLuLevelNodeViewGroup = (m_groups.IsIndexValid(i) ? m_groups.get_Item(i) : CreateGroup());
			yiJianLuLevelNodeViewGroup.name = $"{m_prefabName}_{i}";
			yiJianLuLevelNodeViewGroup.SetActive(_1: true);
			yiJianLuLevelNodeViewGroup.ShowNodeViews(yiJianLuLevelNodeGroupVO, m_levelNodeManager, _1, OnNodeViewClicked);
		}
		for (int j = num; j < m_groups.Count; j++)
		{
			m_groups.get_Item(j).SetActive(_1: false);
		}
		if (_1)
		{
			ScrollToNodeViewGroupByLevelId(_1);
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
			group.SetActive(_1: false);
		}
	}

	public void SelectOneNodeView(int _1, bool _1)
	{
		if (m_groups == null)
		{
			return;
		}
		foreach (YiJianLuLevelNodeViewGroup group in m_groups)
		{
			if (group.gameObject.activeSelf)
			{
				group.SelectOneNodeView(_1);
			}
		}
		if (_1)
		{
			ScrollToNodeViewGroupByLevelId(_1);
		}
	}

	public bool ScrollToNodeViewGroupByLevelId(int _1)
	{
		int num = m_levelNodeManager.FindGroupByLevelId(_1);
		return ScrollToNodeViewGroupByGroup(num);
	}

	public bool ScrollToNodeViewGroupByGroup(int _1)
	{
		if (_1 < 0)
		{
			return false;
		}
		foreach (YiJianLuLevelNodeViewGroup group in m_groups)
		{
			if (group.gameObject.activeSelf && group.GroupVO != null && group.GroupVO.Group == _1)
			{
				float num = 0f - (group.transform as RectTransform).anchoredPosition.y - 60f;
				ScrollToTargetAnchoredPosY(num);
				return true;
			}
		}
		return false;
	}

	public void ScrollToTargetAnchoredPosY(float _1)
	{
		RectTransform obj = m_layout.transform as RectTransform;
		float y = obj.sizeDelta.y;
		_1 = Mathf.Clamp(_1, 0f, y);
		m_scrollRect.StopMovement();
		obj.SetAnchoredPositionY(_1);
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

	private void OnNodeViewClicked(UIControllerBase _1)
	{
		YiJianLuLevelNodeView obj = _1 as YiJianLuLevelNodeView;
		if (EventOnNodeViewClicked != null)
		{
			EventOnNodeViewClicked(obj);
		}
	}
}
