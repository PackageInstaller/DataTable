using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Dispatch_start : Proto_Base
{
	private delegate void delegateCreateForm(string id, List<int> team);

	public ProtoData_Dispatch_info DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dispatch/start" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Dispatch_start()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string id, List<int> team)
	{
		_form = new WWWForm();
		AddValue("id", id);
		AddValue("team", Parser.GetJsonStringOfList(team));
	}
}
