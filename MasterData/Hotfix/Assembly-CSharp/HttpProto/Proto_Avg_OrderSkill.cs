using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Avg_OrderSkill : Proto_Base
{
	private delegate void delegateCreateForm(List<int> skills);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/avg/save/skills" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Avg_OrderSkill()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> skills)
	{
		_form = new WWWForm();
		AddValue("skills", Parser.GetJsonStringOfList(skills));
	}
}
