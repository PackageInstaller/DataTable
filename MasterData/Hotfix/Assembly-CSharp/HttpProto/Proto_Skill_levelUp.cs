using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Skill_levelUp : Proto_Base
{
	private delegate void delegateCreateForm(int in_charId, int in_skillId);

	public ProtoData_UseItem[] DATA;

	public ProtoData_UseItem[] _DATA => DATA ?? new ProtoData_UseItem[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/update/skill" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Skill_levelUp()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_charId, int in_skillId)
	{
		_form = new WWWForm();
		AddValue("charaId", in_charId.ToString());
		AddValue("skillId", in_skillId.ToString());
	}
}
