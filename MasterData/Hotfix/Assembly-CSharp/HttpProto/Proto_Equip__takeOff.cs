using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Equip__takeOff : Proto_Base
{
	private delegate void delegateCreateForm(int in_buddyId, int in_positionId, long in_equipId);

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/equip/takeoff" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Equip__takeOff()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_buddyId, int in_positionId, long in_equipId)
	{
		_form = new WWWForm();
		AddValue("buddyid", in_buddyId.ToString());
		AddValue("positionid", in_positionId.ToString());
		AddValue("itemid", in_equipId.ToString());
	}
}
