using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JECAOIAKGOH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DMJKNAANJHM
	{
		public GJGNLALBAMG GJGNLALBAMG;

		public DMJKNAANJHM()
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

	public class DNHOGBNPAIB
	{
		public Text BALPIFAECBK;

		public Image GCLAMIDCKEG;

		public Image GBPKIOJKBPO;

		public Animator FDOOIIGEDKA;

		private MMDDCGIIIPI JKCODFEMCNK;

		public RepeatedField<uint> MBKDIPHKEFF;

		public bool ANCLLGMIGPE;

		public MMDDCGIIIPI GBKKCIIIALI => JKCODFEMCNK;

		public DNHOGBNPAIB(Transform DDOPNAPOLMD, uint LCHEENAAGGA)
		{
			JKCODFEMCNK = LKPKEOCIFAI.MGMJMPKDCNE.GetDataById(LCHEENAAGGA);
			LuaBindingNew component = DDOPNAPOLMD.GetComponent<LuaBindingNew>();
			BALPIFAECBK = component.GMBACJEEACH<Text>("mText_Des");
			GCLAMIDCKEG = component.GMBACJEEACH<Image>("mImg_Icon");
			GBPKIOJKBPO = component.GMBACJEEACH<Image>("mImg_Bg");
			FDOOIIGEDKA = component.GMBACJEEACH<Animator>("mAnimator_KindItem");
			FDOOIIGEDKA.keepAnimatorControllerStateOnDisable = true;
			MBKDIPHKEFF = JKCODFEMCNK.MJBCLIGOCKL;
			GCLAMIDCKEG.sprite = APCFNMEIDEM.AHPLGKIEBKA("ControlRoom", JKCODFEMCNK.HJANMMINPGN);
			string iJIFPNKFDHP = JKCODFEMCNK.OFCGONAHHGK;
			GBPKIOJKBPO.sprite = APCFNMEIDEM.AHPLGKIEBKA("ControlRoom", iJIFPNKFDHP);
			BALPIFAECBK.text = JPKBLHJDOAI.MEKONCAOKFG(JKCODFEMCNK.MOLMKCBPIAH);
		}

		private void KIKIGOOBEJP(bool HAGLNLAFGNA)
		{
			FDOOIIGEDKA.SetBool(DKLDMOIJKBG, HAGLNLAFGNA);
		}

		public void CDANDDCACOC(List<uint> EGEPAPIPAOE)
		{
			if (EGEPAPIPAOE == null)
			{
				ANCLLGMIGPE = false;
				KIKIGOOBEJP(ANCLLGMIGPE);
				return;
			}
			foreach (uint item in EGEPAPIPAOE)
			{
				if (MBKDIPHKEFF.Contains(item))
				{
					KIKIGOOBEJP(HAGLNLAFGNA: true);
					ANCLLGMIGPE = true;
					return;
				}
			}
			ANCLLGMIGPE = false;
			KIKIGOOBEJP(ANCLLGMIGPE);
		}

		public void HCBMGOFIGLH()
		{
			KIKIGOOBEJP(ANCLLGMIGPE);
		}
	}

	private List<EOICOPLMKAL> FFHAFGCCHHG;

	private List<uint> OKMIHACMKMN;

	private List<uint> BAJBJFAAOHH;

	private bool DNPBMMEHCKO = true;

	[CompilerGenerated]
	private GJGNLALBAMG KMDOPKKHNLA__BackingField;

	private JPMPMFICJBO DGDAFPKHAFH;

	private Dictionary<uint, DNHOGBNPAIB> PDKJOALEBMI;

	private List<uint> BLAJDEIIMBK;

	private List<PJNPACGBAKN> IACKIGILIOH;

	private static readonly int POCODBPIKJM = Animator.StringToHash("Previous");

	private static readonly int MCHDLFOLIFB = Animator.StringToHash("Next");

	private static readonly int DKLDMOIJKBG = Animator.StringToHash("Bool");

	private static readonly int FJFJHNBDGDA = Animator.StringToHash("Avatar");

	private List<LuaBindingNew> AJOLBAIBJCI;

	private bool HLPFJPCBPAF;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text BALPIFAECBK;

	private Text AEAEMNGPIFA;

	private Text PMJNMNCODMF;

	private Text EGFMLJCFILF;

	private Button PNKIBPJNPPM;

	private GFButton INPFCDNOKNP;

	private Button GFKJCDIECBK;

	private Button NMLEDDFACCG;

	private Button EFNGIBDCLCK;

	private RectTransform PFBABGBJCEC;

	private ScrollListChild KAJIADBBMCL;

	private ScrollListChild BHLLENKOAEK;

	private ScrollListChild NMBANBCOOHE;

	private ScrollListChild GEJEIEDFANM;

	private ScrollListChild ENKEIEPIALD;

	private RectTransform MBEOPBHMADK;

	private RectTransform ADGPHNLBEJA;

	private RectTransform OKLDBLBAHGG;

	private RectTransform GKDDENBLEGI;

	private Text MBDILMMLNHD;

	private RectTransform GMJGMENDLDL;

	private RectTransform DLKGNKNFGEA;

	private Image JLAOPHIJGLJ;

	private RectTransform HFIPFIJPNDL;

	private RectTransform LNAFNIIMFMN;

	private Button GDAFPBPJKPG;

	private RectTransform JJIEAGBJGAI;

	private Button EBKJPOHGDOK;

	private Animator KNLOEPNJDIK;

	private Animation GIOKECLMCCG;

	public List<EOICOPLMKAL> EDDADHMIKGP => FFHAFGCCHHG;

	private GJGNLALBAMG BJGDNCCBMCO
	{
		[CompilerGenerated]
		get
		{
			return KMDOPKKHNLA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KMDOPKKHNLA__BackingField = value;
		}
	}

	public List<uint> KKPHKPOLBJK => BLAJDEIIMBK;

	[CompilerGenerated]
	private void IMOHHBFKJLA(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ == -1000001)
		{
			PKBKGFGNFBL();
			KHKGLKPGKBJ.MGPIDFNAHJN lCHDHKPOFMB = new KHKGLKPGKBJ.MGPIDFNAHJN
			{
				DPNKEELNENO = HOMJKCMHFCE.OEFJKLGKDEC(400047),
				FLENMJFHPKK = () =>
				{
					DLODMMBEMDK(NGADOECMJMP: true);
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomAssessTipsDialog, lCHDHKPOFMB);
		}
		else
		{
			DLODMMBEMDK(NGADOECMJMP: true);
		}
	}

	[CompilerGenerated]
	private void COLELEBHKFL(GameObject PJIBLJBPEAO)
	{
		if (BJGDNCCBMCO.CHMEIGMIDOF == null)
		{
			LoggerHelper.Error("mylog:取消派遣按钮不应该显示");
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(400048), null, (object BPHHALPPCME) =>
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			Singleton<MAIACLPCDLN>.Instance.NICGFJOOBCL(BJGDNCCBMCO.CHMEIGMIDOF.IHCHOJFOAAJ, (int ONIFPOFFDEJ) =>
			{
				if (ONIFPOFFDEJ == -1000001)
				{
					PKBKGFGNFBL();
				}
				DLODMMBEMDK(NGADOECMJMP: true);
			});
		});
	}

	[CompilerGenerated]
	private void OHOMAPDPAKE(GameObject PJIBLJBPEAO)
	{
		DNPBMMEHCKO = false;
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<MAIACLPCDLN>.Instance.GEDGNAKLDOL(new RepeatedField<uint> { BJGDNCCBMCO.CHMEIGMIDOF.IHCHOJFOAAJ }, (int ONIFPOFFDEJ) =>
		{
			PKBKGFGNFBL();
			DLODMMBEMDK(NGADOECMJMP: true);
			DNPBMMEHCKO = true;
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void AGAAIJFILND(List<uint> JPFCMHEDDEJ)
	{
		bool hLPFJPCBPAF = HLPFJPCBPAF;
		CDANDDCACOC(JPFCMHEDDEJ);
		if (!hLPFJPCBPAF.Equals(HLPFJPCBPAF) && HLPFJPCBPAF)
		{
			GIOKECLMCCG.Play();
		}
	}

	[CompilerGenerated]
	private void NGBADAHAJKE(object BPHHALPPCME)
	{
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<MAIACLPCDLN>.Instance.NICGFJOOBCL(BJGDNCCBMCO.CHMEIGMIDOF.IHCHOJFOAAJ, (int ONIFPOFFDEJ) =>
		{
			if (ONIFPOFFDEJ == -1000001)
			{
				PKBKGFGNFBL();
			}
			DLODMMBEMDK(NGADOECMJMP: true);
		});
	}

	private void LHHNLIMKJJO()
	{
		if (!DNPBMMEHCKO)
		{
			return;
		}
		OKLDBLBAHGG.KJKHOEOBEPE(DGDAFPKHAFH == null);
		JJIEAGBJGAI.KJKHOEOBEPE(DGDAFPKHAFH != null && !BJGDNCCBMCO.ANCLLGMIGPE);
		GKDDENBLEGI.KJKHOEOBEPE(DGDAFPKHAFH != null && BJGDNCCBMCO.ANCLLGMIGPE);
		if (DGDAFPKHAFH != null)
		{
			if (!BJGDNCCBMCO.ANCLLGMIGPE)
			{
				MBDILMMLNHD.text = DKPKAKAEJLO.JEMMALGLOMD((uint)BJGDNCCBMCO.MJECGMHCBJB);
			}
		}
		else
		{
			AEAEMNGPIFA.text = DKPKAKAEJLO.JEMMALGLOMD(BJGDNCCBMCO.FHGFCABIMMN);
		}
		EFNGIBDCLCK.transform.parent.KJKHOEOBEPE(!BJGDNCCBMCO.ANCLLGMIGPE && DGDAFPKHAFH != null);
		NMLEDDFACCG.transform.parent.KJKHOEOBEPE(BJGDNCCBMCO.ANCLLGMIGPE && DGDAFPKHAFH != null);
	}

	private void DHBHJDMFHJP()
	{
		AJOLBAIBJCI = new List<LuaBindingNew>();
		HNPDKPBBNJF.ABABFFDGNDJ(ENKEIEPIALD.transform, ECACABAAFDJ: false);
		for (int i = 0; i < Singleton<MAIACLPCDLN>.Instance.EAJLPFPLAOP; i++)
		{
			Transform transform = ((i < ENKEIEPIALD.transform.childCount) ? ENKEIEPIALD.transform.GetChild(i) : ENKEIEPIALD.GHHMGPGKEBD());
			LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
			AJOLBAIBJCI.Add(component);
		}
	}

	private void PKBKGFGNFBL()
	{
		DNPBMMEHCKO = true;
		Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.FOKGIECGNFO.TryGetValue(BJGDNCCBMCO.CHMEIGMIDOF.IHCHOJFOAAJ, out DGDAFPKHAFH);
		MDPHBEDHNFI.text = BJGDNCCBMCO.CHMEIGMIDOF.MOLMKCBPIAH.EFBNCCHMFCE;
		BALPIFAECBK.text = JPKBLHJDOAI.MEKONCAOKFG(BJGDNCCBMCO.CHMEIGMIDOF.CKDEHPPKOEB);
		INPFCDNOKNP.KJKHOEOBEPE(DGDAFPKHAFH == null);
		GFKJCDIECBK.transform.parent.KJKHOEOBEPE(DGDAFPKHAFH == null);
		NMLEDDFACCG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		EFNGIBDCLCK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (DGDAFPKHAFH != null)
		{
			EFNGIBDCLCK.transform.parent.KJKHOEOBEPE(!BJGDNCCBMCO.ANCLLGMIGPE);
			NMLEDDFACCG.transform.parent.KJKHOEOBEPE(BJGDNCCBMCO.ANCLLGMIGPE);
		}
		BGONNKLCOHL();
		INFJDNLEKBB();
		LLHJNHMIAHK();
		CDANDDCACOC(DGDAFPKHAFH?.MBKDIPHKEFF);
		EFNODPDPDBH();
	}

	private void JMBIJHPIHBI()
	{
		FFHAFGCCHHG?.Clear();
		FFHAFGCCHHG = new List<EOICOPLMKAL>(Singleton<JPNCPBHPNLA>.Instance.GNNEGBPINAA());
		FFHAFGCCHHG = (from o in FFHAFGCCHHG
			orderby o.LCDIABMMHJG ? 1 : 0, (o.NBFBMMFLOMP == FBMAHOJBHKD.NAHPBEBEEFN.Assessing) ? 1 : 0
			select o).ThenBy((EOICOPLMKAL BPHHALPPCME) => (!BLAJDEIIMBK.Contains(BPHHALPPCME.OMPKIALFHKL)) ? 1 : 0).ThenBy((EOICOPLMKAL o) => o.DDNGCNFMGGI).ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		}))
			.ToList();
	}

	[CompilerGenerated]
	private void CIKKMPPIHJM(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ == -1000001)
		{
			PKBKGFGNFBL();
		}
		DLODMMBEMDK(NGADOECMJMP: true);
	}

	[CompilerGenerated]
	private void BBDHHENPBDJ()
	{
		LAJMPGLKDLI(GNNMPHMIFFF: false);
	}

	[CompilerGenerated]
	private int EPDOPBHLCJD(EOICOPLMKAL BPHHALPPCME)
	{
		if (!BLAJDEIIMBK.Contains(BPHHALPPCME.OMPKIALFHKL))
		{
			return 1;
		}
		return 0;
	}

	private void KPGDDECJGOJ()
	{
		bool flag = KNLOEPNJDIK.GetBool(FJFJHNBDGDA);
		if (OKMIHACMKMN == null || OKMIHACMKMN.Count == 0)
		{
			if (!flag.Equals(obj: false))
			{
				KNLOEPNJDIK.ResetTrigger(POCODBPIKJM);
				KNLOEPNJDIK.SetTrigger(MCHDLFOLIFB);
			}
			KNLOEPNJDIK.SetBool(FJFJHNBDGDA, value: false);
			HFIPFIJPNDL.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (!flag.Equals(obj: true))
		{
			KNLOEPNJDIK.ResetTrigger(POCODBPIKJM);
			KNLOEPNJDIK.SetTrigger(MCHDLFOLIFB);
		}
		KNLOEPNJDIK.SetBool(FJFJHNBDGDA, value: true);
		uint num = OKMIHACMKMN.get_Item(0);
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
		if (eOICOPLMKAL == null)
		{
			LoggerHelper.Error($"UIControlRoomDispatchDialog.SetAvatar: gunCmdData is null for gunId={num}");
			return;
		}
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.CEDEKFNOHFJ(eOICOPLMKAL.GOPBIHCCKAD.CLPIBAHMDDP);
		PMJNMNCODMF.text = eOICOPLMKAL.KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE;
		string text = eOICOPLMKAL.KHPNDKKKENF.HOOFIJHBEGF.EFBNCCHMFCE;
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			LNAFNIIMFMN.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		LNAFNIIMFMN.KJKHOEOBEPE(JLDANEKNAAH: true);
		EGFMLJCFILF.text = text;
	}

	[CompilerGenerated]
	private void AHAEEDIKAMA(GameObject PJIBLJBPEAO)
	{
		FHOKAFJFIFO();
	}

	private void PCPANOLKFGF()
	{
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		component.GMBACJEEACH<GFButton>("mBtn_PreGun").ABKMCKCGHPF(() =>
		{
			LAJMPGLKDLI(GNNMPHMIFFF: false);
		});
		component.GMBACJEEACH<GFButton>("mBtn_NextGun").ABKMCKCGHPF(() =>
		{
			LAJMPGLKDLI(GNNMPHMIFFF: true);
		});
		ButtonEventTriggerListener.GMBACJEEACH(INPFCDNOKNP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FHOKAFJFIFO();
		};
		ButtonEventTriggerListener.GMBACJEEACH(GFKJCDIECBK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MNBDKJCIEPP();
		};
		ButtonEventTriggerListener.GMBACJEEACH(NMLEDDFACCG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DNPBMMEHCKO = false;
			DLODMMBEMDK(NGADOECMJMP: false);
			Singleton<MAIACLPCDLN>.Instance.GEDGNAKLDOL(new RepeatedField<uint> { BJGDNCCBMCO.CHMEIGMIDOF.IHCHOJFOAAJ }, (int ONIFPOFFDEJ) =>
			{
				PKBKGFGNFBL();
				DLODMMBEMDK(NGADOECMJMP: true);
				DNPBMMEHCKO = true;
			});
		};
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(EBKJPOHGDOK.gameObject).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(EFNGIBDCLCK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (BJGDNCCBMCO.CHMEIGMIDOF == null)
			{
				LoggerHelper.Error("mylog:取消派遣按钮不应该显示");
			}
			else
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(400048), null, (object BPHHALPPCME) =>
				{
					DLODMMBEMDK(NGADOECMJMP: false);
					Singleton<MAIACLPCDLN>.Instance.NICGFJOOBCL(BJGDNCCBMCO.CHMEIGMIDOF.IHCHOJFOAAJ, (int ONIFPOFFDEJ) =>
					{
						if (ONIFPOFFDEJ == -1000001)
						{
							PKBKGFGNFBL();
						}
						DLODMMBEMDK(NGADOECMJMP: true);
					});
				});
			}
		};
	}

	[CompilerGenerated]
	private void CBNBBDNOBKC()
	{
		DLODMMBEMDK(NGADOECMJMP: true);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		foreach (KeyValuePair<uint, DNHOGBNPAIB> item in PDKJOALEBMI)
		{
			item.Value.HCBMGOFIGLH();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PKBKGFGNFBL();
	}

	private void LLHJNHMIAHK()
	{
		IACKIGILIOH = new List<PJNPACGBAKN>();
		HNPDKPBBNJF.ABABFFDGNDJ(BHLLENKOAEK.transform, ECACABAAFDJ: false);
		for (int i = 0; i < 2; i++)
		{
			Transform transform = ((i < BHLLENKOAEK.transform.childCount) ? BHLLENKOAEK.transform.GetChild(i) : BHLLENKOAEK.GHHMGPGKEBD());
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			PJNPACGBAKN pJNPACGBAKN = new PJNPACGBAKN(transform);
			IACKIGILIOH.Add(pJNPACGBAKN);
			EOICOPLMKAL dMLAAAJAFLL = null;
			if (DGDAFPKHAFH != null && DGDAFPKHAFH.MBKDIPHKEFF != null && i < DGDAFPKHAFH.MBKDIPHKEFF.Length)
			{
				dMLAAAJAFLL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(DGDAFPKHAFH.MBKDIPHKEFF[i]);
			}
			pJNPACGBAKN.MBCDJGEMPOI(dMLAAAJAFLL);
			pJNPACGBAKN.GOFECCKNCBK(EIBDNPEOABC);
		}
	}

	[CompilerGenerated]
	internal static void JCEHIPKALNF(JHCFGJPMEPJ PCEPLLLAMKD, ScrollListChild FPOBJFHKGJI, bool IBKGIMEHCIL)
	{
		HNPDKPBBNJF.ABABFFDGNDJ(FPOBJFHKGJI.transform, ECACABAAFDJ: false);
		for (int i = 0; i < PCEPLLLAMKD.OMLJOLDNBOE.Count; i++)
		{
			Transform transform = ((i < FPOBJFHKGJI.transform.childCount) ? FPOBJFHKGJI.transform.GetChild(i) : FPOBJFHKGJI.GHHMGPGKEBD());
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(transform);
			uint num = PCEPLLLAMKD.OMLJOLDNBOE[i];
			uint iNBEPFFJIJG = PCEPLLLAMKD.DNKINNAGKKE[i];
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			mJHJCPICCOD.AGBIEHDPONB(dataById, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			mJHJCPICCOD.IKBIKOEMPNH(IBKGIMEHCIL);
		}
	}

	private void EIBDNPEOABC()
	{
		if (DGDAFPKHAFH != null)
		{
			return;
		}
		BOMLECMDMML.APOELBJJICI aPOELBJJICI = new BOMLECMDMML.APOELBJJICI();
		aPOELBJJICI.GJGNLALBAMG = BJGDNCCBMCO;
		aPOELBJJICI.EDDADHMIKGP = FFHAFGCCHHG;
		aPOELBJJICI.JOEGGCHHPEL = OKMIHACMKMN;
		aPOELBJJICI.KKPHKPOLBJK = BLAJDEIIMBK;
		aPOELBJJICI.GDIFOGEPNHI = (List<uint> JPFCMHEDDEJ) =>
		{
			bool hLPFJPCBPAF = HLPFJPCBPAF;
			CDANDDCACOC(JPFCMHEDDEJ);
			if (!hLPFJPCBPAF.Equals(HLPFJPCBPAF) && HLPFJPCBPAF)
			{
				GIOKECLMCCG.Play();
			}
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomDispatchSelectChrDialog, aPOELBJJICI);
	}

	public JECAOIAKGOH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		DMJKNAANJHM dMJKNAANJHM = BLBAOLKJKLI.CEGOMBCLFEM as DMJKNAANJHM;
		BJGDNCCBMCO = dMJKNAANJHM.GJGNLALBAMG;
	}

	public static JHCFGJPMEPJ FDPCJHBIHGL(JHCFGJPMEPJ JLLCLAIJBLO, MapField<uint, uint> NFHLFNJAIIO)
	{
		JHCFGJPMEPJ jHCFGJPMEPJ = new JHCFGJPMEPJ(JLLCLAIJBLO);
		foreach (KeyValuePair<uint, uint> item in NFHLFNJAIIO)
		{
			uint key = item.Key;
			uint value = item.Value;
			int num = -1;
			for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
			{
				if (jHCFGJPMEPJ.OMLJOLDNBOE[i] == key)
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				jHCFGJPMEPJ.OMLJOLDNBOE.Add(key);
				jHCFGJPMEPJ.DNKINNAGKKE.Add(value);
			}
			else
			{
				jHCFGJPMEPJ.DNKINNAGKKE[num] += value;
			}
		}
		return jHCFGJPMEPJ;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		LHHNLIMKJJO();
	}

	private void INFJDNLEKBB()
	{
		PDKJOALEBMI = new Dictionary<uint, DNHOGBNPAIB>();
		BLAJDEIIMBK?.Clear();
		BLAJDEIIMBK = new List<uint>();
		HNPDKPBBNJF.ABABFFDGNDJ(KAJIADBBMCL.transform, ECACABAAFDJ: false);
		RepeatedField<uint> repeatedField = BJGDNCCBMCO.CHMEIGMIDOF.AFGENGNGGDF;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			Transform transform = ((i < KAJIADBBMCL.transform.childCount) ? KAJIADBBMCL.transform.GetChild(i) : KAJIADBBMCL.GHHMGPGKEBD());
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			uint num = repeatedField[i];
			DNHOGBNPAIB dNHOGBNPAIB = new DNHOGBNPAIB(transform, num);
			PDKJOALEBMI.Add(num, dNHOGBNPAIB);
			BLAJDEIIMBK.AddRange(dNHOGBNPAIB.GBKKCIIIALI.MJBCLIGOCKL);
		}
		JMBIJHPIHBI();
	}

	[CompilerGenerated]
	private void FGPBHBLAKNP(int ONIFPOFFDEJ)
	{
		PKBKGFGNFBL();
		DLODMMBEMDK(NGADOECMJMP: true);
		DNPBMMEHCKO = true;
	}

	[CompilerGenerated]
	private void PGGDIBNLKJK()
	{
		LAJMPGLKDLI(GNNMPHMIFFF: true);
	}

	private void LAJMPGLKDLI(bool GNNMPHMIFFF)
	{
		GJGNLALBAMG iMBDBDFDNLH = Singleton<MAIACLPCDLN>.Instance.CGMAHPNAMGK(BJGDNCCBMCO, GNNMPHMIFFF);
		BJGDNCCBMCO = iMBDBDFDNLH;
		PKBKGFGNFBL();
		if (GNNMPHMIFFF)
		{
			KNLOEPNJDIK.ResetTrigger(POCODBPIKJM);
			KNLOEPNJDIK.SetTrigger(MCHDLFOLIFB);
		}
		else
		{
			KNLOEPNJDIK.ResetTrigger(MCHDLFOLIFB);
			KNLOEPNJDIK.SetTrigger(POCODBPIKJM);
		}
	}

	private void CDANDDCACOC(RepeatedField<uint> EGEPAPIPAOE)
	{
		List<uint> list = new List<uint>();
		if (EGEPAPIPAOE != null)
		{
			foreach (uint item in EGEPAPIPAOE)
			{
				list.Add(item);
			}
		}
		CDANDDCACOC(list);
	}

	[CompilerGenerated]
	private void GGEEBDOGEHG(GameObject PJIBLJBPEAO)
	{
		MNBDKJCIEPP();
	}

	private void BGONNKLCOHL()
	{
		JHCFGJPMEPJ jLLCLAIJBLO = new JHCFGJPMEPJ(BJGDNCCBMCO.CHMEIGMIDOF.INIJCFJPPFG);
		MapField<uint, uint> nFHLFNJAIIO = Singleton<MAIACLPCDLN>.Instance.AEEJHNPJICI.BPGLKMJMMJL;
		JCEHIPKALNF(FDPCJHBIHGL(jLLCLAIJBLO, nFHLFNJAIIO), NMBANBCOOHE, IBKGIMEHCIL: false);
		JHCFGJPMEPJ jLLCLAIJBLO2 = new JHCFGJPMEPJ(BJGDNCCBMCO.CHMEIGMIDOF.MHCMBJDGLPF);
		MapField<uint, uint> nFHLFNJAIIO2 = Singleton<MAIACLPCDLN>.Instance.AEEJHNPJICI.KOGMLIGIJCJ;
		JCEHIPKALNF(FDPCJHBIHGL(jLLCLAIJBLO2, nFHLFNJAIIO2), GEJEIEDFANM, IBKGIMEHCIL: true);
	}

	private void FHOKAFJFIFO()
	{
		OKMIHACMKMN.Clear();
		BAJBJFAAOHH.Clear();
		foreach (EOICOPLMKAL item in FFHAFGCCHHG)
		{
			if (OKMIHACMKMN.Count >= 2)
			{
				break;
			}
			if (item.NBFBMMFLOMP == FBMAHOJBHKD.NAHPBEBEEFN.Assessed && BJGDNCCBMCO.CHMEIGMIDOF.AFGENGNGGDF.Contains(item.DDNGCNFMGGI) && !item.LCDIABMMHJG && !BAJBJFAAOHH.Contains(item.DDNGCNFMGGI))
			{
				OKMIHACMKMN.Add(item.OMPKIALFHKL);
				BAJBJFAAOHH.Add(item.DDNGCNFMGGI);
			}
		}
		if (OKMIHACMKMN.Count < 2)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400035));
		}
		else
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(400034));
		}
		bool hLPFJPCBPAF = HLPFJPCBPAF;
		CDANDDCACOC(OKMIHACMKMN);
		if (!hLPFJPCBPAF.Equals(HLPFJPCBPAF) && HLPFJPCBPAF)
		{
			GIOKECLMCCG.Play();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		DHBHJDMFHJP();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		PMJNMNCODMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AvatarName");
		EGFMLJCFILF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des_2");
		PNKIBPJNPPM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Avatar");
		INPFCDNOKNP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Auto");
		GFKJCDIECBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStart");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		PFBABGBJCEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpArrow");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		BHLLENKOAEK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList_1");
		NMBANBCOOHE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList_2");
		GEJEIEDFANM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList_3");
		ENKEIEPIALD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpProgress");
		MBEOPBHMADK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_KindItem");
		ADGPHNLBEJA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ProgressItem");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		MBDILMMLNHD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		HFIPFIJPNDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Avatar");
		LNAFNIIMFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextDialog");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JJIEAGBJGAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RemainingTime");
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BGClose");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GIOKECLMCCG = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_Finished");
	}

	private void CDANDDCACOC(List<uint> EGEPAPIPAOE)
	{
		OKMIHACMKMN = new List<uint>(EGEPAPIPAOE);
		BAJBJFAAOHH = new List<uint>();
		HLPFJPCBPAF = true;
		foreach (KeyValuePair<uint, DNHOGBNPAIB> item in PDKJOALEBMI)
		{
			DNHOGBNPAIB value = item.Value;
			value.CDANDDCACOC(EGEPAPIPAOE);
			HLPFJPCBPAF &= value.ANCLLGMIGPE;
		}
		GMJGMENDLDL.KJKHOEOBEPE(HLPFJPCBPAF);
		DLKGNKNFGEA.KJKHOEOBEPE(!HLPFJPCBPAF);
		foreach (PJNPACGBAKN item2 in IACKIGILIOH)
		{
			item2.MBCDJGEMPOI(null);
			item2.EGIIBBHLJFA(DOPNDNCHIAB: true);
		}
		for (int i = 0; i < EGEPAPIPAOE.Count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(EGEPAPIPAOE.get_Item(i));
			if (eOICOPLMKAL == null)
			{
				LoggerHelper.Error($"UIControlRoomDispatchDialog.SetGuns: gunCmdData is null for gunId={EGEPAPIPAOE.get_Item(i)}");
				continue;
			}
			IACKIGILIOH.get_Item(i).MBCDJGEMPOI(eOICOPLMKAL);
			MMDDCGIIIPI mMDDCGIIIPI = eOICOPLMKAL.GBKKCIIIALI;
			Sprite jNBEAMCADBB = APCFNMEIDEM.AHPLGKIEBKA("ControlRoom", mMDDCGIIIPI.HJANMMINPGN + "_B");
			bool flag = eOICOPLMKAL.NBFBMMFLOMP == FBMAHOJBHKD.NAHPBEBEEFN.Assessed;
			bool aMCINFDGPOO = PDKJOALEBMI.ContainsKey(eOICOPLMKAL.DDNGCNFMGGI);
			IACKIGILIOH.get_Item(i).NBCJLCOLAGM(!flag, aMCINFDGPOO, jNBEAMCADBB);
			IACKIGILIOH.get_Item(i).HPNKAIJKCGL(HAGLNLAFGNA: false);
			IACKIGILIOH.get_Item(i).EGIIBBHLJFA(DGDAFPKHAFH == null);
			BAJBJFAAOHH.Add(eOICOPLMKAL.DDNGCNFMGGI);
		}
		KPGDDECJGOJ();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void EFNODPDPDBH()
	{
		for (int i = 0; i < AJOLBAIBJCI.Count; i++)
		{
			LuaBindingNew luaBindingNew = AJOLBAIBJCI.get_Item(i);
			luaBindingNew.KJKHOEOBEPE(JLDANEKNAAH: true);
			luaBindingNew.GMBACJEEACH<Transform>("mTrans_ImgCurrent").transform.KJKHOEOBEPE(i == BJGDNCCBMCO.JGHOMMNALCB);
		}
	}

	private void MNBDKJCIEPP()
	{
		if (Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.FOKGIECGNFO.Count == LKPKEOCIFAI.BJMMMPMHJKI.HKFDBADMANB)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400021));
			return;
		}
		if (OKMIHACMKMN == null || OKMIHACMKMN.Count < BJGDNCCBMCO.CHMEIGMIDOF.GGJLKLIECAM)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400036));
			return;
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<MAIACLPCDLN>.Instance.JHFGPIKHCJD(BJGDNCCBMCO.CHMEIGMIDOF.IHCHOJFOAAJ, OKMIHACMKMN, (int ONIFPOFFDEJ) =>
		{
			if (ONIFPOFFDEJ == -1000001)
			{
				PKBKGFGNFBL();
				KHKGLKPGKBJ.MGPIDFNAHJN lCHDHKPOFMB = new KHKGLKPGKBJ.MGPIDFNAHJN
				{
					DPNKEELNENO = HOMJKCMHFCE.OEFJKLGKDEC(400047),
					FLENMJFHPKK = () =>
					{
						DLODMMBEMDK(NGADOECMJMP: true);
					}
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomAssessTipsDialog, lCHDHKPOFMB);
			}
			else
			{
				DLODMMBEMDK(NGADOECMJMP: true);
			}
		});
	}
}
