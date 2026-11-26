using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.MapManager;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal sealed class BigMapNodeLayerFeature
{
	private const string BIG_AREA_NODE = "big_areaNode";

	private const string SUB_AREA_NODE = "sub_areaNode";

	private const string OTHER_NODE = "otherNode";

	private readonly PageBigMap.BigMapFeatureContext m_Context;

	private readonly HashSet<int> m_OtherNodeMoveTypes = new HashSet<int>();

	private readonly Dictionary<MapNodeBase, Transform> m_OtherNodeOriginalParents = new Dictionary<MapNodeBase, Transform>();

	private RectTransform m_AreaNode;

	private RectTransform m_SubAreaNode;

	private RectTransform m_OtherNode;

	private bool m_IsAreaBlockOnlyMode;

	public bool IsAreaBlockOnlyMode => m_IsAreaBlockOnlyMode;

	public BigMapNodeLayerFeature(PageBigMap.BigMapFeatureContext context)
	{
		m_Context = context;
	}

	public void BindComponents()
	{
		m_AreaNode = m_Context.GetRectTransform("big_areaNode");
		m_SubAreaNode = m_Context.GetRectTransform("sub_areaNode");
		m_OtherNode = m_Context.GetRectTransform("otherNode");
	}

	public void SetAreaBlockOnlyMode(bool isOnlyShowAreaBlock)
	{
		SetAreaBlockOnlyMode(isOnlyShowAreaBlock, (IEnumerable<int>)null);
	}

	public void SetAreaBlockOnlyMode(bool isOnlyShowAreaBlock, IEnumerable<mapSievingType> otherNodeTypes)
	{
		List<int> list = null;
		if (otherNodeTypes != null)
		{
			list = new List<int>();
			foreach (mapSievingType otherNodeType in otherNodeTypes)
			{
				list.Add((int)otherNodeType);
			}
		}
		SetAreaBlockOnlyMode(isOnlyShowAreaBlock, list);
	}

	public void SetAreaBlockOnlyMode(bool isOnlyShowAreaBlock, IEnumerable<int> otherNodeTypes)
	{
		m_IsAreaBlockOnlyMode = isOnlyShowAreaBlock;
		if (isOnlyShowAreaBlock)
		{
			RestoreOtherNodeMapNodes();
			SetOtherNodeMoveTypes(otherNodeTypes);
		}
		else
		{
			RestoreOtherNodeMapNodes();
			m_OtherNodeMoveTypes.Clear();
		}
		RefreshAreaBlockOnlyMode();
	}

	public void RefreshAreaBlockOnlyMode()
	{
		if (m_IsAreaBlockOnlyMode)
		{
			MoveSelectedMapNodesToOtherNode();
		}
		else
		{
			RestoreOtherNodeMapNodes();
		}
		bool flag = m_Context.Owner.mapStatus == PageBigMap.EMapStatus.KiboArena;
		bool active = !m_IsAreaBlockOnlyMode;
		SetActive(m_Context.EntityNode, active);
		SetActive(m_Context.NoMaskNode, active);
		SetActive(m_Context.ModuleMapPointRoot, active);
		SetActive(m_AreaNode, !flag);
		SetActive(m_SubAreaNode, active: true);
		SetActive(m_OtherNode, m_IsAreaBlockOnlyMode && m_OtherNodeOriginalParents.Count > 0);
	}

	public void RefreshGeneratedMapNode(MapNodeBase node)
	{
		if (m_IsAreaBlockOnlyMode && node != null)
		{
			TryMoveMapNodeToOtherNode(node);
			SetActive(m_OtherNode, m_OtherNodeOriginalParents.Count > 0);
		}
	}

	public void GenerateAreaBlockNode(MapNodeBase node)
	{
		if (node.type == 38 || node.type == 39)
		{
			node.Generate(m_Context.MapMaskNode.transform);
			return;
		}
		Transform parent;
		if (node.type == 36)
		{
			parent = ((m_AreaNode != null) ? m_AreaNode.transform : m_Context.EntityNode.transform);
		}
		else if (node.type != 37)
		{
			parent = m_Context.EntityNode.transform;
		}
		else
		{
			parent = ((m_SubAreaNode != null) ? m_SubAreaNode.transform : m_Context.EntityNode.transform);
		}
		node.Generate(parent);
		if (node is MapAreaBlockNode mapAreaBlockNode)
		{
			mapAreaBlockNode.SetExplorationDisplayEnabled(enabled: true);
		}
		m_Context.InsertMapNodeAtDisplayOrder(parent, node.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(node));
	}

	public void ClearMovedNodes()
	{
		m_OtherNodeOriginalParents.Clear();
	}

	public void RemoveMovedNode(MapNodeBase node)
	{
		if (node != null)
		{
			m_OtherNodeOriginalParents.Remove(node);
		}
	}

	private static void SetActive(RectTransform trans, bool active)
	{
		if (trans != null)
		{
			trans.gameObject.SetActive(active);
		}
	}

	private void SetOtherNodeMoveTypes(IEnumerable<int> otherNodeTypes)
	{
		m_OtherNodeMoveTypes.Clear();
		if (otherNodeTypes == null)
		{
			return;
		}
		foreach (int otherNodeType in otherNodeTypes)
		{
			m_OtherNodeMoveTypes.Add(otherNodeType);
		}
	}

	private void MoveSelectedMapNodesToOtherNode()
	{
		if (m_OtherNode == null || m_OtherNodeMoveTypes.Count == 0 || m_Context.NodeDic == null)
		{
			return;
		}
		foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item in m_Context.NodeDic)
		{
			foreach (MapNodeBase item2 in item.Value)
			{
				TryMoveMapNodeToOtherNode(item2);
			}
		}
	}

	private void TryMoveMapNodeToOtherNode(MapNodeBase node)
	{
		if (node == null || node.trans == null || m_OtherNode == null || !m_OtherNodeMoveTypes.Contains(node.type))
		{
			return;
		}
		Transform parent = node.trans.parent;
		if (!(parent != m_Context.EntityNode) || !(parent != m_Context.NoMaskNode))
		{
			if (!m_OtherNodeOriginalParents.ContainsKey(node))
			{
				m_OtherNodeOriginalParents.set_Item(node, parent);
			}
			MoveNodeToParent(node, m_OtherNode.transform);
		}
	}

	private void RestoreOtherNodeMapNodes()
	{
		if (m_OtherNodeOriginalParents.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<MapNodeBase, Transform> item in m_OtherNodeOriginalParents.ToList())
		{
			MapNodeBase key = item.Key;
			Transform value = item.Value;
			if (!(key?.trans == null) && !(value == null))
			{
				MoveNodeToParent(key, value);
			}
		}
		m_OtherNodeOriginalParents.Clear();
	}

	private void MoveNodeToParent(MapNodeBase node, Transform parent)
	{
		if (!(node?.trans == null) && !(parent == null))
		{
			node.trans.SetParent(parent, worldPositionStays: false);
			m_Context.InsertMapNodeAtDisplayOrder(parent, node.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(node));
		}
	}
}
