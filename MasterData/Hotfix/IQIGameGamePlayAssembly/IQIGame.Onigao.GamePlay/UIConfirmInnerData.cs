using System;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class UIConfirmInnerData : IReusableClass
{
	public int id;

	public CfgNotice cfgNotice;

	public string finalDesc;

	public Action callBtnConfirm;

	public Action callBtnCancel;

	public Action callBtnClose;

	public bool canAwait;

	public long playerId;

	public uint MaxStore => 2u;

	public void OnReset()
	{
		id = 0;
		cfgNotice = null;
		finalDesc = null;
		callBtnConfirm = null;
		callBtnCancel = null;
		callBtnClose = null;
		canAwait = false;
		playerId = 0L;
	}
}
