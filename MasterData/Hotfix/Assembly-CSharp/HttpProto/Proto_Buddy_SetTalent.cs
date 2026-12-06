using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Buddy_SetTalent : Proto_Base
{
	private delegate void delegateCreateForm(int charId, List<int> talents);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/update/talent" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Buddy_SetTalent()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int charId, List<int> talents)
	{
		_form = new WWWForm();
		AddValue("charaId", charId);
		AddValue("talents", Parser.GetJsonStringOfList(talents));
	}
}
