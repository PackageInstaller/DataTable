using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Gacha__poolHistory : Proto_Base
{
	private delegate void delegateCreateForm(int in_poolId);

	public int FLAG;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/gacha/islotterycard" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Gacha__poolHistory()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_poolId)
	{
		_form = new WWWForm();
		AddValue("poolid", in_poolId.ToString());
	}
}
