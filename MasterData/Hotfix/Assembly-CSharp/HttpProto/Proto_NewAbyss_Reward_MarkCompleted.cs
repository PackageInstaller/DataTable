using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_NewAbyss_Reward_MarkCompleted : Proto_Base
{
	private delegate void delegateCreateForm(List<int> list);

	public int[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newAbyss/reward/completed" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_NewAbyss_Reward_MarkCompleted()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> list)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfList(list));
	}
}
