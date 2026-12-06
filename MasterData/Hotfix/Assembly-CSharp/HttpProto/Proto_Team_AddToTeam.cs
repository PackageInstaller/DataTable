using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Team_AddToTeam : Proto_Base
{
	private delegate void delegateCreateForm(int pos, int buddyid);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/team/addToTeam" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Team_AddToTeam()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int pos, int buddid)
	{
		_form = new WWWForm();
		AddValue("buddyId", buddid.ToString());
	}
}
