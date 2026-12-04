using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_Confirm : UIBaseData
{
	public CfgNotice cfgNotice;

	public string finalDesc;

	public Action callBtnConfirm;

	public Action callBtnCancel;

	public Action callBtnClose;

	public override uint MaxStore => 10u;

	public static UD_Confirm Create(CfgNotice cfgNotice, string finelDesc, Action callConfirm, Action callCancel, Action callClose)
	{
		UD_Confirm uD_Confirm = ClassPool<UD_Confirm>.Get();
		uD_Confirm.cfgNotice = cfgNotice;
		uD_Confirm.finalDesc = finelDesc;
		uD_Confirm.callBtnConfirm = callConfirm;
		uD_Confirm.callBtnCancel = callCancel;
		uD_Confirm.callBtnClose = callClose;
		return uD_Confirm;
	}

	public override void OnPoolReset()
	{
		cfgNotice = null;
		finalDesc = null;
		callBtnConfirm = null;
		callBtnCancel = null;
		callBtnClose = null;
	}
}
