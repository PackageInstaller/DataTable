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
		m_layout.SetEnableSafely(_1: false);
		m_nodeViews = new List<YiJianLuLevelNodeView> { GameObjectUtility.AddControllerToGameObject<YiJianLuLevelNodeView>(m_prefabNode.gameObject) };
	}

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
		if (!_1)
		{
			GroupVO = null;
			HideAllNodeViews();
		}
	}

	public YiJianLuLevelNodeView CreateNodeView()
	{
		YiJianLuLevelNodeView yiJianLuLevelNodeView = GameObjectUtility.AddControllerToGameObject<YiJianLuLevelNodeView>(GameObjectInstanteUtil.Instantiate(m_prefabNode.gameObject, m_layout.transform));
		yiJianLuLevelNodeView.Initlize("YiJianLuLevelNodeView", _1: true);
		m_nodeViews.Add(yiJianLuLevelNodeView);
		return yiJianLuLevelNodeView;
	}

	public void ShowNodeViews(YiJianLuLevelNodeGroupVO _1, YiJianLuLevelNodeManager _1, int _1, Action<UIControllerBase> _1)
	{
		GroupVO = _1;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < _1.NodeVOs.Length; i++)
		{
			YiJianLuLevelNodeVO yiJianLuLevelNodeVO = _1.NodeVOs[i];
			if (yiJianLuLevelNodeVO != null)
			{
				num2++;
				YiJianLuLevelNodeView yiJianLuLevelNodeView = (m_nodeViews.IsIndexValid(num) ? m_nodeViews.get_Item(num) : CreateNodeView());
				num++;
				yiJianLuLevelNodeView.gameObject.name = $"{m_prefabName}_{i}";
				yiJianLuLevelNodeView.SetActive(_1: true);
				(yiJianLuLevelNodeView.transform as RectTransform).SetAnchoredPositionX(GetNodeViewPositionX(i));
				yiJianLuLevelNodeView.Inflate(yiJianLuLevelNodeVO, _1, _1 == yiJianLuLevelNodeVO.LevelInfo.ID);
				yiJianLuLevelNodeView.SetOnClickListener(_1);
			}
		}
		for (int j = num2; j < m_nodeViews.Count; j++)
		{
			m_nodeViews.get_Item(j).SetActive(_1: false);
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
			nodeView.SetActive(_1: false);
		}
	}

	public void SelectOneNodeView(int _1)
	{
		if (m_nodeViews == null)
		{
			return;
		}
		foreach (YiJianLuLevelNodeView nodeView in m_nodeViews)
		{
			if (nodeView.gameObject.activeSelf)
			{
				bool flag = nodeView.NodeVO != null && nodeView.NodeVO.LevelInfo.ID == _1;
				nodeView.SetSelectState(flag, _1: false);
			}
		}
	}

	private float GetNodeViewPositionX(int _1)
	{
		float num = (m_layout.transform as RectTransform).sizeDelta.x * 0.5f;
		float x = m_prefabNode.sizeDelta.x;
		return _1 switch
		{
			0 => num - x - m_layout.spacing, 
			1 => num, 
			2 => num + x + m_layout.spacing, 
			_ => -10000f, 
		};
	}
}
