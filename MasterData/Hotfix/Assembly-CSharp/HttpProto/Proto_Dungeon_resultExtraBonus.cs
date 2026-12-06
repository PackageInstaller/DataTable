using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Dungeon_resultExtraBonus : Proto_Base
{
	private delegate void delegateCreateForm(int in_levelId);

	public ProtoData_DungeonResultExtraBonusReward LOTTERY_REWARD_LSIT;

	public ProtoData_UseItem[] USE_ITEMLIST;

	public ProtoData_UseItem[] _USE_ITEMLIST => USE_ITEMLIST ?? new ProtoData_UseItem[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dungeon/lottery" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Dungeon_resultExtraBonus()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_levelId)
	{
		_form = new WWWForm();
		AddValue("levelId", in_levelId.ToString());
	}
}
