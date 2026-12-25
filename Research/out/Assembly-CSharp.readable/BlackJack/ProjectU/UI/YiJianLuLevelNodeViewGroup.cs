using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YiJianLuLevelNodeViewGroup : UIControllerBase
{
	private string m_prefabName;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public HorizontalLayoutGroup m_layout;

	[AutoBind("./Node", AutoBindAttribute.InitState.Inactive, false)]
	public RectTransform m_prefabNode;

	public List<YiJianLuLevelNodeView> m_nodeViews { get; private set; }

	public YiJianLuLevelNodeGroupVO GroupVO { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_prefabName = m_prefabNode.name;
		m_layout.SetEnableSafely(p2: false);
		m_nodeViews = new List<YiJianLuLevelNodeView> { GameObjectUtility.AddControllerToGameObject<YiJianLuLevelNodeView>(m_prefabNode.gameObject) };
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
		if (!p1)
		{
			GroupVO = null;
			HideAllNodeViews();
		}
	}

	public YiJianLuLevelNodeView CreateNodeView()
	{
		YiJianLuLevelNodeView yiJianLuLevelNodeView = GameObjectUtility.AddControllerToGameObject<YiJianLuLevelNodeView>(GameObjectInstanteUtil.Instantiate(m_prefabNode.gameObject, m_layout.transform));
		yiJianLuLevelNodeView.Initlize("YiJianLuLevelNodeView", p2: true);
		m_nodeViews.Add(yiJianLuLevelNodeView);
		return yiJianLuLevelNodeView;
	}

	public void ShowNodeViews(YiJianLuLevelNodeGroupVO p1, YiJianLuLevelNodeManager p2, int p3, Action<UIControllerBase> p4)
	{
		GroupVO = p1;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < p1.NodeVOs.Length; i++)
		{
			YiJianLuLevelNodeVO yiJianLuLevelNodeVO = p1.NodeVOs[i];
			if (yiJianLuLevelNodeVO != null)
			{
				num2++;
				YiJianLuLevelNodeView yiJianLuLevelNodeView = (m_nodeViews.IsIndexValid(num) ? m_nodeViews.get_Item(num) : CreateNodeView());
				num++;
				yiJianLuLevelNodeView.gameObject.name = $"{m_prefabName}_{i}";
				yiJianLuLevelNodeView.SetActive(p1: true);
				(yiJianLuLevelNodeView.transform as RectTransform).SetAnchoredPositionX(GetNodeViewPositionX(i));
				yiJianLuLevelNodeView.Inflate(yiJianLuLevelNodeVO, p2, p3 == yiJianLuLevelNodeVO.LevelInfo.ID);
				yiJianLuLevelNodeView.SetOnClickListener(p4);
			}
		}
		for (int j = num2; j < m_nodeViews.Count; j++)
		{
			m_nodeViews.get_Item(j).SetActive(p1: false);
		}
	}

	public void HideAllNodeViews()
	{
		if (m_nodeViews == null)
		{
			return;
		}
		foreach (YiJianLuLevelNodeView nodeView in m_nodeViews)
		{
			nodeView.SetActive(p1: false);
		}
	}

	public void SelectOneNodeView(int p1)
	{
		if (m_nodeViews == null)
		{
			return;
		}
		foreach (YiJianLuLevelNodeView nodeView in m_nodeViews)
		{
			if (nodeView.gameObject.activeSelf)
			{
				bool p2 = nodeView.NodeVO != null && nodeView.NodeVO.LevelInfo.ID == p1;
				nodeView.SetSelectState(p2, p2: false);
			}
		}
	}

	private float GetNodeViewPositionX(int p1)
	{
		float num = (m_layout.transform as RectTransform).sizeDelta.x * 0.5f;
		float x = m_prefabNode.sizeDelta.x;
		return p1 switch
		{
			0 => num - x - m_layout.spacing, 
			1 => num, 
			2 => num + x + m_layout.spacing, 
			_ => -10000f, 
		};
	}
}
