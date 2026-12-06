using System.Collections.Generic;
using UnityEngine;

public class KitFilterNode
{
	public CardKitFilterType FilterType;

	public CardKitFilterType ChildFilterType;

	public CardKitFilterType RootType;

	public int Index;

	public int FilterParamId;

	public int ParentNode;

	public bool IsSelected;

	public List<int> ChildNode;

	public KitFilterNode(int index, CardKitFilterType filterType, CardKitFilterType childFilterType, CardKitFilterType rootType, int filterParamId, int parentNode, bool isSelected)
	{
		Index = index;
		FilterType = filterType;
		ChildFilterType = childFilterType;
		RootType = rootType;
		FilterParamId = filterParamId;
		ParentNode = parentNode;
		IsSelected = isSelected;
		ChildNode = new List<int>();
		if (rootType > CardKitFilterType.AllKitType)
		{
			Debug.LogError("传入的根节点类型错误，需要修改代码");
			RootType = CardKitFilterType.AllSoldier;
		}
	}

	public void SetChild(int childIndex)
	{
		ChildNode.Add(childIndex);
	}
}
