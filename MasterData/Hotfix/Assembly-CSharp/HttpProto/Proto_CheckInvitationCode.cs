using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_CheckInvitationCode : Proto_Base
{
	private delegate void delegateCreateForm(string in_udid, string in_code);

	public ProtData_InvVerifyStatus DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return "/do/invitation/code";
	}

	public Proto_CheckInvitationCode()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string in_udid, string in_code)
	{
		_form = new WWWForm();
		AddValue("deviceUId", in_udid);
		if (!string.IsNullOrEmpty(in_code))
		{
			AddValue("inviteCode", in_code);
		}
	}
}
