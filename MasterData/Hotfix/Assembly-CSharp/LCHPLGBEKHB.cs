using System;

public class LCHPLGBEKHB
{
	private int KNHOEHLCBBA;

	private float DHEJPAMOPPK;

	private int BNFJNMAKFFL;

	private int EAOIHILGHJK;

	public int FNLCIGPMGNH => KNHOEHLCBBA;

	public int FMHOEFPLBNC => EAOIHILGHJK;

	public void GGMBBFPLMHH(bool JHHAEDBHFEI = false)
	{
		KNHOEHLCBBA = 0;
		DHEJPAMOPPK = 0f;
		if (JHHAEDBHFEI)
		{
			EAOIHILGHJK = 0;
		}
	}

	public bool MNJCDHPHIBP(float FFABEPFMOEI = 1f)
	{
		DHEJPAMOPPK += FFABEPFMOEI;
		int num = 0;
		try
		{
			num = GFMath.FloorToInt(DHEJPAMOPPK);
		}
		catch
		{
			num = (int)Math.Floor(DHEJPAMOPPK);
		}
		if (num > 0)
		{
			KNHOEHLCBBA += num;
			EAOIHILGHJK += num;
			DHEJPAMOPPK -= num;
			return true;
		}
		return false;
	}

	public LCHPLGBEKHB()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public LCHPLGBEKHB(int FCHFLHJOAIO)
	{
		BNFJNMAKFFL = FCHFLHJOAIO;
	}

	public bool DPPEDLPDOOC()
	{
		return KNHOEHLCBBA >= BNFJNMAKFFL;
	}
}
