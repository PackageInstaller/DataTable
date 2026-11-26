using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Managers;

public class BinaryBinPacker : IAtlasBinPacker
{
	public int atlasWidth;

	public int atlasHeight;

	private int m_nextReginId = 1;

	private Dictionary<int, PackNode> m_nodeMap = new Dictionary<int, PackNode>();

	private PackNode m_maxFreeNode;

	public PackNode root { get; private set; }

	public RectInt MaxPlaceableArea
	{
		get
		{
			if (!IsValidMaxFreeNode(m_maxFreeNode))
			{
				FindNewMaxFreeNode();
			}
			if (IsValidMaxFreeNode(m_maxFreeNode))
			{
				return m_maxFreeNode.rect;
			}
			return new RectInt(0, 0, 0, 0);
		}
	}

	public int MaxPlaceableWidth => MaxPlaceableArea.width;

	public int MaxPlaceableHeight => MaxPlaceableArea.height;

	public int MaxPlaceableAreaSize => MaxPlaceableArea.width * MaxPlaceableArea.height;

	public BinaryBinPacker(int width, int height)
	{
		atlasWidth = width;
		atlasHeight = height;
		root = ClassManager.Get<PackNode>();
		root.regin = new AtlasRegin(0, new RectInt(0, 0, width, height));
		root.binPacker = this;
		m_maxFreeNode = root;
	}

	public AtlasRegin Insert(int width, int height)
	{
		PackNode packNode = root.TryOccupied(width, height);
		if (packNode == null)
		{
			return default;
		}
		packNode.regin.id = ++m_nextReginId;
		m_nodeMap.set_Item(m_nextReginId, packNode);
		return packNode.regin;
	}

	public bool Remove(AtlasRegin regin)
	{
		if (m_nodeMap == null)
		{
			return false;
		}
		bool flag = m_nodeMap.TryGetValue(regin.id, out var value);
		if (flag)
		{
			value.Free(isParentDetect: true);
			m_nodeMap.Remove(regin.id);
		}
		return flag;
	}

	public void Reset()
	{
		root.Free();
		m_nodeMap.Clear();
		m_maxFreeNode = root;
	}

	public void Destroy()
	{
		ClassManager.Free(root);
		root = null;
		m_nodeMap.Clear();
		m_nodeMap = null;
	}

	public float GetOccupancy()
	{
		if (m_nodeMap.Count == 0)
		{
			return 0f;
		}
		int num = 0;
		foreach (PackNode value in m_nodeMap.Values)
		{
			num += value.rect.width * value.rect.height;
		}
		int num2 = atlasWidth * atlasHeight;
		return (float)num / (float)num2;
	}

	public List<AtlasRegin> GetAllRegions()
	{
		List<AtlasRegin> list = new List<AtlasRegin>(m_nodeMap.Count);
		foreach (PackNode value in m_nodeMap.Values)
		{
			list.Add(value.regin);
		}
		return list;
	}

	public PackNode GetRootNode()
	{
		return root;
	}

	public bool CanPlace(int width, int height)
	{
		RectInt maxPlaceableArea = MaxPlaceableArea;
		if (width <= maxPlaceableArea.width)
		{
			return height <= maxPlaceableArea.height;
		}
		return false;
	}

	internal void NotifyFreeNode(PackNode freeNode)
	{
		if (freeNode == null || freeNode.used || !freeNode.isLeaf)
		{
			return;
		}
		if (m_maxFreeNode == null || !IsValidMaxFreeNode(m_maxFreeNode))
		{
			m_maxFreeNode = freeNode;
			return;
		}
		int num = m_maxFreeNode.rect.width * m_maxFreeNode.rect.height;
		int num2 = freeNode.rect.width * freeNode.rect.height;
		if (num2 > num || (num2 == num && IsMoreSquare(freeNode.rect, m_maxFreeNode.rect)))
		{
			m_maxFreeNode = freeNode;
		}
	}

	internal void NotifyNodeOccupied(PackNode occupiedNode)
	{
		if (m_maxFreeNode == occupiedNode)
		{
			m_maxFreeNode = null;
		}
	}

	private bool IsValidMaxFreeNode(PackNode node)
	{
		if (node != null && !node.used)
		{
			return node.isLeaf;
		}
		return false;
	}

	private void FindNewMaxFreeNode()
	{
		m_maxFreeNode = null;
		FindMaxFreeNodeRecursive(root);
	}

	private void FindMaxFreeNodeRecursive(PackNode node)
	{
		if (node == null)
		{
			return;
		}
		if (!node.used && node.isLeaf)
		{
			if (m_maxFreeNode == null)
			{
				m_maxFreeNode = node;
			}
			else
			{
				int num = m_maxFreeNode.rect.width * m_maxFreeNode.rect.height;
				int num2 = node.rect.width * node.rect.height;
				if (num2 > num || (num2 == num && IsMoreSquare(node.rect, m_maxFreeNode.rect)))
				{
					m_maxFreeNode = node;
				}
			}
		}
		if (node.children == null)
		{
			return;
		}
		foreach (PackNode child in node.children)
		{
			FindMaxFreeNodeRecursive(child);
		}
	}

	public FragmentationStats GetFragmentationStats()
	{
		FragmentationStats fragmentationStats = new FragmentationStats();
		CollectFragmentationStats(root, fragmentationStats);
		return fragmentationStats;
	}

	private bool IsMoreSquare(RectInt rect1, RectInt rect2)
	{
		if (rect2.width == 0 || rect2.height == 0)
		{
			return true;
		}
		float num = Mathf.Max((float)rect1.width / (float)rect1.height, (float)rect1.height / (float)rect1.width);
		float num2 = Mathf.Max((float)rect2.width / (float)rect2.height, (float)rect2.height / (float)rect2.width);
		return num < num2;
	}

	private void CollectFragmentationStats(PackNode node, FragmentationStats stats)
	{
		if (node == null)
		{
			return;
		}
		if (!node.used)
		{
			int num = node.rect.width * node.rect.height;
			stats.totalFreeArea += num;
			stats.freeBlockCount++;
			if (num < stats.smallestFreeBlock)
			{
				stats.smallestFreeBlock = num;
			}
			if (num > stats.largestFreeBlock)
			{
				stats.largestFreeBlock = num;
			}
		}
		else if (node.regin.id > 0)
		{
			stats.usedBlockCount++;
			stats.totalUsedArea += node.rect.width * node.rect.height;
		}
		if (node.children == null)
		{
			return;
		}
		foreach (PackNode child in node.children)
		{
			CollectFragmentationStats(child, stats);
		}
	}
}
