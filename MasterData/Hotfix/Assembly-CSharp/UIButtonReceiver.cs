public abstract class UIButtonReceiver : HIDInputMono, PHOGFDNJFID
{
	private HIDInputBindMainPage MAHPHEKDJFC;

	public abstract bool IFKPJJBMAMA(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG);

	protected UIButtonReceiver()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEE*/;
	}

	protected virtual void NOKIMNOHPBO()
	{
	}

	public HIDInputBindMainPage IGNIHPPEKHK()
	{
		return MAHPHEKDJFC;
	}

	protected override void PMMCMFCDMEI()
	{
		MAHPHEKDJFC?.HCHBDIFHHLC(this);
	}

	protected override void AADOHGMEKHM()
	{
		if (MAHPHEKDJFC == null)
		{
			MAHPHEKDJFC = GetComponentInParent<HIDInputBindMainPage>();
		}
		if (MAHPHEKDJFC != null)
		{
			MAHPHEKDJFC.LCPMNAPPIEL(this);
		}
	}
}
