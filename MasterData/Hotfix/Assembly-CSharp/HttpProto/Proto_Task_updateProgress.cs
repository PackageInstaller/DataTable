using System;
using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Task_updateProgress : Proto_Base
{
	private delegate void delegateCreateForm(List<VecIntIntStrInt> in_list);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/task/some/update" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Task_updateProgress()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<VecIntIntStrInt> in_list)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfTaskUpdate(in_list));
	}
}
