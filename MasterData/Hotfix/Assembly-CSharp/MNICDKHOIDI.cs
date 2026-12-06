using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MNICDKHOIDI : IGDEADNNMJH
{
	public class HGMNDPIGCDP
	{
		private static int BBHENMCALKA;

		private readonly int HCJPPENCLFB;

		private DHIAMOMOGMN JFONDEAIJDO;

		private Action<DHIAMOMOGMN> BLJJEBDHNMJ;

		private Queue<GMGHLOGLJHG> BAANPJDECGP = new Queue<GMGHLOGLJHG>();

		private MNICDKHOIDI KDGLKNCNOHG;

		private float CPEOKDGGKIE;

		[CompilerGenerated]
		private bool BKJHBCMMAFH__BackingField;

		public bool ONLPMPFPNBC
		{
			[CompilerGenerated]
			get
			{
				return BKJHBCMMAFH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				BKJHBCMMAFH__BackingField = value;
			}
		}

		public bool CHKNEHEFAIH => JFONDEAIJDO != null;

		public static int NFDMODMMDBG => BBHENMCALKA;

		public HGMNDPIGCDP GGMBBFPLMHH()
		{
			BAANPJDECGP.Clear();
			JFONDEAIJDO = null;
			BLJJEBDHNMJ = null;
			return this;
		}

		private void BKOFCMJOAOH()
		{
			ICGIBJMKKJL.JDBICMFCDPD(" CallFailedBack  {0}", HCJPPENCLFB);
			BAANPJDECGP.Clear();
			PKCELBLFAOO.NCAMHHKCGJC(112, 105);
		}

		public bool BKOJAMLGCDM()
		{
			if (ONLPMPFPNBC)
			{
				return true;
			}
			if (KIGCPGPLCJE(10f))
			{
				DEOLKPJOOIJ();
				return true;
			}
			return false;
		}

		public async void KLCHGOALOBM(BBLAAEDENAL LBAGFFMFJLC = null)
		{
			KDGLKNCNOHG = new MNICDKHOIDI();
			KDGLKNCNOHG.HCJPPENCLFB = HCJPPENCLFB;
			if (LBAGFFMFJLC == null)
			{
				LBAGFFMFJLC = new BBLAAEDENAL();
			}
			ONLPMPFPNBC = false;
			CPEOKDGGKIE = Time.realtimeSinceStartup;
			while (BAANPJDECGP.Count > 0)
			{
				switch ((await BAANPJDECGP.Dequeue().DJDHCBOKDCK(LBAGFFMFJLC, KDGLKNCNOHG)).Item2)
				{
				case JBPOEBBEHFG.Break:
					CEBDJLNHLPK();
					break;
				case JBPOEBBEHFG.Failed:
					MMIFIAINHID();
					break;
				case JBPOEBBEHFG.FailedBack:
					BKOFCMJOAOH();
					break;
				}
			}
			ONLPMPFPNBC = BAANPJDECGP.Count <= 0;
			CPKFOBAOBFN();
		}

		public HGMNDPIGCDP()
		{
			HCJPPENCLFB = ++BBHENMCALKA;
		}

		public void AOHFOJDMJNC(DHIAMOMOGMN MKEEPLMCHFD, Action<DHIAMOMOGMN> LMDNMDKLLFO)
		{
			KDGLKNCNOHG.CHDPHFNHFNI = true;
			BLJJEBDHNMJ = LMDNMDKLLFO;
			JFONDEAIJDO = MKEEPLMCHFD;
		}

		public bool HNHLPNAPJBI()
		{
			return HCJPPENCLFB == BBHENMCALKA;
		}

		private void CEBDJLNHLPK()
		{
			BAANPJDECGP.Clear();
			ICGIBJMKKJL.JDBICMFCDPD(" CallBreak  {0}", HCJPPENCLFB);
		}

		public HGMNDPIGCDP DEOLKPJOOIJ()
		{
			KDGLKNCNOHG.FMPHAGONONG = true;
			GGMBBFPLMHH();
			return this;
		}

		private void MMIFIAINHID()
		{
			BAANPJDECGP.Clear();
			ICGIBJMKKJL.JDBICMFCDPD(" CallFailed  {0}", HCJPPENCLFB);
		}

		private void CPKFOBAOBFN()
		{
			if (CHKNEHEFAIH)
			{
				ICGIBJMKKJL.JDBICMFCDPD(" SC_DarkZoneFinished CallInterruptResult count {0}", HCJPPENCLFB);
				BLJJEBDHNMJ?.Invoke(JFONDEAIJDO);
			}
		}

		public HGMNDPIGCDP MCNPGKGAJMA(GMGHLOGLJHG ECBCNGFNLMP)
		{
			BAANPJDECGP.Enqueue(ECBCNGFNLMP);
			return this;
		}

		public bool KIGCPGPLCJE(float LMPKNNDBFFF)
		{
			return Time.realtimeSinceStartup - CPEOKDGGKIE > LMPKNNDBFFF;
		}
	}

	[CompilerGenerated]
	private bool OPNOIBBBMFH__BackingField;

	[CompilerGenerated]
	private bool JKKMALBDPMF__BackingField;

	[CompilerGenerated]
	private int MKCNBGIKMCA__BackingField;

	public bool FMPHAGONONG
	{
		[CompilerGenerated]
		get
		{
			return OPNOIBBBMFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OPNOIBBBMFH__BackingField = value;
		}
	}

	public bool CHDPHFNHFNI
	{
		[CompilerGenerated]
		get
		{
			return JKKMALBDPMF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JKKMALBDPMF__BackingField = value;
		}
	}

	public int HCJPPENCLFB
	{
		[CompilerGenerated]
		get
		{
			return MKCNBGIKMCA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MKCNBGIKMCA__BackingField = value;
		}
	}

	public bool HNHLPNAPJBI()
	{
		return HCJPPENCLFB == HGMNDPIGCDP.NFDMODMMDBG;
	}

	public MNICDKHOIDI()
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
