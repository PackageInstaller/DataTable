using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_pve__rank : Proto_Base
{
	private delegate void delegateCreateForm(int in_actId);

	public ProtoData_pve__rank[] RANK_LIST;

	public ProtoData_pve__rank[] _RANK_LIST => RANK_LIST ?? new ProtoData_pve__rank[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/pvp/getGveRankList" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_pve__rank()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_actId)
	{
		_form = new WWWForm();
		AddValue("actId", in_actId.ToString());
	}
}
