using System;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MFOGIEIFGFG : AAKMOBMEIBK
{
	public enum PCCBIEKGJNJ
	{
		Begin,
		OptionFront,
		OptionSelect,
		OptionBehind,
		RewardDialog,
		PopReward,
		EventBehind,
		End
	}

	public class IJGJGHBLIDD
	{
		public uint JKIMNMBNFFJ;

		public uint OMLLHNECHED;

		public JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH GJPPMAPDKKF;

		public IJGJGHBLIDD()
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
	private sealed class EHJGMFNEJAD
	{
		public MFOGIEIFGFG _003C_003E4__this;

		public Action callback;

		public EHJGMFNEJAD()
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

		internal void LOOGCJBLLAD(object o)
		{
			_003C_003E4__this.OBJNOMPICLE.KHAGAAMPGLA(IOGMOAGOGMP.Talk, JLDANEKNAAH: false);
			callback?.Invoke();
		}
	}

	private KFJIBJKLGMP OBJNOMPICLE;

	[CompilerGenerated]
	private uint EIOFBBANCBN__BackingField;

	private KEPPEMGMLGD MIBPEAMAHKI;

	private int KBMMJJFKGMJ;

	private bool LPNBGEGDDKG;

	private PCCBIEKGJNJ OIOINJIMDGA;

	private IJGJGHBLIDD IDGJLKCJKIE;

	private PLKECIHLBIN PAHKEPDNCKC;

	private bool PJCPDPBONMD;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private ScrollRect DGDEAALIDFK;

	private bool FOFAMDNKCNM;

	public const uint CHMENOFGKDG = 21999u;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EGGFMCMCMOK;

	private Button GDAFPBPJKPG;

	private Button PKPJMBOFBBJ;

	private ScrollListChild NOMHGGLMLIO;

	private Text AIANDFJBKDJ;

	private RectTransform BNNHDNBAMFA;

	private Image GBPKIOJKBPO;

	private RectTransform MKLLFHOCHEB;

	private Text COKEHIFFDAO;

	private Animator IIELBLPBLKC;

	private uint NNOFDHGAFAH
	{
		[CompilerGenerated]
		get
		{
			return EIOFBBANCBN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EIOFBBANCBN__BackingField = value;
		}
	}

	private void HHGOOKDAIAK()
	{
		ICGIBJMKKJL.JDBICMFCDPD("[roguev2] add BehindEvent");
		foreach (uint item in MIBPEAMAHKI.PDHLIFBICGM)
		{
			DPFCDLDALEE(EJPDDLKDJFJ(LKPKEOCIFAI.PAKMBFKGGIE.GetDataById(item)));
		}
	}

	private void JFCHFFAMKAJ(AMFLDJALEND IHIJNGMLPPK)
	{
		if (OIOINJIMDGA == PCCBIEKGJNJ.PopReward)
		{
			JLNLNMJPAOC();
		}
	}

	private void LNCFLCKOMAB()
	{
		if (DGDEAALIDFK == null)
		{
			DGDEAALIDFK = NOMHGGLMLIO.GetComponentInParent<ScrollRect>();
		}
		if (DAJCDMAMFBD != null && !DAJCDMAMFBD.FEIPBNPOGBJ)
		{
			return;
		}
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.05f, (object BPHHALPPCME) =>
		{
			if (DGDEAALIDFK != null)
			{
				DGDEAALIDFK.verticalNormalizedPosition = 0f;
			}
			DAJCDMAMFBD.CMDIPCEEPHO();
		});
	}

	private void INEFBDGJHPP(JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH BGDCACDFJBA)
	{
		ICGIBJMKKJL.JDBICMFCDPD($"[roguev2] eventInfo.EventId{BGDCACDFJBA.EGMMPPMFOHG}");
		LPNBGEGDDKG = BGDCACDFJBA.ALLHIIJICGC;
		MIBPEAMAHKI = LKPKEOCIFAI.EHLOAOPJPAI.GetDataById(BGDCACDFJBA.EGMMPPMFOHG);
		if (!BGDCACDFJBA.CHBHOPHEGHL)
		{
			return;
		}
		EGGFMCMCMOK.color = PLKECIHLBIN.ENHEPDINHNM;
		uint num = BGDCACDFJBA.FHLHKEINJIN.First();
		IDGJLKCJKIE.JKIMNMBNFFJ = num;
		bool flag = BGDCACDFJBA.FHLHKEINJIN.Count > 0;
		IILDDHIEIEN(PCCBIEKGJNJ.OptionFront);
		DFBKGDJDPGA();
		IILDDHIEIEN(PCCBIEKGJNJ.OptionSelect);
		JEANGKLNKHA(num);
		if (!flag)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[roguev2] !isSelect");
			return;
		}
		NAMAEOENGMF(num);
		IILDDHIEIEN(PCCBIEKGJNJ.RewardDialog);
		JOINEEFKECC nNJELAHPNIH = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.NNJELAHPNIH;
		bool flag2 = BGDCACDFJBA.MBGKEEIAPJK != null && BGDCACDFJBA.MBGKEEIAPJK.EGMMPPMFOHG != 0;
		bool flag3 = flag2 && BGDCACDFJBA.MBGKEEIAPJK.FHLHKEINJIN.Count > 0;
		bool num2 = nNJELAHPNIH != null && nNJELAHPNIH.CGIENHDBKFE == null && !flag3;
		bool flag4 = flag2 && BGDCACDFJBA.MBGKEEIAPJK.FHLHKEINJIN.Count == 0;
		BJDAPBGFECB(num);
		if (num2 | flag4)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[roguev2] isHaveReward");
			return;
		}
		HHGOOKDAIAK();
		IILDDHIEIEN(PCCBIEKGJNJ.End);
		if (!flag2)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[roguev2] !isHaveChild");
			COKEHIFFDAO.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(382159));
		}
		else
		{
			IILDDHIEIEN(PCCBIEKGJNJ.Begin);
			INEFBDGJHPP(BGDCACDFJBA.MBGKEEIAPJK);
		}
	}

	private void IEMDDAPPCIG()
	{
		JOINEEFKECC nNJELAHPNIH = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.NNJELAHPNIH;
		if (nNJELAHPNIH?.CGIENHDBKFE != null)
		{
			IILDDHIEIEN(PCCBIEKGJNJ.Begin);
			MIBPEAMAHKI = LKPKEOCIFAI.EHLOAOPJPAI.GetDataById(nNJELAHPNIH.CGIENHDBKFE.EGMMPPMFOHG);
			LPNBGEGDDKG = true;
			BFJHKEHMJLJ();
		}
		else
		{
			if (PJCPDPBONMD)
			{
				return;
			}
			PJCPDPBONMD = true;
			LBCCGHOJMLB(() =>
			{
				GCKIFJJBDKO gCKIFJJBDKO = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(NNOFDHGAFAH);
				if (gCKIFJJBDKO != null && !gCKIFJJBDKO.CHBHOPHEGHL)
				{
					OKPECGKGFLA.DJKANPBGLGJ(NNOFDHGAFAH, (int BPHHALPPCME) =>
					{
						PJCPDPBONMD = false;
					});
				}
				else
				{
					PJCPDPBONMD = false;
				}
			});
		}
	}

	private void IILDDHIEIEN(PCCBIEKGJNJ CLJAGNNBCDP)
	{
		ICGIBJMKKJL.JDBICMFCDPD("[roguev2]talkStep:" + CLJAGNNBCDP);
		COKEHIFFDAO.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC((CLJAGNNBCDP == PCCBIEKGJNJ.End) ? 382159 : 382004));
		switch (CLJAGNNBCDP)
		{
		case PCCBIEKGJNJ.OptionFront:
			KBMMJJFKGMJ = 0;
			GDAFPBPJKPG.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (MIBPEAMAHKI.MOPKCINNNCE.Count == 0)
			{
				IILDDHIEIEN(PCCBIEKGJNJ.OptionSelect);
			}
			else
			{
				OIOINJIMDGA = PCCBIEKGJNJ.OptionFront;
			}
			break;
		case PCCBIEKGJNJ.OptionBehind:
			KBMMJJFKGMJ = 0;
			if (LKPKEOCIFAI.FKMCHMJMMPJ.GetDataById(IDGJLKCJKIE.JKIMNMBNFFJ).LGIMEGHNOFE.Count == 0)
			{
				IILDDHIEIEN(PCCBIEKGJNJ.RewardDialog);
			}
			else
			{
				OIOINJIMDGA = PCCBIEKGJNJ.OptionBehind;
			}
			break;
		case PCCBIEKGJNJ.EventBehind:
			KBMMJJFKGMJ = 0;
			if (MIBPEAMAHKI.PDHLIFBICGM.Count == 0)
			{
				IILDDHIEIEN(PCCBIEKGJNJ.End);
			}
			else
			{
				OIOINJIMDGA = CLJAGNNBCDP;
			}
			break;
		case PCCBIEKGJNJ.PopReward:
		{
			JOINEEFKECC nNJELAHPNIH = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.NNJELAHPNIH;
			if (nNJELAHPNIH != null && nNJELAHPNIH.CGIENHDBKFE == null)
			{
				OIOINJIMDGA = CLJAGNNBCDP;
			}
			else
			{
				IILDDHIEIEN(PCCBIEKGJNJ.EventBehind);
			}
			break;
		}
		case PCCBIEKGJNJ.RewardDialog:
			if (LKPKEOCIFAI.FKMCHMJMMPJ.GetDataById(IDGJLKCJKIE.JKIMNMBNFFJ).MECDMDGLPDG == 0)
			{
				IILDDHIEIEN(PCCBIEKGJNJ.PopReward);
			}
			else
			{
				OIOINJIMDGA = CLJAGNNBCDP;
			}
			break;
		case PCCBIEKGJNJ.End:
			if (IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.NNJELAHPNIH?.CGIENHDBKFE != null)
			{
				COKEHIFFDAO.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(382004));
			}
			OIOINJIMDGA = CLJAGNNBCDP;
			break;
		default:
			OIOINJIMDGA = CLJAGNNBCDP;
			break;
		}
	}

	private void CMJPDBJHKOC()
	{
		JOINEEFKECC nNJELAHPNIH = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.NNJELAHPNIH;
		if (nNJELAHPNIH != null && nNJELAHPNIH?.CGIENHDBKFE == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = MIBPEAMAHKI.PDHLIFBICGM;
		if (repeatedField.Count > KBMMJJFKGMJ)
		{
			IHABAGBBKKB dataById = LKPKEOCIFAI.PAKMBFKGGIE.GetDataById(repeatedField[KBMMJJFKGMJ]);
			DPFCDLDALEE(EJPDDLKDJFJ(dataById));
			KBMMJJFKGMJ++;
			if (repeatedField.Count <= KBMMJJFKGMJ)
			{
				IILDDHIEIEN(PCCBIEKGJNJ.End);
			}
		}
		else
		{
			IILDDHIEIEN(PCCBIEKGJNJ.End);
		}
	}

	public override void JCIPJPLKGPA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	private void DDNAPNKNBJB()
	{
		ICGIBJMKKJL.JDBICMFCDPD("[roguev2]talkStep:" + OIOINJIMDGA);
		switch (OIOINJIMDGA)
		{
		case PCCBIEKGJNJ.Begin:
			BFJHKEHMJLJ();
			break;
		case PCCBIEKGJNJ.OptionFront:
			BFJHKEHMJLJ();
			break;
		case PCCBIEKGJNJ.OptionSelect:
			AHAMEKMFHFG();
			break;
		case PCCBIEKGJNJ.OptionBehind:
			EDABEFHHONA();
			break;
		case PCCBIEKGJNJ.RewardDialog:
			HINABMCFBDM();
			break;
		case PCCBIEKGJNJ.PopReward:
			JLNLNMJPAOC();
			break;
		case PCCBIEKGJNJ.EventBehind:
			CMJPDBJHKOC();
			break;
		case PCCBIEKGJNJ.End:
			IEMDDAPPCIG();
			break;
		}
	}

	public MFOGIEIFGFG(Transform PPJGFEAOAKE, KFJIBJKLGMP ICGOGCPECCD)
		: base(PPJGFEAOAKE, ICGOGCPECCD)
	{
		ScrollListChild component = DBJOIDADKOE.GetComponent<ScrollListChild>();
		component.PNIJEOPHBEE();
		Transform iIHMKDNGOAA = component.JBJILGPFMHJ();
		CABFAEFNFJI(iIHMKDNGOAA);
		PKPJMBOFBBJ.ABKMCKCGHPF(DDNAPNKNBJB);
		GDAFPBPJKPG.ABKMCKCGHPF(DDNAPNKNBJB);
		OBJNOMPICLE = ICGOGCPECCD;
	}

	private void NAMAEOENGMF(uint EDGPDDKABLO)
	{
		ICGIBJMKKJL.JDBICMFCDPD("[roguev2] add BehindOption");
		foreach (uint item in LKPKEOCIFAI.FKMCHMJMMPJ.GetDataById(EDGPDDKABLO).LGIMEGHNOFE)
		{
			DPFCDLDALEE(EJPDDLKDJFJ(LKPKEOCIFAI.PAKMBFKGGIE.GetDataById(item)));
		}
	}

	private void EDABEFHHONA()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.FKMCHMJMMPJ.GetDataById(IDGJLKCJKIE.JKIMNMBNFFJ).LGIMEGHNOFE;
		if (repeatedField.Count > KBMMJJFKGMJ)
		{
			IHABAGBBKKB dataById = LKPKEOCIFAI.PAKMBFKGGIE.GetDataById(repeatedField[KBMMJJFKGMJ]);
			DPFCDLDALEE(EJPDDLKDJFJ(dataById));
			KBMMJJFKGMJ++;
			if (repeatedField.Count <= KBMMJJFKGMJ)
			{
				IILDDHIEIEN(PCCBIEKGJNJ.RewardDialog);
			}
		}
		else
		{
			IILDDHIEIEN(PCCBIEKGJNJ.RewardDialog);
		}
	}

	private void JLNLNMJPAOC()
	{
		JOINEEFKECC nNJELAHPNIH = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.NNJELAHPNIH;
		if (nNJELAHPNIH != null && nNJELAHPNIH.CGIENHDBKFE == null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(41614u, null);
		}
		else
		{
			IILDDHIEIEN(PCCBIEKGJNJ.EventBehind);
		}
	}

	private void BJDAPBGFECB(uint JKIMNMBNFFJ)
	{
		ICGIBJMKKJL.JDBICMFCDPD("[roguev2] add Select reward");
		PJEOBCOMBGA dataById = LKPKEOCIFAI.FKMCHMJMMPJ.GetDataById(JKIMNMBNFFJ);
		DPFCDLDALEE(EJPDDLKDJFJ(dataById, CFOAPHDJNKF: true), CFOAPHDJNKF: true);
		IILDDHIEIEN(PCCBIEKGJNJ.PopReward);
	}

	private void BFJHKEHMJLJ()
	{
		EGGFMCMCMOK.color = PLKECIHLBIN.ENHEPDINHNM;
		RepeatedField<uint> repeatedField = MIBPEAMAHKI.MOPKCINNNCE;
		if (OIOINJIMDGA == PCCBIEKGJNJ.Begin)
		{
			IILDDHIEIEN(PCCBIEKGJNJ.OptionFront);
		}
		if (repeatedField.Count > KBMMJJFKGMJ)
		{
			IHABAGBBKKB dataById = LKPKEOCIFAI.PAKMBFKGGIE.GetDataById(repeatedField[KBMMJJFKGMJ]);
			DPFCDLDALEE(EJPDDLKDJFJ(dataById));
			PKPJMBOFBBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			BNNHDNBAMFA.KJKHOEOBEPE(JLDANEKNAAH: false);
			MKLLFHOCHEB.KJKHOEOBEPE(!FOFAMDNKCNM);
			KBMMJJFKGMJ++;
			if (repeatedField.Count <= KBMMJJFKGMJ)
			{
				IILDDHIEIEN(PCCBIEKGJNJ.OptionSelect);
			}
		}
		else
		{
			IILDDHIEIEN(PCCBIEKGJNJ.OptionSelect);
		}
	}

	private void BIIEOBLPPFD(JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH BGDCACDFJBA)
	{
		IILDDHIEIEN(PCCBIEKGJNJ.Begin);
		COKEHIFFDAO.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(382004));
		MIBPEAMAHKI = LKPKEOCIFAI.EHLOAOPJPAI.GetDataById(BGDCACDFJBA.EGMMPPMFOHG);
		DCLHIBHKHKB.text = MIBPEAMAHKI.FGEANDDHBBM.EFBNCCHMFCE;
		EGGFMCMCMOK.text = MCMDOCNFDEG.OFPLFDOMLNN(MIBPEAMAHKI.JCBCJKCPEFG);
		EGGFMCMCMOK.KJKHOEOBEPE(!FOFAMDNKCNM);
		LKGPHDMOALO dataById = LKPKEOCIFAI.PJAKMEMIPBK.GetDataById(MIBPEAMAHKI.PAPJDGEPNMB);
		AIANDFJBKDJ.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.HFPBKKEMBMI);
		PKPJMBOFBBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		BNNHDNBAMFA.KJKHOEOBEPE(!BGDCACDFJBA.CHBHOPHEGHL && !FOFAMDNKCNM);
		MKLLFHOCHEB.KJKHOEOBEPE(BGDCACDFJBA.CHBHOPHEGHL && !FOFAMDNKCNM);
		EGGFMCMCMOK.transform.parent.KJKHOEOBEPE(!FOFAMDNKCNM);
		GDAFPBPJKPG.KJKHOEOBEPE(JLDANEKNAAH: true);
		NOMHGGLMLIO.PNIJEOPHBEE();
		EGGFMCMCMOK.color = PLKECIHLBIN.JEJBOFDJGAP;
	}

	private void NGCFIMPDIML(JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH BGDCACDFJBA)
	{
		MIBPEAMAHKI = LKPKEOCIFAI.EHLOAOPJPAI.GetDataById(BGDCACDFJBA.EGMMPPMFOHG);
		FOFAMDNKCNM = MIBPEAMAHKI.JCBCJKCPEFG == 0;
		BIIEOBLPPFD(BGDCACDFJBA);
		INEFBDGJHPP(BGDCACDFJBA);
		if (BGDCACDFJBA.FHLHKEINJIN.Count == 0 && FOFAMDNKCNM)
		{
			BFJHKEHMJLJ();
		}
	}

	private void DPFCDLDALEE(PLKECIHLBIN.BHAPJBELFAJ BLBAOLKJKLI, bool CFOAPHDJNKF = false)
	{
		PKPJMBOFBBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		BNNHDNBAMFA.KJKHOEOBEPE(JLDANEKNAAH: false);
		MKLLFHOCHEB.KJKHOEOBEPE(!FOFAMDNKCNM);
		if (!string.IsNullOrEmpty(BLBAOLKJKLI.NGKDJOAJPGD))
		{
			PLKECIHLBIN pLKECIHLBIN = new PLKECIHLBIN(NOMHGGLMLIO.JBJILGPFMHJ());
			pLKECIHLBIN.MLLNNPOCEDM.transform.SetAsLastSibling();
			pLKECIHLBIN.PKBKGFGNFBL(BLBAOLKJKLI);
			PAHKEPDNCKC?.IOPCJKIJNOL(MBDGOKCACLG: true);
			pLKECIHLBIN.IOPCJKIJNOL(MBDGOKCACLG: false);
			pLKECIHLBIN.FGCBHAOMAMA(CFOAPHDJNKF);
			PAHKEPDNCKC = pLKECIHLBIN;
			LNCFLCKOMAB();
		}
	}

	private void HINABMCFBDM()
	{
		BJDAPBGFECB(IDGJLKCJKIE.JKIMNMBNFFJ);
	}

	private void JEANGKLNKHA(uint JKIMNMBNFFJ)
	{
		PJEOBCOMBGA dataById = LKPKEOCIFAI.FKMCHMJMMPJ.GetDataById(JKIMNMBNFFJ);
		ICGIBJMKKJL.JDBICMFCDPD("[roguev2] add player dialog");
		DPFCDLDALEE(EJPDDLKDJFJ(dataById, CFOAPHDJNKF: false));
		IILDDHIEIEN(PCCBIEKGJNJ.OptionBehind);
	}

	protected override void KMOJODPFGFL()
	{
		base.KMOJODPFGFL();
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AMFLDJALEND>(AFKDMDMGOAJ.MsgScRougeGameOption, JFCHFFAMKAJ);
	}

	private PLKECIHLBIN.BHAPJBELFAJ EJPDDLKDJFJ(PJEOBCOMBGA PEDOBGMOFJL, bool CFOAPHDJNKF)
	{
		PLKECIHLBIN.BHAPJBELFAJ bHAPJBELFAJ = new PLKECIHLBIN.BHAPJBELFAJ
		{
			AFGJDJJPBKG = !CFOAPHDJNKF,
			NLCEOGLCJCH = (CFOAPHDJNKF ? 1u : 0u)
		};
		IJPAGDNBOOA dataById = LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(21999L);
		bool flag = Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Female;
		bHAPJBELFAJ.GPCAEFFCAME = APCFNMEIDEM.LACOLGMKKAJ((!flag) ? dataById.GPCAEFFCAME : dataById.HKPDAKGPPEF);
		bHAPJBELFAJ.MOLMKCBPIAH = Singleton<AccountNetCmdHandler>.Instance.GetName();
		bHAPJBELFAJ.NGKDJOAJPGD = MCMDOCNFDEG.OFPLFDOMLNN(CFOAPHDJNKF ? PEDOBGMOFJL.MECDMDGLPDG : PEDOBGMOFJL.JNCBNFNDCDE);
		return bHAPJBELFAJ;
	}

	private void LBCCGHOJMLB(Action JJKNCOLEFOO = null)
	{
		EHJGMFNEJAD CS_0024_003C_003E8__locals4 = new EHJGMFNEJAD();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		IIELBLPBLKC.NPLHKJDDACM("FadeOut");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object o) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.OBJNOMPICLE.KHAGAAMPGLA(IOGMOAGOGMP.Talk, JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals4.callback?.Invoke();
		});
	}

	public override void OHIGNNNJNEK(object BLBAOLKJKLI = null)
	{
		base.OHIGNNNJNEK(BLBAOLKJKLI);
		if (BLBAOLKJKLI is IJGJGHBLIDD iJGJGHBLIDD)
		{
			IDGJLKCJKIE = iJGJGHBLIDD;
			IILDDHIEIEN(PCCBIEKGJNJ.Begin);
			if (iJGJGHBLIDD.GJPPMAPDKKF != null)
			{
				NNOFDHGAFAH = iJGJGHBLIDD.OMLLHNECHED;
				NGCFIMPDIML(iJGJGHBLIDD.GJPPMAPDKKF);
				GBPKIOJKBPO.NOKAKOLECDM(MCMDOCNFDEG.KHNJOJNCBIG(iJGJGHBLIDD.GJPPMAPDKKF.EGMMPPMFOHG));
			}
			else if (iJGJGHBLIDD.JKIMNMBNFFJ != 0)
			{
				JEANGKLNKHA(iJGJGHBLIDD.JKIMNMBNFFJ);
			}
		}
	}

	[CompilerGenerated]
	private void CKLGCMHDHDL(object BPHHALPPCME)
	{
		if (DGDEAALIDFK != null)
		{
			DGDEAALIDFK.verticalNormalizedPosition = 0f;
		}
		DAJCDMAMFBD.CMDIPCEEPHO();
	}

	[CompilerGenerated]
	private void JBEFAAMOJIF()
	{
		GCKIFJJBDKO gCKIFJJBDKO = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(NNOFDHGAFAH);
		if (gCKIFJJBDKO != null && !gCKIFJJBDKO.CHBHOPHEGHL)
		{
			OKPECGKGFLA.DJKANPBGLGJ(NNOFDHGAFAH, (int BPHHALPPCME) =>
			{
				PJCPDPBONMD = false;
			});
		}
		else
		{
			PJCPDPBONMD = false;
		}
	}

	protected override void KEINKKPOJNL()
	{
		base.KEINKKPOJNL();
		COKEHIFFDAO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name0");
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AMFLDJALEND>(AFKDMDMGOAJ.MsgScRougeGameOption, JFCHFFAMKAJ);
	}

	private void AHAMEKMFHFG()
	{
		OBJNOMPICLE.KHAGAAMPGLA(IOGMOAGOGMP.Event, JLDANEKNAAH: true, new MPKKFNOCILM.LHMHGMAOAMI
		{
			EGMMPPMFOHG = MIBPEAMAHKI.EAHLKOBOILN,
			OMLLHNECHED = ((!LPNBGEGDDKG) ? NNOFDHGAFAH : 0u)
		});
	}

	private void DFBKGDJDPGA()
	{
		ICGIBJMKKJL.JDBICMFCDPD("[roguev2] add FrontOption");
		foreach (uint item in MIBPEAMAHKI.KIMDBPKPFFB)
		{
			DPFCDLDALEE(EJPDDLKDJFJ(LKPKEOCIFAI.PAKMBFKGGIE.GetDataById(item)));
		}
	}

	[CompilerGenerated]
	private void HOJBFLMGDBN(int BPHHALPPCME)
	{
		PJCPDPBONMD = false;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		PKPJMBOFBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnNext");
		NOMHGGLMLIO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentList");
		AIANDFJBKDJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextType");
		BNNHDNBAMFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHintNext");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private PLKECIHLBIN.BHAPJBELFAJ EJPDDLKDJFJ(IHABAGBBKKB EFAOABPGIJN)
	{
		return new PLICNDBDEPL(EFAOABPGIJN).NGKDJOAJPGD;
	}
}
