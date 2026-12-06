using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_GVETeam_createTeam : Proto_Base
{
	private delegate void delegateCreateForm(int actId, int pub, int las, string pwd);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/pvp/teamCreate" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_GVETeam_createTeam()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int actId, int pub, int las, string pwd)
	{
		_form = new WWWForm();
		AddValue("actId", actId);
		AddValue("public", pub);
		AddValue("lvl", las);
		AddValue("pwd", pwd);
	}
}
