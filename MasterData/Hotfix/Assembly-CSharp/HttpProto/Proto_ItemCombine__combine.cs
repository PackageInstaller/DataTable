using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ItemCombine__combine : Proto_Base
{
	private delegate void delegateCreateForm(int in_id, int in_num);

	public ProtoData_ItemCombine__combine DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/combine" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_ItemCombine__combine()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_id, int in_num)
	{
		_form = new WWWForm();
		AddValue("id", in_id.ToString());
		AddValue("num", in_num.ToString());
	}
}
