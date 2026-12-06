using CommonFrameWork;
using GF2.Message;

public sealed class MEDOCNALCHF : PCEPNDJDGOD
{
	private uint FLAGOKDGNPL;

	private uint FCPGFIFHLFO;

	private uint KKLDDNLAGHN;

	public override uint ODFNNDKHJOC => FLAGOKDGNPL;

	protected override void MHEEICBDOEE()
	{
	}

	public void LPGHBBNLIFA(uint FLAGOKDGNPL, uint FCPGFIFHLFO, uint KKLDDNLAGHN)
	{
		this.FLAGOKDGNPL = FLAGOKDGNPL;
		this.FCPGFIFHLFO = FCPGFIFHLFO;
		this.KKLDDNLAGHN = KKLDDNLAGHN;
	}

	public MEDOCNALCHF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	protected override void BJFOOFKNDEM()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnClickLobbyInteraction, NDLEMPFINCE);
	}

	protected override void CFHGLIJENFG()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnClickLobbyInteraction, NDLEMPFINCE);
	}

	public override bool NDPNBENBNIG()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void NDLEMPFINCE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		DIIPMHFOPOD dIIPMHFOPOD = (DIIPMHFOPOD)IHIJNGMLPPK.NGKDJOAJPGD;
		if (dIIPMHFOPOD.HGDCIDANMCL == FCPGFIFHLFO && dIIPMHFOPOD.LPKHEECLCMA == KKLDDNLAGHN)
		{
			BHJJHABHLIL();
		}
	}
}
