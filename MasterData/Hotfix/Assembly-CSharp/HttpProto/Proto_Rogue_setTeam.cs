using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_setTeam : Proto_Base
{
	private delegate void delegateCreateForm(List<int> in_list);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/set/team" + SessionVarify.Get() + "/{0}/{1}", in_strArgs);
	}

	public Proto_Rogue_setTeam()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<int> in_list)
	{
		_form = new WWWForm();
		AddValue("list", Parser.GetJsonStringOfList(in_list));
	}
}
