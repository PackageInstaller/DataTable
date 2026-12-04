using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public interface IUIList
{
	GameObject AddListItem();

	GameObject AddListItemFront();

	GameObject AddMultiItem(string templateName);

	GameObject AddMultiItemFront(string templateName);

	void IdleItem(GameObject gameObject);

	void IdleItemByIndex(int index);

	void IdleAll();

	int GetItemCount();

	GameObject GetItemByIndex(int index);

	List<GameObject> GetChildList();
}
