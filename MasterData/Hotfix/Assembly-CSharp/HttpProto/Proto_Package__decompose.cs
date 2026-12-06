using System;
using System.Collections.Generic;
using GameLogic.Helper;

namespace HttpProto;

[Serializable]
public class Proto_Package__decompose : Proto_Base
{
	private delegate void delegateCreateForm(List<VecLongInt> in_list);

	public ProtoData_Package__decompose DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/decompose" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Package__decompose()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<VecLongInt> in_list)
	{
		AddValue("itemList", Parser.GetJsonStringOfDecomposeList(in_list));
	}
}
