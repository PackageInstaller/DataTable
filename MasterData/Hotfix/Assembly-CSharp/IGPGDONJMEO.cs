using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

internal sealed class IGPGDONJMEO : JKHKOJOFLOO
{
	private enum CPFAKHBIIGJ
	{
		Unknown,
		InsideDefend,
		InsideFailed,
		OutsideFailed
	}

	private sealed class JHCDLPLEOGO : KOBDBDHMMAP
	{
		private readonly HashSet<GAOIAFMJJNA> AMOAPCPJKHE = new HashSet<GAOIAFMJJNA> { GAOIAFMJJNA.UnitCharacter };

		private readonly FPHGDKJCODL LDDJOHEGLDH;

		private readonly FPHGDKJCODL OLPOMHBANIC;

		private readonly NOIBENINIII ADJLDNENEON;

		[CompilerGenerated]
		private CPFAKHBIIGJ KNNELPPLJPB__BackingField = CPFAKHBIIGJ.InsideDefend;

		public CPFAKHBIIGJ AFPCDFBNIMF
		{
			[CompilerGenerated]
			get
			{
				return KNNELPPLJPB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KNNELPPLJPB__BackingField = value;
			}
		}

		public HashSet<GAOIAFMJJNA> NLNCLPNFFIP => AMOAPCPJKHE;

		public void JFDNGNLAPGA(in List<NOIBENINIII> EFNMHDGBFLO)
		{
			for (int i = 0; i < EFNMHDGBFLO.Count; i++)
			{
				if (EFNMHDGBFLO.get_Item(i) == ADJLDNENEON)
				{
					AFPCDFBNIMF = (LDDJOHEGLDH.IFFPPDILBLP(ADJLDNENEON) ? CPFAKHBIIGJ.InsideDefend : CPFAKHBIIGJ.InsideFailed);
					return;
				}
			}
			AFPCDFBNIMF = CPFAKHBIIGJ.OutsideFailed;
		}

		public JHCDLPLEOGO(Vector3 OEKBDIEELED, float DMHFEIKKHEP, float NFIBNOCMKBD, NOIBENINIII FOKCCMBPPMC)
		{
			LDDJOHEGLDH = new FPHGDKJCODL(OEKBDIEELED, Vector3.zero, DMHFEIKKHEP);
			OLPOMHBANIC = new FPHGDKJCODL(OEKBDIEELED, Vector3.zero, NFIBNOCMKBD);
			ADJLDNENEON = FOKCCMBPPMC;
		}

		private void MDBDNPFCHJA(in List<NOIBENINIII> EFNMHDGBFLO)
		{
			JFDNGNLAPGA(in EFNMHDGBFLO);
		}

		void KOBDBDHMMAP.JFDNGNLAPGA(in List<NOIBENINIII> EFNMHDGBFLO)
		{
			//ILSpy generated this explicit interface implementation from .override directive in MDBDNPFCHJA
			this.MDBDNPFCHJA(in EFNMHDGBFLO);
		}

		public BNLDIHEGMIB FJABCJPEOOM()
		{
			return OLPOMHBANIC;
		}
	}

	private const int MHLJOCGFECB = 2;

	private const int ALELAMHOBNA = 2009040;

	private const int EHGHAABCCKB = 2009041;

	private const int LCOIAIMFNDH = 2009042;

	private const int BEIHCMGFOMF = 2009043;

	private const int IKODLNCJIGP = 2009044;

	private const int AELHMLIODIH = 2009045;

	private const string MLALHPNPMHN = "3fddaf";

	private const string LAMONEPMKID = "f0af14";

	private const string HDKKLKHIICH = "f73e3e";

	private const float DENAHLBAGDJ = 0.01f;

	private const float OBPPEAJCIDG = 86400f;

	private int JDIJEPMGHOP;

	private int DOHBAKPMEDJ;

	private int PGIGMJCGHPF;

	private uint MLOPNGMJMKM;

	private uint KCABPJOGLHF;

	private uint MLHBALEKKAD;

	private int CACOAFNKJGI;

	private uint OEDCGNHHFNP;

	private float GBNGDKGAFEA;

	private float PCLNFBGPPDM;

	private float ICFOMGDMNKO;

	private float EABONJDJCGM;

	private float IPJIMPMGAKN;

	private float GDHGHICDDAO;

	private uint FBIOABFKHLA;

	private bool LCANGEINOPJ;

	private bool PLHJAJEICFH;

	private uint OILHENJENBD;

	private uint CNFONDDKBOD;

	private uint ABDOHGCHAEM;

	private uint DLHMIBDIFNC;

	private bool CIHAAIDCPAI;

	private bool OPOAOOJAFMG;

	private bool IMNNHEJDJGL;

	private bool NDLDGIKEHCE;

	private bool CCDAOGHMDBB;

	private bool IJGIPJNDLBA;

	private bool LJCMLGAKPGJ;

	private bool GNENLCFFEIA;

	private bool FPADEPAJCNA;

	private bool EDLPBPFMFIO;

	private CPFAKHBIIGJ FAHCOBBCKAJ;

	private JHCDLPLEOGO HOJLOHDMNCL;

	private string AIKAGGMBOEM;

	protected override bool BLGPMJHPHOL => CCDAOGHMDBB;

	private bool JEGLLDIEGKE => JDIJEPMGHOP > 0;

	private void AKBMONNDAFP()
	{
		if (BFNMHCFDELN == FFKHNIJCPCB.Inactive)
		{
			CLMHKIKNFKA();
		}
		else if (!CIHAAIDCPAI && !OPOAOOJAFMG)
		{
			CIHAAIDCPAI = true;
			FAHCOBBCKAJ = CPFAKHBIIGJ.Unknown;
			IMNNHEJDJGL = PGIGMJCGHPF <= 0;
			NDLDGIKEHCE = false;
			GBNGDKGAFEA = (JEGLLDIEGKE ? ((float)JDIJEPMGHOP / 1000f) : 0f);
			PCLNFBGPPDM = Mathf.Max(0f, (float)CACOAFNKJGI / 1000f);
			IPJIMPMGAKN = 0f;
			ICFOMGDMNKO = GBNGDKGAFEA;
			EABONJDJCGM = PCLNFBGPPDM;
			GDHGHICDDAO = IPJIMPMGAKN;
			IJGIPJNDLBA = false;
			CNFONDDKBOD = 0u;
			if (!LCANGEINOPJ && OILHENJENBD == 0 && ACICDLHOIDK.EOIDOHOJADJ(out var OKCEHEAJJHK))
			{
				OILHENJENBD = OKCEHEAJJHK;
			}
			IMGJCKONECM.LIEHHBGCMBJ.EKMJPLKPJJE(GHANPBPAOJN(2009040), GMAHOEJDMGK());
			OFNEKPNAJHL();
			FBEEJDKMOEK();
		}
	}

	protected override void LOJAHJOGHKB()
	{
		OPOAOOJAFMG = false;
		if (LCANGEINOPJ && PLHJAJEICFH && ABDOHGCHAEM == FBIOABFKHLA)
		{
			OPOAOOJAFMG = true;
			FEPJJICKLCJ();
		}
		else
		{
			AKBMONNDAFP();
		}
	}

	protected override void AICGDHBOOMO(uint OHIEAEDCIGB, uint CPMIKNACCMH)
	{
		if (!CIHAAIDCPAI || OPOAOOJAFMG)
		{
			return;
		}
		if (!LCANGEINOPJ && OILHENJENBD == 0)
		{
			OILHENJENBD = OHIEAEDCIGB;
		}
		OFNEKPNAJHL();
		IAOBCONEMAA(OHIEAEDCIGB);
		if (!IMNNHEJDJGL)
		{
			return;
		}
		HGNEOIFMPBF();
		if (!FPADEPAJCNA)
		{
			KJPKGLDBAOJ();
		}
		CPFAKHBIIGJ cPFAKHBIIGJ = ((!FPADEPAJCNA) ? CPFAKHBIIGJ.InsideDefend : HOJLOHDMNCL.AFPCDFBNIMF);
		if (cPFAKHBIIGJ != FAHCOBBCKAJ)
		{
			FAHCOBBCKAJ = cPFAKHBIIGJ;
			JENNHPDIKFO(cPFAKHBIIGJ);
			GHDJNMNBHOC(cPFAKHBIIGJ);
		}
		if (cPFAKHBIIGJ == CPFAKHBIIGJ.OutsideFailed)
		{
			AGPJGDAGING(OHIEAEDCIGB);
			IMGJCKONECM.LIEHHBGCMBJ.HPNJGABONNK(Mathf.Max(0f, PCLNFBGPPDM));
			JPDOHDANALF();
			if ((!JEGLLDIEGKE || GBNGDKGAFEA > 0f) && PCLNFBGPPDM <= 0f)
			{
				ABDOHGCHAEM = FBIOABFKHLA;
				PLHJAJEICFH = LCANGEINOPJ;
				IBNGOMEDHEE(DMABCFMOFHP: false);
			}
		}
		else
		{
			MAJDIKJBBJB();
			IIPAIOPJFJA();
			JPDOHDANALF();
		}
	}

	protected override void BGGMHCLPHOE(bool MLPFMKBHHJA)
	{
		if (!OPOAOOJAFMG)
		{
			bool num = MLPFMKBHHJA && NDLDGIKEHCE && DOHBAKPMEDJ > 0 && GDHGHICDDAO < (float)DOHBAKPMEDJ;
			OPOAOOJAFMG = true;
			AGMLBEGJNIH(MLPFMKBHHJA);
			if (num)
			{
				CCDAOGHMDBB = true;
				AIKAGGMBOEM = GHANPBPAOJN(2009041);
				IMGJCKONECM.LIEHHBGCMBJ.DNODOFOKHPH(DIKLJMOJEML(GDHGHICDDAO), AIKAGGMBOEM);
				IMGJCKONECM.LIEHHBGCMBJ.JGFDAHINDEM();
			}
			else if (MLPFMKBHHJA)
			{
				IMGJCKONECM.LIEHHBGCMBJ.INJFOCDOKFJ(GHANPBPAOJN(2009040), GMAHOEJDMGK(), GHANPBPAOJN(2009044), OENNHHMNBJE: true);
			}
		}
	}

	private float DIKLJMOJEML(float KPLHOHPMKMN)
	{
		if (DOHBAKPMEDJ <= 0)
		{
			return 0f;
		}
		return Mathf.Clamp(KPLHOHPMKMN / (float)DOHBAKPMEDJ * 100f, 0f, 100f);
	}

	protected override void GEGLIPKKHMG()
	{
		AGMLBEGJNIH();
		IMGJCKONECM.LIEHHBGCMBJ.PMKPMEIBGOK();
		FBIOABFKHLA = 0u;
		LCANGEINOPJ = false;
		ABDOHGCHAEM = 0u;
		PLHJAJEICFH = false;
	}

	public override void CKEBHMKNPPN(int HEKKADDFCHC, uint PJAFKALODCF)
	{
		BNLMNIPNNAO(PJAFKALODCF);
		switch (HEKKADDFCHC)
		{
		case 0:
		case 2:
		case 4:
			if (LCANGEINOPJ && PLHJAJEICFH && ABDOHGCHAEM == FBIOABFKHLA)
			{
				AGMLBEGJNIH();
				IMGJCKONECM.LIEHHBGCMBJ.PMKPMEIBGOK();
				OPOAOOJAFMG = true;
				FEPJJICKLCJ();
			}
			else
			{
				AKBMONNDAFP();
				FBEEJDKMOEK();
			}
			break;
		case 1:
		case 3:
			break;
		}
	}

	private void LHPGPJGEBEM()
	{
		if (FPADEPAJCNA && HOJLOHDMNCL != null)
		{
			DMAIBPDOCDD.FDBKGLOJOMP?.OACLLBBOHCP<PNFIPJOHGPC>()?.KAHPDLCHJAH(HOJLOHDMNCL);
		}
		FPADEPAJCNA = false;
		HOJLOHDMNCL = null;
	}

	private void AGMLBEGJNIH(bool PCHBOBEICGM = true)
	{
		CCDAOGHMDBB = false;
		CIHAAIDCPAI = false;
		IMNNHEJDJGL = false;
		NDLDGIKEHCE = false;
		OILHENJENBD = 0u;
		MAJDIKJBBJB();
		GBNGDKGAFEA = 0f;
		ICFOMGDMNKO = 0f;
		EABONJDJCGM = 0f;
		LJCMLGAKPGJ = false;
		GNENLCFFEIA = false;
		FAHCOBBCKAJ = CPFAKHBIIGJ.Unknown;
		LBEJEHDIBEE();
		if (PCHBOBEICGM)
		{
			IMGJCKONECM.LIEHHBGCMBJ.FNKBAFGIICK(IDJOLHPECMD: false);
		}
	}

	private void LNOMHKBHGLK(string IBOGKECBFEI)
	{
		JDIJEPMGHOP = 0;
		DOHBAKPMEDJ = 0;
		PGIGMJCGHPF = 0;
		MLOPNGMJMKM = 0u;
		KCABPJOGLHF = 0u;
		MLHBALEKKAD = 0u;
		CACOAFNKJGI = 0;
		OEDCGNHHFNP = 0u;
		if (string.IsNullOrEmpty(IBOGKECBFEI))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[DarkovPOI] Occupy custom_param is empty, poiId:{NIBPOOJFOBN}");
			return;
		}
		string[] array = IBOGKECBFEI.Split(';');
		if (array.Length < 7)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[DarkovPOI] Occupy custom_param segment count is invalid, poiId:{NIBPOOJFOBN}, " + "customParam:" + IBOGKECBFEI);
			return;
		}
		HAOPACOHJNK(array, 0, ref JDIJEPMGHOP);
		HAOPACOHJNK(array, 1, ref DOHBAKPMEDJ);
		HAOPACOHJNK(array, 2, ref PGIGMJCGHPF);
		GGBKICGLDJP(array, 3, ref MLOPNGMJMKM);
		GGBKICGLDJP(array, 4, ref KCABPJOGLHF);
		GGBKICGLDJP(array, 6, ref OEDCGNHHFNP);
		if (array.Length > 5)
		{
			string[] mHJJIJFELHB = array[5].Split(',');
			GGBKICGLDJP(mHJJIJFELHB, 0, ref MLHBALEKKAD);
			HAOPACOHJNK(mHJJIJFELHB, 1, ref CACOAFNKJGI);
		}
		if (MLHBALEKKAD < KCABPJOGLHF)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[DarkovPOI] Occupy failed area must contain defend area, poiId:{NIBPOOJFOBN}, " + $"defendArea:{KCABPJOGLHF}, failedArea:{MLHBALEKKAD}");
			MLHBALEKKAD = KCABPJOGLHF;
		}
		if (JDIJEPMGHOP < 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[DarkovPOI] Occupy TotalTime must be >= 0, poiId:{NIBPOOJFOBN}, totalTime:{JDIJEPMGHOP}");
			JDIJEPMGHOP = 0;
		}
		if (DOHBAKPMEDJ <= 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[DarkovPOI] Occupy DefendTime must be > 0, poiId:{NIBPOOJFOBN}, defendTime:{DOHBAKPMEDJ}");
		}
		if (PGIGMJCGHPF < 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[DarkovPOI] Occupy DelayFightTime must be >= 0, poiId:{NIBPOOJFOBN}, " + $"delayFightTime:{PGIGMJCGHPF}");
			PGIGMJCGHPF = 0;
		}
		if (CACOAFNKJGI < 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[DarkovPOI] Occupy FailedTime must be >= 0, poiId:{NIBPOOJFOBN}, failedTime:{CACOAFNKJGI}");
			CACOAFNKJGI = 0;
		}
	}

	private void LBEJEHDIBEE()
	{
		LHPGPJGEBEM();
		if (DLHMIBDIFNC != 0)
		{
			DMAIBPDOCDD.DFEEPCCOFGG?.OFCHJEBIIKP(DLHMIBDIFNC);
			DLHMIBDIFNC = 0u;
		}
	}

	private static string GHANPBPAOJN(int KFHKDLHKMLC, params object[] FJOHFBDLKDH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 13;
		/*Error near IL_0004: Unknown opcode: 0xA9*/;
	}

	private void CMNMCCMIAJF()
	{
		if (CIHAAIDCPAI && !OPOAOOJAFMG && NDLDGIKEHCE && IMNNHEJDJGL && FAHCOBBCKAJ != CPFAKHBIIGJ.Unknown)
		{
			IMGJCKONECM.LIEHHBGCMBJ.GMIGPEHIOND(string.Empty);
			IMGJCKONECM.LIEHHBGCMBJ.LMGNCDFDEPM(string.Empty);
			if (FAHCOBBCKAJ == CPFAKHBIIGJ.OutsideFailed)
			{
				IMGJCKONECM.LIEHHBGCMBJ.HPNJGABONNK(Mathf.Max(0f, EABONJDJCGM));
			}
			else
			{
				IIPAIOPJFJA();
			}
			JENNHPDIKFO(FAHCOBBCKAJ);
			GHDJNMNBHOC(FAHCOBBCKAJ);
		}
	}

	protected override void CKKBPGKPPBP(float PHLIBECGKMO)
	{
		if (CCDAOGHMDBB)
		{
			if (GDHGHICDDAO >= (float)DOHBAKPMEDJ)
			{
				CCDAOGHMDBB = false;
				IMGJCKONECM.LIEHHBGCMBJ.INJFOCDOKFJ(GHANPBPAOJN(2009040), GMAHOEJDMGK(), GHANPBPAOJN(2009044), OENNHHMNBJE: true);
			}
			else
			{
				GDHGHICDDAO = Mathf.Min(DOHBAKPMEDJ, GDHGHICDDAO + Mathf.Max(0f, PHLIBECGKMO) * 1000f);
				IMGJCKONECM.LIEHHBGCMBJ.DNODOFOKHPH(DIKLJMOJEML(GDHGHICDDAO), AIKAGGMBOEM);
			}
		}
		else
		{
			if (!CIHAAIDCPAI || OPOAOOJAFMG || !NDLDGIKEHCE)
			{
				return;
			}
			float num = Mathf.Max(0f, PHLIBECGKMO);
			if (LJCMLGAKPGJ)
			{
				LJCMLGAKPGJ = false;
			}
			else
			{
				if (JEGLLDIEGKE)
				{
					ICFOMGDMNKO = Mathf.Max(0f, ICFOMGDMNKO - num);
				}
				if (FAHCOBBCKAJ == CPFAKHBIIGJ.OutsideFailed)
				{
					EABONJDJCGM = Mathf.Max(0f, EABONJDJCGM - num);
				}
			}
			if (GNENLCFFEIA)
			{
				GNENLCFFEIA = false;
			}
			else if (FAHCOBBCKAJ == CPFAKHBIIGJ.InsideDefend && DOHBAKPMEDJ > 0)
			{
				GDHGHICDDAO = Mathf.Min(DOHBAKPMEDJ, GDHGHICDDAO + num * 1000f);
			}
			if (FAHCOBBCKAJ != CPFAKHBIIGJ.OutsideFailed)
			{
				IMGJCKONECM.LIEHHBGCMBJ.DNODOFOKHPH(DIKLJMOJEML(GDHGHICDDAO), AIKAGGMBOEM, FAHCOBBCKAJ == CPFAKHBIIGJ.InsideFailed);
			}
			if (FAHCOBBCKAJ == CPFAKHBIIGJ.OutsideFailed)
			{
				IMGJCKONECM.LIEHHBGCMBJ.HPNJGABONNK(EABONJDJCGM);
			}
			else if (JEGLLDIEGKE)
			{
				IMGJCKONECM.LIEHHBGCMBJ.HPNJGABONNK(ICFOMGDMNKO);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		LNOMHKBHGLK(DHHDCBFEGND);
		KNKIJKJGOJP.JCHEFEFHNOA.BKLNOBHICGJ(CMNMCCMIAJF);
	}

	private bool KJPKGLDBAOJ()
	{
		if (FPADEPAJCNA)
		{
			return true;
		}
		if (KCABPJOGLHF == 0 || MLHBALEKKAD == 0)
		{
			if (!EDLPBPFMFIO)
			{
				EDLPBPFMFIO = true;
				ICGIBJMKKJL.HCACLDKOOCC($"[DarkovPOI] Occupy range config is invalid, poiId:{NIBPOOJFOBN}, " + $"defendArea:{KCABPJOGLHF}, failedArea:{MLHBALEKKAD}");
			}
			return false;
		}
		if (!IMGJCKONECM.EGPOKHLBGIN.KBCPNNHNDLA(GOJGEKAKMDL, out var DKCCIKDMMLJ) || DKCCIKDMMLJ == null)
		{
			return false;
		}
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			return false;
		}
		Vector3 oEKBDIEELED = DKCCIKDMMLJ.COAJIAIFHLN.NNIKPDKALCI;
		float num = (float)KCABPJOGLHF * 0.01f;
		float num2 = (float)MLHBALEKKAD * 0.01f;
		HOJLOHDMNCL = new JHCDLPLEOGO(oEKBDIEELED, num * 0.5f, num2 * 0.5f, nOIBENINIII);
		DMAIBPDOCDD.FDBKGLOJOMP.OACLLBBOHCP<PNFIPJOHGPC>().PJOLDGINECL(HOJLOHDMNCL);
		FPADEPAJCNA = true;
		return true;
	}

	protected override void OLDGMHPBDEH()
	{
		if (!OPOAOOJAFMG)
		{
			OPOAOOJAFMG = true;
			AGMLBEGJNIH();
			IMGJCKONECM.LIEHHBGCMBJ.INJFOCDOKFJ(GHANPBPAOJN(2009040), GMAHOEJDMGK(), GHANPBPAOJN(2009045), OENNHHMNBJE: false);
			FEPJJICKLCJ();
		}
	}

	private float GFONPFLCKEH()
	{
		if (!JEGLLDIEGKE)
		{
			return 86400f;
		}
		return Mathf.Max(1f, GBNGDKGAFEA);
	}

	public override void FKBEHNIDJED()
	{
		KNKIJKJGOJP.JCHEFEFHNOA.MODICEEOPPK(CMNMCCMIAJF);
		AGMLBEGJNIH();
		IMGJCKONECM.LIEHHBGCMBJ.PMKPMEIBGOK();
	}

	private void OFNEKPNAJHL()
	{
		if (DLHMIBDIFNC == 0 && CIHAAIDCPAI && !OPOAOOJAFMG && OEDCGNHHFNP != 0 && KCABPJOGLHF != 0 && IMGJCKONECM.EGPOKHLBGIN.KBCPNNHNDLA(GOJGEKAKMDL, out var DKCCIKDMMLJ) && DKCCIKDMMLJ != null)
		{
			float num = (float)KCABPJOGLHF * 0.01f;
			OCPKMAPNEAI eFKLPICPEEE = OCPKMAPNEAI.CPHAJOBJLKL(OEDCGNHHFNP);
			eFKLPICPEEE.IMJEPJKHLDA = OMJJHMKPEPB.Gameplay;
			eFKLPICPEEE.OPADFCOKLIM = DKCCIKDMMLJ.COAJIAIFHLN.NNIKPDKALCI;
			eFKLPICPEEE.LLKOLAIIBDB = Quaternion.identity;
			eFKLPICPEEE.NLEPJEHDPIN = new Vector3(num, 1f, num);
			HDPNPLCJOLL hDPNPLCJOLL = DMAIBPDOCDD.DFEEPCCOFGG?.PADJHECFOCO(eFKLPICPEEE) ?? default(HDPNPLCJOLL);
			if (hDPNPLCJOLL.AFFJPPPMDLD())
			{
				DLHMIBDIFNC = hDPNPLCJOLL.BJHIGAPDGBP;
			}
		}
	}

	private void AGPJGDAGING(uint OHIEAEDCIGB)
	{
		if (!IJGIPJNDLBA)
		{
			CNFONDDKBOD = OHIEAEDCIGB + ACICDLHOIDK.DILHPBGPPMH(CACOAFNKJGI);
			IJGIPJNDLBA = true;
		}
		PCLNFBGPPDM = (float)(ACICDLHOIDK.CBMMNJHIOLH(OHIEAEDCIGB, CNFONDDKBOD) * ACICDLHOIDK.IAHMBKEDGPN) / 1000f;
	}

	private void JENNHPDIKFO(CPFAKHBIIGJ DAGPFEIIKHD)
	{
		if (NDLDGIKEHCE)
		{
			switch (DAGPFEIIKHD)
			{
			case CPFAKHBIIGJ.InsideDefend:
				AIKAGGMBOEM = GHANPBPAOJN(2009041);
				IMGJCKONECM.LIEHHBGCMBJ.FNKBAFGIICK(IDJOLHPECMD: false);
				break;
			case CPFAKHBIIGJ.InsideFailed:
				AIKAGGMBOEM = GHANPBPAOJN(2009042);
				IMGJCKONECM.LIEHHBGCMBJ.FNKBAFGIICK(IDJOLHPECMD: false);
				break;
			case CPFAKHBIIGJ.OutsideFailed:
				IMGJCKONECM.LIEHHBGCMBJ.FNKBAFGIICK(IDJOLHPECMD: true, GHANPBPAOJN(2009043), "f73e3e", Mathf.Max(0f, IJGIPJNDLBA ? EABONJDJCGM : ((float)CACOAFNKJGI / 1000f)));
				break;
			}
		}
	}

	public override void DBDIHEKKOAK(uint DEFOAMHMDLH, uint PJAFKALODCF)
	{
		if (OPOAOOJAFMG || BFNMHCFDELN == FFKHNIJCPCB.Completed || (BFNMHCFDELN == FFKHNIJCPCB.Inactive && !CIHAAIDCPAI))
		{
			return;
		}
		BNLMNIPNNAO(PJAFKALODCF);
		if (LCANGEINOPJ && PLHJAJEICFH && ABDOHGCHAEM == FBIOABFKHLA)
		{
			return;
		}
		if (!CIHAAIDCPAI)
		{
			if (BFNMHCFDELN != FFKHNIJCPCB.Active)
			{
				return;
			}
			AKBMONNDAFP();
		}
		IPJIMPMGAKN = ((DOHBAKPMEDJ > 0) ? Mathf.Min(DEFOAMHMDLH, DOHBAKPMEDJ) : 0f);
		GDHGHICDDAO = IPJIMPMGAKN;
		GNENLCFFEIA = true;
		FBEEJDKMOEK();
		if (NDLDGIKEHCE && FAHCOBBCKAJ != CPFAKHBIIGJ.OutsideFailed)
		{
			IMGJCKONECM.LIEHHBGCMBJ.DNODOFOKHPH(DIKLJMOJEML(GDHGHICDDAO), AIKAGGMBOEM, FAHCOBBCKAJ == CPFAKHBIIGJ.InsideFailed);
		}
	}

	private static void HAOPACOHJNK(IReadOnlyList<string> MHJJIJFELHB, int JFDBEBMJNEE, ref int IEELGIJIDAL)
	{
		if (JFDBEBMJNEE < MHJJIJFELHB.Count && int.TryParse(MHJJIJFELHB.get_Item(JFDBEBMJNEE).Trim(), out var result))
		{
			IEELGIJIDAL = result;
		}
	}

	private void NNDLPKLOJCA()
	{
		NDLDGIKEHCE = false;
		FAHCOBBCKAJ = CPFAKHBIIGJ.Unknown;
		MAJDIKJBBJB();
		LHPGPJGEBEM();
		IMGJCKONECM.LIEHHBGCMBJ.FNKBAFGIICK(IDJOLHPECMD: false);
		IMGJCKONECM.LIEHHBGCMBJ.PMKPMEIBGOK();
	}

	public IGPGDONJMEO(DHNNPHNHDEF LBAGFFMFJLC)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error near IL_0004: Unknown opcode: 0xEB*/;
	}

	private void FBEEJDKMOEK()
	{
		if (CIHAAIDCPAI)
		{
			if (ACICDLHOIDK.EOIDOHOJADJ(out var OKCEHEAJJHK))
			{
				IAOBCONEMAA(OKCEHEAJJHK);
			}
			else if (PGIGMJCGHPF <= 0 || IPJIMPMGAKN > 0f)
			{
				IMNNHEJDJGL = true;
				HGNEOIFMPBF();
			}
		}
	}

	private void GHDJNMNBHOC(CPFAKHBIIGJ DAGPFEIIKHD)
	{
		if (NDLDGIKEHCE)
		{
			if (DAGPFEIIKHD == CPFAKHBIIGJ.OutsideFailed)
			{
				IMGJCKONECM.LIEHHBGCMBJ.MGJDOFNPLDO();
			}
			else
			{
				IMGJCKONECM.LIEHHBGCMBJ.DNODOFOKHPH(DIKLJMOJEML(GDHGHICDDAO), AIKAGGMBOEM, DAGPFEIIKHD == CPFAKHBIIGJ.InsideFailed);
			}
		}
	}

	private void IAOBCONEMAA(uint OHIEAEDCIGB)
	{
		uint num = (LCANGEINOPJ ? FBIOABFKHLA : OILHENJENBD);
		if (!LCANGEINOPJ && num == 0)
		{
			IMNNHEJDJGL = PGIGMJCGHPF <= 0 || IPJIMPMGAKN > 0f;
		}
		else
		{
			long num2 = (long)ACICDLHOIDK.CBMMNJHIOLH(num, OHIEAEDCIGB) * (long)ACICDLHOIDK.IAHMBKEDGPN;
			int num3 = Mathf.Max(0, PGIGMJCGHPF);
			IMNNHEJDJGL = num2 >= num3 || IPJIMPMGAKN > 0f;
			if (JEGLLDIEGKE)
			{
				long num4 = Math.Max(0L, num2 - num3);
				GBNGDKGAFEA = Mathf.Max(0f, (float)(JDIJEPMGHOP - num4) / 1000f);
			}
			else
			{
				GBNGDKGAFEA = 0f;
			}
		}
		if (IMNNHEJDJGL)
		{
			HGNEOIFMPBF();
		}
		else if (NDLDGIKEHCE)
		{
			NNDLPKLOJCA();
		}
	}

	private void BNLMNIPNNAO(uint PJAFKALODCF)
	{
		if (PJAFKALODCF != 0)
		{
			uint num = PJAFKALODCF;
			if (ACICDLHOIDK.JPIOLBMADLL(out var OHIEAEDCIGB))
			{
				uint num2 = OHIEAEDCIGB - ACICDLHOIDK.LDPHIOALKNJ(OHIEAEDCIGB);
				num = PJAFKALODCF - num2;
			}
			if (!LCANGEINOPJ || num != FBIOABFKHLA)
			{
				FBIOABFKHLA = num;
				LCANGEINOPJ = true;
				PLHJAJEICFH = false;
				OILHENJENBD = 0u;
				ABDOHGCHAEM = 0u;
				IJGIPJNDLBA = false;
				CNFONDDKBOD = 0u;
			}
		}
	}

	private void HGNEOIFMPBF()
	{
		if (!NDLDGIKEHCE && CIHAAIDCPAI && IMNNHEJDJGL && !OPOAOOJAFMG)
		{
			NDLDGIKEHCE = true;
			ICFOMGDMNKO = GBNGDKGAFEA;
			EABONJDJCGM = PCLNFBGPPDM;
			GDHGHICDDAO = IPJIMPMGAKN;
			LJCMLGAKPGJ = true;
			GNENLCFFEIA = true;
			IMGJCKONECM.LIEHHBGCMBJ.PMKPMEIBGOK();
			IMGJCKONECM.LIEHHBGCMBJ.GMIGPEHIOND(string.Empty);
			IMGJCKONECM.LIEHHBGCMBJ.LMGNCDFDEPM(string.Empty);
			IIPAIOPJFJA();
			KJPKGLDBAOJ();
			FAHCOBBCKAJ = ((!FPADEPAJCNA) ? CPFAKHBIIGJ.InsideDefend : HOJLOHDMNCL.AFPCDFBNIMF);
			JENNHPDIKFO(FAHCOBBCKAJ);
			GHDJNMNBHOC(FAHCOBBCKAJ);
		}
	}

	private static void GGBKICGLDJP(IReadOnlyList<string> MHJJIJFELHB, int JFDBEBMJNEE, ref uint IEELGIJIDAL)
	{
		if (JFDBEBMJNEE < MHJJIJFELHB.Count && uint.TryParse(MHJJIJFELHB.get_Item(JFDBEBMJNEE).Trim(), out var result))
		{
			IEELGIJIDAL = result;
		}
	}

	private void JPDOHDANALF()
	{
		ICFOMGDMNKO = Mathf.Max(0f, GBNGDKGAFEA);
		EABONJDJCGM = Mathf.Max(0f, PCLNFBGPPDM);
		LJCMLGAKPGJ = true;
	}

	private void MAJDIKJBBJB()
	{
		IJGIPJNDLBA = false;
		CNFONDDKBOD = 0u;
		PCLNFBGPPDM = Mathf.Max(0f, (float)CACOAFNKJGI / 1000f);
	}

	private void IIPAIOPJFJA()
	{
		if (NDLDGIKEHCE)
		{
			if (JEGLLDIEGKE)
			{
				IMGJCKONECM.LIEHHBGCMBJ.HPNJGABONNK(Mathf.Max(0f, GBNGDKGAFEA));
			}
			else
			{
				IMGJCKONECM.LIEHHBGCMBJ.JGFDAHINDEM();
			}
		}
	}
}
