using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_rebron : Proto_Base
{
	private delegate void delegateCreateForm(int id);

	public ProtoData_Rogue_rebronData DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/reborn" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Rogue_rebron()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id)
	{
		_form = new WWWForm();
		AddValue("choice", id.ToString());
	}
}
