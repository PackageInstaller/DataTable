using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_GuideBook_GetReward : Proto_Base
{
	private delegate void delegateCreateForm(int[] list);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/guide/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_GuideBook_GetReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int[] list)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfCharacterArray(list));
	}
}
