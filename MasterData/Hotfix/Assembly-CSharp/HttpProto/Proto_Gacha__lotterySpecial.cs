using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Gacha__lotterySpecial : Proto_Base
{
	private delegate void delegateCreateForm(int in_poolId, bool in_oneLottery);

	public ProtoData_Item[] GET_ITEMLIST;

	public ProtoData_UseItem[] USE_ITEMLIST;

	public ProtoData_Gacha__lottery_ruleData[] RULEDATA;

	public ProtoData_Item[] _GET_ITEMLIST => GET_ITEMLIST ?? new ProtoData_Item[0];

	public ProtoData_UseItem[] _USE_ITEMLIST => USE_ITEMLIST ?? new ProtoData_UseItem[0];

	public ProtoData_Gacha__lottery_ruleData[] _RULEDATA => RULEDATA ?? new ProtoData_Gacha__lottery_ruleData[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/gacha/special_lotterycard" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Gacha__lotterySpecial()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_poolId, bool in_oneLottery)
	{
		_form = new WWWForm();
		AddValue("poolid", in_poolId.ToString());
		AddValue("onelottery", in_oneLottery ? "1" : "2");
	}
}
