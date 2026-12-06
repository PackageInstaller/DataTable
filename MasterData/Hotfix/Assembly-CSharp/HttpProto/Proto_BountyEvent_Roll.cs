using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_BountyEvent_Roll : Proto_Base
{
	private delegate void delegateCreateForm(int pos);

	public ProtoData_BountyEvent_Roll DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/wanted/roll" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_BountyEvent_Roll()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int pos)
	{
		_form = new WWWForm();
		AddValue("pos", pos.ToString());
	}
}
