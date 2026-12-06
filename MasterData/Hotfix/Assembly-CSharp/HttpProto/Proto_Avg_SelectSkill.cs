using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Avg_SelectSkill : Proto_Base
{
	private delegate void delegateCreateForm(int select, int abandon);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/avg/set/skill" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Avg_SelectSkill()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int select, int abandon)
	{
		_form = new WWWForm();
		AddValue("skillId", select);
		AddValue("removeId", abandon);
	}
}
