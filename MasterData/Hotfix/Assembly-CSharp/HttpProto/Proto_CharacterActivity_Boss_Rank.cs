using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_CharacterActivity_Boss_Rank : Proto_Base
{
	private delegate void delegateCreateForm(int actId, int dungeonId, int count);

	public ProtoData_Boss_Rank DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/challenge/rank" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_CharacterActivity_Boss_Rank()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int actId, int dungeonId, int count)
	{
		_form = new WWWForm();
		AddValue("actId", actId);
		AddValue("dungeonId", dungeonId);
		AddValue("count", count);
	}
}
