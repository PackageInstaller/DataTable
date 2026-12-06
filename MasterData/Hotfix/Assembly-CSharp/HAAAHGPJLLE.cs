using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HAAAHGPJLLE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class NBJNCIPNIIO
	{
		public HAAAHGPJLLE _003C_003E4__this;

		public NCCIEPHBFDK item;

		public NBJNCIPNIIO()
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

		internal void BMNCLIAJKAP()
		{
			_003C_003E4__this.NBNHIFEDPLG(item);
		}
	}

	[CompilerGenerated]
	private sealed class CKOBOOGJMKF
	{
		public HAAAHGPJLLE _003C_003E4__this;

		public int costNum;

		public CKOBOOGJMKF()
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

		internal void OHLENECBPGA()
		{
			_003C_003E4__this.NANAAFIODBA(costNum);
		}

		internal void BOBINJKLAIO()
		{
			_003C_003E4__this.DBMKHOMGAGD(null);
		}
	}

	[CompilerGenerated]
	private sealed class GBECKBMGPHG
	{
		public HAAAHGPJLLE _003C_003E4__this;

		public int costNum;

		public MessageBoxAction _003C_003E9__1;

		public MessageBoxAction _003C_003E9__2;

		public MessageBoxAction _003C_003E9__3;

		internal void KKGPDAOMNOL(object o)
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ > 3)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}

		internal void PFJAJEKOPJB(int lack)
		{
			if (lack == 0)
			{
				return;
			}
			_003C_003E4__this.NELAGANGELA = true;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGashaponExchangeDialog, new KGPFIFEDMAG.AFJLPMOOODD(KGPFIFEDMAG.MICAIOCOGJG.SkinGacha, _003C_003E4__this.PBFNDMDPOBJ.IHCHOJFOAAJ, lack, (object ret) =>
			{
				_003C_003E4__this.NELAGANGELA = false;
				if ((int)ret == -1000001)
				{
					_003C_003E4__this.EGMHOAHDLAO(costNum);
				}
				else
				{
					MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(120143), HOMJKCMHFCE.OEFJKLGKDEC(107071), MessageBox.MNHIMMPCGOE.eMidBtn);
				}
			}, (object o) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ > 3)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			}, (object p) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ > 3)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			}));
		}

		internal void PKEACAKNGFG(object ret)
		{
			_003C_003E4__this.NELAGANGELA = false;
			if ((int)ret == -1000001)
			{
				_003C_003E4__this.EGMHOAHDLAO(costNum);
			}
			else
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(120143), HOMJKCMHFCE.OEFJKLGKDEC(107071), MessageBox.MNHIMMPCGOE.eMidBtn);
			}
		}

		public GBECKBMGPHG()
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

		internal void BJDKOKGNOML(object p)
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ > 3)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}
	}

	private uint FLONBLGJLAA;

	private uint ELHONNEEDJP;

	private NCCIEPHBFDK OABJAOECNNF;

	private PPFOGGEBJNC PBFNDMDPOBJ;

	private DGGCNFNKLAG JCILNBEDEEP;

	private OIJFLKHENML JGPHHHLKGFI;

	private OOEDOMCFFAM OCECPOGDBJC;

	private PCODPEIDJAH LFKMKHDANDG;

	private KHLHEMECDPM NHBCAEOMJDC;

	private LDLDDKKCPLH ELAEGMNDLFK;

	private bool IKKIAHMHMNJ;

	private const string PKGCJACBLPD = "FF5E41";

	private const string HMIBMPHGMIJ = "F0AF14";

	private const string MLALHPNPMHN = "EFEFEF";

	private bool NELAGANGELA;

	private Transform FNAKKCFFPMA;

	private Transform PKDDBDPENKA;

	private List<uint> EOHNLCONIGN = new List<uint>();

	private bool OGHLKGKHNAN;

	private bool CFIJCHBOFEL;

	private List<NCCIEPHBFDK> OKNFAMEKGGH = new List<NCCIEPHBFDK>();

	private Dictionary<string, GameObject> OCLNDJGIAAN = new Dictionary<string, GameObject>();

	private RepeatedField<PGCEMCDNEJI> JBMLDKHNCJF;

	private int GBFDGLCHEBG;

	private ELFHGMIKNKC NHAKKAKOALK;

	private ELFHGMIKNKC KFPDFPOMCNP;

	private float PPEMJINGMHL;

	private LDLDDKKCPLH HBHLIJFGPNJ;

	private IECBCGLGBGM FOGGFCCMPJC;

	private bool CGKKOFBKFHM;

	private float ALLDEIFBKAO;

	private bool OBKDLPFGLDC;

	private bool ICPJONJFEPJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Text IDELPIJMEEI;

	private Text PALONHLMCJI;

	private Text DGMNGLLFJCC;

	private Text JDNHODMCIOO;

	private RectTransform GDBADMBODGN;

	private RectTransform AMHIJDNANLG;

	private GFButton OGIFLEFHDFE;

	private GFButton FGLJKIECFBC;

	private GFButton NAOJFEMEPIJ;

	private GFButton DPKOLLJNHBE;

	private GFButton IKPDKCOKGCP;

	private Image GEJDEBKKECA;

	private RectTransform HDBHGGOMEAC;

	private RectTransform MPMAHPLIGFB;

	private RectTransform IOBEMMALPNM;

	private RectTransform FNCLHAMFJDH;

	private Button IGGCBAMPBGC;

	private Button FDHLEJLJAHL;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button HKPLDKGHDFM;

	private RectTransform AAGOIKDABAJ;

	private RectTransform MBMCIEDOFJP;

	private RectTransform OBEDBLNBJHK;

	private RectTransform KPLMBLGFGHB;

	private Image DCCOHPIJBNB;

	private Image CIDJGLBPJGM;

	private GFButton IEKBEIAHOLB;

	private GFButton PEHMEGMFPDK;

	private Text EDMCJLCJDOM;

	private Text GJADLNBCLDD;

	private Image MHLMIHGJAEP;

	private Text FPFAIIJKFDJ;

	private Image ADLIKEGGDAK;

	private Text LCAKKOCHDDK;

	private GFButton NMHJIIFKLKH;

	private GFButton NCGJHBAFBJL;

	private RectTransform OAGBPHKLMHP;

	private RectTransform LIMFOJCJPIF;

	private RectTransform KBOMNJMLCOK;

	private ScrollListChild PIIJKOPHBED;

	private Text HOCBFALEKIO;

	private RectTransform OAJGGADPEJC;

	private RectTransform IOEGJBHDJDP;

	private RectTransform EFBGLJOAAEH;

	private GFButton AIPBNCDFPMP;

	private RectTransform MJCBPAGKFCB;

	private Text MCKDIJJNMLD;

	private RectTransform NLFMHDOKNOG;

	private RectTransform GAJNMMIBOMI;

	private RectTransform MMAAPJFGJAC;

	private Text LDIMAGLOLCN;

	private Text GMKMFJMJLDD;

	private Text MPHCFGOCIHL;

	private RectTransform PKOHHGAOCHI;

	private Text BJNFMPMMGFN;

	private Image FDDLDACIDGD;

	private GFButton IOPAOFBCKEH;

	private GFButton MIHPIFCFIBJ;

	private RectTransform EPMPLPGCNAN;

	private RectTransform OCEALFGBKCK;

	private Image JLAOPHIJGLJ;

	private Text DCLHIBHKHKB;

	private Text INCLHLPNFDD;

	private Text PDBODOOLDOD;

	private Image DHAIJNHGOKM;

	private Image LMOJAIEHJMC;

	private Image EJDHACKLJNB;

	private Image BAIHPPDLJLD;

	private RectTransform NIHBCGLPKMB;

	private RectTransform CPGCFLLBDBD;

	private Text AEAEMNGPIFA;

	private Image CLBPFFGIELL;

	private Image ACCDLNIENGH;

	private Image ICILDBECDFH;

	private Image NDKFHFIKFKL;

	private Image OEILEIACMGG;

	private Image HIPLPCHLIOO;

	private Image ALFNHLGJNDK;

	private Outline HJBPLIKIIKD;

	private Outline OJFFGCBEKEG;

	private Outline FEFCNFPIEPI;

	private Outline HEAOPDNMBEA;

	private RectTransform OPIAMCINHNL;

	private RectTransform HFGHFMJGDEH;

	private RectTransform FEJEJKCLCII;

	private Text BALPIFAECBK;

	[CompilerGenerated]
	private bool EKHFLAOPHBP(NCCIEPHBFDK LMOJOLOLOCJ)
	{
		return LMOJOLOLOCJ.KAALFCONENL.CNDOPKAALBE == FLONBLGJLAA;
	}

	private void POHMCJOBCEN(uint BNGBDKFKIFH)
	{
		PPFOGGEBJNC dataById = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(BNGBDKFKIFH);
		if (dataById != null)
		{
			IEFJJDIPBFP.JPCFHINBFMJ.HDMENCBODAJ(dataById.FLJLLILPOHI);
			IEFJJDIPBFP.JPCFHINBFMJ.KEJPNJJNEFB();
		}
	}

	private uint BOCFKHNFNCE()
	{
		if (FDIACIEHDCH())
		{
			return JCILNBEDEEP.CMGGMOBBBBJ;
		}
		return 10u;
	}

	private void CEBNIPAIEAP(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, new GNHHLMOFCEC.GNHFFGNCPFF(OCECPOGDBJC, GNHHLMOFCEC.LIDIICAHPEO.RepalceableModel));
	}

	private void GECMEHAAGCF()
	{
		PGCDLFJOLEL.JLMFMPLFJFL("Gacha_BuyDiscountStoreTip_" + ELHONNEEDJP, 1);
	}

	private void CFINNMLOKMH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, new GNHHLMOFCEC.GNHFFGNCPFF(OCECPOGDBJC));
	}

	private void PLKABEPENHM(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA)
		{
			AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(JCILNBEDEEP.NGLFBDAEJCB);
			PMFKKOLKOEO.LEAPIPKKACH lEAPIPKKACH = new PMFKKOLKOEO.LEAPIPKKACH();
			lEAPIPKKACH.MICMKHPPDJB = dataById.MEPOINDCEPE;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStorePanelV2, lEAPIPKKACH);
		}
	}

	private void CALJBICNMJM()
	{
		List<PPFOGGEBJNC> list = new List<PPFOGGEBJNC>();
		MGBHEEDPGGI dataById = LKPKEOCIFAI.HNIGEBFBJFC.GetDataById(9L);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			PPFOGGEBJNC dataById2 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(item);
			if ((dataById2.ACFFDNHHDGH <= 0 || num >= dataById2.ACFFDNHHDGH) && (dataById2.GINCOJIAGKC <= 0 || num <= dataById2.GINCOJIAGKC))
			{
				list.Add(dataById2);
			}
		}
		list.Sort((PPFOGGEBJNC a, PPFOGGEBJNC b) => b.CKGCAOMHEGM.CompareTo(a.CKGCAOMHEGM));
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			NCCIEPHBFDK nCCIEPHBFDK = null;
			if (num2 < OKNFAMEKGGH.Count)
			{
				nCCIEPHBFDK = OKNFAMEKGGH.get_Item(num2);
			}
			else
			{
				nCCIEPHBFDK = new NCCIEPHBFDK(PIIJKOPHBED.GHHMGPGKEBD());
				OKNFAMEKGGH.Add(nCCIEPHBFDK);
			}
			EPDEPFDGKEI dMLAAAJAFLL = new EPDEPFDGKEI((int)list.get_Item(num2).IHCHOJFOAAJ);
			nCCIEPHBFDK.PAPAKDEMEHH(num2, dMLAAAJAFLL, JANJCJEIHJC);
		}
		if (OKNFAMEKGGH.Count > 0)
		{
			NCCIEPHBFDK nCCIEPHBFDK2 = OKNFAMEKGGH.get_Item(0);
			if (FLONBLGJLAA != 0)
			{
				NCCIEPHBFDK nCCIEPHBFDK3 = OKNFAMEKGGH.Find((NCCIEPHBFDK LMOJOLOLOCJ) => LMOJOLOLOCJ.KAALFCONENL.CNDOPKAALBE == FLONBLGJLAA);
				if (nCCIEPHBFDK3 != null)
				{
					nCCIEPHBFDK2 = nCCIEPHBFDK3;
				}
			}
			JANJCJEIHJC(nCCIEPHBFDK2);
			LayoutRebuilder.ForceRebuildLayoutImmediate(HFGHFMJGDEH);
			KBEBLHEANKM.HLHBEMKMDEC(OPIAMCINHNL, HFGHFMJGDEH, nCCIEPHBFDK2.IIOABMACGMK.AJCPPGBMDJO());
		}
		MJCBPAGKFCB.KJKHOEOBEPE(list.Count > 1);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		PJDBLMHDNGH();
		NHAKKAKOALK?.OFCHJEBIIKP();
		KFPDFPOMCNP?.OFCHJEBIIKP();
		foreach (KeyValuePair<string, GameObject> item in OCLNDJGIAAN)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
		}
		OCLNDJGIAAN.Clear();
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(0f);
		Singleton<FBMILMFLJFI>.Instance.OIHGIAIPHKI()?.FCHGPGONDMM(KGLHBNLBMMA: false);
		Singleton<FBMILMFLJFI>.Instance.OCKONGHABKM();
	}

	private void IPFKNBFFDIP()
	{
		bool eCACABAAFDJ = Singleton<DFPIPJGBAHF>.Instance.GEAPJJAAJII(ELHONNEEDJP);
		PKDDBDPENKA?.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
		Transform fNAKKCFFPMA = FNAKKCFFPMA;
		if ((object)fNAKKCFFPMA != null)
		{
			fNAKKCFFPMA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		RectTransform kBOMNJMLCOK = KBOMNJMLCOK;
		if ((object)kBOMNJMLCOK != null)
		{
			Transform parent = kBOMNJMLCOK.parent;
			if ((object)parent != null)
			{
				parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
		}
	}

	private void HHNCJLOLOIJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (ELHONNEEDJP == num)
		{
			JBMLDKHNCJF = DKMPBDOFJNA.NGKDJOAJPGD as RepeatedField<PGCEMCDNEJI>;
			MLLNNPOCEDM.JMHGAPHAOEO(ECACABAAFDJ: false);
			LobbyGachaManager.needPlayTimeline = true;
			Singleton<FBMILMFLJFI>.Instance.BPKBLFJDEFA();
		}
	}

	private void EPADLGGNAEP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NBJACAJIAEF();
	}

	private void FBAIDNBIBDD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/* ~/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void BLPNINKDPCL()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/* ~/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void EGMHOAHDLAO(int INBEPFFJIJG)
	{
		NANAAFIODBA(INBEPFFJIJG);
		IPPHGLHMOEI();
	}

	private unsafe void DJIKKKFIAJE(Dictionary<uint, uint> JHNHGDPCHHB)
	{
		NELAGANGELA = true;
		Singleton<HAICIEFCEOB>.Instance.GNEAJIAJPJK(ELHONNEEDJP, JHNHGDPCHHB, (int FBALCCPOKGO) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)checked((short)(*unchecked((uint*)(nint)/*Error near IL_0003: Stack underflow*/))))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		});
	}

	private void KODOEHKOPEH(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0007: Stack underflow*/ <= 104)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = (IntPtr)/*Error near IL_0008: Stack underflow*/;
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ != /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2531345294178463269L;
		if (/*Error near IL_0024: Stack underflow*/ == /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0024: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private unsafe void AADGBDENOIO()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(uint*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF7*/;
	}

	private void OOEAMHDELID(uint BNGBDKFKIFH)
	{
		ELHONNEEDJP = BNGBDKFKIFH;
		PBFNDMDPOBJ = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(BNGBDKFKIFH);
		JCILNBEDEEP = LKPKEOCIFAI.ABPCDJBAHNH.GetDataById(BNGBDKFKIFH);
		JGPHHHLKGFI = HOMJKCMHFCE.OMFPOKKFHHO(JCILNBEDEEP.IIPOBKLHJJB);
		OCECPOGDBJC = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JGPHHHLKGFI.JJJJFNFNCAI[0]);
		LFKMKHDANDG = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(OCECPOGDBJC.AFALBEJNOGK);
		uint num = Singleton<DFPIPJGBAHF>.Instance.DAJOOCOAKOB(BNGBDKFKIFH);
		NHBCAEOMJDC = LKPKEOCIFAI.GFPDNAOJING.GetDataById(num);
		ELAEGMNDLFK = new LDLDDKKCPLH(NHBCAEOMJDC, NHBCAEOMJDC.OBMPCABEPHF);
		POHMCJOBCEN(BNGBDKFKIFH);
		BECGLGNGOJH();
		IPPHGLHMOEI();
		MFPPBGFNCOI(JCILNBEDEEP.IOBIIBIDNIC, EOHNLCONIGN);
		ALLDEIFBKAO = Time.time;
		Singleton<FBMILMFLJFI>.Instance.FBLGDFNOGLH(JCILNBEDEEP.KEMAKMOLDED);
		EJAKCNGJFLM();
	}

	private unsafe void FMGILPNDNMA(Dictionary<uint, uint> JHNHGDPCHHB)
	{
		NELAGANGELA = true;
		Singleton<HAICIEFCEOB>.Instance.JPKIIJDFLKE(ELHONNEEDJP, JHNHGDPCHHB, (int FBALCCPOKGO) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)checked((short)(*unchecked((uint*)(nint)/*Error near IL_0003: Stack underflow*/))))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		});
	}

	private void DBMKHOMGAGD(GameObject PJIBLJBPEAO)
	{
		MNFAIDGAPKG.CIFHNBGDJJJ lCHDHKPOFMB = new MNFAIDGAPKG.CIFHNBGDJJJ(HBHLIJFGPNJ, 0L, null, PIENLHHAGHK: true, () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/* ~/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, lCHDHKPOFMB);
	}

	private void LHHNLIMKJJO()
	{
		long num = PBFNDMDPOBJ.OLHCEDOOEKK - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= 0)
		{
			OGHLKGKHNAN = false;
			DGMNGLLFJCC.text = $"{PBFNDMDPOBJ.MOLMKCBPIAH.EFBNCCHMFCE} {string.Format(HOMJKCMHFCE.OEFJKLGKDEC(500009), DKPKAKAEJLO.FGFEBGGJAKA((uint)num))}";
		}
		else
		{
			OGHLKGKHNAN = true;
			DGMNGLLFJCC.text = HOMJKCMHFCE.OEFJKLGKDEC(270354);
			OAGBPHKLMHP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			LIMFOJCJPIF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		KCGIHBCBBDJ();
		HMIMPHDFCEM();
	}

	private void NANAAFIODBA(int PCGGPJCJDNJ)
	{
		GBECKBMGPHG CS_0024_003C_003E8__locals9 = new GBECKBMGPHG();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.costNum = PCGGPJCJDNJ;
		if (OGHLKGKHNAN)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(270354));
		}
		else
		{
			if (NELAGANGELA)
			{
				return;
			}
			Dictionary<uint, uint> IMKPLHNLGFA;
			if (Singleton<BPFIACAHPME>.Instance.PCJKOPCIGGJ().Count + 1 > LKPKEOCIFAI.NFHGNKKDPII.JJPHDHBBFDD)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(107075));
			}
			else if (Singleton<HAICIEFCEOB>.Instance.BPEKBJFKJHO(CS_0024_003C_003E8__locals9.costNum, PBFNDMDPOBJ, (int lack) =>
			{
				if (lack != 0)
				{
					CS_0024_003C_003E8__locals9._003C_003E4__this.NELAGANGELA = true;
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGashaponExchangeDialog, new KGPFIFEDMAG.AFJLPMOOODD(KGPFIFEDMAG.MICAIOCOGJG.SkinGacha, CS_0024_003C_003E8__locals9._003C_003E4__this.PBFNDMDPOBJ.IHCHOJFOAAJ, lack, (object ret) =>
					{
						CS_0024_003C_003E8__locals9._003C_003E4__this.NELAGANGELA = false;
						if ((int)ret == -1000001)
						{
							CS_0024_003C_003E8__locals9._003C_003E4__this.EGMHOAHDLAO(CS_0024_003C_003E8__locals9.costNum);
						}
						else
						{
							MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(120143), HOMJKCMHFCE.OEFJKLGKDEC(107071), MessageBox.MNHIMMPCGOE.eMidBtn);
						}
					}, (object o) =>
					{
						//IL_0003: Invalid comparison between Unknown and I4
						if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0005: Stack underflow*/ > 3)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 2;
						/*Error: End of method reached without returning.*/;
					}, (object p) =>
					{
						//IL_0003: Invalid comparison between Unknown and I4
						if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0005: Stack underflow*/ > 3)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 2;
						/*Error: End of method reached without returning.*/;
					}));
				}
			}, out IMKPLHNLGFA))
			{
				if (CS_0024_003C_003E8__locals9.costNum == 1)
				{
					FMGILPNDNMA(IMKPLHNLGFA);
				}
				else
				{
					DJIKKKFIAJE(IMKPLHNLGFA);
				}
			}
		}
	}

	private void NBNHIFEDPLG(NCCIEPHBFDK OIAPNLFMIFI)
	{
		foreach (NCCIEPHBFDK item in OKNFAMEKGGH)
		{
			item.NKKEJDKGIKJ(OIAPNLFMIFI.JGHOMMNALCB == item.JGHOMMNALCB);
		}
		OABJAOECNNF = OIAPNLFMIFI;
		OOEAMHDELID(OIAPNLFMIFI.KAALFCONENL.CNDOPKAALBE);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		IDELPIJMEEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tag");
		PALONHLMCJI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameSkin");
		DGMNGLLFJCC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftTime");
		JDNHODMCIOO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameChr");
		GDBADMBODGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_All");
		AMHIJDNANLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Several");
		OGIFLEFHDFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Type");
		FGLJKIECFBC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpAppearance");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		DPKOLLJNHBE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpDorm");
		IKPDKCOKGCP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpVideo");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		HDBHGGOMEAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAppearance");
		MPMAHPLIGFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Preview");
		IOBEMMALPNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDorm");
		FNCLHAMFJDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpVideo");
		IGGCBAMPBGC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_OrderDetails");
		FDHLEJLJAHL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_StoreExchange");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		HKPLDKGHDFM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Desc");
		AAGOIKDABAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Free");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		OBEDBLNBJHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_First");
		KPLMBLGFGHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Discount");
		DCCOHPIJBNB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon_One");
		CIDJGLBPJGM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon_Ten");
		IEKBEIAHOLB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_One");
		PEHMEGMFPDK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Ten");
		EDMCJLCJDOM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ten");
		GJADLNBCLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_One");
		MHLMIHGJAEP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BtnOne");
		FPFAIIJKFDJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BtnOne");
		ADLIKEGGDAK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BtnTen");
		LCAKKOCHDDK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BtnTen");
		NMHJIIFKLKH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item_One");
		NCGJHBAFBJL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item_Ten");
		OAGBPHKLMHP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ConsumeOne");
		LIMFOJCJPIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ConsumeTen");
		KBOMNJMLCOK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OneFreeRed");
		PIIJKOPHBED = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LeftTabContent");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		OAJGGADPEJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBg");
		IOEGJBHDJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTitle");
		EFBGLJOAAEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Part");
		AIPBNCDFPMP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Part");
		MJCBPAGKFCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeftTab");
		MCKDIJJNMLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Discount");
		NLFMHDOKNOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDiscount");
		GAJNMMIBOMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpType");
		MMAAPJFGJAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UP");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		MPHCFGOCIHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Discount_1");
		PKOHHGAOCHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Discount_1");
		BJNFMPMMGFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_2");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		IOPAOFBCKEH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Discount");
		MIHPIFCFIBJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_UP");
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		OCEALFGBKCK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUp");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		INCLHLPNFDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_3");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		EJDHACKLJNB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgShadow");
		BAIHPPDLJLD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg_1");
		NIHBCGLPKMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDiscount_1");
		CPGCFLLBDBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTime");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		CLBPFFGIELL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Img3D");
		ACCDLNIENGH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgCouplesInteract");
		ICILDBECDFH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgHL");
		NDKFHFIKFKL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgHL_1");
		OEILEIACMGG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg_2");
		HIPLPCHLIOO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgHL_2");
		ALFNHLGJNDK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg_3");
		HJBPLIKIIKD = EBPOFLJGDIC.GMBACJEEACH<Outline>("mOutline_TextName");
		OJFFGCBEKEG = EBPOFLJGDIC.GMBACJEEACH<Outline>("mOutline_TextName_1");
		FEFCNFPIEPI = EBPOFLJGDIC.GMBACJEEACH<Outline>("mOutline_Text_NameChr");
		HEAOPDNMBEA = EBPOFLJGDIC.GMBACJEEACH<Outline>("mOutline_Text_NameSkin");
		OPIAMCINHNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Viewport");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		FEJEJKCLCII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Explain");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
	}

	private void HMIMPHDFCEM()
	{
		HBHLIJFGPNJ = null;
		if (PBFNDMDPOBJ != null && PBFNDMDPOBJ.APOCEFEPLFD != null)
		{
			foreach (uint item in PBFNDMDPOBJ.APOCEFEPLFD)
			{
				LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(item);
				if (lDLDDKKCPLH != null && lDLDDKKCPLH.NHNONCOPGKP && !lDLDDKKCPLH.NGIAOPAAMNG())
				{
					HBHLIJFGPNJ = lDLDDKKCPLH;
					break;
				}
			}
		}
		PKOHHGAOCHI.KJKHOEOBEPE(HBHLIJFGPNJ != null);
		if (HBHLIJFGPNJ != null)
		{
			if (HBHLIJFGPNJ.JOPFAHLGKHJ)
			{
				NIHBCGLPKMB.KJKHOEOBEPE(JLDANEKNAAH: true);
				CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: false);
				MPHCFGOCIHL.text = HBHLIJFGPNJ.GOPKOLBPNPJ();
			}
			else if (HBHLIJFGPNJ.CCOBLPIKEFE)
			{
				NIHBCGLPKMB.KJKHOEOBEPE(JLDANEKNAAH: false);
				CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: true);
				AEAEMNGPIFA.text = HBHLIJFGPNJ.OEMMIPHLAGD;
			}
			else
			{
				NIHBCGLPKMB.KJKHOEOBEPE(JLDANEKNAAH: false);
				CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			BJNFMPMMGFN.text = HBHLIJFGPNJ.LOFOELMBDBM;
			FDDLDACIDGD.sprite = APCFNMEIDEM.NKNPPPJIJLH(HBHLIJFGPNJ.HJANMMINPGN);
		}
	}

	[CompilerGenerated]
	private unsafe void IKMDLKBJNIA(int FBALCCPOKGO)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)checked((short)(*unchecked((uint*)(nint)/*Error near IL_0003: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		IPPHGLHMOEI();
		IPFKNBFFDIP();
	}

	private bool HBMILDACNIC()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("Gacha_BuyDiscountStoreTip_" + ELHONNEEDJP) > 0;
	}

	private void LJAGPGNDCAB(int PCGGPJCJDNJ)
	{
		CKOBOOGJMKF CS_0024_003C_003E8__locals7 = new CKOBOOGJMKF();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.costNum = PCGGPJCJDNJ;
		uint iHCHOJFOAAJ = PBFNDMDPOBJ.JINKPHMFNAN;
		if (Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(iHCHOJFOAAJ) < CS_0024_003C_003E8__locals7.costNum && !HBMILDACNIC() && HBHLIJFGPNJ != null && !LBFHJJLHAHE())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreDiscountBuyDialog, new OJGDMLOLNAN.JBCALEINIFK(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(500038), HOMJKCMHFCE.OEFJKLGKDEC(500039), HOMJKCMHFCE.OEFJKLGKDEC(500040), HBHLIJFGPNJ.IHCHOJFOAAJ, () =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.NANAAFIODBA(CS_0024_003C_003E8__locals7.costNum);
			}, () =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.DBMKHOMGAGD(null);
			}));
			GECMEHAAGCF();
		}
		else
		{
			NANAAFIODBA(CS_0024_003C_003E8__locals7.costNum);
		}
	}

	private void EPOMKGDAIBB(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISkinGashaponSelUpDialog, new HCEMJPGIKFB.COBCPHIHOMB(PBFNDMDPOBJ, FOGGFCCMPJC));
	}

	private void CFDDNGDEHAC(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void PCAHIFENIPE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IPFKNBFFDIP();
	}

	private void KBLEAHFGLOB(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA)
		{
			IJEJOMCEIAJ.NNHGDPLJMAL(ELAEGMNDLFK);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MLLBLFHAEHC(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA)
		{
			LJAGPGNDCAB((int)BOCFKHNFNCE());
		}
	}

	private void NBJACAJIAEF()
	{
		GBFDGLCHEBG = 0;
		LCDJLDGEPAB();
	}

	private string IIEDJAHCMHL()
	{
		if (!FDIACIEHDCH())
		{
			return "0";
		}
		return NJLJGIPKOMP.DPNHHMCGAOC(JCILNBEDEEP.GINCOJIAGKC);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (ICPJONJFEPJ)
		{
			if (Time.time - PPEMJINGMHL >= 1f)
			{
				PPEMJINGMHL = Time.time;
				LHHNLIMKJJO();
			}
			if (ALLDEIFBKAO > 0f && Time.time - ALLDEIFBKAO >= 5f)
			{
				ALLDEIFBKAO = 0f;
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f, null, Ease.Linear, EECHJBEKAJE: false);
				OBKDLPFGLDC = false;
			}
		}
	}

	private void KFOGPHABDCL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = (bool)DKMPBDOFJNA.NGKDJOAJPGD;
		DLODMMBEMDK(NGADOECMJMP: true);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f, null, Ease.Linear, EECHJBEKAJE: false);
		ALLDEIFBKAO = 0f;
		OBKDLPFGLDC = false;
		if (ICPJONJFEPJ)
		{
			KNLOEPNJDIK.SetTrigger("Switch");
		}
		ICPJONJFEPJ = true;
	}

	private void DNBBEIKFFEO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OGIFLEFHDFE).onClick = CFINNMLOKMH;
		MHCKECCEIAH.DCCGIKDBLPO(AIPBNCDFPMP).onClick = CEBNIPAIEAP;
		MHCKECCEIAH.DCCGIKDBLPO(FGLJKIECFBC).onClick = KBLEAHFGLOB;
		MHCKECCEIAH.DCCGIKDBLPO(NAOJFEMEPIJ).onClick = PKJFHGPDGMN;
		MHCKECCEIAH.DCCGIKDBLPO(DPKOLLJNHBE).onClick = DMODKDCMHPC;
		MHCKECCEIAH.DCCGIKDBLPO(IKPDKCOKGCP).onClick = EOIGFCPDKGO;
		MHCKECCEIAH.DCCGIKDBLPO(IGGCBAMPBGC).onClick = DKLCMOKEOCA;
		MHCKECCEIAH.DCCGIKDBLPO(FDHLEJLJAHL).onClick = PLKABEPENHM;
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = CFDDNGDEHAC;
		MHCKECCEIAH.DCCGIKDBLPO(IEKBEIAHOLB).onClick = LLIJCKJNMIP;
		MHCKECCEIAH.DCCGIKDBLPO(PEHMEGMFPDK).onClick = MLLBLFHAEHC;
		MHCKECCEIAH.DCCGIKDBLPO(NMHJIIFKLKH).onClick = KODOEHKOPEH;
		MHCKECCEIAH.DCCGIKDBLPO(NCGJHBAFBJL).onClick = IEKAECMICAG;
		MHCKECCEIAH.DCCGIKDBLPO(IOPAOFBCKEH).onClick = DBMKHOMGAGD;
		MHCKECCEIAH.DCCGIKDBLPO(MIHPIFCFIBJ).onClick = EPOMKGDAIBB;
		GBJKFDGPBIB();
	}

	private void IEKAECMICAG(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0007: Stack underflow*/ <= 104)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = (IntPtr)/*Error near IL_0008: Stack underflow*/;
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ != /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2531345294178463269L;
		if (/*Error near IL_0024: Stack underflow*/ == /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0024: Read out of bounds.*/;
	}

	private void IPPHGLHMOEI()
	{
		if (PBFNDMDPOBJ != null)
		{
			AAGOIKDABAJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			MBMCIEDOFJP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			OBEDBLNBJHK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			Sprite sprite = APCFNMEIDEM.JDOODAFMHIC(PBFNDMDPOBJ.HJIEKEMOAPE);
			DCCOHPIJBNB.sprite = sprite;
			CIDJGLBPJGM.sprite = sprite;
			GJADLNBCLDD.text = HOMJKCMHFCE.OEFJKLGKDEC(800304) + "1";
			EDMCJLCJDOM.text = HOMJKCMHFCE.OEFJKLGKDEC(800304) + BOCFKHNFNCE();
			KCGIHBCBBDJ();
			int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(PBFNDMDPOBJ.HJIEKEMOAPE, 0L);
			if (num < 1)
			{
				BJELBPNBMGF.LBBOEIIJKMO(GJADLNBCLDD, "FF5E41");
			}
			else
			{
				BJELBPNBMGF.LBBOEIIJKMO(GJADLNBCLDD, "EFEFEF");
			}
			if (num < BOCFKHNFNCE())
			{
				BJELBPNBMGF.LBBOEIIJKMO(EDMCJLCJDOM, "FF5E41");
			}
			else
			{
				BJELBPNBMGF.LBBOEIIJKMO(EDMCJLCJDOM, "EFEFEF");
			}
			if (OABJAOECNNF != null)
			{
				HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(800301, OABJAOECNNF.KAALFCONENL.AMHINKGEENA.ToString());
			}
			IPFKNBFFDIP();
		}
	}

	public HAAAHGPJLLE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		JOPIGIHHEAL = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is uint[] array && array.Length != 0)
		{
			FLONBLGJLAA = array[0];
		}
		else if (BLBAOLKJKLI.CEGOMBCLFEM is int[] array2 && array2.Length != 0)
		{
			FLONBLGJLAA = (uint)array2[0];
		}
		else if (BLBAOLKJKLI.CEGOMBCLFEM is uint fLONBLGJLAA)
		{
			FLONBLGJLAA = fLONBLGJLAA;
		}
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void LLIJCKJNMIP(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA)
		{
			LJAGPGNDCAB(1);
		}
	}

	private void MFPPBGFNCOI(string AGIAEBKPEIM, List<uint> NAGLKAKFHKI)
	{
		string[] array = AGIAEBKPEIM.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			for (int j = 1; j < array2.Length; j++)
			{
				NAGLKAKFHKI.Add(array2[j].KBPCOLMMOPB());
			}
		}
	}

	private unsafe void LCDJLDGEPAB()
	{
		if (GBFDGLCHEBG >= JBMLDKHNCJF.Count)
		{
			NHAKKAKOALK?.OFCHJEBIIKP();
			KFPDFPOMCNP?.OFCHJEBIIKP();
			NHAKKAKOALK = null;
			KFPDFPOMCNP = null;
			PBAGCMJFFDJ pBAGCMJFFDJ = new PBAGCMJFFDJ(() =>
			{
				_ = 5;
				/*Error near IL_0001: Unknown opcode: 0xE6*/;
			});
			pBAGCMJFFDJ.HDELJFCBLNC = 500001;
			pBAGCMJFFDJ.LHDBHFGNLEJ = HOFJDJDNLAN.SkinGacha;
			pBAGCMJFFDJ.NBGJBKAKGMN = new List<CPCHHGOFGPK.DFADGOHHMJC>();
			pBAGCMJFFDJ.CEKCHDFLCKG(JBMLDKHNCJF);
			Singleton<KOOODOBOGBA>.Instance.FFDLOOPMLEG(pBAGCMJFFDJ);
			MLLNNPOCEDM.JMHGAPHAOEO(ECACABAAFDJ: true);
			Singleton<FBMILMFLJFI>.Instance.FBLGDFNOGLH(JCILNBEDEEP.KEMAKMOLDED);
			return;
		}
		uint num = JBMLDKHNCJF[GBFDGLCHEBG].HFECNFHCGGM;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
		if (JBMLDKHNCJF[GBFDGLCHEBG].MHKEFAALEGD == null || JBMLDKHNCJF[GBFDGLCHEBG].MHKEFAALEGD.Count <= 0)
		{
			if ((long)dataById.PAPJDGEPNMB == 13)
			{
				IJEJOMCEIAJ.CKJIKODGJLJ((uint)dataById.FJOHFBDLKDH[0], MBHBBBGOJGC: false, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(uint*)(nint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xF7*/;
				});
			}
			else if ((long)dataById.PAPJDGEPNMB == 60 || (long)dataById.PAPJDGEPNMB == 61)
			{
				KOCGKBGPAJM kOCGKBGPAJM = new KOCGKBGPAJM();
				kOCGKBGPAJM.HFECNFHCGGM = num;
				kOCGKBGPAJM.EKNGGLBKLLF = () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(uint*)(nint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xF7*/;
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISkinGashaponWeaponDisplayPanel, kOCGKBGPAJM);
			}
			else
			{
				GBFDGLCHEBG++;
				LCDJLDGEPAB();
			}
		}
		else
		{
			GBFDGLCHEBG++;
			LCDJLDGEPAB();
		}
	}

	private void EOIGFCPDKGO(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA)
		{
			Singleton<NMNOFEHKGAE>.Instance.CBFJKKCOHHG(OCECPOGDBJC.IHCHOJFOAAJ, LFKMKHDANDG.FBCJAAKEGHB);
		}
	}

	private void PJDBLMHDNGH()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(31200u, FBAIDNBIBDD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(31201u, PCAHIFENIPE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(120001u, HHNCJLOLOIJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(120010u, NEDLPDCNKLB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyGachaGunShowSceneLoaded, KFOGPHABDCL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnGachaTimelineFinished, EPADLGGNAEP);
	}

	protected override float GOHGCLHMAKJ()
	{
		/*Error: stloc 48 (out-of-bounds)*/;
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private unsafe void DIHGBMABGDL()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(uint*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF7*/;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		Singleton<FBMILMFLJFI>.Instance.FBLGDFNOGLH(JCILNBEDEEP.KEMAKMOLDED);
	}

	private bool LBFHJJLHAHE()
	{
		foreach (uint item in PBFNDMDPOBJ.APOCEFEPLFD)
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(item);
			if (lDLDDKKCPLH != null && lDLDDKKCPLH.JFJCAGEAKFK != 0)
			{
				return true;
			}
		}
		return false;
	}

	private void EJAKCNGJFLM()
	{
		IKKIAHMHMNJ = PBFNDMDPOBJ.FNLAIPODABP.Count > 0;
		JDNHODMCIOO.KJKHOEOBEPE(!IKKIAHMHMNJ);
		GEJDEBKKECA.KJKHOEOBEPE(JLDANEKNAAH: false);
		GAJNMMIBOMI.KJKHOEOBEPE(!IKKIAHMHMNJ);
		MMAAPJFGJAC.KJKHOEOBEPE(IKKIAHMHMNJ);
		FOGGFCCMPJC = Singleton<HAICIEFCEOB>.Instance.EJPMLIBEKFI(ELHONNEEDJP);
		if (FOGGFCCMPJC != null && FOGGFCCMPJC.LCHBPNMACIJ != 0)
		{
			EPMPLPGCNAN.KJKHOEOBEPE(JLDANEKNAAH: false);
			OCEALFGBKCK.KJKHOEOBEPE(JLDANEKNAAH: true);
			uint num = FOGGFCCMPJC.LCHBPNMACIJ;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			if (dataById != null && dataById.FJOHFBDLKDH.Count > 0)
			{
				uint num2 = (uint)dataById.FJOHFBDLKDH[0];
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num2);
				if (dataById2 != null)
				{
					DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.LOFOELMBDBM);
					JLAOPHIJGLJ.sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB("Icon/Avatar/Avatar_Bust_" + dataById2.CLPIBAHMDDP);
				}
			}
			GMKMFJMJLDD.text = HOMJKCMHFCE.OEFJKLGKDEC(500030);
		}
		else
		{
			EPMPLPGCNAN.KJKHOEOBEPE(JLDANEKNAAH: true);
			OCEALFGBKCK.KJKHOEOBEPE(JLDANEKNAAH: false);
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(500029);
			GMKMFJMJLDD.text = HOMJKCMHFCE.OEFJKLGKDEC(500030);
		}
	}

	private bool FDIACIEHDCH()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= JCILNBEDEEP.ACFFDNHHDGH && num <= JCILNBEDEEP.GINCOJIAGKC)
		{
			return true;
		}
		return false;
	}

	private void JANJCJEIHJC(NCCIEPHBFDK OIAPNLFMIFI)
	{
		NBJNCIPNIIO CS_0024_003C_003E8__locals4 = new NBJNCIPNIIO();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.item = OIAPNLFMIFI;
		if (!NELAGANGELA && !OBKDLPFGLDC)
		{
			OBKDLPFGLDC = true;
			DLODMMBEMDK(NGADOECMJMP: false);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f, () =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.NBNHIFEDPLG(CS_0024_003C_003E8__locals4.item);
			}, Ease.Linear, EECHJBEKAJE: false);
		}
	}

	private void NEDLPDCNKLB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EJAKCNGJFLM();
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private unsafe void DFBHFJJOJFP(int FBALCCPOKGO)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)checked((short)(*unchecked((uint*)(nint)/*Error near IL_0003: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void PKJFHGPDGMN(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA && OCECPOGDBJC != null)
		{
			if (ELAEGMNDLFK.NHNONCOPGKP)
			{
				IBJCENFDKEK.PGPCBGKGDNP jKDLNFGCMHA = new IBJCENFDKEK.PGPCBGKGDNP
				{
					GLMHFKJLMDP = OCECPOGDBJC.AHIMLLJCLLP,
					NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIShopClothes,
					OPKMALFJPLH = OCECPOGDBJC.IHCHOJFOAAJ
				};
				FGOOMGOBHMK oGPFOJIEJMD = new FGOOMGOBHMK(OCECPOGDBJC.AHIMLLJCLLP, jKDLNFGCMHA);
				Singleton<IHNCCNCGBBM>.Instance.KKGLEBGLMLO(OPAIOHOAACK.Barrack, oGPFOJIEJMD);
			}
			else
			{
				PDOCNHDPILG.LMNJKPJOPIG(260048);
			}
		}
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BECGLGNGOJH()
	{
		LHHNLIMKJJO();
		PALONHLMCJI.text = JPKBLHJDOAI.MEKONCAOKFG(JCILNBEDEEP.MOLMKCBPIAH);
		JDNHODMCIOO.text = JPKBLHJDOAI.MEKONCAOKFG(LFKMKHDANDG.MOLMKCBPIAH);
		GEJDEBKKECA.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)OCECPOGDBJC.KKGGKKJLEFG);
		GDBADMBODGN.KJKHOEOBEPE(OCECPOGDBJC.FLDHOOJKOOH != 1);
		AMHIJDNANLG.KJKHOEOBEPE(OCECPOGDBJC.FLDHOOJKOOH == 1);
		IOBEMMALPNM.KJKHOEOBEPE(OCECPOGDBJC.FLDHOOJKOOH != 1 && OCECPOGDBJC.DHDIDCIBCCN != 0);
		FNCLHAMFJDH.KJKHOEOBEPE(OCECPOGDBJC.CPDNGOIILPK >= 5);
		EFBGLJOAAEH.KJKHOEOBEPE(Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(OCECPOGDBJC));
		Text componentInChildren = IGGCBAMPBGC.GetComponentInChildren<Text>();
		componentInChildren.text = HOMJKCMHFCE.OEFJKLGKDEC(500010);
		Text componentInChildren2 = FDHLEJLJAHL.GetComponentInChildren<Text>();
		componentInChildren2.text = HOMJKCMHFCE.OEFJKLGKDEC(500011);
		Image componentInChildren3 = IGGCBAMPBGC.GetComponentInChildren<Image>();
		Image componentInChildren4 = FDHLEJLJAHL.GetComponentInChildren<Image>();
		FNAKKCFFPMA = IGGCBAMPBGC.transform.Find("Root/Trans_RedPoint");
		PKDDBDPENKA = FDHLEJLJAHL.transform.Find("Root/Trans_RedPoint");
		string text = "SkinGashapon/" + JCILNBEDEEP.CLPIBAHMDDP + "/";
		BJELBPNBMGF.LBBOEIIJKMO(IDELPIJMEEI, JCILNBEDEEP.CJDNMKAPEKG);
		BJELBPNBMGF.LBBOEIIJKMO(PALONHLMCJI, JCILNBEDEEP.LCJNJDABLFJ);
		BJELBPNBMGF.LBBOEIIJKMO(componentInChildren, JCILNBEDEEP.GJJCADGNOPF);
		BJELBPNBMGF.LBBOEIIJKMO(componentInChildren2, JCILNBEDEEP.GJJCADGNOPF);
		componentInChildren3.sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(text + JCILNBEDEEP.MKAGHPOMIFE);
		componentInChildren4.sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(text + JCILNBEDEEP.MKAGHPOMIFE);
		MHLMIHGJAEP.sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(text + JCILNBEDEEP.NPFOEGOGHLJ);
		ADLIKEGGDAK.sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(text + JCILNBEDEEP.BPCDCNBOEID);
		BJELBPNBMGF.LBBOEIIJKMO(FPFAIIJKFDJ, JCILNBEDEEP.GBLFPMPFGKB);
		BJELBPNBMGF.LBBOEIIJKMO(LCAKKOCHDDK, JCILNBEDEEP.ILCAMAFDFKB);
		BJELBPNBMGF.LBBOEIIJKMO(INCLHLPNFDD, JCILNBEDEEP.KGBBIBKJOHE);
		BJELBPNBMGF.LBBOEIIJKMO(PDBODOOLDOD, JCILNBEDEEP.DNPMKAJMIDB);
		BJELBPNBMGF.LBBOEIIJKMO(DHAIJNHGOKM, JCILNBEDEEP.GEJKAFHIDOO);
		BJELBPNBMGF.LBBOEIIJKMO(MCKDIJJNMLD, JCILNBEDEEP.IKJIMBHCFBK);
		BJELBPNBMGF.LBBOEIIJKMO(LMOJAIEHJMC, JCILNBEDEEP.GICEFJKJJHM);
		BJELBPNBMGF.LBBOEIIJKMO(EJDHACKLJNB, JCILNBEDEEP.JFMAPEPBKDN);
		BJELBPNBMGF.LBBOEIIJKMO(JDNHODMCIOO, JCILNBEDEEP.KCHBBBCOJPF);
		BJELBPNBMGF.LBBOEIIJKMO(BAIHPPDLJLD, JCILNBEDEEP.LJDLIOBCMNN);
		BJELBPNBMGF.LBBOEIIJKMO(BJNFMPMMGFN, JCILNBEDEEP.IALIEAPOEOJ);
		CLBPFFGIELL.sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(text + JCILNBEDEEP.JONMFGMEPKD);
		ACCDLNIENGH.sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(text + JCILNBEDEEP.AIFGMMDLPEN);
		ICILDBECDFH.sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(text + JCILNBEDEEP.LAANJJFDHCI);
		NDKFHFIKFKL.sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(text + JCILNBEDEEP.HHKCDIDADBB);
		OEILEIACMGG.sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(text + JCILNBEDEEP.OKFCPODLPHL);
		HIPLPCHLIOO.sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(text + JCILNBEDEEP.GMOOFKPFBAF);
		IGGCBAMPBGC.transform.Find("Root/ImgHL").GetComponent<Image>().sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(text + JCILNBEDEEP.NPJJKILCACL);
		FDHLEJLJAHL.transform.Find("Root/ImgHL").GetComponent<Image>().sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(text + JCILNBEDEEP.DEGOIAGEBOK);
		ALFNHLGJNDK.sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(text + JCILNBEDEEP.BAMGACCKBJC);
		BJELBPNBMGF.LBBOEIIJKMO(HJBPLIKIIKD, JCILNBEDEEP.NLBHIOPPHPA);
		BJELBPNBMGF.LBBOEIIJKMO(OJFFGCBEKEG, JCILNBEDEEP.PHMFJIDKGJO);
		BJELBPNBMGF.LBBOEIIJKMO(FEFCNFPIEPI, JCILNBEDEEP.EFGJLLLFLOL);
		BJELBPNBMGF.LBBOEIIJKMO(HEAOPDNMBEA, JCILNBEDEEP.PJFHNGFCODD);
		if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(JCILNBEDEEP.AINPMOPAEOD)))
		{
			FEJEJKCLCII.KJKHOEOBEPE(JLDANEKNAAH: true);
			BALPIFAECBK.text = JPKBLHJDOAI.MEKONCAOKFG(JCILNBEDEEP.AINPMOPAEOD);
		}
		else
		{
			FEJEJKCLCII.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		foreach (KeyValuePair<string, GameObject> item in OCLNDJGIAAN)
		{
			item.Value.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (OCLNDJGIAAN.TryGetValue(JCILNBEDEEP.CLPIBAHMDDP, out var value))
		{
			value.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		}
		string oICLNGFHCKK = "SkinGashapon/TitleBg/SkinGashaponMainTitleBgItem_" + JCILNBEDEEP.CLPIBAHMDDP + ".prefab";
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.DJHPNDJKPND(oICLNGFHCKK, IOEGJBHDJDP);
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		OCLNDJGIAAN.Add(JCILNBEDEEP.CLPIBAHMDDP, gameObject);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DNBBEIKFFEO();
		CALJBICNMJM();
		OAJGGADPEJC.KJKHOEOBEPE(JLDANEKNAAH: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.ModelMgr?.FCHGPGONDMM(HAMJCPFIONN: false);
		IEFJJDIPBFP.JPCFHINBFMJ.LPGHBBNLIFA(MDBOOEDJLKF: true);
	}

	private void GBJKFDGPBIB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(31200u, FBAIDNBIBDD);
		Singleton<MessageSystemEx>.Instance.AddListener(31201u, PCAHIFENIPE);
		Singleton<MessageSystemEx>.Instance.AddListener(120001u, HHNCJLOLOIJ);
		Singleton<MessageSystemEx>.Instance.AddListener(120010u, NEDLPDCNKLB);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyGachaGunShowSceneLoaded, KFOGPHABDCL);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnGachaTimelineFinished, EPADLGGNAEP);
	}

	private void DMODKDCMHPC(GameObject PJIBLJBPEAO)
	{
		Singleton<CBKFICBBIIB>.Instance.EOOODGEJEOF(OCECPOGDBJC.AHIMLLJCLLP, OCECPOGDBJC.IHCHOJFOAAJ);
	}

	private void DKLCMOKEOCA(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISkinGashaponProbabilityDetailsDialog, JCILNBEDEEP.BJHIGAPDGBP);
		}
	}

	private void KCGIHBCBBDJ()
	{
		bool flag = FDIACIEHDCH();
		if (flag)
		{
			NLFMHDOKNOG.KJKHOEOBEPE(JLDANEKNAAH: true);
			MCKDIJJNMLD.text = HOMJKCMHFCE.OEFJKLGKDEC(500028, IIEDJAHCMHL());
			KPLMBLGFGHB.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			NLFMHDOKNOG.KJKHOEOBEPE(JLDANEKNAAH: false);
			KPLMBLGFGHB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (!flag && CGKKOFBKFHM)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(500037));
		}
		CGKKOFBKFHM = flag;
	}
}
