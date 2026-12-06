using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class LEIPAOOEBIJ : KKCKODPIGNM
{
	private int AMMLLANOIIM;

	protected override void BCMIACGNMLN()
	{
		base.BCMIACGNMLN();
		if (!(CKPOFGGPFPD is FPFHOOOKBPN fPFHOOOKBPN))
		{
			return;
		}
		GIBLGNHIBAB[] array = DMAIBPDOCDD.MHLBKMBMMJI.CEHFLNFNONE.FGHGKIBKNKH.MNOPONDEPEB;
		if (array != null && array.Length != 0)
		{
			if (array.Length <= AMMLLANOIIM)
			{
				AMMLLANOIIM = 0;
			}
			GIBLGNHIBAB gIBLGNHIBAB = array[AMMLLANOIIM];
			fPFHOOOKBPN.FLKEPOJDCPL(JHPJFMOGIBC.DMPICIMAGNL(gIBLGNHIBAB.IJFEJPCDBKJ), gIBLGNHIBAB.ECMOCKMILON);
		}
	}

	public override void PBDCKMCGLBN()
	{
		base.PBDCKMCGLBN();
		ABMCBOLACMJ = new JFGFJEMHNFP(this);
		ABMCBOLACMJ.Start();
	}

	public override void CPBHFLMNCNG()
	{
		AMMLLANOIIM++;
		base.CPBHFLMNCNG();
	}

	public void IJKIKOBFMFP(bool EJHDHKBBAOK, object NDADPNBIFNF)
	{
		if (!EJHDHKBBAOK)
		{
			DMAIBPDOCDD.LCCKJLDEKND.KBDIDMBGECK(NDADPNBIFNF);
			DMAIBPDOCDD.MHLBKMBMMJI?.BJABODABJCD?.GNPJDAHIBJJ();
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.DarKovLostServer, null, null);
			DMAIBPDOCDD.LCCKJLDEKND.OCGOJPKHKCH(NDADPNBIFNF, null, DGDIOEGPNOP: true);
		}
	}

	public LEIPAOOEBIJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA6*/;
	}

	public override void FGLHFNNDOOM()
	{
		base.FGLHFNNDOOM();
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network))
		{
			LoggerHelper.Info("[新暗区重连诊断] 暗区通道重连耗尽,交给会话兜底退出(OnConnectFailed_ForceToLogin)");
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.ReconnectFailed, "", null);
		COMOOCECGDF();
		DMAIBPDOCDD.MHLBKMBMMJI?.BJABODABJCD?.CMDIPCEEPHO("DarKovReconnectExhausted");
	}
}
