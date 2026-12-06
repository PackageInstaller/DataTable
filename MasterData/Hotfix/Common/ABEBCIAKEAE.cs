using System.Collections.Generic;

public class ABEBCIAKEAE
{
	private List<uint> BKDHPOBCEMF;

	private bool[][] KGKDMPAAENL;

	private ushort OCOKJBLDFFD;

	private ushort BEMNKOPKJAG;

	private ushort KCEBGBAJOJJ;

	private ushort AFLNLPINBHC;

	public List<uint> JNIBKDIHGJA(uint FPLJLPAPCNB)
	{
		List<uint> list = new List<uint>();
		CHMBPKGNJAC(FPLJLPAPCNB);
		BKDHPOBCEMF.Add(FPLJLPAPCNB);
		while (BKDHPOBCEMF.Count > 0)
		{
			uint num = BKDHPOBCEMF.get_Item(BKDHPOBCEMF.Count - 1);
			BKDHPOBCEMF.RemoveAt(BKDHPOBCEMF.Count - 1);
			ushort num2 = OEOECJDKKGM.PNLPOAPCPPF(num);
			ushort num3 = OEOECJDKKGM.MGPCLHCKCHA(num);
			if (num2 < KCEBGBAJOJJ)
			{
				HNJAOOLCDAK((ushort)(num2 + 1), num3);
			}
			if (num2 > OCOKJBLDFFD)
			{
				HNJAOOLCDAK((ushort)(num2 - 1), num3);
			}
			if (num3 < AFLNLPINBHC)
			{
				HNJAOOLCDAK(num2, (ushort)(num3 + 1));
			}
			if (num3 > BEMNKOPKJAG)
			{
				HNJAOOLCDAK(num2, (ushort)(num3 - 1));
			}
			list.Add(num);
		}
		return list;
	}

	private bool NJHBIDKCMOE(uint OGCDMPENHOI)
	{
		ushort num = OEOECJDKKGM.PNLPOAPCPPF(OGCDMPENHOI);
		ushort num2 = OEOECJDKKGM.MGPCLHCKCHA(OGCDMPENHOI);
		return !KGKDMPAAENL[num - OCOKJBLDFFD][num2 - BEMNKOPKJAG];
	}

	public void CHMBPKGNJAC(int MDLJCPCEJCM, int JNMGEKPDOCF)
	{
		KGKDMPAAENL[MDLJCPCEJCM - OCOKJBLDFFD][JNMGEKPDOCF - BEMNKOPKJAG] = true;
	}

	private void HNJAOOLCDAK(ushort DDPIJLAGLOB, ushort FJCPOIPBBHC)
	{
		uint num = OEOECJDKKGM.OOMJHFMKNCA(DDPIJLAGLOB, FJCPOIPBBHC);
		if (NJHBIDKCMOE(num))
		{
			CHMBPKGNJAC(DDPIJLAGLOB, FJCPOIPBBHC);
			BKDHPOBCEMF.Add(num);
		}
	}

	public void CHMBPKGNJAC(uint OGCDMPENHOI)
	{
		ushort num = OEOECJDKKGM.PNLPOAPCPPF(OGCDMPENHOI);
		ushort num2 = OEOECJDKKGM.MGPCLHCKCHA(OGCDMPENHOI);
		KGKDMPAAENL[num - OCOKJBLDFFD][num2 - BEMNKOPKJAG] = true;
	}

	public ABEBCIAKEAE(ushort OCOKJBLDFFD, ushort KCEBGBAJOJJ, ushort BEMNKOPKJAG, ushort AFLNLPINBHC)
	{
		KGKDMPAAENL = new bool[KCEBGBAJOJJ - OCOKJBLDFFD + 1][];
		for (int i = 0; i < KGKDMPAAENL.Length; i++)
		{
			KGKDMPAAENL[i] = new bool[AFLNLPINBHC - BEMNKOPKJAG + 1];
		}
		BKDHPOBCEMF = new List<uint>();
		this.OCOKJBLDFFD = OCOKJBLDFFD;
		this.BEMNKOPKJAG = BEMNKOPKJAG;
		this.KCEBGBAJOJJ = KCEBGBAJOJJ;
		this.AFLNLPINBHC = AFLNLPINBHC;
	}
}
