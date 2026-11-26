using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using UnityEngine;

namespace Lens.Framework.Managers;

public class PackNode : IClass
{
	public AtlasRegin regin;

	public PackNode parent;

	public List<PackNode> children;

	public BinaryBinPacker binPacker;

	public bool isLeaf
	{
		get
		{
			if (children != null)
			{
				return children.Count == 0;
			}
			return true;
		}
	}

	public bool used
	{
		get
		{
			if (regin.id <= 0)
			{
				return !isLeaf;
			}
			return true;
		}
	}

	public RectInt rect => regin.rect;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public PackNode AddChild(RectInt rect)
	{
		if (children == null)
		{
			children = AzurCollectionPool<List<PackNode>, PackNode>.Get();
		}
		PackNode packNode = ClassManager.Get<PackNode>();
		packNode.parent = this;
		packNode.binPacker = binPacker;
		packNode.regin = new AtlasRegin(0, rect);
		children.Add(packNode);
		return packNode;
	}

	public PackNode TryOccupied(int width, int height)
	{
		return FindBest(width, height)?.Split(width, height);
	}

	public void Free(bool isParentDetect = false)
	{
		regin.id = 0;
		ClearChildren();
		if (isParentDetect)
		{
			parent?.TryMergeChildren();
		}
	}

	public PackNode Split(int width, int height)
	{
		binPacker?.NotifyNodeOccupied(this);
		RectInt rectInt = new RectInt(rect.x, rect.y, width, height);
		int num = rect.width - rectInt.width;
		if (num > 0)
		{
			RectInt rectInt2 = new RectInt(rectInt.x + rectInt.width, rect.y, num, rect.height);
			PackNode freeNode = AddChild(rectInt2);
			binPacker?.NotifyFreeNode(freeNode);
		}
		int num2 = rect.height - rectInt.height;
		if (num2 > 0)
		{
			RectInt rectInt3 = new RectInt(rect.x, rectInt.y + rectInt.height, rectInt.width, num2);
			PackNode freeNode2 = AddChild(rectInt3);
			binPacker?.NotifyFreeNode(freeNode2);
		}
		if (!isLeaf)
		{
			return AddChild(rectInt);
		}
		return this;
	}

	public PackNode FindBest(int width, int height)
	{
		if (width <= 0 || height <= 0 || width > rect.width || height > rect.height)
		{
			return null;
		}
		PackNode bestNode = null;
		int bestArea = int.MaxValue;
		FindBestRecursive(width, height, ref bestNode, ref bestArea);
		return bestNode;
	}

	private void FindBestRecursive(int width, int height, ref PackNode bestNode, ref int bestArea)
	{
		if (width > rect.width || height > rect.height)
		{
			return;
		}
		if (!used)
		{
			if (regin.Contains(width, height))
			{
				int num = rect.width * rect.height;
				int num2 = width * height;
				if (num == num2)
				{
					bestNode = this;
					bestArea = num;
				}
				else if (num < bestArea)
				{
					bestNode = this;
					bestArea = num;
				}
			}
		}
		else
		{
			if (children == null)
			{
				return;
			}
			List<(PackNode, int)> list = new List<(PackNode, int)>(children.Count);
			for (int i = 0; i < children.Count; i++)
			{
				PackNode packNode = children.get_Item(i);
				int item = packNode.rect.width * packNode.rect.height;
				if (packNode.rect.width >= width && packNode.rect.height >= height)
				{
					list.Add((packNode, item));
				}
			}
			list.Sort(((PackNode node, int area) a, (PackNode node, int area) b) => a.area.CompareTo(b.area));
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				(PackNode, int) tuple = list.get_Item(num3);
				var (packNode2, _) = tuple;
				if (tuple.Item2 < bestArea)
				{
					packNode2.FindBestRecursive(width, height, ref bestNode, ref bestArea);
					if (bestArea == width * height)
					{
						break;
					}
					continue;
				}
				break;
			}
		}
	}

	public bool TryMergeChildren()
	{
		if (isLeaf)
		{
			return false;
		}
		for (int i = 0; i < children.Count; i++)
		{
			if (children.get_Item(i).used)
			{
				return false;
			}
		}
		ClearChildren();
		if (!used && isLeaf)
		{
			binPacker?.NotifyFreeNode(this);
		}
		parent?.TryMergeChildren();
		return true;
	}

	private void ClearChildren()
	{
		if (children != null)
		{
			for (int i = 0; i < children.Count; i++)
			{
				children.get_Item(i).ClearChildren();
				ClassManager.Free(children.get_Item(i));
			}
			AzurCollectionPool<List<PackNode>, PackNode>.Release(children);
			children = null;
		}
	}

	public void OnReset()
	{
		regin = default;
		parent = null;
		binPacker = null;
		ClearChildren();
	}
}
