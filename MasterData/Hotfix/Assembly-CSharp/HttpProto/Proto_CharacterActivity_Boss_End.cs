using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_CharacterActivity_Boss_End : Proto_Base
{
	private delegate void delegateCreateForm(int score, int dungeonId, List<int> team, int count);

	public ProtoData_CharacterActivity_Boss_Result[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/challenge/end" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_CharacterActivity_Boss_End()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int score, int dungeonId, List<int> team, int count)
	{
		_form = new WWWForm();
		AddValue("score", score);
		AddValue("dungeonId", dungeonId);
		AddValue("team", Parser.GetJsonStringOfList(team));
		AddValue("count", count);
	}
}
