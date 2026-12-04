using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_ConfirmItem : UD_Confirm
{
	public List<int> costItemCidNums;

	public static UD_ConfirmItem Create(CfgNotice cfgNotice, string finelDesc, List<int> costItemCidNums, Action callConfirm, Action callCancel, Action callClose)
	{
		UD_ConfirmItem uD_ConfirmItem = ClassPool<UD_ConfirmItem>.Get();
		uD_ConfirmItem.cfgNotice = cfgNotice;
		uD_ConfirmItem.finalDesc = finelDesc;
		uD_ConfirmItem.costItemCidNums = costItemCidNums;
		uD_ConfirmItem.callBtnConfirm = callConfirm;
		uD_ConfirmItem.callBtnCancel = callCancel;
		uD_ConfirmItem.callBtnClose = callClose;
		return uD_ConfirmItem;
	}

	public override void OnPoolReset()
	{
		base.OnPoolReset();
		ListPool<int>.Put(costItemCidNums);
		costItemCidNums = null;
	}
}
