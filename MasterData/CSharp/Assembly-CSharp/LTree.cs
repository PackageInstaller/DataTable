using System.Collections.Generic;
using UnityEngine;

public class LTree : MonoBehaviour
{
	public int index;

	public bool openAndCloseOthers = true;

	public List<LTreeItem> listTreeItems;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void AddItem(LTreeItem treeItem)
	{
		listTreeItems.Add(treeItem);
	}

	public void SwitchTreeItem(int index)
	{
		if (listTreeItems.Count <= 0)
		{
			return;
		}
		if (listTreeItems.get_Item(index).open)
		{
			listTreeItems.get_Item(index).CloseWithAnimation();
			return;
		}
		int num = -1;
		for (int i = 0; i < listTreeItems.Count; i++)
		{
			if (listTreeItems.get_Item(i).open)
			{
				num = i;
				break;
			}
		}
		if (openAndCloseOthers && num != -1)
		{
			listTreeItems.get_Item(num).CloseWithAnimation();
		}
		listTreeItems.get_Item(index).OpenWithAnimation();
	}
}
