using System;
using System.Collections.Generic;

namespace Lens.Gameplay.UI.Home;

public class ProductCombineLink
{
	private const int MAX_COUNT = 7;

	private List<ProductCombineLinkNode> list = new List<ProductCombineLinkNode>();

	public int Count => list.Count;

	public void Add(ProductCombineLinkNode node)
	{
		list.Add(node);
	}

	public void RemoveTo(ProductCombineLinkNode data, bool includeSelf)
	{
		int num = list.Count - 1;
		while (num >= 0)
		{
			ProductCombineLinkNode productCombineLinkNode = list.get_Item(num);
			if (includeSelf)
			{
				list.RemoveAt(num);
			}
			if (productCombineLinkNode.ItemID != data.ItemID)
			{
				if (!includeSelf)
				{
					list.RemoveAt(num);
				}
				num--;
				continue;
			}
			break;
		}
	}

	public void Clear()
	{
		list.Clear();
	}

	public List<ProductCombineLinkNode> ToList()
	{
		return list;
	}

	public void ForEach(Action<ProductCombineLinkNode> action)
	{
		foreach (ProductCombineLinkNode item in list)
		{
			action(item);
		}
	}

	public ProductCombineLinkNode Find(Predicate<ProductCombineLinkNode> predicate)
	{
		foreach (ProductCombineLinkNode item in list)
		{
			if (predicate(item))
			{
				return item;
			}
		}
		return null;
	}

	public bool IsMax()
	{
		return list.Count >= 7;
	}
}
