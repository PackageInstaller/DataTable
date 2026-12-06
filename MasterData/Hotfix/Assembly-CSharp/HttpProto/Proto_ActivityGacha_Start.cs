using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ActivityGacha_Start : Proto_Base
{
	private delegate void delegateCreateForm(int poolId, int count);

	public ProtoData_ActivityGacha_GachaResult DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/lottery" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_ActivityGacha_Start()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int poolId, int count)
	{
		_form = new WWWForm();
		AddValue("poolId", poolId);
		AddValue("count", count);
	}
}
