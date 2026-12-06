using System.Collections.Generic;
using UnityEngine;

public class FilterNode
{
	public CardFilterType FilterType;

	public CardFilterType ChildFilterType;

	public CardFilterType RootType;

	public int Index;

	public int FilterParamId;

	public int ParentNode;

	public bool IsSelected;

	public List<int> ChildNode;

	public FilterNode(int index, CardFilterType filterType, CardFilterType childFilterType, CardFilterType rootType, int filterParamId, int parentNode, bool isSelected)
	{
		Index = index;
		FilterType = filterType;
		ChildFilterType = childFilterType;
		RootType = rootType;
		FilterParamId = filterParamId;
		ParentNode = parentNode;
		IsSelected = isSelected;
		ChildNode = new List<int>();
		if (rootType > CardFilterType.AllCamp)
		{
			Debug.LogError("传入的根节点类型错误，需要修改代码");
			RootType = CardFilterType.AllSoldier;
		}
	}

	public void SetChild(int childIndex)
	{
		ChildNode.Add(childIndex);
	}
}
