using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Team_DelToTeam : Proto_Base
{
	private delegate void delegateCreateForm(int pos);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/team/delFromTeam" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Team_DelToTeam()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int pos)
	{
		_form = new WWWForm();
		AddValue("buddyId", pos.ToString());
	}
}
