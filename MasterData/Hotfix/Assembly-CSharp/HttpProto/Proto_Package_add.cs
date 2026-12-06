using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Package_add : Proto_Base
{
	private delegate void delegateCreateForm(int in_itemCsvId, int in_itemNum, int in_itemStar, int in_itemlevel, int in_entry);

	public ProtoData_Item[] DATA;

	public ProtoData_Item[] _GET_ITEMLIST => DATA ?? new ProtoData_Item[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/add" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Package_add()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_itemCsvId, int in_itemNum, int in_itemStar, int in_itemlevel, int in_entry)
	{
		_form = new WWWForm();
		AddValue("cItemId", in_itemCsvId.ToString());
		AddValue("itemNum", in_itemNum.ToString());
		AddValue("star", in_itemStar.ToString());
		AddValue("level", in_itemlevel.ToString());
		AddValue("entry", in_entry.ToString());
	}
}
