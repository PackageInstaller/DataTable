using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Character_GetBrief : Proto_Base
{
	private delegate void delegateCreateForm(int in_userId, int[] buddys);

	public ProtoData_Friend_BuddyInfo[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/friend/get/chara" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Character_GetBrief()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int userId, int[] buddys)
	{
		_form = new WWWForm();
		AddValue("friendId", userId.ToString());
		AddValue("list", Parser.GetJsonStringOfCharacterArray(buddys));
	}
}
