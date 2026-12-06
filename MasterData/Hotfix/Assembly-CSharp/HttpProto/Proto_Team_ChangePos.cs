using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Team_ChangePos : Proto_Base
{
	private delegate void delegateCreateForm(int buddyid, int pos);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/team/changePos" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Team_ChangePos()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int pos, int buddid)
	{
		_form = new WWWForm();
		AddValue("srcPos", buddid.ToString());
		AddValue("descPos", pos.ToString());
	}
}
