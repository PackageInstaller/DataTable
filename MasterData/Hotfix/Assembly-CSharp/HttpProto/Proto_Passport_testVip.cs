using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Passport_testVip : Proto_Base
{
	private delegate void delegateCreateForm(int id);

	public ProtoData_Passport_vip DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/passport/set/vip" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Passport_testVip()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id)
	{
		_form = new WWWForm();
		AddValue("id", id.ToString());
	}
}
