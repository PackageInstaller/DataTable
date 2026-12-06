using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ItemCombine__suitCombine : Proto_Base
{
	private delegate void delegateCreateForm(int id, int count, int attr);

	public ProtoData_ItemCombine__combine DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newequip/suit/combine" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_ItemCombine__suitCombine()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id, int count, int attr)
	{
		_form = new WWWForm();
		AddValue("id", id);
		AddValue("count", count);
		AddValue("attr", attr);
	}
}
