using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Gacha__lotterys : Proto_Base
{
	private delegate void delegateCreateForm(int in_poolId, int in_count);

	public ProtoData_Gacha__lotteryResult DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/gacha/lottery" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Gacha__lotterys()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_poolId, int in_count)
	{
		_form = new WWWForm();
		AddValue("poolId", in_poolId.ToString());
		AddValue("count", in_count.ToString());
	}
}
