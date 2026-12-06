using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Gacha__selectReward : Proto_Base
{
	private delegate void delegateCreateForm(int id, int target);

	public ProtoData_Gacha__selectReward DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/gacha/select/reward" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Gacha__selectReward()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id, int target)
	{
		_form = new WWWForm();
		AddValue("id", id.ToString());
		AddValue("target", target.ToString());
	}
}
