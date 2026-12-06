using CommonFrameWork;
using MiniGames.Motorcycle;

public class IJEDOJPGJBD
{
	public uint JDIOPLGDMBD;

	public DJCGKCBHCBE PAPJDGEPNMB;

	public float MKLGCENPBKL;

	public Character KNKKOKLLMCC;

	public float CBNEDKGBAFE;

	public HCEGKLFLLOC OCHPJOOGPJG;

	public IJEDOJPGJBD()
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

	public void Update()
	{
		OCHPJOOGPJG.LKOLLIOIEBI();
		if (MKLGCENPBKL <= 0f || MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - CBNEDKGBAFE >= MKLGCENPBKL)
		{
			KNKKOKLLMCC.PAGEJLGANJH(JDIOPLGDMBD);
		}
	}

	public void GMBACJEEACH(Character HGDKOCEEPPP, uint IAKBKOCGKEE)
	{
		CBNEDKGBAFE = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
		KNKKOKLLMCC = HGDKOCEEPPP;
		JDIOPLGDMBD = IAKBKOCGKEE;
		switch (PAPJDGEPNMB)
		{
		case DJCGKCBHCBE.ParalyzeEnemy:
			OCHPJOOGPJG = new FEBIKGKNKJI();
			break;
		case DJCGKCBHCBE.RangeGas:
			OCHPJOOGPJG = new OEANDMIEFIF();
			break;
		}
		OCHPJOOGPJG?.FAGHHFMMNLH(this);
		OCHPJOOGPJG?.BABKHNIDEKA();
	}

	public float DPNHHMCGAOC()
	{
		if (MKLGCENPBKL <= 0f)
		{
			return 0f;
		}
		return MKLGCENPBKL - (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - CBNEDKGBAFE);
	}

	public void OOBMAFNFHCM()
	{
		CBNEDKGBAFE = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
		OCHPJOOGPJG?.CGECMKLPJAO();
	}

	public void BPHECINOEEH()
	{
		OCHPJOOGPJG?.FBAOCFNNCNI();
	}
}
