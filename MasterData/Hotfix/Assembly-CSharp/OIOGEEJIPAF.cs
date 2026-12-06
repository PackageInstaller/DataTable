using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class OIOGEEJIPAF : global::ANCBEFNHEDD<PPPDFPCCHEH>, EFLHNFKDIHH
{
	public enum OFEHHGJCNHG
	{
		None,
		Day,
		Sunset,
		Night
	}

	public class KAABJCBDOEJ
	{
		public TimeSpan OLFFCCHBKAN;

		public TimeSpan OLHCEDOOEKK;

		public static KAABJCBDOEJ IEDJGKHFIAD(uint IHCHOJFOAAJ)
		{
			NBFHGAPMCPO dataById = LKPKEOCIFAI.OODILOLLFGA.GetDataById(IHCHOJFOAAJ);
			TimeSpan oLFFCCHBKAN = TimeSpan.Parse(dataById.ACFFDNHHDGH);
			TimeSpan oLHCEDOOEKK = TimeSpan.Parse(dataById.GINCOJIAGKC);
			return new KAABJCBDOEJ
			{
				OLFFCCHBKAN = oLFFCCHBKAN,
				OLHCEDOOEKK = oLHCEDOOEKK
			};
		}

		public int BIJPCMBPCFD(TimeSpan LMPKNNDBFFF)
		{
			if (OLHCEDOOEKK > OLFFCCHBKAN)
			{
				TimeSpan timeSpan = OLHCEDOOEKK - LMPKNNDBFFF;
				return timeSpan.Hours * 60 + timeSpan.Minutes;
			}
			if (LMPKNNDBFFF < OLHCEDOOEKK)
			{
				TimeSpan timeSpan2 = OLHCEDOOEKK - LMPKNNDBFFF;
				return timeSpan2.Hours * 60 + timeSpan2.Minutes;
			}
			TimeSpan timeSpan3 = new TimeSpan(24, 0, 0) - LMPKNNDBFFF;
			return timeSpan3.Hours * 60 + timeSpan3.Minutes + OLHCEDOOEKK.Hours * 60 + OLHCEDOOEKK.Minutes;
		}

		public KAABJCBDOEJ()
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

		public bool MGOMLMNJBOA(TimeSpan LMPKNNDBFFF)
		{
			if (OLHCEDOOEKK > OLFFCCHBKAN)
			{
				if (LMPKNNDBFFF >= OLFFCCHBKAN)
				{
					return LMPKNNDBFFF < OLHCEDOOEKK;
				}
				return false;
			}
			if (!(LMPKNNDBFFF >= OLFFCCHBKAN))
			{
				return LMPKNNDBFFF < OLHCEDOOEKK;
			}
			return true;
		}
	}

	public interface HGFLCOCKJHG
	{
		bool IBNGOMEDHEE { get; }

		void CGOLMBEAJIA(OIOGEEJIPAF EIKBPCDDPBM);
	}

	public class DEGANBFFABJ : HGFLCOCKJHG
	{
		[CompilerGenerated]
		private sealed class MJBCCEEDLBD
		{
			public OIOGEEJIPAF comp;

			public DEGANBFFABJ _003C_003E4__this;

			public MJBCCEEDLBD()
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

			internal void NHNENDMNADO(object obj)
			{
				comp.BANANOOBONP.AGHHMENBCAK(IDJOLHPECMD: false);
				_003C_003E4__this.MKHDLMMIPJG = true;
			}
		}

		private string DGHIOOJCBNJ;

		private Sprite HJANMMINPGN;

		private bool MKHDLMMIPJG;

		public bool IBNGOMEDHEE => MKHDLMMIPJG;

		public DEGANBFFABJ(string DGHIOOJCBNJ, Sprite HJANMMINPGN)
		{
			this.DGHIOOJCBNJ = DGHIOOJCBNJ;
			this.HJANMMINPGN = HJANMMINPGN;
			MKHDLMMIPJG = false;
		}

		public void CGOLMBEAJIA(OIOGEEJIPAF EIKBPCDDPBM)
		{
			MJBCCEEDLBD CS_0024_003C_003E8__locals7 = new MJBCCEEDLBD();
			CS_0024_003C_003E8__locals7.comp = EIKBPCDDPBM;
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			MKHDLMMIPJG = false;
			CS_0024_003C_003E8__locals7.comp.BANANOOBONP.AGHHMENBCAK(IDJOLHPECMD: true);
			CS_0024_003C_003E8__locals7.comp.BANANOOBONP.GBAHFMJDMEJ(DGHIOOJCBNJ);
			CS_0024_003C_003E8__locals7.comp.BANANOOBONP.AFMBOLABGMJ(HJANMMINPGN);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3.1f, (object obj) =>
			{
				CS_0024_003C_003E8__locals7.comp.BANANOOBONP.AGHHMENBCAK(IDJOLHPECMD: false);
				CS_0024_003C_003E8__locals7._003C_003E4__this.MKHDLMMIPJG = true;
			});
		}
	}

	public class MHAHPLHNOHP : HGFLCOCKJHG
	{
		[CompilerGenerated]
		private sealed class KEJFKBHMOGF
		{
			public OIOGEEJIPAF comp;

			public MHAHPLHNOHP _003C_003E4__this;

			internal void NHNENDMNADO(object obj)
			{
				comp.PDALDHCIIOF.AGHHMENBCAK(IDJOLHPECMD: false);
				_003C_003E4__this.MKHDLMMIPJG = true;
			}

			public KEJFKBHMOGF()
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

		private string DGHIOOJCBNJ;

		private int ANBGMENAJGI;

		private bool MKHDLMMIPJG;

		public bool IBNGOMEDHEE => MKHDLMMIPJG;

		public MHAHPLHNOHP(string DGHIOOJCBNJ, int ANBGMENAJGI)
		{
			this.DGHIOOJCBNJ = DGHIOOJCBNJ;
			this.ANBGMENAJGI = ANBGMENAJGI;
			MKHDLMMIPJG = false;
		}

		public void CGOLMBEAJIA(OIOGEEJIPAF EIKBPCDDPBM)
		{
			KEJFKBHMOGF CS_0024_003C_003E8__locals7 = new KEJFKBHMOGF();
			CS_0024_003C_003E8__locals7.comp = EIKBPCDDPBM;
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			MKHDLMMIPJG = false;
			CS_0024_003C_003E8__locals7.comp.PDALDHCIIOF.AGHHMENBCAK(IDJOLHPECMD: true);
			CS_0024_003C_003E8__locals7.comp.PDALDHCIIOF.GBAHFMJDMEJ(DGHIOOJCBNJ);
			CS_0024_003C_003E8__locals7.comp.PDALDHCIIOF.AJLFGOLFHLC(ANBGMENAJGI);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3.1f, (object obj) =>
			{
				CS_0024_003C_003E8__locals7.comp.PDALDHCIIOF.AGHHMENBCAK(IDJOLHPECMD: false);
				CS_0024_003C_003E8__locals7._003C_003E4__this.MKHDLMMIPJG = true;
			});
		}
	}

	private const uint CEDKEFJLJND = 1u;

	private const uint JDPFPBBLMJG = 2u;

	private const uint MMHILHNNJKB = 3u;

	private CEOBNIGBCAJ EDOGDJDGCDA;

	private DCACAAPOPFC BANANOOBONP;

	private ODEICEOMMGD PDALDHCIIOF;

	private Queue<HGFLCOCKJHG> MIJCLHMLKBJ = new Queue<HGFLCOCKJHG>();

	private HGFLCOCKJHG HBPMBBGBLCN;

	private OFEHHGJCNHG JLHGGFFEMBF;

	private Dictionary<OFEHHGJCNHG, KAABJCBDOEJ> BKDBGJHHEMO = new Dictionary<OFEHHGJCNHG, KAABJCBDOEJ>();

	private uint NIEEICHGBOH = 120u;

	private int ECHKEKFDNEJ;

	private TimeSpan DBDBLOLLHNL = TimeSpan.Zero;

	public void IFEOEGOLKAI()
	{
		if (EDOGDJDGCDA.NHNONCOPGKP)
		{
			KAAJGHLDADN();
			IKENKJDGGJE();
			LHHNLIMKJJO();
			LLKLAOBKAIA();
		}
	}

	private int IJFBBIBGFMJ()
	{
		return DMAIBPDOCDD.NLLDHFAACJG.KMMKCHBBEIL;
	}

	public void OGHFCIGAAPN(string DGHIOOJCBNJ, Sprite HJANMMINPGN)
	{
		DEGANBFFABJ pNCCFCEPJIB = new DEGANBFFABJ(DGHIOOJCBNJ, HJANMMINPGN);
		JOIODDFPHAE(pNCCFCEPJIB);
	}

	private void LHHNLIMKJJO()
	{
		int hours = ECIFLGJLDEO();
		int minutes = IJFBBIBGFMJ();
		TimeSpan timeSpan = new TimeSpan(hours, minutes, 0);
		if (JLHGGFFEMBF == OFEHHGJCNHG.None)
		{
			foreach (KeyValuePair<OFEHHGJCNHG, KAABJCBDOEJ> item in BKDBGJHHEMO)
			{
				if (item.Value.MGOMLMNJBOA(timeSpan))
				{
					JLHGGFFEMBF = item.Key;
					break;
				}
			}
		}
		if (BKDBGJHHEMO.TryGetValue(JLHGGFFEMBF, out var value) && !value.MGOMLMNJBOA(timeSpan))
		{
			if (JLHGGFFEMBF == OFEHHGJCNHG.Day)
			{
				JLHGGFFEMBF = OFEHHGJCNHG.Sunset;
			}
			else if (JLHGGFFEMBF == OFEHHGJCNHG.Sunset)
			{
				JLHGGFFEMBF = OFEHHGJCNHG.Night;
				OGHFCIGAAPN(JLHGGFFEMBF);
			}
			else
			{
				JLHGGFFEMBF = OFEHHGJCNHG.Day;
				OGHFCIGAAPN(JLHGGFFEMBF);
			}
		}
		if (timeSpan < DBDBLOLLHNL)
		{
			TimeSpan timeSpan2 = DBDBLOLLHNL - timeSpan;
			int num = timeSpan2.Hours * 60 + timeSpan2.Minutes;
			if (ECHKEKFDNEJ > NIEEICHGBOH && num <= NIEEICHGBOH)
			{
				OGHFCIGAAPN(OFEHHGJCNHG.Sunset);
			}
			ECHKEKFDNEJ = num;
		}
	}

	private void LLKLAOBKAIA()
	{
		if (HBPMBBGBLCN != null && HBPMBBGBLCN.IBNGOMEDHEE)
		{
			if (MIJCLHMLKBJ.Count == 0)
			{
				HBPMBBGBLCN = null;
				return;
			}
			HBPMBBGBLCN = MIJCLHMLKBJ.Dequeue();
			DENAAIGCANI();
		}
	}

	private void IKENKJDGGJE()
	{
		bool flag = DMAIBPDOCDD.NLLDHFAACJG.OGGACGOIAKH;
		EDOGDJDGCDA.OOIOBDEFOID(flag);
		if (flag)
		{
			int num = DMAIBPDOCDD.NLLDHFAACJG.DNAAJGKFCMN;
			bool iHBCBEOGLID = ((num > 0) ? LKPKEOCIFAI.NDGDFFJEIHB.GetDataById(num) : null)?.JHJGNEGIBHF ?? false;
			EDOGDJDGCDA.BNNMKNPDMPL(DMAIBPDOCDD.NLLDHFAACJG.JBDFCNEPAMH, iHBCBEOGLID);
		}
	}

	private void LGAHCCGNGLD(int APHNAKNEGED)
	{
		EDOGDJDGCDA.MKBFFOAHNFM(APHNAKNEGED);
		if (APHNAKNEGED == 0)
		{
			return;
		}
		BBEOHKGEHIK dataById = LKPKEOCIFAI.NDGDFFJEIHB.GetDataById(APHNAKNEGED);
		if (dataById == null)
		{
			return;
		}
		MHAHPLHNOHP pNCCFCEPJIB = new MHAHPLHNOHP(dataById.LOFOELMBDBM.EFBNCCHMFCE, (int)(dataById.IHCHOJFOAAJ - 1));
		JOIODDFPHAE(pNCCFCEPJIB);
		foreach (uint item in dataById.OHOGOGKPOKB)
		{
			string eFAOABPGIJN = HOMJKCMHFCE.OEFJKLGKDEC((int)item);
			PHLALMOHEID.NJDAHKKCOKB.FEPBMINCPII.AFJEJHEECGF(eFAOABPGIJN);
		}
	}

	private void JOIODDFPHAE(HGFLCOCKJHG PNCCFCEPJIB)
	{
		if (HBPMBBGBLCN != null)
		{
			MIJCLHMLKBJ.Enqueue(PNCCFCEPJIB);
			return;
		}
		HBPMBBGBLCN = PNCCFCEPJIB;
		DENAAIGCANI();
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		DMAIBPDOCDD.NLLDHFAACJG.GMANLEGEABB.MODICEEOPPK(LGAHCCGNGLD);
		AJEIKDPGGEK.LBHFEDPLNHK.PNIJEOPHBEE();
		AJEIKDPGGEK.BFFIMMFFDKF.PNIJEOPHBEE();
		AJEIKDPGGEK.FEAFOMGBGCN.PNIJEOPHBEE();
		EDOGDJDGCDA.MHEEICBDOEE();
		BANANOOBONP.MHEEICBDOEE();
		PDALDHCIIOF.MHEEICBDOEE();
	}

	private void DENAAIGCANI()
	{
		HBPMBBGBLCN.CGOLMBEAJIA(this);
	}

	public override void OHFINPJHGHO(bool LAPECPONGPF)
	{
	}

	private int ECIFLGJLDEO()
	{
		return DMAIBPDOCDD.NLLDHFAACJG.AIIEFCPAAPD;
	}

	private void KAAJGHLDADN()
	{
		int cHELPAKEKJD = ECIFLGJLDEO();
		int fAANHOOCANF = IJFBBIBGFMJ();
		EDOGDJDGCDA.CAHHANAPPPC(cHELPAKEKJD, fAANHOOCANF);
	}

	public void OGHFCIGAAPN(OFEHHGJCNHG AMMODNCBIGI)
	{
		string dGHIOOJCBNJ = string.Empty;
		Sprite hJANMMINPGN = null;
		switch (AMMODNCBIGI)
		{
		case OFEHHGJCNHG.Day:
		{
			NBFHGAPMCPO dataById3 = LKPKEOCIFAI.OODILOLLFGA.GetDataById(1L);
			hJANMMINPGN = APCFNMEIDEM.FMDKIMCMDMB(string.Format("{0}/ES/Main/{1}.png", "Assets/_UI/UIRes/Atlas", dataById3.HJANMMINPGN));
			dGHIOOJCBNJ = HOMJKCMHFCE.OEFJKLGKDEC(2011010);
			break;
		}
		case OFEHHGJCNHG.Night:
		{
			NBFHGAPMCPO dataById2 = LKPKEOCIFAI.OODILOLLFGA.GetDataById(3L);
			hJANMMINPGN = APCFNMEIDEM.FMDKIMCMDMB(string.Format("{0}/ES/Main/{1}.png", "Assets/_UI/UIRes/Atlas", dataById2.HJANMMINPGN));
			dGHIOOJCBNJ = HOMJKCMHFCE.OEFJKLGKDEC(2011009);
			break;
		}
		case OFEHHGJCNHG.Sunset:
		{
			NBFHGAPMCPO dataById = LKPKEOCIFAI.OODILOLLFGA.GetDataById(2L);
			hJANMMINPGN = APCFNMEIDEM.FMDKIMCMDMB(string.Format("{0}/ES/Main/{1}.png", "Assets/_UI/UIRes/Atlas", dataById.HJANMMINPGN));
			TimeSpan timeSpan = new TimeSpan(0, (int)NIEEICHGBOH, 0);
			string text = null;
			if (timeSpan.Minutes != 0)
			{
				string text2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2011011), timeSpan.Hours);
				string text3 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2011012), timeSpan.Minutes);
				text = text2 + text3;
			}
			else
			{
				text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2011011), timeSpan.Hours);
			}
			dGHIOOJCBNJ = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2011008), text);
			break;
		}
		}
		OGHFCIGAAPN(dGHIOOJCBNJ, hJANMMINPGN);
	}

	public override void KHKKOIACPJF(BDFKKLCPFGI CKAAEELGKDP)
	{
		BKDBGJHHEMO.Add(OFEHHGJCNHG.Day, KAABJCBDOEJ.IEDJGKHFIAD(1u));
		BKDBGJHHEMO.Add(OFEHHGJCNHG.Sunset, KAABJCBDOEJ.IEDJGKHFIAD(2u));
		KAABJCBDOEJ kAABJCBDOEJ = KAABJCBDOEJ.IEDJGKHFIAD(3u);
		DBDBLOLLHNL = kAABJCBDOEJ.OLFFCCHBKAN;
		BKDBGJHHEMO.Add(OFEHHGJCNHG.Night, kAABJCBDOEJ);
		NIEEICHGBOH = LKPKEOCIFAI.PBKDJDIEMAG.HBIKEJGBPHH;
		Transform iIHMKDNGOAA = AJEIKDPGGEK.LBHFEDPLNHK.JBJILGPFMHJ();
		EDOGDJDGCDA = new CEOBNIGBCAJ(iIHMKDNGOAA);
		EDOGDJDGCDA.MKBFFOAHNFM(DMAIBPDOCDD.NLLDHFAACJG.HJAJDIOHKIK);
		EDOGDJDGCDA.CFIMEKCGCKE(!LBKIEKEGODH.NNLPLAFNKEC());
		DMAIBPDOCDD.NLLDHFAACJG.GMANLEGEABB.BKLNOBHICGJ(LGAHCCGNGLD);
		Transform iIHMKDNGOAA2 = AJEIKDPGGEK.BFFIMMFFDKF.JBJILGPFMHJ();
		BANANOOBONP = new DCACAAPOPFC(iIHMKDNGOAA2);
		BANANOOBONP.AGHHMENBCAK(IDJOLHPECMD: false);
		Transform iIHMKDNGOAA3 = AJEIKDPGGEK.FEAFOMGBGCN.JBJILGPFMHJ();
		PDALDHCIIOF = new ODEICEOMMGD(iIHMKDNGOAA3);
		PDALDHCIIOF.AGHHMENBCAK(IDJOLHPECMD: false);
		KAAJGHLDADN();
		IKENKJDGGJE();
		LHHNLIMKJJO();
	}
}
