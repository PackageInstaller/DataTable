using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Team_SelectTeamLeadeer : Proto_Base
{
	private delegate void delegateCreateForm(int buddyid);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/team/selectTeamLeader" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Team_SelectTeamLeadeer()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int buddyid)
	{
		_form = new WWWForm();
		AddValue("buddyId", buddyid.ToString());
	}
}
