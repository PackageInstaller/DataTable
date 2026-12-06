using CommonFrameWork;
using GF2.Message;

public abstract class ENDBHLPHEKC : JDLFPCJFJHK
{
	protected ulong IHCHOJFOAAJ;

	public ulong GPNEDNDNELJ => IHCHOJFOAAJ;

	public abstract BECIJEEFCEB OLHHOHBGCGP { get; set; }

	protected abstract void GJDKIDGLNPM(bool NHGJFIGOIGG = false);

	public void DKJLEFNNDFI()
	{
		if (OLHHOHBGCGP.HasFlag(BECIJEEFCEB.Selected))
		{
			OLHHOHBGCGP ^= BECIJEEFCEB.Selected;
		}
		if (OLHHOHBGCGP == BECIJEEFCEB.NoSelect)
		{
			IFDOLALENLD();
		}
		else
		{
			MHNKCONJIJD();
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(DBPIFMNAPEO.OnSelectChange, null, null);
	}

	public abstract bool AKNNIFMCAHJ();

	public abstract void MADIPFCCMIB();

	protected abstract void LDDLGCPBFMJ();

	public void APGFNCOCDNP()
	{
		OLHHOHBGCGP |= BECIJEEFCEB.CanSelect;
		if (OLHHOHBGCGP.HasFlag(BECIJEEFCEB.HighLight))
		{
			OLHHOHBGCGP ^= BECIJEEFCEB.HighLight;
		}
		MHNKCONJIJD();
	}

	private void MHNKCONJIJD()
	{
		if (OLHHOHBGCGP.HasFlag(BECIJEEFCEB.Selected))
		{
			MADIPFCCMIB();
		}
		else if (OLHHOHBGCGP.HasFlag(BECIJEEFCEB.CanSelect))
		{
			CMLNJFAEFHI();
		}
		else if (OLHHOHBGCGP.HasFlag(BECIJEEFCEB.HighLight))
		{
			IBKBJFNKMKD();
		}
	}

	public void LPGHBBNLIFA(ulong IHCHOJFOAAJ)
	{
		this.IHCHOJFOAAJ = IHCHOJFOAAJ;
		OLHHOHBGCGP = BECIJEEFCEB.NoSelect;
	}

	protected virtual void MHEEICBDOEE()
	{
	}

	protected abstract void EANFJGHKCNK();

	public abstract void IFDOLALENLD();

	protected ENDBHLPHEKC()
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

	public abstract void IBKBJFNKMKD();

	public void DNNNKNKAEEC()
	{
		OLHHOHBGCGP = BECIJEEFCEB.HighLight;
		MHNKCONJIJD();
	}

	public abstract void OAIIEPEECLI();

	public void GCOIBHGFMOC()
	{
		MHEEICBDOEE();
	}

	public abstract void CMLNJFAEFHI();

	public void MLOGMAKDOEA()
	{
		OLHHOHBGCGP |= BECIJEEFCEB.Selected;
		if (OLHHOHBGCGP.HasFlag(BECIJEEFCEB.HighLight))
		{
			OLHHOHBGCGP ^= BECIJEEFCEB.HighLight;
		}
		MHNKCONJIJD();
		Singleton<MessageSystemEx>.Instance.SendMessage(DBPIFMNAPEO.OnSelectChange, null, null);
	}

	public void NALMLFBHNBK()
	{
		IHCHOJFOAAJ = 0uL;
		OLHHOHBGCGP = BECIJEEFCEB.NoSelect;
		EANFJGHKCNK();
	}
}
