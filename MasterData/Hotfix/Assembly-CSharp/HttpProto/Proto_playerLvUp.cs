using System;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_playerLvUp : Proto_Base
{
	private delegate void delegateCreateForm();

	public Proto_characterLvUp_DATA DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/gm/user/level_up/" + Singleton<PlayerManager>.Get().Master.UserID, in_strArgs);
	}

	public Proto_playerLvUp()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm()
	{
		_form = new WWWForm();
	}
}
