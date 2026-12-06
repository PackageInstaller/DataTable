using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KHMMIBPDKEN
{
	[CompilerGenerated]
	private sealed class KLHGOLBEGMG
	{
		public KHMMIBPDKEN _003C_003E4__this;

		public uint coinItemId;

		internal void GNCOFNMIFOB(GameObject o)
		{
			ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
			{
				NGIAFEBEBLH = _003C_003E4__this.JENLPJOHCLC(),
				ICEEOKIEEPA = new NJEDNGHNLKB
				{
					LPPNHNIELOA = coinItemId
				}
			});
		}

		public KLHGOLBEGMG()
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

	[CompilerGenerated]
	private sealed class DODJIKJOMKC
	{
		public List<MHJIIPMGNOD.JEAMNEOFEDK> repairList;

		public KHMMIBPDKEN _003C_003E4__this;

		internal void CJNEHLDCEKN(int ret)
		{
			if (ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideRepairCompleteDialog, new NPPFJGDDPHG.LKHDBDPPNIF
				{
					FJCKKPPFOEF = repairList
				});
				_003C_003E4__this.ACABLCAJEMN(repairList);
				_003C_003E4__this.GDPOJKGKLJO();
			}
		}

		public DODJIKJOMKC()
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

	[CompilerGenerated]
	private sealed class NAADODFLNDI
	{
		public RectTransform targetRect;

		public JPBNMLAOJGJ.JIGIJNGKFIJ focusType;

		public KHMMIBPDKEN _003C_003E4__this;

		internal void PNEJKPGFCEC(object o)
		{
			_003C_003E4__this.LLGFKJCEOHK(targetRect);
			if (_003C_003E4__this.OPDGBAONPKL.ContainsKey(focusType) && _003C_003E4__this.OPDGBAONPKL.get_Item(focusType) != null && _003C_003E4__this.OPDGBAONPKL.get_Item(focusType).IIOABMACGMK.gameObject.activeSelf)
			{
				_003C_003E4__this.OICBBCENBPF(focusType);
			}
			else
			{
				_003C_003E4__this.ODDKEKFADEO.onValueChanged.AddListener(_003C_003E4__this.EDCLAFKBFJB);
			}
		}

		public NAADODFLNDI()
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

	private NBIIGEIBIJI NMLJBJBIFMG;

	private NBIIGEIBIJI MFNJPBHPIDM;

	private readonly List<uint> OFLEKADEIFG = new List<uint>();

	private readonly List<int> CHLLIJFODGE = new List<int>();

	private readonly List<uint> HGGIKCBDDME = new List<uint>();

	private readonly List<int> OAPGDFPPOEL = new List<int>();

	private readonly Dictionary<ulong, MHJIIPMGNOD.JEAMNEOFEDK> ELMEEHCNKMC = new Dictionary<ulong, MHJIIPMGNOD.JEAMNEOFEDK>();

	private readonly List<MHJIIPMGNOD.JEAMNEOFEDK> CODLKHOJHFL = new List<MHJIIPMGNOD.JEAMNEOFEDK>();

	private LDIGPOEBIDL PEAJGEHPDDM;

	private LDIGPOEBIDL IBILNJFCFMB;

	private LDIGPOEBIDL NODLHNHOLAG;

	private Dictionary<ulong, MHJIIPMGNOD.JEAMNEOFEDK> NECEHGLEFOM = new Dictionary<ulong, MHJIIPMGNOD.JEAMNEOFEDK>();

	private List<NJEDNGHNLKB> BKKOFNILPFO = new List<NJEDNGHNLKB>();

	private bool DOGHIJBENHN;

	private CKCFMAAMCKC HAKFFFKDHCK;

	private COHKDBEIIOP GDMCOHCFHNJ;

	private IIHJOOOFPJD KAAGAHCGANB;

	private MHJIIPMGNOD.JEAMNEOFEDK BGIOBDLBAAF;

	private List<MHJIIPMGNOD.JEAMNEOFEDK> BCKNMHMNFCK = new List<MHJIIPMGNOD.JEAMNEOFEDK>();

	private List<MHJIIPMGNOD.JEAMNEOFEDK> IKKGMPPGEON = new List<MHJIIPMGNOD.JEAMNEOFEDK>();

	private List<MHJIIPMGNOD.JEAMNEOFEDK> EEIBAEMHEFG = new List<MHJIIPMGNOD.JEAMNEOFEDK>();

	private bool JFJONKDPGGO;

	private Dictionary<JPBNMLAOJGJ.JIGIJNGKFIJ, JMKMFDHICKE> OPDGBAONPKL = new Dictionary<JPBNMLAOJGJ.JIGIJNGKFIJ, JMKMFDHICKE>();

	private List<JMKMFDHICKE> GBLGNOBFEOG = new List<JMKMFDHICKE>();

	private RectTransform GBKHMKOOLIG;

	private List<float> HHIOKIGGGML = new List<float>();

	private AJKNCHEJGEA OAELBLLPNKF;

	private bool LGFICBCOEMF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild KIPENOHGOCE;

	private RectTransform EPMPLPGCNAN;

	private RectTransform HFGHFMJGDEH;

	private GFButton GCJCMIONHLJ;

	private GFButton NFKGKPPIBEK;

	private Text FDDMKCOBHPD;

	private RectTransform OLNINAMODGP;

	private RectTransform NPDJKABGFOL;

	private ScrollListChild CEMOKBKNCON;

	private Button PBHKPOKFFJI;

	private RectTransform MJDJIEKLEEB;

	private RectTransform IEMLJEKMILG;

	private RectTransform KOFOCGDHJJA;

	private Text NOPAKCMDPPL;

	private Image KGAPJJMCCBC;

	private SuperGridScrollerController OMKHJKKKEJD;

	private RectTransform EAKMOGOJMDL;

	private Text MDPHBEDHNFI;

	private ScrollListChild KEGFGDEJHLI;

	private ScrollListChild DFODLJMGCHH;

	private ScrollRect ODDKEKFADEO;

	private ScrollListChild KPPMOEMFFAC;

	private RectTransform GJMDOHFJFNC;

	private RectTransform KEIPOPPPKOA;

	private GFButton IDOKEOFPGKD;

	private Text PGDPEMGPHGP;

	private RectTransform BIADDINIJDP;

	private GFButton COGODCCAHMB;

	private Text DPLGGBDCEOB;

	private Animator IPIKCNCHHGC;

	private RectTransform IJIEIBBLBOC;

	private Text BGILIGCIPCH;

	private RectTransform EEDJLCAIHEO;

	private RectTransform JOOOAJPAGKB;

	private GFButton IBLKJPFNKJE;

	private Button AGGHIEPLMCD;

	private void BIPBCBJEIEJ()
	{
		AJEDAFGALFG();
		bool flag = OFLEKADEIFG.Count > 0;
		IJIEIBBLBOC.EJIOKCJNFOL(flag);
		if (!flag)
		{
			MFNJPBHPIDM?.AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		GJLEPDFCLLE();
		if (MFNJPBHPIDM != null)
		{
			BGILIGCIPCH.text = HOMJKCMHFCE.OEFJKLGKDEC(2005070);
			MFNJPBHPIDM.AGHHMENBCAK(IDJOLHPECMD: true);
			MFNJPBHPIDM.MKDIAKHFBIM(OFLEKADEIFG, CHLLIJFODGE, MAMBPCEPLGM);
			CFGEGHKEAGG(MFNJPBHPIDM);
		}
	}

	private void GJJALNNEIHK()
	{
		HCJJEAFKMMK();
		bool flag = HGGIKCBDDME.Count > 0;
		EAKMOGOJMDL.EJIOKCJNFOL(flag);
		if (!flag)
		{
			NMLJBJBIFMG?.AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(2005002);
		NMNFJKFNLMB();
		NMLJBJBIFMG.AGHHMENBCAK(IDJOLHPECMD: true);
		NMLJBJBIFMG.MKDIAKHFBIM(HGGIKCBDDME, OAPGDFPPOEL, MAMBPCEPLGM);
		CFGEGHKEAGG(NMLJBJBIFMG);
	}

	public void CFHIPHDPNFF(MHJIIPMGNOD.JEAMNEOFEDK CBJNHMPKKCN, CKCFMAAMCKC LFBAJPKIIHA)
	{
		MCBKJOJHANC(CBJNHMPKKCN);
		if (CBJNHMPKKCN == null || CBJNHMPKKCN.BBIPLPPPFFN == null)
		{
			return;
		}
		if (CBJNHMPKKCN.BBIPLPPPFFN.FFILIMEPCOO())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2005067));
			return;
		}
		bool flag = CBJNHMPKKCN.BBIPLPPPFFN.MNJKNNPKNOP();
		bool flag2 = Singleton<MHJIIPMGNOD>.Instance.MFFCOKMOGLC(CBJNHMPKKCN.BBIPLPPPFFN);
		if (flag && !flag2)
		{
			int num = Singleton<MHJIIPMGNOD>.Instance.AIGDBKEPGIH(CBJNHMPKKCN.BBIPLPPPFFN);
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018060, num));
			return;
		}
		if (flag & flag2)
		{
			bool flag3 = NECEHGLEFOM.ContainsKey(CBJNHMPKKCN.BBIPLPPPFFN.MEGFONCMLPG);
			JMKMFDHICKE jMKMFDHICKE = CKLDHNMKEHA(CBJNHMPKKCN.MHKODMDMAPH);
			if (flag3)
			{
				NECEHGLEFOM.Remove(CBJNHMPKKCN.BBIPLPPPFFN.MEGFONCMLPG);
				jMKMFDHICKE?.BFIMKEGFBBE(jMKMFDHICKE.PLOJGEPEHHL - 1);
			}
			else
			{
				NECEHGLEFOM.Add(CBJNHMPKKCN.BBIPLPPPFFN.MEGFONCMLPG, CBJNHMPKKCN);
				jMKMFDHICKE?.BFIMKEGFBBE(jMKMFDHICKE.PLOJGEPEHHL + 1);
			}
			LFBAJPKIIHA?.LCGEKGGGEPP(!flag3);
		}
		GDMCOHCFHNJ?.CNFFJKJFNIN(HKFCBABODJJ: false);
		GDMCOHCFHNJ = null;
		BGIOBDLBAAF = CBJNHMPKKCN;
		HAKFFFKDHCK?.NHLDJLPAAAP(HKFCBABODJJ: false);
		HAKFFFKDHCK = LFBAJPKIIHA;
		HAKFFFKDHCK?.NHLDJLPAAAP(HKFCBABODJJ: true);
		KAAGAHCGANB?.PKBKGFGNFBL(CBJNHMPKKCN.BBIPLPPPFFN, IIHJOOOFPJD.FDODPNKJOIB.Repair, new IIHJOOOFPJD.DNPAJFIGKFA());
		KCMANICCLMJ();
		HJFADFEHDGP();
	}

	private void GDPOJKGKLJO()
	{
		ELGMFGBDALP();
		PKBKGFGNFBL();
		if (!PAGNMFLPNKH(BGIOBDLBAAF))
		{
			GFNPLLOGOJG();
		}
		OOBMAFNFHCM();
		if (BGIOBDLBAAF != null)
		{
			ONACPJFHKGB();
		}
	}

	private void KMBCFIMHFMN()
	{
		KGDPAHDMPLO();
		if (CODLKHOJHFL.Count == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2005069));
			return;
		}
		for (int i = 0; i < CODLKHOJHFL.Count; i++)
		{
			MHJIIPMGNOD.JEAMNEOFEDK jEAMNEOFEDK = CODLKHOJHFL.get_Item(i);
			if (jEAMNEOFEDK?.BBIPLPPPFFN != null && jEAMNEOFEDK.BBIPLPPPFFN.MEGFONCMLPG != 0L)
			{
				NECEHGLEFOM.set_Item(jEAMNEOFEDK.BBIPLPPPFFN.MEGFONCMLPG, jEAMNEOFEDK);
			}
		}
		COBBGIJIBJC();
		CFGEGHKEAGG(NMLJBJBIFMG);
		CFGEGHKEAGG(MFNJPBHPIDM);
		PEAJGEHPDDM?.MABPMPIEBKF(NECEHGLEFOM);
		IBILNJFCFMB?.MABPMPIEBKF(NECEHGLEFOM);
		NODLHNHOLAG?.MABPMPIEBKF(NECEHGLEFOM);
		KCMANICCLMJ();
	}

	private void HLAAAPFGDBK(List<MHJIIPMGNOD.JEAMNEOFEDK> PLDNADKNAIA, Dictionary<ulong, bool> PBGHKCDAANF, MHJIIPMGNOD.JEAMNEOFEDK CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN?.BBIPLPPPFFN != null && CBJNHMPKKCN.BBIPLPPPFFN.MEGFONCMLPG != 0L)
		{
			MCBKJOJHANC(CBJNHMPKKCN);
			if (CBJNHMPKKCN.BBIPLPPPFFN != null && CBJNHMPKKCN.BBIPLPPPFFN.LPPNHNIELOA != 0 && !PBGHKCDAANF.ContainsKey(CBJNHMPKKCN.BBIPLPPPFFN.MEGFONCMLPG))
			{
				PBGHKCDAANF.Add(CBJNHMPKKCN.BBIPLPPPFFN.MEGFONCMLPG, value: true);
				PLDNADKNAIA.Add(CBJNHMPKKCN);
			}
		}
	}

	[CompilerGenerated]
	private void EDKBPKPEGPE(GameObject BPHHALPPCME)
	{
		JFJONKDPGGO = !JFJONKDPGGO;
		HJFADFEHDGP();
		KCMANICCLMJ();
	}

	public void PPLLHILLAJP()
	{
		KLHGOLBEGMG CS_0024_003C_003E8__locals6 = new KLHGOLBEGMG();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (!Singleton<MHJIIPMGNOD>.Instance.BPHKMBEEBCD())
		{
			HFGHFMJGDEH.EJIOKCJNFOL(JMIBAFKJDJF: false);
			EPMPLPGCNAN.EJIOKCJNFOL(JMIBAFKJDJF: false);
			BIADDINIJDP.EJIOKCJNFOL(JMIBAFKJDJF: true);
			NIDEIDFFIFO();
			return;
		}
		BIADDINIJDP.EJIOKCJNFOL(JMIBAFKJDJF: false);
		CS_0024_003C_003E8__locals6.coinItemId = MHJIIPMGNOD.LGANPNBEHKP();
		if (CS_0024_003C_003E8__locals6.coinItemId != 0)
		{
			KGAPJJMCCBC.sprite = APCFNMEIDEM.NKNPPPJIJLH(CS_0024_003C_003E8__locals6.coinItemId);
			MHCKECCEIAH.DCCGIKDBLPO(IDOKEOFPGKD).onClick = (GameObject o) =>
			{
				ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
				{
					NGIAFEBEBLH = CS_0024_003C_003E8__locals6._003C_003E4__this.JENLPJOHCLC(),
					ICEEOKIEEPA = new NJEDNGHNLKB
					{
						LPPNHNIELOA = CS_0024_003C_003E8__locals6.coinItemId
					}
				});
			};
		}
		bool flag = Singleton<MHJIIPMGNOD>.Instance.IHCOPNCPBOP();
		if (flag)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(2005002);
			EAKMOGOJMDL.EJIOKCJNFOL(JMIBAFKJDJF: true);
			NMNFJKFNLMB();
		}
		else
		{
			EAKMOGOJMDL.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		bool flag2 = Singleton<MHJIIPMGNOD>.Instance.GJAGAPGPKMB();
		if (flag2)
		{
			BGILIGCIPCH.text = HOMJKCMHFCE.OEFJKLGKDEC(2005070);
			IJIEIBBLBOC.EJIOKCJNFOL(JMIBAFKJDJF: true);
			GJLEPDFCLLE();
		}
		else
		{
			IJIEIBBLBOC.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		PEAJGEHPDDM = new LDIGPOEBIDL(KIPENOHGOCE.GHHMGPGKEBD());
		IBILNJFCFMB = new LDIGPOEBIDL(KIPENOHGOCE.GHHMGPGKEBD());
		NODLHNHOLAG = new LDIGPOEBIDL(KIPENOHGOCE.GHHMGPGKEBD());
		SuperGridScrollerController oMKHJKKKEJD = OMKHJKKKEJD;
		oMKHJKKKEJD.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(oMKHJKKKEJD.FNDPOPNPFMI, new Action<LoopGridViewItem>(FNDPOPNPFMI));
		SuperGridScrollerController oMKHJKKKEJD2 = OMKHJKKKEJD;
		oMKHJKKKEJD2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(oMKHJKKKEJD2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PLPAJEHLGFB));
		bool flag3 = BCKNMHMNFCK.Count + IKKGMPPGEON.Count + EEIBAEMHEFG.Count == 0 && !flag && !flag2;
		HFGHFMJGDEH.EJIOKCJNFOL(!flag3);
		EPMPLPGCNAN.EJIOKCJNFOL(flag3);
		if (flag3 && PGDPEMGPHGP != null)
		{
			PGDPEMGPHGP.text = HOMJKCMHFCE.OEFJKLGKDEC(2005019);
		}
		NIDEIDFFIFO();
	}

	private void ACABLCAJEMN(List<MHJIIPMGNOD.JEAMNEOFEDK> MMPOMDOFNLH)
	{
		if (MMPOMDOFNLH == null)
		{
			return;
		}
		for (int i = 0; i < MMPOMDOFNLH.Count; i++)
		{
			MHJIIPMGNOD.JEAMNEOFEDK jEAMNEOFEDK = MMPOMDOFNLH.get_Item(i);
			if (jEAMNEOFEDK?.BBIPLPPPFFN != null && jEAMNEOFEDK.BBIPLPPPFFN.MEGFONCMLPG != 0L)
			{
				MCBKJOJHANC(jEAMNEOFEDK);
				if (jEAMNEOFEDK.BBIPLPPPFFN != null && jEAMNEOFEDK.BBIPLPPPFFN.MEGFONCMLPG != 0L)
				{
					ELMEEHCNKMC.set_Item(jEAMNEOFEDK.BBIPLPPPFFN.MEGFONCMLPG, jEAMNEOFEDK);
				}
			}
		}
	}

	public void IBHPFEDGPJH(ulong EBPECFDFKJL, HJIDLMLOJGF KMGKMBGJOCK, int MFKPKHGPOCK, uint GLMHFKJLMDP)
	{
		LGFICBCOEMF = false;
		if (EBPECFDFKJL != 0L)
		{
			NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.LBHFJAEFBBA(KMGKMBGJOCK, (uint)MFKPKHGPOCK, GLMHFKJLMDP, out var _, 0uL);
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0 && nJEDNGHNLKB.MEGFONCMLPG == EBPECFDFKJL && GFJBBMGAJEH(nJEDNGHNLKB))
			{
				NECEHGLEFOM.set_Item(EBPECFDFKJL, new MHJIIPMGNOD.JEAMNEOFEDK
				{
					BBIPLPPPFFN = nJEDNGHNLKB,
					MHKODMDMAPH = KMGKMBGJOCK,
					DMPHBCMIKDG = MFKPKHGPOCK,
					OMPKIALFHKL = GLMHFKJLMDP
				});
				BGIOBDLBAAF = NECEHGLEFOM.get_Item(EBPECFDFKJL);
				LGFICBCOEMF = true;
			}
		}
	}

	private void HJFADFEHDGP()
	{
		if (DPLGGBDCEOB != null)
		{
			DPLGGBDCEOB.KJKHOEOBEPE(JLDANEKNAAH: true);
			DPLGGBDCEOB.text = HOMJKCMHFCE.OEFJKLGKDEC(JFJONKDPGGO ? 2005066 : 2005065);
		}
		if (IPIKCNCHHGC != null)
		{
			IPIKCNCHHGC.SetBool("Bool", JFJONKDPGGO);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KIPENOHGOCE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpInfo");
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		GCJCMIONHLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Choose");
		NFKGKPPIBEK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RepairList");
		FDDMKCOBHPD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChooseNum");
		OLNINAMODGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNone");
		NPDJKABGFOL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCostContent");
		CEMOKBKNCON = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_CostContent");
		PBHKPOKFFJI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Repair");
		MJDJIEKLEEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RepairDisabled");
		IEMLJEKMILG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSelNum");
		KOFOCGDHJJA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCoinCost");
		NOPAKCMDPPL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CoinCostNum");
		KGAPJJMCCBC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CoinIcon");
		OMKHJKKKEJD = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpCostList");
		EAKMOGOJMDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWeapon");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		KEGFGDEJHLI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpWeapon");
		DFODLJMGCHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LeftTab");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		KPPMOEMFFAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpRight");
		GJMDOHFJFNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LefttabContent");
		KEIPOPPPKOA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CenterContent");
		IDOKEOFPGKD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CurrencyIcon");
		PGDPEMGPHGP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNoneDes");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		COGODCCAHMB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Switch");
		DPLGGBDCEOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextOther");
		IPIKCNCHHGC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Switch");
		IJIEIBBLBOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpOtherWeapon");
		BGILIGCIPCH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_OtherTitle");
		EEDJLCAIHEO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SelectLock");
		JOOOAJPAGKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SelectNormal");
		IBLKJPFNKJE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Select");
		AGGHIEPLMCD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RepairLack");
	}

	public void EDCLAFKBFJB(Vector2 IMBDBDFDNLH)
	{
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			return;
		}
		float y = KEIPOPPPKOA.anchoredPosition.y;
		float y2 = KEIPOPPPKOA.sizeDelta.y;
		float num = y / y2;
		float height = KEIPOPPPKOA.rect.height;
		HHIOKIGGGML.Clear();
		if (EAKMOGOJMDL.gameObject.activeSelf)
		{
			HHIOKIGGGML.Add(EAKMOGOJMDL.GetComponent<RectTransform>().rect.height / height);
		}
		if (PEAJGEHPDDM.IIOABMACGMK.gameObject.activeSelf)
		{
			HHIOKIGGGML.Add(PEAJGEHPDDM.IIOABMACGMK.GetComponent<RectTransform>().rect.height / height);
		}
		if (IBILNJFCFMB.IIOABMACGMK.gameObject.activeSelf)
		{
			HHIOKIGGGML.Add(IBILNJFCFMB.IIOABMACGMK.GetComponent<RectTransform>().rect.height / height);
		}
		bool activeSelf = IJIEIBBLBOC.gameObject.activeSelf;
		if (NODLHNHOLAG.IIOABMACGMK.gameObject.activeSelf)
		{
			HHIOKIGGGML.Add(NODLHNHOLAG.IIOABMACGMK.GetComponent<RectTransform>().rect.height / height + (float)((!activeSelf) ? 1 : 0));
		}
		if (activeSelf)
		{
			HHIOKIGGGML.Add(IJIEIBBLBOC.rect.height / height + 1f);
		}
		int num2 = 0;
		for (int i = 0; i < GBLGNOBFEOG.Count; i++)
		{
			if (GBLGNOBFEOG.get_Item(i) == null || !GBLGNOBFEOG.get_Item(i).IIOABMACGMK.gameObject.activeSelf)
			{
				continue;
			}
			if (num2 >= HHIOKIGGGML.Count)
			{
				break;
			}
			if (num <= HHIOKIGGGML.get_Item(num2))
			{
				for (int j = 0; j < GBLGNOBFEOG.Count; j++)
				{
					GBLGNOBFEOG.get_Item(j).OCJHPGDFPFE(i == j);
				}
				break;
			}
			num -= HHIOKIGGGML.get_Item(num2);
			num2++;
		}
	}

	private int FCGIOAMHCNP(uint AEAHKABGCPH, uint ANMGKJAKFLC)
	{
		_ = 3;
		/*Error near IL_0001: Read out of bounds.*/;
	}

	private bool PAGNMFLPNKH(MHJIIPMGNOD.JEAMNEOFEDK CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN?.BBIPLPPPFFN == null || CBJNHMPKKCN.BBIPLPPPFFN.MEGFONCMLPG == 0L)
		{
			return false;
		}
		ulong num = CBJNHMPKKCN.BBIPLPPPFFN.MEGFONCMLPG;
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.LBHFJAEFBBA(CBJNHMPKKCN.MHKODMDMAPH, (uint)CBJNHMPKKCN.DMPHBCMIKDG, CBJNHMPKKCN.OMPKIALFHKL, out var _, 0uL);
		if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0)
		{
			return nJEDNGHNLKB.MEGFONCMLPG == num;
		}
		return false;
	}

	private void CFGEGHKEAGG(NBIIGEIBIJI OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		ulong num = 0uL;
		if (BGIOBDLBAAF != null && BGIOBDLBAAF.BBIPLPPPFFN != null)
		{
			num = BGIOBDLBAAF.BBIPLPPPFFN.MEGFONCMLPG;
		}
		foreach (COHKDBEIIOP item in OIAPNLFMIFI.GMAFMPBCFDO)
		{
			bool dNICENLELLB = item.ALPBFMIOKNP != 0L && NECEHGLEFOM.ContainsKey(item.ALPBFMIOKNP);
			item.KIMIMNKIKJF(dNICENLELLB);
			bool flag = num != 0L && item.ALPBFMIOKNP == num;
			item.CNFFJKJFNIN(flag);
			if (flag)
			{
				GDMCOHCFHNJ = item;
			}
		}
	}

	public void MAMBPCEPLGM(MHJIIPMGNOD.JEAMNEOFEDK CBJNHMPKKCN, COHKDBEIIOP MDKKBOICDIG)
	{
		MCBKJOJHANC(CBJNHMPKKCN);
		if (CBJNHMPKKCN == null || CBJNHMPKKCN.BBIPLPPPFFN == null || CBJNHMPKKCN.BBIPLPPPFFN.PEHCALJNMGF == null)
		{
			return;
		}
		if (CBJNHMPKKCN.BBIPLPPPFFN.FFILIMEPCOO())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2005067));
			return;
		}
		bool flag = CBJNHMPKKCN.BBIPLPPPFFN.MNJKNNPKNOP();
		bool flag2 = Singleton<MHJIIPMGNOD>.Instance.MFFCOKMOGLC(CBJNHMPKKCN.BBIPLPPPFFN);
		if (flag && !flag2)
		{
			int num = Singleton<MHJIIPMGNOD>.Instance.AIGDBKEPGIH(CBJNHMPKKCN.BBIPLPPPFFN);
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018060, num));
			return;
		}
		if (flag & flag2)
		{
			bool flag3 = NECEHGLEFOM.ContainsKey(CBJNHMPKKCN.BBIPLPPPFFN.MEGFONCMLPG);
			JMKMFDHICKE jMKMFDHICKE = EGBPGGAGKPO(CBJNHMPKKCN);
			if (flag3)
			{
				NECEHGLEFOM.Remove(CBJNHMPKKCN.BBIPLPPPFFN.MEGFONCMLPG);
				jMKMFDHICKE?.BFIMKEGFBBE(jMKMFDHICKE.PLOJGEPEHHL - 1);
			}
			else
			{
				NECEHGLEFOM.Add(CBJNHMPKKCN.BBIPLPPPFFN.MEGFONCMLPG, CBJNHMPKKCN);
				jMKMFDHICKE?.BFIMKEGFBBE(jMKMFDHICKE.PLOJGEPEHHL + 1);
			}
			MDKKBOICDIG?.KIMIMNKIKJF(!flag3);
		}
		HAKFFFKDHCK?.NHLDJLPAAAP(HKFCBABODJJ: false);
		HAKFFFKDHCK = null;
		BGIOBDLBAAF = CBJNHMPKKCN;
		GDMCOHCFHNJ?.CNFFJKJFNIN(HKFCBABODJJ: false);
		GDMCOHCFHNJ = MDKKBOICDIG;
		GDMCOHCFHNJ.CNFFJKJFNIN(HKFCBABODJJ: true);
		KAAGAHCGANB?.PKBKGFGNFBL(CBJNHMPKKCN.BBIPLPPPFFN, IIHJOOOFPJD.FDODPNKJOIB.Repair, new IIHJOOOFPJD.DNPAJFIGKFA());
		KCMANICCLMJ();
		HJFADFEHDGP();
	}

	private void AJEDAFGALFG()
	{
		Singleton<MHJIIPMGNOD>.Instance.FKGCJFPJDIC(OFLEKADEIFG, CHLLIJFODGE);
		foreach (MHJIIPMGNOD.JEAMNEOFEDK value in ELMEEHCNKMC.Values)
		{
			if (value == null || value.MHKODMDMAPH != HJIDLMLOJGF.Weapon)
			{
				continue;
			}
			MCBKJOJHANC(value);
			if (value.BBIPLPPPFFN == null || value.BBIPLPPPFFN.MEGFONCMLPG == 0L || !Singleton<MHJIIPMGNOD>.Instance.HIGPAADNEAO(value.OMPKIALFHKL, value.BBIPLPPPFFN))
			{
				continue;
			}
			bool flag = false;
			int num = ((OFLEKADEIFG.Count < CHLLIJFODGE.Count) ? OFLEKADEIFG.Count : CHLLIJFODGE.Count);
			for (int i = 0; i < num; i++)
			{
				if (OFLEKADEIFG.get_Item(i) == value.OMPKIALFHKL && CHLLIJFODGE.get_Item(i) == value.DMPHBCMIKDG)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				OFLEKADEIFG.Add(value.OMPKIALFHKL);
				CHLLIJFODGE.Add(value.DMPHBCMIKDG);
			}
		}
		JEIDGAIKMJF();
	}

	[CompilerGenerated]
	private void JDPFLJMPLID(GameObject BPHHALPPCME)
	{
		DODJIKJOMKC CS_0024_003C_003E8__locals7 = new DODJIKJOMKC();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (NECEHGLEFOM.Count == 0 || !DOGHIJBENHN)
		{
			return;
		}
		CS_0024_003C_003E8__locals7.repairList = new List<MHJIIPMGNOD.JEAMNEOFEDK>(NECEHGLEFOM.Values);
		Singleton<MHJIIPMGNOD>.Instance.DDFMPJILLDJ(CS_0024_003C_003E8__locals7.repairList, (int ret) =>
		{
			if (ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideRepairCompleteDialog, new NPPFJGDDPHG.LKHDBDPPNIF
				{
					FJCKKPPFOEF = CS_0024_003C_003E8__locals7.repairList
				});
				CS_0024_003C_003E8__locals7._003C_003E4__this.ACABLCAJEMN(CS_0024_003C_003E8__locals7.repairList);
				CS_0024_003C_003E8__locals7._003C_003E4__this.GDPOJKGKLJO();
			}
		}, JFJONKDPGGO);
	}

	public void EDCDDBDGCMD()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GCJCMIONHLJ).onClick = (GameObject BPHHALPPCME) =>
		{
			ELGMFGBDALP();
			OOBMAFNFHCM();
		};
		MHCKECCEIAH.DCCGIKDBLPO(NFKGKPPIBEK).onClick = (GameObject BPHHALPPCME) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideRepairDetailsDialog, new JPBNMLAOJGJ.KFLAPBGBNNH
			{
				FJCKKPPFOEF = NECEHGLEFOM.Values.ToList()
			});
		};
		if (COGODCCAHMB != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(COGODCCAHMB).onClick = (GameObject BPHHALPPCME) =>
			{
				JFJONKDPGGO = !JFJONKDPGGO;
				HJFADFEHDGP();
				KCMANICCLMJ();
			};
		}
		MHCKECCEIAH.DCCGIKDBLPO(AGGHIEPLMCD).onClick = (GameObject o) =>
		{
			/*Error: ldloca 119 (out-of-bounds)*/;
			/*Error near IL_0002: Unknown opcode: 0xAC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(PBHKPOKFFJI).onClick = (GameObject BPHHALPPCME) =>
		{
			DODJIKJOMKC CS_0024_003C_003E8__locals7 = new DODJIKJOMKC();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			if (NECEHGLEFOM.Count != 0 && DOGHIJBENHN)
			{
				CS_0024_003C_003E8__locals7.repairList = new List<MHJIIPMGNOD.JEAMNEOFEDK>(NECEHGLEFOM.Values);
				Singleton<MHJIIPMGNOD>.Instance.DDFMPJILLDJ(CS_0024_003C_003E8__locals7.repairList, (int ret) =>
				{
					if (ret == -1000001)
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideRepairCompleteDialog, new NPPFJGDDPHG.LKHDBDPPNIF
						{
							FJCKKPPFOEF = CS_0024_003C_003E8__locals7.repairList
						});
						CS_0024_003C_003E8__locals7._003C_003E4__this.ACABLCAJEMN(CS_0024_003C_003E8__locals7.repairList);
						CS_0024_003C_003E8__locals7._003C_003E4__this.GDPOJKGKLJO();
					}
				}, JFJONKDPGGO);
			}
		};
	}

	public JMKMFDHICKE CKLDHNMKEHA(HJIDLMLOJGF KMGKMBGJOCK)
	{
		JMKMFDHICKE result = null;
		switch (KMGKMBGJOCK)
		{
		case HJIDLMLOJGF.Weapon:
			if (OPDGBAONPKL.ContainsKey(JPBNMLAOJGJ.JIGIJNGKFIJ.Gun))
			{
				result = OPDGBAONPKL.get_Item(JPBNMLAOJGJ.JIGIJNGKFIJ.Gun);
			}
			break;
		case HJIDLMLOJGF.Equip:
			if (OPDGBAONPKL.ContainsKey(JPBNMLAOJGJ.JIGIJNGKFIJ.Equip))
			{
				result = OPDGBAONPKL.get_Item(JPBNMLAOJGJ.JIGIJNGKFIJ.Equip);
			}
			break;
		case HJIDLMLOJGF.Bag:
			if (OPDGBAONPKL.ContainsKey(JPBNMLAOJGJ.JIGIJNGKFIJ.Bag))
			{
				result = OPDGBAONPKL.get_Item(JPBNMLAOJGJ.JIGIJNGKFIJ.Bag);
			}
			break;
		case HJIDLMLOJGF.Repo:
			if (OPDGBAONPKL.ContainsKey(JPBNMLAOJGJ.JIGIJNGKFIJ.Storage))
			{
				result = OPDGBAONPKL.get_Item(JPBNMLAOJGJ.JIGIJNGKFIJ.Storage);
			}
			break;
		}
		return result;
	}

	public KHMMIBPDKEN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(IBLKJPFNKJE).onClick = (GameObject BPHHALPPCME) =>
		{
			KMBCFIMHFMN();
		};
		PKBKGFGNFBL();
		PPLLHILLAJP();
		if (!Singleton<MHJIIPMGNOD>.Instance.BPHKMBEEBCD())
		{
			DGGHCHADFCB();
			return;
		}
		EDCDDBDGCMD();
		FAHKBGEIHCB();
		DGGHCHADFCB();
		HJFADFEHDGP();
	}

	private JPBNMLAOJGJ.JIGIJNGKFIJ FKECGFBJAEL(MHJIIPMGNOD.JEAMNEOFEDK CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN == null)
		{
			return JPBNMLAOJGJ.JIGIJNGKFIJ.Equip;
		}
		if (CBJNHMPKKCN.MHKODMDMAPH == HJIDLMLOJGF.Weapon)
		{
			if (!Singleton<MHJIIPMGNOD>.Instance.HIGPAADNEAO(CBJNHMPKKCN.OMPKIALFHKL, CBJNHMPKKCN.BBIPLPPPFFN))
			{
				return JPBNMLAOJGJ.JIGIJNGKFIJ.Gun;
			}
			return JPBNMLAOJGJ.JIGIJNGKFIJ.OtherWeapon;
		}
		return CBJNHMPKKCN.MHKODMDMAPH switch
		{
			HJIDLMLOJGF.Bag => JPBNMLAOJGJ.JIGIJNGKFIJ.Bag, 
			HJIDLMLOJGF.Repo => JPBNMLAOJGJ.JIGIJNGKFIJ.Storage, 
			_ => JPBNMLAOJGJ.JIGIJNGKFIJ.Equip, 
		};
	}

	public void ELGMFGBDALP()
	{
		NECEHGLEFOM.Clear();
		foreach (KeyValuePair<JPBNMLAOJGJ.JIGIJNGKFIJ, JMKMFDHICKE> item in OPDGBAONPKL)
		{
			if (item.Value != null)
			{
				item.Value.BFIMKEGFBBE(0);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		if (IDJOLHPECMD)
		{
			ODDKEKFADEO.onValueChanged.AddListener(EDCLAFKBFJB);
			return;
		}
		OAELBLLPNKF?.OFCHJEBIIKP();
		ODDKEKFADEO.onValueChanged.RemoveAllListeners();
	}

	[CompilerGenerated]
	private int JEBJJFLPMAF(int ACCGGGPIHAM, int FMDHHEJLPML)
	{
		int num = FCGIOAMHCNP(OFLEKADEIFG.get_Item(ACCGGGPIHAM), OFLEKADEIFG.get_Item(FMDHHEJLPML));
		if (num != 0)
		{
			return num;
		}
		return CHLLIJFODGE.get_Item(ACCGGGPIHAM).CompareTo(CHLLIJFODGE.get_Item(FMDHHEJLPML));
	}

	private void MCBKJOJHANC(MHJIIPMGNOD.JEAMNEOFEDK CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN?.BBIPLPPPFFN != null)
		{
			ulong num = CBJNHMPKKCN.BBIPLPPPFFN.MEGFONCMLPG;
			NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.LBHFJAEFBBA(CBJNHMPKKCN.MHKODMDMAPH, (uint)CBJNHMPKKCN.DMPHBCMIKDG, CBJNHMPKKCN.OMPKIALFHKL, out var _, 0uL);
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0 && nJEDNGHNLKB.MEGFONCMLPG == num)
			{
				CBJNHMPKKCN.BBIPLPPPFFN = nJEDNGHNLKB;
			}
			else
			{
				CBJNHMPKKCN.BBIPLPPPFFN = null;
			}
		}
	}

	private bool GFJBBMGAJEH(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.MEGFONCMLPG == 0L)
		{
			return false;
		}
		if (OIAPNLFMIFI.FFILIMEPCOO())
		{
			return false;
		}
		if (!OIAPNLFMIFI.MNJKNNPKNOP())
		{
			return false;
		}
		return Singleton<MHJIIPMGNOD>.Instance.MFFCOKMOGLC(OIAPNLFMIFI);
	}

	public void IAAOOLCJLAJ()
	{
		ELMEEHCNKMC.Clear();
		PKBKGFGNFBL();
	}

	[CompilerGenerated]
	private void MALFJBDKMBL(object BPHHALPPCME)
	{
		ODDKEKFADEO.onValueChanged.AddListener(EDCLAFKBFJB);
	}

	public void LKOLLIOIEBI()
	{
		KAAGAHCGANB?.LKOLLIOIEBI();
	}

	private List<MHJIIPMGNOD.JEAMNEOFEDK> AECKHGJBHHO(List<MHJIIPMGNOD.JEAMNEOFEDK> AEPJJGGOCLM, List<MHJIIPMGNOD.JEAMNEOFEDK> LBPPIKNOGOI, HJIDLMLOJGF PAPJDGEPNMB)
	{
		List<MHJIIPMGNOD.JEAMNEOFEDK> list = new List<MHJIIPMGNOD.JEAMNEOFEDK>();
		Dictionary<ulong, bool> dictionary = new Dictionary<ulong, bool>();
		if (AEPJJGGOCLM != null)
		{
			for (int i = 0; i < AEPJJGGOCLM.Count; i++)
			{
				MHJIIPMGNOD.JEAMNEOFEDK jEAMNEOFEDK = AEPJJGGOCLM.get_Item(i);
				if (jEAMNEOFEDK?.BBIPLPPPFFN == null || jEAMNEOFEDK.BBIPLPPPFFN.MEGFONCMLPG == 0L)
				{
					continue;
				}
				MCBKJOJHANC(jEAMNEOFEDK);
				if (jEAMNEOFEDK.BBIPLPPPFFN != null && jEAMNEOFEDK.BBIPLPPPFFN.LPPNHNIELOA != 0)
				{
					bool flag = jEAMNEOFEDK.BBIPLPPPFFN.MNJKNNPKNOP();
					bool flag2 = ELMEEHCNKMC.ContainsKey(jEAMNEOFEDK.BBIPLPPPFFN.MEGFONCMLPG);
					if ((flag || flag2) && !dictionary.ContainsKey(jEAMNEOFEDK.BBIPLPPPFFN.MEGFONCMLPG))
					{
						dictionary.Add(jEAMNEOFEDK.BBIPLPPPFFN.MEGFONCMLPG, value: true);
						list.Add(jEAMNEOFEDK);
					}
				}
			}
		}
		HLAAAPFGDBK(list, dictionary, LBPPIKNOGOI);
		foreach (MHJIIPMGNOD.JEAMNEOFEDK value in ELMEEHCNKMC.Values)
		{
			if (value != null && value.MHKODMDMAPH == PAPJDGEPNMB)
			{
				HLAAAPFGDBK(list, dictionary, value);
			}
		}
		return list;
	}

	[CompilerGenerated]
	private void GONHDCFJNBM(GameObject BPHHALPPCME)
	{
		ELGMFGBDALP();
		OOBMAFNFHCM();
	}

	public void GFNPLLOGOJG()
	{
		HAKFFFKDHCK?.NHLDJLPAAAP(HKFCBABODJJ: false);
		BGIOBDLBAAF = null;
		GDMCOHCFHNJ?.CNFFJKJFNIN(HKFCBABODJJ: false);
		KAAGAHCGANB?.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.Repair);
	}

	private void HLAAAPFGDBK(List<MHJIIPMGNOD.JEAMNEOFEDK> PLDNADKNAIA, Dictionary<ulong, bool> PBGHKCDAANF, List<MHJIIPMGNOD.JEAMNEOFEDK> JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ != null)
		{
			for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
			{
				HLAAAPFGDBK(PLDNADKNAIA, PBGHKCDAANF, JPFCMHEDDEJ.get_Item(i));
			}
		}
	}

	private void NIDEIDFFIFO()
	{
		KGDPAHDMPLO();
		bool flag = CODLKHOJHFL.Count > 0;
		JOOOAJPAGKB.EJIOKCJNFOL(flag);
		EEDJLCAIHEO.EJIOKCJNFOL(!flag);
	}

	public void ONACPJFHKGB()
	{
		if (BGIOBDLBAAF == null || BGIOBDLBAAF.BBIPLPPPFFN == null)
		{
			KAAGAHCGANB?.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.Repair);
			return;
		}
		BGIOBDLBAAF.BBIPLPPPFFN = Singleton<MHJIIPMGNOD>.Instance.LBHFJAEFBBA(BGIOBDLBAAF.MHKODMDMAPH, (uint)BGIOBDLBAAF.DMPHBCMIKDG, BGIOBDLBAAF.OMPKIALFHKL, out var _, 0uL);
		if (BGIOBDLBAAF.BBIPLPPPFFN == null)
		{
			LoggerHelper.Error("currentClickedItemInfo null! wtf");
		}
		else
		{
			KAAGAHCGANB?.PKBKGFGNFBL(BGIOBDLBAAF.BBIPLPPPFFN, IIHJOOOFPJD.FDODPNKJOIB.Repair, new IIHJOOOFPJD.DNPAJFIGKFA());
		}
	}

	private void JEIDGAIKMJF()
	{
		int num = ((OFLEKADEIFG.Count < CHLLIJFODGE.Count) ? OFLEKADEIFG.Count : CHLLIJFODGE.Count);
		if (num > 1)
		{
			List<int> list = new List<int>(num);
			for (int i = 0; i < num; i++)
			{
				list.Add(i);
			}
			list.Sort((int ACCGGGPIHAM, int FMDHHEJLPML) =>
			{
				int num3 = FCGIOAMHCNP(OFLEKADEIFG.get_Item(ACCGGGPIHAM), OFLEKADEIFG.get_Item(FMDHHEJLPML));
				return (num3 != 0) ? num3 : CHLLIJFODGE.get_Item(ACCGGGPIHAM).CompareTo(CHLLIJFODGE.get_Item(FMDHHEJLPML));
			});
			List<uint> list2 = new List<uint>(num);
			List<int> list3 = new List<int>(num);
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				list2.Add(OFLEKADEIFG.get_Item(list.get_Item(num2)));
				list3.Add(CHLLIJFODGE.get_Item(list.get_Item(num2)));
			}
			OFLEKADEIFG.Clear();
			CHLLIJFODGE.Clear();
			OFLEKADEIFG.AddRange(list2);
			CHLLIJFODGE.AddRange(list3);
		}
	}

	private void HCJJEAFKMMK()
	{
		HGGIKCBDDME.Clear();
		OAPGDFPPOEL.Clear();
		int num = Singleton<LOFJLNJOJHC>.Instance.HKBCLHLLPBK();
		for (int i = 0; i < num; i++)
		{
			uint num2 = Singleton<LOFJLNJOJHC>.Instance.KFALPNKGFOK(i);
			NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(num2, out var JFDBEBMJNEE);
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0 && nJEDNGHNLKB.MEGFONCMLPG != 0L && (Singleton<MHJIIPMGNOD>.Instance.BMDGFLHODPP(nJEDNGHNLKB) || ELMEEHCNKMC.ContainsKey(nJEDNGHNLKB.MEGFONCMLPG)))
			{
				HGGIKCBDDME.Add(num2);
				OAPGDFPPOEL.Add(JFDBEBMJNEE);
			}
		}
	}

	private void ABKEIBJOPGP()
	{
		if (Singleton<MHJIIPMGNOD>.Instance.BPHKMBEEBCD())
		{
			bool flag = HGGIKCBDDME.Count > 0;
			bool flag2 = OFLEKADEIFG.Count > 0;
			bool flag3 = IKKGMPPGEON.Count == 0 && EEIBAEMHEFG.Count == 0 && BCKNMHMNFCK.Count == 0 && !flag && !flag2;
			HFGHFMJGDEH.EJIOKCJNFOL(!flag3);
			EPMPLPGCNAN.EJIOKCJNFOL(flag3);
			if (flag3 && PGDPEMGPHGP != null)
			{
				PGDPEMGPHGP.text = HOMJKCMHFCE.OEFJKLGKDEC(2005019);
			}
			CPPLKOFFGDJ(flag, flag2);
		}
	}

	private JMKMFDHICKE EGBPGGAGKPO(MHJIIPMGNOD.JEAMNEOFEDK CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN == null)
		{
			return null;
		}
		uint oMPKIALFHKL = CBJNHMPKKCN.OMPKIALFHKL;
		JPBNMLAOJGJ.JIGIJNGKFIJ key = (Singleton<MHJIIPMGNOD>.Instance.HIGPAADNEAO(oMPKIALFHKL, CBJNHMPKKCN.BBIPLPPPFFN) ? JPBNMLAOJGJ.JIGIJNGKFIJ.OtherWeapon : JPBNMLAOJGJ.JIGIJNGKFIJ.Gun);
		if (OPDGBAONPKL.ContainsKey(key))
		{
			return OPDGBAONPKL.get_Item(key);
		}
		return null;
	}

	private void COBBGIJIBJC()
	{
		foreach (KeyValuePair<JPBNMLAOJGJ.JIGIJNGKFIJ, JMKMFDHICKE> item in OPDGBAONPKL)
		{
			item.Value?.BFIMKEGFBBE(0);
		}
		foreach (MHJIIPMGNOD.JEAMNEOFEDK value in NECEHGLEFOM.Values)
		{
			if (value != null)
			{
				JMKMFDHICKE jMKMFDHICKE = ((value.MHKODMDMAPH == HJIDLMLOJGF.Weapon) ? EGBPGGAGKPO(value) : CKLDHNMKEHA(value.MHKODMDMAPH));
				jMKMFDHICKE?.BFIMKEGFBBE(jMKMFDHICKE.PLOJGEPEHHL + 1);
			}
		}
	}

	public void KCMANICCLMJ()
	{
		bool flag = NECEHGLEFOM.Count == 0;
		OLNINAMODGP.EJIOKCJNFOL(JMIBAFKJDJF: false);
		IEMLJEKMILG.EJIOKCJNFOL(!flag);
		NPDJKABGFOL.EJIOKCJNFOL(!flag);
		KOFOCGDHJJA.EJIOKCJNFOL(!flag);
		PBHKPOKFFJI.transform.parent.EJIOKCJNFOL(!flag);
		MJDJIEKLEEB.EJIOKCJNFOL(flag);
		if (flag)
		{
			DOGHIJBENHN = false;
		}
		if (!flag)
		{
			DOGHIJBENHN = true;
			Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
			uint num = 0u;
			foreach (MHJIIPMGNOD.JEAMNEOFEDK value in NECEHGLEFOM.Values)
			{
				if (value.BBIPLPPPFFN == null)
				{
					continue;
				}
				MHJIIPMGNOD.IJGNHADINMP(value.BBIPLPPPFFN, out var BNJNHANLNJH, out var KPPCEACPGBN, JFJONKDPGGO);
				num += KPPCEACPGBN;
				foreach (KeyValuePair<uint, uint> item2 in BNJNHANLNJH)
				{
					if (dictionary.ContainsKey(item2.Key))
					{
						dictionary.get_Item(item2.Key) += item2.Value;
					}
					else
					{
						dictionary.set_Item(item2.Key, item2.Value);
					}
				}
			}
			FDDMKCOBHPD.text = HOMJKCMHFCE.OEFJKLGKDEC(2005010, NECEHGLEFOM.Count);
			IDOKEOFPGKD.KJKHOEOBEPE(!JFJONKDPGGO);
			if (!JFJONKDPGGO)
			{
				uint num2 = MHJIIPMGNOD.LGANPNBEHKP();
				if (num2 != 0)
				{
					int num3 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num2, 0L);
					if (num3 < num)
					{
						DOGHIJBENHN = false;
						NOPAKCMDPPL.text = $"<color=#FF6637>{num3}</color>/{num}";
					}
					else
					{
						NOPAKCMDPPL.text = $"{num3}/{num}";
					}
				}
			}
			BKKOFNILPFO.Clear();
			foreach (KeyValuePair<uint, uint> item3 in dictionary)
			{
				NJEDNGHNLKB item = new NJEDNGHNLKB
				{
					LPPNHNIELOA = item3.Key,
					PLOJGEPEHHL = (int)item3.Value
				};
				BKKOFNILPFO.Add(item);
				if (Singleton<MHJIIPMGNOD>.Instance.LEMMOOEPCDK(item3.Key) < (int)item3.Value)
				{
					DOGHIJBENHN = false;
				}
			}
			BKKOFNILPFO.Sort((NJEDNGHNLKB a, NJEDNGHNLKB b) =>
			{
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_0045: Invalid comparison between Unknown and I4
				if ((int)/*Error near IL_0004: Stack underflow*/ > 7)
				{
					if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_000e: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_000e: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
				if (/*Error near IL_003e: Stack underflow*/ <= /*Error near IL_003e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0043: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if ((int)/*Error near IL_0047: Stack underflow*/ <= 2)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0049: Stack underflow*/ != /*Error near IL_0049: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_004b: Stack underflow*/ != /*Error near IL_004b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_004d: Stack underflow*/ >= /*Error near IL_004d: Stack underflow*/)
				{
					if ((int)/*Error near IL_0062: ldarg 51 (out-of-bounds)*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0066: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0066: Read out of bounds.*/;
				}
				if (/*Error near IL_004f: Stack underflow*/ <= /*Error near IL_004f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0051: Stack underflow*/ < /*Error near IL_0051: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0056: Stack underflow*/ == /*Error near IL_0056: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_005b: Stack underflow*/ > /*Error near IL_005b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_005d: Stack underflow*/ <= /*Error near IL_005d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				int num4 = (int)/*Error near IL_005e: Stack underflow*/;
				if (/*Error near IL_0063: Stack underflow*/ == /*Error near IL_0063: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0065: Stack underflow*/ != /*Error near IL_0065: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0066: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0066: Read out of bounds.*/;
			});
			OMKHJKKKEJD.NDHGHLJMJKB = BKKOFNILPFO.Count;
			OMKHJKKKEJD.OOBMAFNFHCM();
		}
		bool jMIBAFKJDJF = !flag && DOGHIJBENHN;
		PBHKPOKFFJI.EJIOKCJNFOL(jMIBAFKJDJF);
		AGGHIEPLMCD.EJIOKCJNFOL(!flag && !DOGHIJBENHN);
	}

	private void KGDPAHDMPLO()
	{
		CODLKHOJHFL.Clear();
		int num = Singleton<LOFJLNJOJHC>.Instance.HKBCLHLLPBK();
		for (int i = 0; i < num; i++)
		{
			uint num2 = Singleton<LOFJLNJOJHC>.Instance.KFALPNKGFOK(i);
			NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(num2, out var JFDBEBMJNEE);
			if (GFJBBMGAJEH(nJEDNGHNLKB))
			{
				CODLKHOJHFL.Add(new MHJIIPMGNOD.JEAMNEOFEDK
				{
					BBIPLPPPFFN = nJEDNGHNLKB,
					MHKODMDMAPH = HJIDLMLOJGF.Weapon,
					OMPKIALFHKL = num2,
					DMPHBCMIKDG = JFDBEBMJNEE
				});
			}
		}
		Singleton<MHJIIPMGNOD>.Instance.FKGCJFPJDIC(OFLEKADEIFG, CHLLIJFODGE);
		for (int j = 0; j < OFLEKADEIFG.Count && j < CHLLIJFODGE.Count; j++)
		{
			GDHAKPPDOJN gDHAKPPDOJN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(OFLEKADEIFG.get_Item(j));
			int num3 = CHLLIJFODGE.get_Item(j);
			if (gDHAKPPDOJN?.ACIDBBLGGGK != null && num3 >= 0 && num3 < gDHAKPPDOJN.ACIDBBLGGGK.Count)
			{
				NJEDNGHNLKB nJEDNGHNLKB2 = gDHAKPPDOJN.ACIDBBLGGGK[num3];
				if (GFJBBMGAJEH(nJEDNGHNLKB2))
				{
					CODLKHOJHFL.Add(new MHJIIPMGNOD.JEAMNEOFEDK
					{
						BBIPLPPPFFN = nJEDNGHNLKB2,
						MHKODMDMAPH = HJIDLMLOJGF.Weapon,
						OMPKIALFHKL = OFLEKADEIFG.get_Item(j),
						DMPHBCMIKDG = num3
					});
				}
			}
		}
		INFNOHEAAPN(BCKNMHMNFCK);
		INFNOHEAAPN(IKKGMPPGEON);
		INFNOHEAAPN(EEIBAEMHEFG);
	}

	private void OICBBCENBPF(JPBNMLAOJGJ.JIGIJNGKFIJ PAPJDGEPNMB)
	{
		foreach (KeyValuePair<JPBNMLAOJGJ.JIGIJNGKFIJ, JMKMFDHICKE> item in OPDGBAONPKL)
		{
			if (item.Value != null)
			{
				item.Value.OCJHPGDFPFE(PAPJDGEPNMB == item.Key);
			}
		}
		OAELBLLPNKF?.OFCHJEBIIKP();
		OAELBLLPNKF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			ODDKEKFADEO.onValueChanged.AddListener(EDCLAFKBFJB);
		});
	}

	private void CPPLKOFFGDJ(bool OMDMJOFODNL, bool FFHIDGKNDGD)
	{
		foreach (KeyValuePair<JPBNMLAOJGJ.JIGIJNGKFIJ, JMKMFDHICKE> item in OPDGBAONPKL)
		{
			if (item.Value != null)
			{
				bool iDJOLHPECMD = false;
				switch (item.Key)
				{
				case JPBNMLAOJGJ.JIGIJNGKFIJ.Gun:
					iDJOLHPECMD = OMDMJOFODNL;
					break;
				case JPBNMLAOJGJ.JIGIJNGKFIJ.Equip:
					iDJOLHPECMD = BCKNMHMNFCK.Count > 0;
					break;
				case JPBNMLAOJGJ.JIGIJNGKFIJ.Bag:
					iDJOLHPECMD = IKKGMPPGEON.Count > 0;
					break;
				case JPBNMLAOJGJ.JIGIJNGKFIJ.Storage:
					iDJOLHPECMD = EEIBAEMHEFG.Count > 0;
					break;
				case JPBNMLAOJGJ.JIGIJNGKFIJ.OtherWeapon:
					iDJOLHPECMD = FFHIDGKNDGD;
					break;
				}
				item.Value.AGHHMENBCAK(iDJOLHPECMD);
			}
		}
	}

	private void CECPGHHFPIL()
	{
		for (int num = BCKNMHMNFCK.Count - 1; num >= 0; num--)
		{
			MHJIIPMGNOD.JEAMNEOFEDK jEAMNEOFEDK = BCKNMHMNFCK.get_Item(num);
			if ((jEAMNEOFEDK?.BBIPLPPPFFN == null || !ELMEEHCNKMC.ContainsKey(jEAMNEOFEDK.BBIPLPPPFFN.MEGFONCMLPG)) && !GFJBBMGAJEH(jEAMNEOFEDK?.BBIPLPPPFFN))
			{
				BCKNMHMNFCK.RemoveAt(num);
			}
		}
	}

	private void INFNOHEAAPN(List<MHJIIPMGNOD.JEAMNEOFEDK> JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ == null)
		{
			return;
		}
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			MHJIIPMGNOD.JEAMNEOFEDK jEAMNEOFEDK = JPFCMHEDDEJ.get_Item(i);
			if (jEAMNEOFEDK != null && GFJBBMGAJEH(jEAMNEOFEDK.BBIPLPPPFFN))
			{
				CODLKHOJHFL.Add(jEAMNEOFEDK);
			}
		}
	}

	private unsafe void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(bool*)(nint)/*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000f: Stack underflow*/% /*Error near IL_000f: Stack underflow*/;
		/*Error near IL_000f: Not a type handle*/;
	}

	public void PKBKGFGNFBL()
	{
		BCKNMHMNFCK = AECKHGJBHHO(BCKNMHMNFCK, Singleton<MHJIIPMGNOD>.Instance.LACCHNIEKBJ(HJIDLMLOJGF.Equip), HJIDLMLOJGF.Equip);
		CECPGHHFPIL();
		IKKGMPPGEON = AECKHGJBHHO(IKKGMPPGEON, Singleton<MHJIIPMGNOD>.Instance.LACCHNIEKBJ(HJIDLMLOJGF.Bag), HJIDLMLOJGF.Bag);
		EEIBAEMHEFG = AECKHGJBHHO(EEIBAEMHEFG, Singleton<MHJIIPMGNOD>.Instance.LACCHNIEKBJ(HJIDLMLOJGF.Repo), HJIDLMLOJGF.Repo);
	}

	private void GJLEPDFCLLE()
	{
		if (MFNJPBHPIDM == null)
		{
			ScrollListChild component = IJIEIBBLBOC.GetComponent<ScrollListChild>();
			if (!(component == null))
			{
				MFNJPBHPIDM = new NBIIGEIBIJI(component.GHHMGPGKEBD());
			}
		}
	}

	[CompilerGenerated]
	private void FBLKKJFIPEO(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideRepairDetailsDialog, new JPBNMLAOJGJ.KFLAPBGBNNH
		{
			FJCKKPPFOEF = NECEHGLEFOM.Values.ToList()
		});
	}

	[CompilerGenerated]
	private void BGCCGECFFOG(GameObject BPHHALPPCME)
	{
		KMBCFIMHFMN();
	}

	public void MHEEICBDOEE()
	{
		if (GBKHMKOOLIG != null)
		{
			UnityEngine.Object.Destroy(GBKHMKOOLIG.gameObject);
			GBKHMKOOLIG = null;
		}
	}

	private void LLGFKJCEOHK(RectTransform PELLKEJMBKO)
	{
		if (ODDKEKFADEO == null || PELLKEJMBKO == null)
		{
			return;
		}
		RectTransform content = ODDKEKFADEO.content;
		if (content == null)
		{
			return;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(content);
		RectTransform rectTransform = ((ODDKEKFADEO.viewport != null) ? ODDKEKFADEO.viewport : ODDKEKFADEO.GetComponent<RectTransform>());
		if (!(rectTransform == null))
		{
			float num = content.rect.height - rectTransform.rect.height;
			if (!(num <= 0f))
			{
				float num2 = content.InverseTransformPoint(PELLKEJMBKO.position).y + (1f - PELLKEJMBKO.pivot.y) * PELLKEJMBKO.rect.height;
				float num3 = content.rect.yMax - num2;
				float value = 1f - num3 / num;
				ODDKEKFADEO.onValueChanged.RemoveAllListeners();
				ODDKEKFADEO.verticalNormalizedPosition = Mathf.Clamp01(value);
			}
		}
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < BKKOFNILPFO.Count && OIAPNLFMIFI.DMLAAAJAFLL is CBCGPNPIKAL cBCGPNPIKAL)
		{
			cBCGPNPIKAL.FBLAPOADHKD(BKKOFNILPFO.get_Item(JFDBEBMJNEE));
		}
	}

	public void FAHKBGEIHCB()
	{
		bool flag = Singleton<MHJIIPMGNOD>.Instance.IHCOPNCPBOP();
		bool flag2 = Singleton<MHJIIPMGNOD>.Instance.GJAGAPGPKMB();
		for (int i = 0; i < 5; i++)
		{
			bool flag3 = false;
			switch ((JPBNMLAOJGJ.JIGIJNGKFIJ)i)
			{
			case JPBNMLAOJGJ.JIGIJNGKFIJ.Gun:
				flag3 = flag;
				break;
			case JPBNMLAOJGJ.JIGIJNGKFIJ.Equip:
				flag3 = BCKNMHMNFCK.Count > 0;
				break;
			case JPBNMLAOJGJ.JIGIJNGKFIJ.Bag:
				flag3 = IKKGMPPGEON.Count > 0;
				break;
			case JPBNMLAOJGJ.JIGIJNGKFIJ.Storage:
				flag3 = EEIBAEMHEFG.Count > 0;
				break;
			case JPBNMLAOJGJ.JIGIJNGKFIJ.OtherWeapon:
				flag3 = flag2;
				break;
			}
			if (flag3)
			{
				JMKMFDHICKE jMKMFDHICKE = new JMKMFDHICKE(DFODLJMGCHH.GHHMGPGKEBD());
				switch ((JPBNMLAOJGJ.JIGIJNGKFIJ)i)
				{
				case JPBNMLAOJGJ.JIGIJNGKFIJ.Gun:
					jMKMFDHICKE.PKBKGFGNFBL((JPBNMLAOJGJ.JIGIJNGKFIJ)i, EAKMOGOJMDL, ODDKEKFADEO, OICBBCENBPF);
					break;
				case JPBNMLAOJGJ.JIGIJNGKFIJ.Equip:
					jMKMFDHICKE.PKBKGFGNFBL((JPBNMLAOJGJ.JIGIJNGKFIJ)i, PEAJGEHPDDM.IIOABMACGMK.GetComponent<RectTransform>(), ODDKEKFADEO, OICBBCENBPF);
					break;
				case JPBNMLAOJGJ.JIGIJNGKFIJ.Bag:
					jMKMFDHICKE.PKBKGFGNFBL((JPBNMLAOJGJ.JIGIJNGKFIJ)i, IBILNJFCFMB.IIOABMACGMK.GetComponent<RectTransform>(), ODDKEKFADEO, OICBBCENBPF);
					break;
				case JPBNMLAOJGJ.JIGIJNGKFIJ.Storage:
					jMKMFDHICKE.PKBKGFGNFBL((JPBNMLAOJGJ.JIGIJNGKFIJ)i, NODLHNHOLAG.IIOABMACGMK.GetComponent<RectTransform>(), ODDKEKFADEO, OICBBCENBPF);
					break;
				case JPBNMLAOJGJ.JIGIJNGKFIJ.OtherWeapon:
					jMKMFDHICKE.PKBKGFGNFBL((JPBNMLAOJGJ.JIGIJNGKFIJ)i, IJIEIBBLBOC, ODDKEKFADEO, OICBBCENBPF);
					break;
				}
				if (OPDGBAONPKL.ContainsKey((JPBNMLAOJGJ.JIGIJNGKFIJ)i))
				{
					OPDGBAONPKL.set_Item((JPBNMLAOJGJ.JIGIJNGKFIJ)i, jMKMFDHICKE);
					continue;
				}
				OPDGBAONPKL.Add((JPBNMLAOJGJ.JIGIJNGKFIJ)i, jMKMFDHICKE);
				GBLGNOBFEOG.Add(jMKMFDHICKE);
			}
		}
	}

	public void DGGHCHADFCB()
	{
		KAAGAHCGANB = new IIHJOOOFPJD(KPPMOEMFFAC.GHHMGPGKEBD(), new GMJFGFBCAMH());
		KAAGAHCGANB.KIAHKHEHJMG(IIHJOOOFPJD.FDODPNKJOIB.Repair);
	}

	public void OOBMAFNFHCM()
	{
		PEAJGEHPDDM?.PKBKGFGNFBL(BCKNMHMNFCK, HJIDLMLOJGF.Equip, CFHIPHDPNFF);
		IBILNJFCFMB?.PKBKGFGNFBL(IKKGMPPGEON, HJIDLMLOJGF.Bag, CFHIPHDPNFF);
		NODLHNHOLAG?.PKBKGFGNFBL(EEIBAEMHEFG, HJIDLMLOJGF.Repo, CFHIPHDPNFF);
		GDMCOHCFHNJ = null;
		GJJALNNEIHK();
		BIPBCBJEIEJ();
		PEAJGEHPDDM?.MABPMPIEBKF(NECEHGLEFOM);
		IBILNJFCFMB?.MABPMPIEBKF(NECEHGLEFOM);
		NODLHNHOLAG?.MABPMPIEBKF(NECEHGLEFOM);
		ulong eBPECFDFKJL = ((BGIOBDLBAAF?.BBIPLPPPFFN != null) ? BGIOBDLBAAF.BBIPLPPPFFN.MEGFONCMLPG : 0);
		HAKFFFKDHCK = PEAJGEHPDDM?.EECLMPDDJHO(eBPECFDFKJL);
		if (HAKFFFKDHCK == null)
		{
			HAKFFFKDHCK = IBILNJFCFMB?.EECLMPDDJHO(eBPECFDFKJL);
		}
		if (HAKFFFKDHCK == null)
		{
			HAKFFFKDHCK = NODLHNHOLAG?.EECLMPDDJHO(eBPECFDFKJL);
		}
		ABKEIBJOPGP();
		NIDEIDFFIFO();
		KCMANICCLMJ();
		HJFADFEHDGP();
		if (LGFICBCOEMF && BGIOBDLBAAF != null)
		{
			COBBGIJIBJC();
		}
		if (LGFICBCOEMF && BGIOBDLBAAF != null)
		{
			NAADODFLNDI CS_0024_003C_003E8__locals15 = new NAADODFLNDI();
			CS_0024_003C_003E8__locals15._003C_003E4__this = this;
			CS_0024_003C_003E8__locals15.focusType = FKECGFBJAEL(BGIOBDLBAAF);
			ref RectTransform reference = ref CS_0024_003C_003E8__locals15.targetRect;
			RectTransform rectTransform;
			if (GDMCOHCFHNJ != null)
			{
				rectTransform = GDMCOHCFHNJ.IIOABMACGMK as RectTransform;
			}
			else
			{
				rectTransform = ((HAKFFFKDHCK != null) ? (HAKFFFKDHCK.IIOABMACGMK as RectTransform) : null);
			}
			reference = rectTransform;
			ONACPJFHKGB();
			LGFICBCOEMF = false;
			ODDKEKFADEO.onValueChanged.RemoveAllListeners();
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.LLGFKJCEOHK(CS_0024_003C_003E8__locals15.targetRect);
				if (CS_0024_003C_003E8__locals15._003C_003E4__this.OPDGBAONPKL.ContainsKey(CS_0024_003C_003E8__locals15.focusType) && CS_0024_003C_003E8__locals15._003C_003E4__this.OPDGBAONPKL.get_Item(CS_0024_003C_003E8__locals15.focusType) != null && CS_0024_003C_003E8__locals15._003C_003E4__this.OPDGBAONPKL.get_Item(CS_0024_003C_003E8__locals15.focusType).IIOABMACGMK.gameObject.activeSelf)
				{
					CS_0024_003C_003E8__locals15._003C_003E4__this.OICBBCENBPF(CS_0024_003C_003E8__locals15.focusType);
				}
				else
				{
					CS_0024_003C_003E8__locals15._003C_003E4__this.ODDKEKFADEO.onValueChanged.AddListener(CS_0024_003C_003E8__locals15._003C_003E4__this.EDCLAFKBFJB);
				}
			});
			return;
		}
		for (int num = 0; num < 5; num++)
		{
			if (OPDGBAONPKL.ContainsKey((JPBNMLAOJGJ.JIGIJNGKFIJ)num) && OPDGBAONPKL.get_Item((JPBNMLAOJGJ.JIGIJNGKFIJ)num) != null && OPDGBAONPKL.get_Item((JPBNMLAOJGJ.JIGIJNGKFIJ)num).IIOABMACGMK.gameObject.activeSelf)
			{
				OICBBCENBPF((JPBNMLAOJGJ.JIGIJNGKFIJ)num);
				break;
			}
		}
	}

	private Transform JENLPJOHCLC()
	{
		if (IDOKEOFPGKD == null)
		{
			return null;
		}
		RectTransform rectTransform = IDOKEOFPGKD.transform as RectTransform;
		if (rectTransform == null)
		{
			return IDOKEOFPGKD.transform;
		}
		if (GBKHMKOOLIG == null)
		{
			GameObject gameObject = new GameObject("CurrencyDetailPosAnchor", typeof(RectTransform));
			GBKHMKOOLIG = gameObject.GetComponent<RectTransform>();
			GBKHMKOOLIG.SetParent(rectTransform.parent, worldPositionStays: false);
			GBKHMKOOLIG.sizeDelta = Vector2.zero;
		}
		GBKHMKOOLIG.anchorMin = rectTransform.anchorMin;
		GBKHMKOOLIG.anchorMax = rectTransform.anchorMax;
		GBKHMKOOLIG.pivot = rectTransform.pivot;
		GBKHMKOOLIG.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x - 80f, rectTransform.anchoredPosition.y);
		return GBKHMKOOLIG;
	}

	private void NMNFJKFNLMB()
	{
		if (NMLJBJBIFMG == null)
		{
			NMLJBJBIFMG = new NBIIGEIBIJI(KEGFGDEJHLI.GHHMGPGKEBD());
		}
	}
}
