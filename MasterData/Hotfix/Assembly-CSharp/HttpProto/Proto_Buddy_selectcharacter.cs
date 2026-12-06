using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Buddy_selectcharacter : Proto_Base
{
	private delegate void delegateCreateForm(int buddyId, int characterId);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/buddy/selectCharacter" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Buddy_selectcharacter()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int buddyId, int characterId)
	{
		_form = new WWWForm();
		AddValue("buddyId", buddyId.ToString());
		AddValue("characterId", characterId.ToString());
	}
}
