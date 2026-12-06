using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BlackInfoCtrl : HotBehaviour
{
	public Transform ItemParent;

	public RectTransform ItemField;

	public VerticalLayoutGroup ItemGrid;

	public GameObject NoFriend;

	public void InitData(object initFriendsInfo)
	{
		Common.ClearChilds(ItemParent);
		List<object> list = initFriendsInfo as List<object>;
		for (int i = 0; i < list.Count; i++)
		{
			Dictionary<string, object> dictionary = list.get_Item(i) as Dictionary<string, object>;
			string areaId = dictionary.get_Item("areaId").ToString();
			string name = dictionary.get_Item("nickname").ToString();
			string lv = dictionary.get_Item("level").ToString();
			string uid = dictionary.get_Item("uid").ToString();
			OnAddFriend(name, lv, uid, areaId);
		}
		if (list.Count == 0)
		{
			NoFriend.SetActive(value: true);
		}
		else
		{
			NoFriend.SetActive(value: false);
		}
	}

	public void OnAddFriend(string name, string lv, string uid, string areaId)
	{
		BlackItemsCtrl friendsItem = BlackItemsCtrl.GetFriendsItem(ItemParent);
		friendsItem.InitShow(uid, name, lv, isCheck: true, areaId);
		friendsItem.gameObject.SetActive(value: true);
	}
}
