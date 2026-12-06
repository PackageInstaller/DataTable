using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_battleFinish : Proto_Base
{
	private delegate void delegateCreateForm(int in_isWin, int in_battleTime, long in_teamhp1, long in_teamhp2, long in_teamhp3, long in_teamhpMax1, long in_teamhpMax2, long in_teamhpMax3);

	public ProtoData_Rogue_battleFinish DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/battle/finish" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Rogue_battleFinish()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_isWin, int in_battleTime, long in_teamhp1, long in_teamhp2, long in_teamhp3, long in_teamhpMax1, long in_teamhpMax2, long in_teamhpMax3)
	{
		_form = new WWWForm();
		AddValue("isWin", in_isWin.ToString());
		AddValue("battleTime", in_battleTime.ToString());
		AddValue("hpList", "[" + in_teamhp1 + "," + in_teamhp2 + "," + in_teamhp3 + "]");
		AddValue("hpMaxList", "[" + in_teamhpMax1 + "," + in_teamhpMax2 + "," + in_teamhpMax3 + "]");
	}
}
