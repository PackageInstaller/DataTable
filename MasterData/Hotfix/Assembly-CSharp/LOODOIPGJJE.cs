using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class LOODOIPGJJE : CKDBPNGOEDK
{
	protected override void FAHBAIGEDHJ()
	{
		base.FAHBAIGEDHJ();
		Singleton<MessageSystemEx>.Instance.RemoveListener(NMGEPGLEION.LoginSucAndCanSendMessage, KJNHCNNOFOI);
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		Singleton<MessageSystemEx>.Instance.AddListener(NMGEPGLEION.LoginSucAndCanSendMessage, KJNHCNNOFOI);
	}

	protected override async void IAEAODFINFO()
	{
		GIBLGNHIBAB gIBLGNHIBAB = LBAGFFMFJLC.FGHGKIBKNKH.EAKHHICFHPB();
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			LoggerHelper.Info($"[新暗区重连诊断] 管线② CreateConnect 开始连接:拨暗区网关 {gIBLGNHIBAB.IJFEJPCDBKJ}:{gIBLGNHIBAB.ECMOCKMILON}");
		}
		Singleton<OLOPEGPBALI>.Instance.AJAJNEPOKBF(gIBLGNHIBAB.IJFEJPCDBKJ, gIBLGNHIBAB.ECMOCKMILON);
		if ((await LHECAAGFDDA<IAPDMKMFHNP>(AFKDMDMGOAJ.MsgScDarkZoneLogin)).Item2 != ADACNNHIHMJ.Success)
		{
			KJFBKFFEHOJ(JIOHDAJHPIN.FailedBack);
		}
	}

	public LOODOIPGJJE()
	{
		//IL_0004: Expected I8, but got Obj
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (long)((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void KJNHCNNOFOI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			LoggerHelper.Info("[新暗区重连诊断] ③ 连接成功:CreateConnect relogin 完成(LoginSucAndCanSendMessage)");
		}
		KJFBKFFEHOJ(JIOHDAJHPIN.Success);
	}
}
