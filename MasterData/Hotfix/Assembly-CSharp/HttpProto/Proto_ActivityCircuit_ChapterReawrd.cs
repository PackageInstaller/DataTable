using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ActivityCircuit_ChapterReawrd : Proto_Base
{
	private delegate void delegateCreateForm(List<int> list);

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/circuit/reward/chapter" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_ActivityCircuit_ChapterReawrd()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> list)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfList(list));
	}
}
