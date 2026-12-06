using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_CharacterActivity_Boss_History : Proto_Base
{
	private delegate void delegateCreateForm(int actId, int dungeonId);

	public ProtoData_CharacterActivity_Boss_History DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/challenge/info" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_CharacterActivity_Boss_History()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int actId, int dungeonId)
	{
		_form = new WWWForm();
		AddValue("actId", actId);
		AddValue("dungeonId", dungeonId);
	}
}
