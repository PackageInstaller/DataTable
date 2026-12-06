using System.Collections.Generic;

public class FNHHJLNCDCI
{
	public class IDFCAKOPLBE
	{
		public readonly bool GGKJCGLJEKO;

		public readonly float CKJKEOBCBPG;

		public readonly float INPPOOGDNOC;

		public readonly float NPODNNFPABF;

		public readonly float JDBGDGCFKLN;

		public readonly float PKEAOKDFOCI;

		public readonly float KEDOICFMELD;

		public readonly float EDAALDENGOI;

		public readonly float PMGFJMJAMEN;

		public readonly float GLAPAGBNEII;

		public readonly bool BCDMOPBHKJL;

		public IDFCAKOPLBE(FENHIAIDINA PGNGAOJMPEF)
		{
			string[] array = PGNGAOJMPEF.FPMDJCJLLFN.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array.Length == 3)
			{
				CKJKEOBCBPG = float.Parse(array[0]);
				INPPOOGDNOC = float.Parse(array[2]);
				NPODNNFPABF = float.Parse(array[1]);
			}
			string[] array2 = PGNGAOJMPEF.EBPCPPNNFLF.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array2.Length == 3)
			{
				JDBGDGCFKLN = float.Parse(array2[0]);
				PKEAOKDFOCI = float.Parse(array2[2]);
				KEDOICFMELD = float.Parse(array2[1]);
			}
			string[] array3 = PGNGAOJMPEF.DJKMEPDLHDA.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array3.Length == 3)
			{
				EDAALDENGOI = float.Parse(array3[0]);
				PMGFJMJAMEN = float.Parse(array3[2]);
				GLAPAGBNEII = float.Parse(array3[1]);
			}
			GGKJCGLJEKO = PGNGAOJMPEF.NKICGHKAPFF == 1;
			BCDMOPBHKJL = PGNGAOJMPEF.KEBKEMLGMJG == 1;
		}
	}

	private IDFCAKOPLBE JGLFIBMLMAB;

	private bool GMAJBLPHHOK;

	public IDFCAKOPLBE DIOIFHDNCBH => JGLFIBMLMAB;

	public bool CEJHGHDMNPM => GMAJBLPHHOK;

	public bool HJCPNBLECMN
	{
		get
		{
			if (GMAJBLPHHOK)
			{
				return JGLFIBMLMAB.BCDMOPBHKJL;
			}
			return false;
		}
	}

	public bool LCOIFBEAHKO
	{
		get
		{
			if (GMAJBLPHHOK)
			{
				return JGLFIBMLMAB.GGKJCGLJEKO;
			}
			return false;
		}
	}

	public void LPGHBBNLIFA(uint PAPNJOHELJJ)
	{
		JPPMBNOKHNM dataById = LKPKEOCIFAI.FOJKHCCHCBE.GetDataById(PAPNJOHELJJ, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		using IEnumerator<uint> enumerator = dataById.BJHIGAPDGBP.GetEnumerator();
		if (enumerator.MoveNext())
		{
			uint current = enumerator.Current;
			FENHIAIDINA dataById2 = LKPKEOCIFAI.BKKOFGBGMDE.GetDataById(current);
			JGLFIBMLMAB = new IDFCAKOPLBE(dataById2);
			GMAJBLPHHOK = true;
			DOIAAKIFOEE.MEADEDBENEP = true;
		}
	}

	public void GCOIBHGFMOC()
	{
		GMAJBLPHHOK = false;
		JGLFIBMLMAB = null;
		DOIAAKIFOEE.MEADEDBENEP = false;
	}

	public FNHHJLNCDCI()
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
}
