using System;
using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Package_consume_items : Proto_Base
{
	private delegate void delegateCreateForm(List<VecLongInt> in_list);

	public ProtoData_Package_useData[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/use/some" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Package_consume_items()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<VecLongInt> in_list)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfDecomposeList(in_list));
	}
}
