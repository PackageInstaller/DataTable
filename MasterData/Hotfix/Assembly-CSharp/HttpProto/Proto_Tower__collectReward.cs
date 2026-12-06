using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Tower__collectReward : Proto_Base
{
	private delegate void delegateCreateForm();

	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/tower/reward/collector" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Tower__collectReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm()
	{
		_form = new WWWForm();
	}
}
