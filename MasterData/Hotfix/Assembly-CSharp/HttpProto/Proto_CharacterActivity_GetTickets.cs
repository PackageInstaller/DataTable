using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_CharacterActivity_GetTickets : Proto_Base
{
	private delegate void delegateCreateForm(List<int> actIds);

	public ProtoData_CharacterActivity_Tickets[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/point/list" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_CharacterActivity_GetTickets()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> actIds)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfList(actIds));
	}
}
