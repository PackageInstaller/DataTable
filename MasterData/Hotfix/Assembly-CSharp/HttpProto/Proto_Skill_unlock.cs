using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Skill_unlock : Proto_Base
{
	private delegate void delegateCreateForm(int in_charId, int in_skillId, int in_flag);

	public ProtoData_Skill_levelUp DATA;

	public ProtoData_UseItem[] USE_ITEMLIST;

	public ProtoData_UseItem[] _USE_ITEMLIST => USE_ITEMLIST ?? new ProtoData_UseItem[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/buddy/unlockSkill" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Skill_unlock()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_charId, int in_skillId, int in_flag)
	{
		_form = new WWWForm();
		AddValue("characterId", in_charId.ToString());
		AddValue("skillId", in_skillId.ToString());
		AddValue("flag", in_flag.ToString());
	}
}
