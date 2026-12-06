using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ACKKGDBNILK : IGDEADNNMJH
{
	public class ECOLPDOIOAG
	{
		private static int BBHENMCALKA;

		private readonly int HCJPPENCLFB;

		private DHIAMOMOGMN JFONDEAIJDO;

		private Action<DHIAMOMOGMN> BLJJEBDHNMJ;

		private Queue<CKDBPNGOEDK> BAANPJDECGP = new Queue<CKDBPNGOEDK>();

		private ACKKGDBNILK KDGLKNCNOHG;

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

		private void CEBDJLNHLPK()
		{
			BAANPJDECGP.Clear();
			ICGIBJMKKJL.JDBICMFCDPD(" CallBreak  {0}", HCJPPENCLFB);
		}

		private void HIOAEMDCCEG(string PLDNADKNAIA)
		{
			if (!HNHLPNAPJBI())
			{
				ICGIBJMKKJL.JDBICMFCDPD(" stale launcher {0} result {1} ignored", HCJPPENCLFB, PLDNADKNAIA);
			}
			else
			{
				DMAIBPDOCDD.MHLBKMBMMJI?.BJABODABJCD?.FDCOCJEPAKK(PLDNADKNAIA);
			}
		}

		private void BKOFCMJOAOH()
		{
			ICGIBJMKKJL.JDBICMFCDPD(" CallFailedBack  {0}", HCJPPENCLFB);
			BAANPJDECGP.Clear();
			HIOAEMDCCEG("FailedBack");
		}

		public ECOLPDOIOAG MCNPGKGAJMA(CKDBPNGOEDK ECBCNGFNLMP)
		{
			BAANPJDECGP.Enqueue(ECBCNGFNLMP);
			return this;
		}

		public bool HNHLPNAPJBI()
		{
			return HCJPPENCLFB == BBHENMCALKA;
		}

		public ECOLPDOIOAG DEOLKPJOOIJ()
		{
			KDGLKNCNOHG.FMPHAGONONG = true;
			GGMBBFPLMHH();
			return this;
		}

		public ECOLPDOIOAG GGMBBFPLMHH()
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match);
			BAANPJDECGP.Clear();
			JFONDEAIJDO = null;
			BLJJEBDHNMJ = null;
			return this;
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

		public ECOLPDOIOAG()
		{
			HCJPPENCLFB = ++BBHENMCALKA;
		}

		public async void KLCHGOALOBM(AKOHCGHMNLA LBAGFFMFJLC = null)
		{
			KDGLKNCNOHG = new ACKKGDBNILK();
			KDGLKNCNOHG.HCJPPENCLFB = HCJPPENCLFB;
			if (LBAGFFMFJLC == null)
			{
				LBAGFFMFJLC = new AKOHCGHMNLA();
			}
			ONLPMPFPNBC = false;
			CPEOKDGGKIE = Time.realtimeSinceStartup;
			while (BAANPJDECGP.Count > 0)
			{
				CKDBPNGOEDK cKDBPNGOEDK = BAANPJDECGP.Dequeue();
				if (HNHLPNAPJBI())
				{
					DMAIBPDOCDD.MHLBKMBMMJI?.BJABODABJCD?.DELBKDPHOLP(cKDBPNGOEDK.GetType().Name);
				}
				switch ((await cKDBPNGOEDK.DJDHCBOKDCK(LBAGFFMFJLC, KDGLKNCNOHG)).Item2)
				{
				case JIOHDAJHPIN.Break:
					CEBDJLNHLPK();
					break;
				case JIOHDAJHPIN.Failed:
					MMIFIAINHID();
					break;
				case JIOHDAJHPIN.FailedBack:
					BKOFCMJOAOH();
					break;
				}
			}
			ONLPMPFPNBC = BAANPJDECGP.Count <= 0;
			CPKFOBAOBFN();
		}

		public void AOHFOJDMJNC(DHIAMOMOGMN MKEEPLMCHFD, Action<DHIAMOMOGMN> LMDNMDKLLFO)
		{
			KDGLKNCNOHG.CHDPHFNHFNI = true;
			BLJJEBDHNMJ = LMDNMDKLLFO;
			JFONDEAIJDO = MKEEPLMCHFD;
		}

		public bool KIGCPGPLCJE(float LMPKNNDBFFF)
		{
			return Time.realtimeSinceStartup - CPEOKDGGKIE > LMPKNNDBFFF;
		}

		private void CPKFOBAOBFN()
		{
			if (CHKNEHEFAIH)
			{
				ICGIBJMKKJL.JDBICMFCDPD(" SC_DarkZoneFinished CallInterruptResult count {0}", HCJPPENCLFB);
				BLJJEBDHNMJ?.Invoke(JFONDEAIJDO);
			}
		}

		private void MMIFIAINHID()
		{
			BAANPJDECGP.Clear();
			ICGIBJMKKJL.JDBICMFCDPD(" CallFailed  {0}", HCJPPENCLFB);
			HIOAEMDCCEG("Failed");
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
		return HCJPPENCLFB == ECOLPDOIOAG.NFDMODMMDBG;
	}

	public ACKKGDBNILK()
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
