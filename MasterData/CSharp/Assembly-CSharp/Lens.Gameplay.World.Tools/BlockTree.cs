using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

public class BlockTree
{
	public List<BlockNode> nodeList = new List<BlockNode>();

	public int blockCapacity = 50;

	private Bounds m_rootBound;

	public const float WIDTH_MAX = 3000f;

	public Bounds rootBound => m_rootBound;

	public BlockTree(int blockCapacity = 50)
	{
		this.blockCapacity = Mathf.Clamp(blockCapacity, 2, 500);
		BlockNode blockNode = new BlockNode();
		m_rootBound = new Bounds(Vector3.zero, new Vector3(3000f, 3000f, 3000f));
		blockNode.bound = m_rootBound;
		nodeList.Add(blockNode);
	}

	public BlockTree(List<Transform> transList, int blockCapacity = 50)
	{
		this.blockCapacity = Mathf.Clamp(blockCapacity, 2, 500);
		m_rootBound = GetRealBound(transList);
		Vector3 size = m_rootBound.size;
		if (size.x == 0f)
		{
			size.x = 10f;
		}
		if (size.y == 0f)
		{
			size.y = 10f;
		}
		if (size.z == 0f)
		{
			size.z = 10f;
		}
		m_rootBound.size = size * 1.5f;
		BlockNode item = new BlockNode
		{
			bound = m_rootBound
		};
		nodeList.Add(item);
		foreach (Transform trans in transList)
		{
			Add(trans);
		}
	}

	public void Add(Transform trans)
	{
		SelectNodeToInsert(nodeList, trans);
	}

	private bool SelectNodeToInsert(List<BlockNode> list, Transform trans)
	{
		for (int num = list.Count - 1; num >= 0; num--)
		{
			BlockNode blockNode = list.get_Item(num);
			if (blockNode.bound.Contains(trans.position))
			{
				return InsertNode(blockNode, trans);
			}
		}
		return false;
	}

	private bool InsertNode(BlockNode node, Transform trans)
	{
		bool flag = node.capacity >= blockCapacity;
		if (flag)
		{
			List<BlockNode> list = SplitBlock(node);
			SelectNodeToInsert(list, trans);
			nodeList.Remove(node);
			nodeList.AddRange(list);
			return flag;
		}
		node.transList.Add(trans);
		return flag;
	}

	private List<BlockNode> SplitBlock(BlockNode node)
	{
		List<BlockNode> list = new List<BlockNode>();
		Bounds realBound = GetRealBound(node.transList);
		Vector3 center = realBound.center;
		Vector3 size = realBound.size;
		BlockNode blockNode = new BlockNode();
		BlockNode blockNode2 = new BlockNode();
		Vector3 max = node.bound.max;
		Vector3 min = node.bound.min;
		if (size.x > size.y && size.x > size.z)
		{
			blockNode.bound.SetMinMax(min, new Vector3(center.x, max.y, max.z));
			blockNode2.bound.SetMinMax(new Vector3(center.x, min.y, min.z), max);
			foreach (Transform trans3 in node.transList)
			{
				if (trans3.position.x < center.x)
				{
					blockNode.InsertTrans(trans3);
				}
				else
				{
					blockNode2.InsertTrans(trans3);
				}
			}
		}
		else if (size.y > size.x && size.y > size.z)
		{
			Debug.LogError("建议高度单独划分~");
			if (size.x > size.z)
			{
				blockNode.bound.SetMinMax(min, new Vector3(center.x, max.y, max.z));
				blockNode2.bound.SetMinMax(new Vector3(center.x, min.y, min.z), max);
				foreach (Transform trans4 in node.transList)
				{
					if (trans4.position.x < center.x)
					{
						blockNode.InsertTrans(trans4);
					}
					else
					{
						blockNode2.InsertTrans(trans4);
					}
				}
			}
			else if (size.x < size.z)
			{
				blockNode.bound.SetMinMax(min, new Vector3(max.x, max.y, center.z));
				blockNode2.bound.SetMinMax(new Vector3(min.x, min.y, center.z), max);
				foreach (Transform trans5 in node.transList)
				{
					if (trans5.position.z < center.z)
					{
						blockNode.InsertTrans(trans5);
					}
					else
					{
						blockNode2.InsertTrans(trans5);
					}
				}
			}
			else
			{
				blockNode.bound.SetMinMax(min, new Vector3(max.x, max.y, center.z));
				blockNode2.bound.SetMinMax(new Vector3(min.x, min.y, center.z), max);
				double num = (double)node.capacity * 0.5;
				if (num > 0.0)
				{
					num--;
				}
				for (int i = 0; i < node.capacity; i++)
				{
					Transform trans = node.transList.get_Item(i);
					if ((double)i > num)
					{
						blockNode.InsertTrans(trans);
					}
					else
					{
						blockNode2.InsertTrans(trans);
					}
				}
			}
		}
		else if (size.z > size.x && size.z > size.y)
		{
			blockNode.bound.SetMinMax(min, new Vector3(max.x, max.y, center.z));
			blockNode2.bound.SetMinMax(new Vector3(min.x, min.y, center.z), max);
			foreach (Transform trans6 in node.transList)
			{
				if (trans6.position.z < center.z)
				{
					blockNode.InsertTrans(trans6);
				}
				else
				{
					blockNode2.InsertTrans(trans6);
				}
			}
		}
		else
		{
			blockNode.bound.SetMinMax(min, new Vector3(max.x, max.y, center.z));
			blockNode2.bound.SetMinMax(new Vector3(min.x, min.y, center.z), max);
			double num2 = (double)node.capacity * 0.5;
			if (num2 > 0.0)
			{
				num2--;
			}
			for (int j = 0; j < node.capacity; j++)
			{
				Transform trans2 = node.transList.get_Item(j);
				if ((double)j > num2)
				{
					blockNode.InsertTrans(trans2);
				}
				else
				{
					blockNode2.InsertTrans(trans2);
				}
			}
		}
		list.Add(blockNode);
		list.Add(blockNode2);
		return list;
	}

	public Bounds GetRealBound(List<Transform> transList)
	{
		Bounds result = default;
		if (transList.Count > 0)
		{
			Transform transform = transList.get_Item(0);
			result.SetMinMax(transform.position, transform.position);
			for (int i = 1; i < transList.Count; i++)
			{
				Vector3 position = transList.get_Item(i).position;
				Vector3 min = result.min;
				Vector3 max = result.max;
				if (min.x > position.x)
				{
					min.x = position.x;
				}
				else if (max.x < position.x)
				{
					max.x = position.x;
				}
				if (min.y > position.y)
				{
					min.y = position.y;
				}
				else if (max.y < position.y)
				{
					max.y = position.y;
				}
				if (min.z > position.z)
				{
					min.z = position.z;
				}
				else if (max.z < position.z)
				{
					max.z = position.z;
				}
				result.SetMinMax(min, max);
			}
		}
		return result;
	}

	public Dictionary<Transform, int> GenerateBlockID()
	{
		Dictionary<Transform, int> dictionary = new Dictionary<Transform, int>();
		for (int i = 0; i < nodeList.Count; i++)
		{
			BlockNode blockNode = nodeList.get_Item(i);
			blockNode.blockID = i + 1;
			foreach (Transform trans in blockNode.transList)
			{
				dictionary.Add(trans, blockNode.blockID);
			}
		}
		return dictionary;
	}
}
