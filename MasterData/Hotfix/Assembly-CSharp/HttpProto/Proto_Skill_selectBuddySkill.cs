using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Skill_selectBuddySkill : Proto_Base
{
	private delegate void delegateCreateForm(int in_charId, int[] in_selectedSkill);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/buddy/selectSkill" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Skill_selectBuddySkill()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_charId, int[] in_selectedSkill)
	{
		_form = new WWWForm();
		AddValue("characterId", in_charId.ToString());
		AddValue("selectSkills", Parser.GetJsonStringOfCharacterSkill(in_charId, in_selectedSkill));
	}
}
