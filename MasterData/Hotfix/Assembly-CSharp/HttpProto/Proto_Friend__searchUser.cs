using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Friend__searchUser : Proto_Base
{
	private delegate void delegateCreateForm(string in_key);

	public ProtoData_Friend__brief DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/friend/search" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Friend__searchUser()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string in_key)
	{
		_form = new WWWForm();
		AddValue("searchkey", in_key);
	}
}
