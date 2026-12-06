using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;
using ProtoCsmsg;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GEPAPMGJOHF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class KGFLMDNOKNP
	{
		public GEPAPMGJOHF _003C_003E4__this;

		public Action callback;

		internal void FHIOKKIKCBN()
		{
			callback?.Invoke();
		}

		internal void GAOOPNFJFHG(float value)
		{
			_003C_003E4__this.PAKMKIAJCOH.alpha = value;
		}

		internal float FEGIOOANKNA()
		{
			return _003C_003E4__this.PAKMKIAJCOH.alpha;
		}

		public KGFLMDNOKNP()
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
	private sealed class EAIJHEGDFIK
	{
		public GEPAPMGJOHF _003C_003E4__this;

		public uint tempLoveLevel;

		internal void CPNOEBCDBBO(object x)
		{
			_003C_003E4__this.ALECGJNLLNK.text = $"0{tempLoveLevel}";
		}

		public EAIJHEGDFIK()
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
	private sealed class JONHEBCFHHF
	{
		public MJHJCPICCOD item;

		public GEPAPMGJOHF _003C_003E4__this;

		public KeyValuePair<uint, int> data;

		internal void BICOMKGPMGH()
		{
			if (item.FMBHABKBHNA())
			{
				return;
			}
			if (_003C_003E4__this.ALGBDPDHMAF >= 1f)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(300046));
				return;
			}
			if (_003C_003E4__this.MNHJHPIOMFH.ContainsKey(data.Key))
			{
				if (_003C_003E4__this.MNHJHPIOMFH[data.Key] < data.Value)
				{
					_003C_003E4__this.MNHJHPIOMFH[data.Key]++;
					item.DAMHKOBHHGM(_003C_003E4__this.MNHJHPIOMFH[data.Key], data.Value);
				}
			}
			else
			{
				_003C_003E4__this.MNHJHPIOMFH[data.Key] = 1u;
				item.DAMHKOBHHGM(1u, data.Value);
			}
			item.KKHAKPAOKLN(JMIBAFKJDJF: true);
			_003C_003E4__this.IJKGHACDMJA();
		}

		public JONHEBCFHHF()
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
	private sealed class PKNLKKNHEDC
	{
		public GEPAPMGJOHF _003C_003E4__this;

		public MJHJCPICCOD item;

		public KeyValuePair<uint, int> data;

		public PKNLKKNHEDC()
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

		internal void CJKLDLPECAI()
		{
			if (_003C_003E4__this.MNHJHPIOMFH.ContainsKey(data.Key))
			{
				if (_003C_003E4__this.MNHJHPIOMFH[data.Key] > 1)
				{
					_003C_003E4__this.MNHJHPIOMFH[data.Key]--;
					item.DAMHKOBHHGM(_003C_003E4__this.MNHJHPIOMFH[data.Key], data.Value);
				}
				else
				{
					_003C_003E4__this.MNHJHPIOMFH.Remove(data.Key);
					item.KKHAKPAOKLN(JMIBAFKJDJF: false);
					item.DAMHKOBHHGM(0u, data.Value);
				}
				_003C_003E4__this.IJKGHACDMJA();
			}
		}

		internal void AHIEGCFHDNG(GameObject go, PointerEventData eventData, int numDeltaSpeed)
		{
			if (_003C_003E4__this.MNHJHPIOMFH.ContainsKey(data.Key))
			{
				if (_003C_003E4__this.MNHJHPIOMFH[data.Key] >= numDeltaSpeed)
				{
					_003C_003E4__this.MNHJHPIOMFH[data.Key] = (uint)Math.Max(0L, _003C_003E4__this.MNHJHPIOMFH[data.Key] - numDeltaSpeed);
					_003C_003E4__this.IJKGHACDMJA();
					item.DAMHKOBHHGM(_003C_003E4__this.MNHJHPIOMFH[data.Key], data.Value);
				}
				else
				{
					_003C_003E4__this.MNHJHPIOMFH.Remove(data.Key);
					item.KKHAKPAOKLN(JMIBAFKJDJF: false);
					_003C_003E4__this.IJKGHACDMJA();
					item.DAMHKOBHHGM(0u, data.Value);
				}
			}
		}

		internal void AICAOJJKGKH(GameObject go, PointerEventData eventdata)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		}

		internal void PFJAHABCOIL(GameObject go, PointerEventData eventData, int numDeltaSpeed)
		{
			if (!(_003C_003E4__this.ALGBDPDHMAF >= 1f))
			{
				item.KKHAKPAOKLN(JMIBAFKJDJF: true);
				uint num = (uint)Math.Min(numDeltaSpeed, data.Value);
				if (!_003C_003E4__this.MNHJHPIOMFH.ContainsKey(data.Key))
				{
					_003C_003E4__this.MNHJHPIOMFH.Add(data.Key, 0u);
					item.DAMHKOBHHGM(num, data.Value);
				}
				else if (_003C_003E4__this.MNHJHPIOMFH[data.Key] >= data.Value)
				{
					_003C_003E4__this.MNHJHPIOMFH[data.Key] = (uint)data.Value;
					return;
				}
				_003C_003E4__this.MNHJHPIOMFH[data.Key] = (uint)Math.Min(_003C_003E4__this.MNHJHPIOMFH[data.Key] + num, data.Value);
				long num2 = ((Singleton<CBKFICBBIIB>.Instance.LNPOPBEFFDP != 0 && Singleton<CBKFICBBIIB>.Instance.FEFEDPMMKCH == _003C_003E4__this.EPKCNLCKBAA.OMPKIALFHKL) ? Singleton<CBKFICBBIIB>.Instance.ABPLBJCBFAJ : _003C_003E4__this.EPKCNLCKBAA.GNJKHHNHNDO.KEBPCGHDCNO);
				HIDAINNGJCG dataById = LKPKEOCIFAI.CNACEGOHHBG.GetDataById(data.Key);
				double val = Math.Ceiling(Math.Max(0.0, 1.0 * (double)_003C_003E4__this.GBABMABCIOM.EGNKMFPPLDL - (double)num2) / (1.0 * (double)dataById.EGNKMFPPLDL));
				_003C_003E4__this.MNHJHPIOMFH[data.Key] = (uint)Math.Min(_003C_003E4__this.MNHJHPIOMFH[data.Key], val);
				_003C_003E4__this.IJKGHACDMJA();
				item.DAMHKOBHHGM(_003C_003E4__this.MNHJHPIOMFH[data.Key], data.Value);
			}
		}

		internal void CAMMCDMEFKN(GameObject go, PointerEventData eventData)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		}

		internal void MMJBONFIBPB(GameObject go, PointerEventData eventdata)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		}

		internal void LCAAPFHEELF(GameObject go, PointerEventData eventdata)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		}
	}

	private NLLOAOELOLN IEMGPEGAELI;

	private List<KeyValuePair<uint, int>> IJLKAHFLKHJ;

	private EOICOPLMKAL EPKCNLCKBAA;

	private MapField<uint, uint> MNHJHPIOMFH = new MapField<uint, uint>();

	private EBOKHIFNPPP GBABMABCIOM;

	private float ALGBDPDHMAF;

	private List<MJHJCPICCOD> NMADCNHILHG = new List<MJHJCPICCOD>();

	private bool GNIEMKPBEBA;

	private LECNNBLJJMF KDMKGKOMNGF;

	private bool AOLPHBJAMHO;

	private float NCHMHKEICNC;

	public float JDJFCFCFING;

	private AJKNCHEJGEA ACCDNPGIPBA;

	private float CCNDAJHFDPH;

	private bool ABJPKINKIAF;

	private float HAKHMKADMOO = 0.01f;

	private AJKNCHEJGEA PEMEMDGMFNH;

	private Action LBMGENDDBAI;

	private int PMHPEMGHDOJ;

	private float BALGGKCLLOI;

	private Action IMDKKKAALGF;

	private bool EGEOGAPBBNG;

	private bool BOMGKNHPOEH;

	private AJKNCHEJGEA DMCBJAJHNKC;

	private bool AODHLDHKILD;

	private bool LKFDLGMOBJL;

	private AJKNCHEJGEA PBKCMGOKPJN;

	private uint OCIBFIFJCNO;

	private AJKNCHEJGEA PDCNGOAHDLD;

	private string[] ELNOGLLLELK = new string[3] { "Dorm/Icon_DormArchivesCenter_Story", "Dorm/Icon_DormArchivesCenter_Remember", "Dorm/Icon_DormArchivesCenter_Audio" };

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private GFButton AFEODGDFMED;

	private Text KKCAKFGEILN;

	private GFButton NFDNEGGGONC;

	private Text ALECGJNLLNK;

	private SmoothMask FBNIAJKBNIL;

	private SmoothMask FDFENBKFLKN;

	private Text PGNJGOFEKHH;

	private Text IKMIHKKMLFG;

	private GFButton IEJLLEMLGBL;

	private Button CDMHCAJBMCM;

	private SuperGridScrollerController IGBLNABFKPG;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform OBOEPKHJEBJ;

	private GFButton EKLHLCICAGO;

	private RectTransform LFGPHLFKBDN;

	private RectTransform HIMAOOCEEGI;

	private Text EPCMBLPKIEN;

	private Text CACFOENHGOB;

	private Text MNNCEGFBCDB;

	private Text GELHFCNDIFB;

	private RectTransform MCLHOMGAGEK;

	private ScrollListChild ECPCOGMFEPE;

	private GFButton BLBFNBOAPIC;

	private Text MIAIMHOFENJ;

	private Button EOEFCKDNDBN;

	private RectTransform MDFIJJNGHLI;

	private RectTransform EJGGFKJKHPB;

	private RectTransform FDFIJELPFCN;

	private GFButton MEEOOJNKHAI;

	private Text FLFOJBALKPN;

	private RectTransform HDNOCBKKKCH;

	private Image FGAHPKJEGNF;

	private RectTransform NHBCEOLONAF;

	private Animator KNLOEPNJDIK;

	private Animator BAGAMJFKPPF;

	private ScrollRect EMEFIJFHKEM;

	private Animator FIMIEBDIMHJ;

	private RectTransform BNMPJJOHGOG;

	private RectTransform KKJIBJOEPIH;

	private AutoScrollFade DGCBHFJCAIB;

	private Text DCLHIBHKHKB;

	private RectTransform NCHBMDOMGEG;

	private RectTransform CCKFJGIIOPC;

	private RectTransform DKKDPLICCIA;

	private RectTransform ALNGOPFLMAD;

	private Animation IMJLAEFPMAB;

	private GFButton BLLEKMGFBIM;

	private RectTransform IJIPDFLJPKI;

	private GFButton GLIKJEEEFHH;

	private RectTransform JNMLCKBNKGB;

	private RectTransform CIMGBFAABDH;

	private RectTransform AABOGEEAJEF;

	private RectTransform HAEGLHJDGDA;

	private RectTransform HJEECEDOOMI;

	private RectTransform ILFIDEDLKPI;

	private RectTransform BHEDFEMIEJN;

	private HIDInputBindPage MKADPBIMGGE;

	private Image IOOFCPOJJLG;

	private CanvasGroup PAKMKIAJCOH;

	private ScrollListChild CLLEPEPAIFO;

	protected override float JOAAKFCOFED()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Unknown opcode: 0xAA*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void KPLJEFKLCHA()
	{
		if (IEMGPEGAELI == null)
		{
			IEMGPEGAELI = new NLLOAOELOLN(CLLEPEPAIFO.GHHMGPGKEBD());
		}
		IEMGPEGAELI.JMLBIHFIGJC();
		IEMGPEGAELI.JMKDJIDEIFL(HDLCPDJDIEG: false);
	}

	public void PMOLCIHHPJO()
	{
		if (Singleton<CBKFICBBIIB>.Instance.JLMNIBHEDFF == EPKCNLCKBAA.OMPKIALFHKL)
		{
			Singleton<CBKFICBBIIB>.Instance.JLMNIBHEDFF = 0u;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormLoveUpDialog, LBMGENDDBAI);
			return;
		}
		AOLPHBJAMHO = false;
		JOMPLHOIDNC();
		PNIIJHGEIMA();
		IJKGHACDMJA();
	}

	public void LMJOPKHDGEF()
	{
		if (EPKCNLCKBAA != null && EPKCNLCKBAA.GNJKHHNHNDO != null)
		{
			EGEOGAPBBNG = false;
			int num = Singleton<CBKFICBBIIB>.Instance.JMHBABDFIPA();
			BAGAMJFKPPF.SetInteger("Switch", num);
			switch (num)
			{
			case 0:
				FGAHPKJEGNF.sprite = APCFNMEIDEM.AHPLGKIEBKA("Dorm", "Icon_DormVow_1");
				break;
			case 1:
				FGAHPKJEGNF.sprite = APCFNMEIDEM.AHPLGKIEBKA("Dorm", "Icon_DormVow_2");
				break;
			default:
				FGAHPKJEGNF.sprite = APCFNMEIDEM.AHPLGKIEBKA("Dorm", "Icon_DormVow_3");
				break;
			}
			NCHBMDOMGEG.gameObject.SetActive(EPKCNLCKBAA.GNJKHHNHNDO.HJHIMCMNHJD);
			ALNGOPFLMAD.gameObject.SetActive(!EPKCNLCKBAA.GNJKHHNHNDO.HJHIMCMNHJD);
			if (EPKCNLCKBAA.GNJKHHNHNDO.HJHIMCMNHJD)
			{
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(300028);
			}
			else
			{
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(300027);
			}
		}
	}

	public void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xA8*/;
	}

	public GEPAPMGJOHF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		if (Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME)
		{
			BOMGKNHPOEH = true;
			Singleton<FBMILMFLJFI>.Instance.PMGKAGLNBOP().FCHGPGONDMM(HAMJCPFIONN: false);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.3f, null, Ease.Linear, Singleton<CBKFICBBIIB>.Instance.DFAPHOHCEJD);
			Singleton<CBKFICBBIIB>.Instance.DFAPHOHCEJD = true;
		}
		else
		{
			BOMGKNHPOEH = false;
		}
	}

	[CompilerGenerated]
	private void LOCBJLDBDDD(object BPNAMLNEDMJ)
	{
		if (KNLOEPNJDIK.enabled)
		{
			ILHNFGAMHIB();
			KNLOEPNJDIK.SetTrigger("GrpLoveUp_FadeIn");
			NMDBPCKLKAE();
		}
	}

	public void HGOHECHPDNE()
	{
		Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
		MLLNNPOCEDM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		GBCJFEMEKNH();
	}

	private void CPJDGIFPGJF()
	{
		if (ACCDNPGIPBA != null)
		{
			ACCDNPGIPBA.OFCHJEBIIKP();
			ACCDNPGIPBA = null;
		}
	}

	public void AMGACCNMNKK()
	{
		IEMGPEGAELI?.JMKDJIDEIFL(HDLCPDJDIEG: false);
		ADCMHIKNFII();
		LMJOPKHDGEF();
		LBCCEJJHPBL();
		GBCJFEMEKNH();
		if (Singleton<CBKFICBBIIB>.Instance.JLMNIBHEDFF != EPKCNLCKBAA.OMPKIALFHKL)
		{
			return;
		}
		float pBJNMIALFIJ = 0.35f;
		PBKCMGOKPJN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object BPHHALPPCME) =>
		{
			if (Singleton<CBKFICBBIIB>.Instance.JLMNIBHEDFF == EPKCNLCKBAA.OMPKIALFHKL)
			{
				Singleton<CBKFICBBIIB>.Instance.JLMNIBHEDFF = 0u;
				Singleton<CBKFICBBIIB>.Instance.ICHBEEFDBBP();
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormLoveUpDialog);
			}
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		if (Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF || BOMGKNHPOEH)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object callBack) =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f, () =>
				{
				}, Ease.InOutSine);
			});
		}
	}

	public void LGFOEJJBNFN()
	{
		if (DMCBJAJHNKC != null)
		{
			DMCBJAJHNKC.OFCHJEBIIKP();
			DMCBJAJHNKC = null;
		}
	}

	private void JOMPLHOIDNC()
	{
		EPKCNLCKBAA = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		KKCAKFGEILN.text = JPKBLHJDOAI.MEKONCAOKFG(EPKCNLCKBAA.FFHKAFDGNAD.LOFOELMBDBM);
		if (EPKCNLCKBAA == null || EPKCNLCKBAA.GNJKHHNHNDO == null)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormGiftPanel);
			return;
		}
		GBABMABCIOM = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP);
		if ((EPKCNLCKBAA.GNJKHHNHNDO != null && EPKCNLCKBAA.GNJKHHNHNDO.AOOEAKNIMKB != 0) || (Singleton<CBKFICBBIIB>.Instance.LNPOPBEFFDP != 0 && Singleton<CBKFICBBIIB>.Instance.FEFEDPMMKCH == EPKCNLCKBAA.OMPKIALFHKL))
		{
			BMKJMFPHFMK();
		}
		else
		{
			NJJMKGHCMLO();
		}
		LMJOPKHDGEF();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		LoungeHelper.ILNFNOGCAIG(LKFDLGMOBJL);
		Singleton<CBKFICBBIIB>.Instance.OKNJGAMIAAF = true;
		for (int i = 0; i < NMADCNHILHG.Count; i++)
		{
			NMADCNHILHG.get_Item(i).MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
		MNHJHPIOMFH.Clear();
		AOLPHBJAMHO = false;
		EGEOGAPBBNG = false;
		CPJDGIFPGJF();
		ILHNFGAMHIB();
		LGFOEJJBNFN();
		GBCJFEMEKNH();
		if (PDCNGOAHDLD != null)
		{
			PDCNGOAHDLD.OFCHJEBIIKP();
			PDCNGOAHDLD = null;
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(3000u, LBCCEJJHPBL);
		if (Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF)
		{
			Singleton<FBMILMFLJFI>.Instance.PKNMDDKMCLH().IEHELNOGDLE(Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM);
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: true);
			Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = false;
		}
		if (AODHLDHKILD)
		{
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: true);
		}
		else if (BOMGKNHPOEH)
		{
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
		}
		if (LobbyHelper.CPNLJKGNMAK() && BOMGKNHPOEH)
		{
			EFBEJOEMLPE eFBEJOEMLPE = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<EFBEJOEMLPE>();
			if (eFBEJOEMLPE != null)
			{
				Singleton<FBMILMFLJFI>.Instance.FANDBEMGLCM(eFBEJOEMLPE);
			}
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		Singleton<CBKFICBBIIB>.Instance.OKNJGAMIAAF = false;
		IEMGPEGAELI.PAKDFLPCMOL();
		if (Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM != null && Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.EOICOPLMKAL.OMPKIALFHKL != EPKCNLCKBAA.OMPKIALFHKL)
		{
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
			Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(EPKCNLCKBAA.OMPKIALFHKL);
			Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(EPKCNLCKBAA.OMPKIALFHKL, (PAKFDMOIIFN JJKNCOLEFOO) =>
			{
				ADCMHIKNFII();
				Singleton<EEDEOLNDCFF>.Instance.JDBNGLNILAF(GNPEIJIEMJM: false);
			});
			Singleton<CBKFICBBIIB>.Instance.EIIDELNOANF();
			LoungeHelper.OKCIGDAPKMO.CameraObj.BKJOMOAMDFM();
			LoungeHelper.OKCIGDAPKMO.CameraObj.ELCFALOJNOP();
		}
		else
		{
			PMOLCIHHPJO();
			Singleton<EEDEOLNDCFF>.Instance.JDBNGLNILAF(GNPEIJIEMJM: false);
		}
	}

	private void JPCLGLIGEPL()
	{
		CPJDGIFPGJF();
		NCHMHKEICNC += ALGBDPDHMAF * 0.05f;
		FDFENBKFLKN.FillAmount = Math.Min(NCHMHKEICNC, CCNDAJHFDPH);
		if (!(NCHMHKEICNC < CCNDAJHFDPH))
		{
			return;
		}
		ACCDNPGIPBA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.03f, (object BPNAMLNEDMJ) =>
		{
			if (NCHMHKEICNC < CCNDAJHFDPH)
			{
				NCHMHKEICNC += ALGBDPDHMAF * 0.05f;
				FDFENBKFLKN.FillAmount = Math.Min(NCHMHKEICNC, CCNDAJHFDPH);
			}
			else
			{
				FDFENBKFLKN.FillAmount = CCNDAJHFDPH;
				CPJDGIFPGJF();
			}
		}, null, -1);
	}

	private void NMDBPCKLKAE()
	{
		if (PDCNGOAHDLD != null)
		{
			PDCNGOAHDLD.OFCHJEBIIKP();
		}
		MKADPBIMGGE.ILLIIPANEOH();
		PDCNGOAHDLD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			MKADPBIMGGE.JHPBPHNNDNB();
		});
	}

	[CompilerGenerated]
	private void KGKBFCLBPIK(object BPNAMLNEDMJ)
	{
		if (NCHMHKEICNC < CCNDAJHFDPH)
		{
			NCHMHKEICNC += ALGBDPDHMAF * 0.05f;
			FDFENBKFLKN.FillAmount = Math.Min(NCHMHKEICNC, CCNDAJHFDPH);
		}
		else
		{
			FDFENBKFLKN.FillAmount = CCNDAJHFDPH;
			CPJDGIFPGJF();
		}
	}

	protected override void EOOJECNCONI(IMHOCDOPHBO MKNJOJLENFF, bool LNNJAJPDCIK)
	{
		if (LNNJAJPDCIK)
		{
			LKFDLGMOBJL = Physics.autoSimulation;
			LoungeHelper.ILNFNOGCAIG(DOPNDNCHIAB: false);
		}
	}

	[CompilerGenerated]
	private void CJMBLFDFINB(object BPHHALPPCME)
	{
		if (Singleton<CBKFICBBIIB>.Instance.JLMNIBHEDFF == EPKCNLCKBAA.OMPKIALFHKL)
		{
			Singleton<CBKFICBBIIB>.Instance.JLMNIBHEDFF = 0u;
			Singleton<CBKFICBBIIB>.Instance.ICHBEEFDBBP();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormLoveUpDialog);
		}
	}

	public void PNIIJHGEIMA()
	{
		HDNOCBKKKCH.gameObject.SetActive(Singleton<CBKFICBBIIB>.Instance.FMGEAHCJOCF(EPKCNLCKBAA));
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<CBKFICBBIIB>.Instance.OKNJGAMIAAF = false;
	}

	[CompilerGenerated]
	private void PBMECKENBGG(GameObject MDLJCPCEJCM)
	{
		if (KDMKGKOMNGF != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormChrLoveDemandDialog, KDMKGKOMNGF);
		}
	}

	[CompilerGenerated]
	private void LCMHHNIKEOJ(PAKFDMOIIFN JJKNCOLEFOO)
	{
		ADCMHIKNFII();
		Singleton<EEDEOLNDCFF>.Instance.JDBNGLNILAF(GNPEIJIEMJM: false);
	}

	public void LBCCEJJHPBL()
	{
		AOLPHBJAMHO = false;
		MNHJHPIOMFH.Clear();
		JOMPLHOIDNC();
		PNIIJHGEIMA();
		MNHJHPIOMFH.Clear();
		IJKGHACDMJA();
	}

	private void BLNADMDHGNK()
	{
		KKCAKFGEILN.text = JPKBLHJDOAI.MEKONCAOKFG(EPKCNLCKBAA.FFHKAFDGNAD.LOFOELMBDBM);
		IJKGHACDMJA();
		PNIIJHGEIMA();
	}

	public void IOGIFBNGMCF(MJHJCPICCOD OIAPNLFMIFI)
	{
		if (!(ALGBDPDHMAF >= 1f))
		{
			OIAPNLFMIFI.FNPHJKMHNCC(1);
			OIAPNLFMIFI.FODNHJGGLHD(0);
			OIAPNLFMIFI.ECLJHLHHIEH(3);
			OIAPNLFMIFI.IGLNLOMBIAG(1);
			OIAPNLFMIFI.MPCKKADMPJF();
			OIAPNLFMIFI.NLHFGFIMHHH(-1f * (float)LKPKEOCIFAI.EKOLJCJLCJM.MCNDLFKJMGI / 1000f);
			OIAPNLFMIFI.JKCLALFNJOG(1f * (float)LKPKEOCIFAI.EKOLJCJLCJM.FJJEPJCBDHE / 1000f);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		if (Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF || BOMGKNHPOEH)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
		}
		GBCJFEMEKNH();
	}

	public void ADCMHIKNFII()
	{
		EGEOGAPBBNG = false;
		if (!Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG)
		{
			if (Singleton<CBKFICBBIIB>.Instance.KCNOFKEIFLM)
			{
				Singleton<CBKFICBBIIB>.Instance.KCNOFKEIFLM = false;
				Singleton<CBKFICBBIIB>.Instance.ADCMHIKNFII = true;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormLoveRewardDialog, true);
			}
			else if (Singleton<CBKFICBBIIB>.Instance.ADCMHIKNFII)
			{
				PMOLCIHHPJO();
				Singleton<CBKFICBBIIB>.Instance.ADCMHIKNFII = false;
			}
		}
	}

	[CompilerGenerated]
	private void PBGNILLDFBN(GameObject MDLJCPCEJCM)
	{
		if (!Singleton<CBKFICBBIIB>.Instance.LIMEBACAPIC(EPKCNLCKBAA.OMPKIALFHKL))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103051));
		}
		else
		{
			if (EPKCNLCKBAA == null)
			{
				return;
			}
			if (EPKCNLCKBAA.CKFLHHDEGKC())
			{
				if (EGEOGAPBBNG)
				{
					return;
				}
				EGEOGAPBBNG = true;
				HGOHECHPDNE();
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.2f, () =>
				{
					Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = true;
					Singleton<FBMILMFLJFI>.Instance.ODCADDIBDKM((IMHOCDOPHBO s) =>
					{
						Singleton<FBMILMFLJFI>.Instance.HPGFOLDMPGP()?.NGMJEEHJKGB(HEPFKLCBIDB.IMLEBFEAGAJ.Replay);
					});
				});
			}
			else
			{
				if (Singleton<CBKFICBBIIB>.Instance.NPPHENJKDIA())
				{
					HDNOCBKKKCH.gameObject.SetActive(value: false);
					Singleton<CBKFICBBIIB>.Instance.OLPHDPFJFCM(EPKCNLCKBAA.OMPKIALFHKL, 1);
				}
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormVowRewardDialog);
			}
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		IEMGPEGAELI?.JMKDJIDEIFL(HDLCPDJDIEG: false);
		if (!ABJPKINKIAF)
		{
			ABJPKINKIAF = true;
			JOMPLHOIDNC();
		}
		LGFOEJJBNFN();
		if (LoungeHelper.OKCIGDAPKMO != null)
		{
			LoungeHelper.OKCIGDAPKMO.isDebug = false;
		}
		else
		{
			DMCBJAJHNKC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object MDLJCPCEJCM) =>
			{
				LGFOEJJBNFN();
				if (LoungeHelper.OKCIGDAPKMO != null)
				{
					LoungeHelper.OKCIGDAPKMO.isDebug = false;
				}
			});
		}
		if (Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME)
		{
			Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME = false;
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f, () =>
			{
				Singleton<FBMILMFLJFI>.Instance.PMGKAGLNBOP().FCHGPGONDMM(HAMJCPFIONN: true);
			}, Ease.InOutSine);
		}
		if (Singleton<CBKFICBBIIB>.Instance.JLMNIBHEDFF == EPKCNLCKBAA.OMPKIALFHKL || (Singleton<CBKFICBBIIB>.Instance.LNPOPBEFFDP != 0 && EPKCNLCKBAA.GNJKHHNHNDO != null && EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP != Singleton<CBKFICBBIIB>.Instance.LNPOPBEFFDP && Singleton<CBKFICBBIIB>.Instance.FEFEDPMMKCH == EPKCNLCKBAA.OMPKIALFHKL))
		{
			PMOLCIHHPJO();
		}
	}

	public void HMEDFPFPEAH()
	{
		Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: false);
		MLLNNPOCEDM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		Singleton<EEDEOLNDCFF>.Instance.JDBNGLNILAF(GNPEIJIEMJM: false);
	}

	public void GBCJFEMEKNH()
	{
		PBKCMGOKPJN?.OFCHJEBIIKP();
		PBKCMGOKPJN = null;
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(3000u, LBCCEJJHPBL);
		MLMKNPCIAIB(MHLBHAGNBMO.ModelRemoved, DMBFCHCCDFK);
		MLMKNPCIAIB(MHLBHAGNBMO.ModelChanged, PMHPNGHHMKA);
	}

	private void PAILLGAKFJB(int PAPJDGEPNMB, uint NLNIODAMACF)
	{
		GameObject gameObject;
		if (CCKFJGIIOPC.childCount > PMHPEMGHDOJ)
		{
			gameObject = CCKFJGIIOPC.GetChild(PMHPEMGHDOJ).gameObject;
		}
		else
		{
			gameObject = UnityEngine.Object.Instantiate(DKKDPLICCIA.gameObject, CCKFJGIIOPC);
			gameObject.transform.SetAsLastSibling();
		}
		gameObject.SetActive(value: true);
		Image component = gameObject.transform.Find("Img_Icon").GetComponent<Image>();
		Text component2 = gameObject.transform.Find("Text_Name").GetComponent<Text>();
		component.sprite = APCFNMEIDEM.ELMBHNGLMGJ(ELNOGLLLELK[PAPJDGEPNMB]);
		switch (PAPJDGEPNMB)
		{
		case 0:
		{
			MLIJHIJMPPP mLIJHIJMPPP = Singleton<CBKFICBBIIB>.Instance.IELFNKBFFPE(EPKCNLCKBAA.OMPKIALFHKL, NLNIODAMACF);
			if (mLIJHIJMPPP != null)
			{
				component2.text = JPKBLHJDOAI.MEKONCAOKFG(mLIJHIJMPPP.FGEANDDHBBM);
			}
			break;
		}
		case 1:
		{
			AHBNJLPOPOA aHBNJLPOPOA = Singleton<CBKFICBBIIB>.Instance.AJNCDBKJGNE(EPKCNLCKBAA.OMPKIALFHKL, NLNIODAMACF);
			if (aHBNJLPOPOA != null)
			{
				component2.text = JPKBLHJDOAI.MEKONCAOKFG(aHBNJLPOPOA.LOFOELMBDBM);
			}
			break;
		}
		default:
		{
			NPMNHFOAPPF nPMNHFOAPPF = Singleton<CBKFICBBIIB>.Instance.OHCKBOKICBP(EPKCNLCKBAA.OMPKIALFHKL, NLNIODAMACF);
			if (nPMNHFOAPPF != null)
			{
				component2.text = JPKBLHJDOAI.MEKONCAOKFG(nPMNHFOAPPF.HCOFMKGEPLK);
			}
			break;
		}
		}
		PMHPEMGHDOJ++;
	}

	private void HCPNCOKEFED()
	{
		OCIBFIFJCNO++;
		JFPNILIKICL(OLNJLCGMCGL: true);
	}

	protected override float GOHGCLHMAKJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Unknown opcode: 0xAA*/;
	}

	private void DMBFCHCCDFK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KNLOEPNJDIK.SetTrigger("Switch_Out");
		FEICKKOMCGA(MCHCBNJDIDL: true, 0.5f);
	}

	private void FEICKKOMCGA(bool MCHCBNJDIDL, float LMPKNNDBFFF, Action JJKNCOLEFOO = null)
	{
		KGFLMDNOKNP CS_0024_003C_003E8__locals5 = new KGFLMDNOKNP();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		DLODMMBEMDK(!MCHCBNJDIDL);
		IOOFCPOJJLG.raycastTarget = MCHCBNJDIDL;
		DOTween.To(() => CS_0024_003C_003E8__locals5._003C_003E4__this.PAKMKIAJCOH.alpha, (float value) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.PAKMKIAJCOH.alpha = value;
		}, MCHCBNJDIDL ? 1 : 0, LMPKNNDBFFF).SetEase(Ease.Linear).OnStepComplete(() =>
		{
			CS_0024_003C_003E8__locals5.callback?.Invoke();
		});
	}

	private void ILHNFGAMHIB()
	{
		if (PEMEMDGMFNH != null)
		{
			PEMEMDGMFNH.OFCHJEBIIKP();
			PEMEMDGMFNH = null;
		}
	}

	public void BMKJMFPHFMK()
	{
		EJGGFKJKHPB.gameObject.SetActive(value: false);
		FDFIJELPFCN.gameObject.SetActive(value: false);
		HIMAOOCEEGI.gameObject.SetActive(value: true);
		LFGPHLFKBDN.gameObject.SetActive(value: false);
		HNPDKPBBNJF.EJIOKCJNFOL(EKLHLCICAGO, JLDANEKNAAH: false);
		ILHNFGAMHIB();
		if (KNLOEPNJDIK.enabled)
		{
			KNLOEPNJDIK.SetTrigger("GrpLoveUp_FadeIn");
			NMDBPCKLKAE();
		}
		else
		{
			PEMEMDGMFNH = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.05f, (object BPNAMLNEDMJ) =>
			{
				if (KNLOEPNJDIK.enabled)
				{
					ILHNFGAMHIB();
					KNLOEPNJDIK.SetTrigger("GrpLoveUp_FadeIn");
					NMDBPCKLKAE();
				}
			}, null, -1);
		}
		uint num;
		if (Singleton<CBKFICBBIIB>.Instance.LNPOPBEFFDP != 0 && Singleton<CBKFICBBIIB>.Instance.FEFEDPMMKCH == EPKCNLCKBAA.OMPKIALFHKL)
		{
			num = Singleton<CBKFICBBIIB>.Instance.LNPOPBEFFDP + 1;
			POPAJIOIOEA dataById = LKPKEOCIFAI.ADOGMOIAHCC.GetDataById(EPKCNLCKBAA.OMPKIALFHKL);
			if (dataById != null)
			{
				for (int num2 = 0; num2 < dataById.BJHIGAPDGBP.Count; num2++)
				{
					LECNNBLJJMF dataById2 = LKPKEOCIFAI.EABKGIKFBHI.GetDataById(dataById.BJHIGAPDGBP[num2]);
					if (dataById2.KLBPMFNKIEI == Singleton<CBKFICBBIIB>.Instance.FJDOFNAHGKO)
					{
						KDMKGKOMNGF = dataById2;
						break;
					}
				}
			}
		}
		else
		{
			num = EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP + 1;
			KDMKGKOMNGF = Singleton<CBKFICBBIIB>.Instance.BFALLLAMFMO();
		}
		EBOKHIFNPPP dataById3 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(num);
		MDFIJJNGHLI.gameObject.SetActive(value: false);
		MCLHOMGAGEK.gameObject.SetActive(value: false);
		if (dataById3 == null)
		{
			return;
		}
		List<string> list = Singleton<CBKFICBBIIB>.Instance.KCILCJMKPKK(dataById3.FKHILEHKBOL);
		List<string> list2 = Singleton<CBKFICBBIIB>.Instance.KPDALLMGIGI();
		if (list.Count > 0)
		{
			EPCMBLPKIEN.text = list.get_Item(0);
			CACFOENHGOB.text = $"+{list2.get_Item(0)}";
			MDFIJJNGHLI.gameObject.SetActive(value: true);
		}
		if (list.Count > 1)
		{
			MNNCEGFBCDB.text = list.get_Item(1);
			GELHFCNDIFB.text = $"+{list2.get_Item(1)}";
			MCLHOMGAGEK.gameObject.SetActive(value: true);
		}
		BNMPJJOHGOG.gameObject.SetActive(list.Count > 0);
		if (Singleton<CBKFICBBIIB>.Instance.FHKFENKEPBG() == LKPKEOCIFAI.EKOLJCJLCJM.ODOOKNBGFJE)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(BLBFNBOAPIC, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(MEEOOJNKHAI, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(BLLEKMGFBIM, JLDANEKNAAH: true);
		}
		else if (KDMKGKOMNGF != null)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(BLBFNBOAPIC, KDMKGKOMNGF.ONGNCEJOLOF == 2);
			HNPDKPBBNJF.EJIOKCJNFOL(MEEOOJNKHAI, KDMKGKOMNGF.ONGNCEJOLOF == 1);
			HNPDKPBBNJF.EJIOKCJNFOL(BLLEKMGFBIM, JLDANEKNAAH: false);
			if (KDMKGKOMNGF.ONGNCEJOLOF == 2)
			{
				MIAIMHOFENJ.text = JPKBLHJDOAI.MEKONCAOKFG(KDMKGKOMNGF.ABLCKAODLNM);
			}
			else
			{
				FLFOJBALKPN.text = JPKBLHJDOAI.MEKONCAOKFG(KDMKGKOMNGF.ABLCKAODLNM);
			}
		}
		List<uint> list3 = Singleton<CBKFICBBIIB>.Instance.BLINFIKNOML(dataById3);
		List<uint> list4 = Singleton<CBKFICBBIIB>.Instance.FPOKJMNDGJJ();
		for (int num3 = 0; num3 < list3.Count; num3++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (NMADCNHILHG.Count > num3)
			{
				mJHJCPICCOD = NMADCNHILHG.get_Item(num3);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(ECPCOGMFEPE.GHHMGPGKEBD());
				NMADCNHILHG.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(list3.get_Item(num3)), (int)list4.get_Item(num3), 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			mJHJCPICCOD.EIMHGINGCII(JMIBAFKJDJF: true);
		}
		if (NMADCNHILHG.Count > list3.Count)
		{
			for (int num4 = list3.Count; num4 < NMADCNHILHG.Count; num4++)
			{
				NMADCNHILHG.get_Item(num4).EIMHGINGCII(JMIBAFKJDJF: false);
			}
		}
		PMHPEMGHDOJ = 0;
		if (dataById3.IHLBHNFAMGG != 0 && Singleton<CBKFICBBIIB>.Instance.IELFNKBFFPE(EPKCNLCKBAA.OMPKIALFHKL, dataById3.IHLBHNFAMGG) != null)
		{
			PAILLGAKFJB(0, dataById3.IHLBHNFAMGG);
		}
		if (dataById3.LLDNGHMDOKF != 0 && Singleton<CBKFICBBIIB>.Instance.AJNCDBKJGNE(EPKCNLCKBAA.OMPKIALFHKL, dataById3.LLDNGHMDOKF) != null)
		{
			PAILLGAKFJB(1, dataById3.LLDNGHMDOKF);
		}
		if (dataById3.CFOCGEJILOI != 0 && Singleton<CBKFICBBIIB>.Instance.OHCKBOKICBP(EPKCNLCKBAA.OMPKIALFHKL, dataById3.CFOCGEJILOI) != null)
		{
			PAILLGAKFJB(2, dataById3.CFOCGEJILOI);
		}
		if (CCKFJGIIOPC.childCount > PMHPEMGHDOJ)
		{
			for (int num5 = PMHPEMGHDOJ; num5 < CCKFJGIIOPC.childCount; num5++)
			{
				CCKFJGIIOPC.GetChild(num5).gameObject.SetActive(value: false);
			}
		}
	}

	[CompilerGenerated]
	private void HLLMNMFLONN(object MDLJCPCEJCM)
	{
		LGFOEJJBNFN();
		if (LoungeHelper.OKCIGDAPKMO != null)
		{
			LoungeHelper.OKCIGDAPKMO.isDebug = false;
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		ADCMHIKNFII();
		LMJOPKHDGEF();
		IEMGPEGAELI.BBAHFHJFANH();
	}

	public void NJJMKGHCMLO()
	{
		HIMAOOCEEGI.gameObject.SetActive(value: false);
		LFGPHLFKBDN.gameObject.SetActive(value: true);
		ILHNFGAMHIB();
		if (KNLOEPNJDIK.enabled)
		{
			KNLOEPNJDIK.SetTrigger("GrpGiftSend_FadeIn");
		}
		else
		{
			PEMEMDGMFNH = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.05f, (object BPNAMLNEDMJ) =>
			{
				if (KNLOEPNJDIK.enabled)
				{
					ILHNFGAMHIB();
					KNLOEPNJDIK.SetTrigger("GrpGiftSend_FadeIn");
				}
			}, null, -1);
		}
		IJLKAHFLKHJ = Singleton<CBKFICBBIIB>.Instance.MONLMDHPBFN(EPKCNLCKBAA);
		OBOEPKHJEBJ.gameObject.SetActive(value: false);
		EJGGFKJKHPB.gameObject.SetActive(value: false);
		FDFIJELPFCN.gameObject.SetActive(value: false);
		IGBLNABFKPG.gameObject.SetActive(value: false);
		HNPDKPBBNJF.EJIOKCJNFOL(EKLHLCICAGO, JLDANEKNAAH: false);
		NHBCEOLONAF.gameObject.SetActive(value: false);
		if (EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP >= LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL)
		{
			FDFENBKFLKN.FillAmount = 1f;
			EJGGFKJKHPB.gameObject.SetActive(value: true);
			JNMLCKBNKGB.KJKHOEOBEPE(JLDANEKNAAH: true);
			LFGPHLFKBDN.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP >= LKPKEOCIFAI.EKOLJCJLCJM.BONBNPEBLOM)
		{
			if (!Singleton<CBKFICBBIIB>.Instance.LIMEBACAPIC(EPKCNLCKBAA.OMPKIALFHKL))
			{
				FDFENBKFLKN.FillAmount = 1f;
				EJGGFKJKHPB.gameObject.SetActive(value: true);
				JNMLCKBNKGB.KJKHOEOBEPE(JLDANEKNAAH: false);
				LFGPHLFKBDN.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else if (EPKCNLCKBAA.GNJKHHNHNDO.HJHIMCMNHJD)
			{
				NHBCEOLONAF.gameObject.SetActive(value: true);
				if (IJLKAHFLKHJ.Count == 0)
				{
					OBOEPKHJEBJ.gameObject.SetActive(value: true);
					return;
				}
				if (!GNIEMKPBEBA)
				{
					GNIEMKPBEBA = true;
					IGBLNABFKPG.FNDPOPNPFMI = IMEGMNLEKDE;
					IGBLNABFKPG.PLPAJEHLGFB = IBKHNIKNMJB;
				}
				HNPDKPBBNJF.EJIOKCJNFOL(EKLHLCICAGO, IJLKAHFLKHJ.Count > 0);
				IGBLNABFKPG.gameObject.SetActive(value: true);
				if (!AOLPHBJAMHO)
				{
					AOLPHBJAMHO = true;
					DGCBHFJCAIB.enabled = true;
				}
				else
				{
					DGCBHFJCAIB.enabled = false;
				}
				IGBLNABFKPG.NDHGHLJMJKB = IJLKAHFLKHJ.Count;
				IGBLNABFKPG.CHMBEHKCGJE(0);
				IGBLNABFKPG.OOBMAFNFHCM();
			}
			else
			{
				FDFIJELPFCN.gameObject.SetActive(value: true);
			}
			return;
		}
		NHBCEOLONAF.gameObject.SetActive(value: true);
		if (IJLKAHFLKHJ.Count == 0)
		{
			OBOEPKHJEBJ.gameObject.SetActive(value: true);
			return;
		}
		if (!GNIEMKPBEBA)
		{
			GNIEMKPBEBA = true;
			IGBLNABFKPG.FNDPOPNPFMI = IMEGMNLEKDE;
			IGBLNABFKPG.PLPAJEHLGFB = IBKHNIKNMJB;
		}
		HNPDKPBBNJF.EJIOKCJNFOL(EKLHLCICAGO, IJLKAHFLKHJ.Count > 0);
		IGBLNABFKPG.gameObject.SetActive(value: true);
		if (!AOLPHBJAMHO)
		{
			AOLPHBJAMHO = true;
			DGCBHFJCAIB.enabled = true;
		}
		else
		{
			DGCBHFJCAIB.enabled = false;
		}
		IGBLNABFKPG.NDHGHLJMJKB = IJLKAHFLKHJ.Count;
		IGBLNABFKPG.CHMBEHKCGJE(0);
		IGBLNABFKPG.OOBMAFNFHCM();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GNIEMKPBEBA = false;
		AOLPHBJAMHO = false;
		EGEOGAPBBNG = false;
		ABJPKINKIAF = false;
		IKMIHKKMLFG.text = "";
		KPLJEFKLCHA();
		KJFKOMLDANH();
		BLNADMDHGNK();
		FJNHIPFPBME();
		HJOMJBKODMC();
		LBMGENDDBAI = () =>
		{
			//IL_0001: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0006: Stack underflow*/ != 6)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Unknown opcode: 0xF0*/;
		};
		IMDKKKAALGF = () =>
		{
			LECNNBLJJMF kDMKGKOMNGF = KDMKGKOMNGF;
			if (kDMKGKOMNGF != null && kDMKGKOMNGF.ONGNCEJOLOF == 2 && Singleton<CBKFICBBIIB>.Instance.DDMLJDALPEN() < 0)
			{
				KECMOMBLHJL.CJCFMJDCPML((uint)LKPKEOCIFAI.NFHGNKKDPII.EIIHEBIJDJJ, (Action LBMGENDDBAI, bool FFCKJDNJJJE) =>
				{
					Singleton<CBKFICBBIIB>.Instance.LFAFPLGDOGJ(1);
					LMJOPKHDGEF();
				});
			}
		};
		Singleton<CBKFICBBIIB>.Instance.DCFENOPGAOB(EPKCNLCKBAA.KHPNDKKKENF.IHCHOJFOAAJ);
	}

	private void HDKNJHPKAJF()
	{
		OCIBFIFJCNO--;
		if (OCIBFIFJCNO == 0)
		{
			JFPNILIKICL(OLNJLCGMCGL: false);
			OCIBFIFJCNO = 0u;
		}
	}

	[CompilerGenerated]
	private void DCGBPOLFCOO(Action LBMGENDDBAI, bool FFCKJDNJJJE)
	{
		Singleton<CBKFICBBIIB>.Instance.LFAFPLGDOGJ(1);
		LMJOPKHDGEF();
	}

	public void LBCCEJJHPBL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (Singleton<CBKFICBBIIB>.Instance.JLMNIBHEDFF == EPKCNLCKBAA.OMPKIALFHKL)
		{
			Singleton<CBKFICBBIIB>.Instance.JLMNIBHEDFF = 0u;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormLoveUpDialog, LBMGENDDBAI);
		}
		else
		{
			LBCCEJJHPBL();
		}
	}

	public void IJKGHACDMJA()
	{
		EAIJHEGDFIK CS_0024_003C_003E8__locals12 = new EAIJHEGDFIK();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		long num;
		if (Singleton<CBKFICBBIIB>.Instance.LNPOPBEFFDP != 0 && Singleton<CBKFICBBIIB>.Instance.FEFEDPMMKCH == EPKCNLCKBAA.OMPKIALFHKL)
		{
			num = Singleton<CBKFICBBIIB>.Instance.ABPLBJCBFAJ;
			CS_0024_003C_003E8__locals12.tempLoveLevel = Singleton<CBKFICBBIIB>.Instance.LNPOPBEFFDP;
		}
		else
		{
			num = EPKCNLCKBAA.GNJKHHNHNDO.KEBPCGHDCNO;
			CS_0024_003C_003E8__locals12.tempLoveLevel = EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP;
		}
		if (Singleton<CBKFICBBIIB>.Instance.MPCGILOFKPH)
		{
			Singleton<CBKFICBBIIB>.Instance.MPCGILOFKPH = false;
			ALECGJNLLNK.text = $"0{CS_0024_003C_003E8__locals12.tempLoveLevel - 1}";
			FIMIEBDIMHJ.SetTrigger("Light");
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object x) =>
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.ALECGJNLLNK.text = $"0{CS_0024_003C_003E8__locals12.tempLoveLevel}";
			});
		}
		else
		{
			ALECGJNLLNK.text = $"0{CS_0024_003C_003E8__locals12.tempLoveLevel}";
		}
		float num2 = GBABMABCIOM.KEBPCGHDCNO;
		if (num2 == 0f)
		{
			EBOKHIFNPPP dataById = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL - 1);
			if (dataById != null)
			{
				num2 = dataById.KEBPCGHDCNO;
			}
		}
		long num3 = num;
		if (CS_0024_003C_003E8__locals12.tempLoveLevel > 1 && CS_0024_003C_003E8__locals12.tempLoveLevel < LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL)
		{
			EBOKHIFNPPP dataById2 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(CS_0024_003C_003E8__locals12.tempLoveLevel - 1);
			num3 = num - dataById2.KEBPCGHDCNO;
			num2 -= (float)dataById2.KEBPCGHDCNO;
		}
		CCNDAJHFDPH = (float)num3 / num2;
		if (NCHMHKEICNC != CCNDAJHFDPH)
		{
			JDJFCFCFING = CCNDAJHFDPH - NCHMHKEICNC;
			JPCLGLIGEPL();
		}
		else
		{
			FDFENBKFLKN.FillAmount = CCNDAJHFDPH;
		}
		BALGGKCLLOI = 0f;
		if (MNHJHPIOMFH.Count > 0)
		{
			foreach (KeyValuePair<uint, uint> item in MNHJHPIOMFH)
			{
				HIDAINNGJCG dataById3 = LKPKEOCIFAI.CNACEGOHHBG.GetDataById(item.Key);
				float num4 = Singleton<CBKFICBBIIB>.Instance.HMIMAHOIEIH(EPKCNLCKBAA.OMPKIALFHKL, item.Key);
				BALGGKCLLOI += (float)dataById3.EGNKMFPPLDL * num4 * (float)item.Value;
			}
		}
		if (BALGGKCLLOI == 0f)
		{
			bool flag = Singleton<CBKFICBBIIB>.Instance.LIMEBACAPIC(EPKCNLCKBAA.OMPKIALFHKL);
			if (CS_0024_003C_003E8__locals12.tempLoveLevel >= LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF && (!flag || !EPKCNLCKBAA.GNJKHHNHNDO.HJHIMCMNHJD))
			{
				EBOKHIFNPPP dataById4 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF - 2);
				EBOKHIFNPPP dataById5 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF - 1);
				if (dataById4 != null && dataById5 != null)
				{
					uint num5 = dataById5.KEBPCGHDCNO - dataById4.KEBPCGHDCNO;
					PGNJGOFEKHH.text = $"{num5}/{num5}";
					FDFENBKFLKN.FillAmount = 1f;
				}
			}
			else if (CS_0024_003C_003E8__locals12.tempLoveLevel >= LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL)
			{
				EBOKHIFNPPP dataById6 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL - 1);
				if (dataById6 != null)
				{
					PGNJGOFEKHH.text = $"{num3}/{dataById6.KEBPCGHDCNO}";
				}
			}
			else
			{
				PGNJGOFEKHH.text = $"{num3}/{num2}";
			}
		}
		else
		{
			string arg = "<color=#EBB163>+" + Math.Round(BALGGKCLLOI) + "</color>";
			PGNJGOFEKHH.text = $"{num3}{arg}/{num2}";
		}
		ALGBDPDHMAF = CCNDAJHFDPH + BALGGKCLLOI / num2;
		FBNIAJKBNIL.FillAmount = ALGBDPDHMAF;
	}

	[CompilerGenerated]
	private void AGFDHLMDGMB(GameObject PJIBLJBPEAO)
	{
		GBCJFEMEKNH();
		HGOHECHPDNE();
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.2f, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
			Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = true;
			Singleton<FBMILMFLJFI>.Instance.ODCADDIBDKM((IMHOCDOPHBO s) =>
			{
				//IL_0001: Invalid comparison between Unknown and I4
				//IL_0008: Invalid comparison between Unknown and I4
				if ((int)/*Error near IL_0006: Stack underflow*/ != 3)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000a: Stack underflow*/ > ((/*Error near IL_0008: Stack underflow*/ == /*Error near IL_0008: Stack underflow*/) ? 1 : 0))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000f: Read out of bounds.*/;
			});
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		AFEODGDFMED = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnChrChange");
		KKCAKFGEILN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName");
		NFDNEGGGONC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Feel");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FBNIAJKBNIL = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_AddBar");
		FDFENBKFLKN = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_Bar");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		IKMIHKKMLFG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AddNum");
		IEJLLEMLGBL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Vow");
		CDMHCAJBMCM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Info");
		IGBLNABFKPG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Confirm");
		LFGPHLFKBDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GiftSend");
		HIMAOOCEEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LovelUp");
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		MNNCEGFBCDB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute1");
		GELHFCNDIFB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num3");
		MCLHOMGAGEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute2");
		ECPCOGMFEPE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content1");
		BLBFNBOAPIC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Event");
		MIAIMHOFENJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EventName");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		MDFIJJNGHLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute1");
		EJGGFKJKHPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Max");
		FDFIJELPFCN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MaxBreak");
		MEEOOJNKHAI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Event2");
		FLFOJBALKPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EventName2");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		FGAHPKJEGNF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Vow");
		NHBCEOLONAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GiftInfo");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BAGAMJFKPPF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Vow");
		EMEFIJFHKEM = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_List");
		FIMIEBDIMHJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BtnFeel");
		BNMPJJOHGOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttributeList");
		KKJIBJOEPIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChangeRedPoint");
		DGCBHFJCAIB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_Content");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		NCHBMDOMGEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Vow");
		CCKFJGIIOPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RecordList");
		DKKDPLICCIA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Record1");
		ALNGOPFLMAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Love");
		IMJLAEFPMAB = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_Bar");
		BLLEKMGFBIM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Event3");
		IJIPDFLJPKI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Event3");
		GLIKJEEEFHH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Max");
		JNMLCKBNKGB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MaxBtn");
		CIMGBFAABDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_Increase");
		AABOGEEAJEF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_Reduce");
		HAEGLHJDGDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_Inter");
		HJEECEDOOMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_GrpList");
		ILFIDEDLKPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_RewardContent");
		BHEDFEMIEJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_Confirm");
		MKADPBIMGGE = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mHIDInputBindPage_DormGiftPanel");
		IOOFCPOJJLG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBlack");
		PAKMKIAJCOH = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_ImgBlack");
		CLLEPEPAIFO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ComChrSelect");
	}

	private void CKHOCNFCGCO(MJHJCPICCOD OIAPNLFMIFI, KeyValuePair<uint, int> DMLAAAJAFLL)
	{
		PKNLKKNHEDC CS_0024_003C_003E8__locals77 = new PKNLKKNHEDC();
		CS_0024_003C_003E8__locals77._003C_003E4__this = this;
		CS_0024_003C_003E8__locals77.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals77.data = DMLAAAJAFLL;
		CS_0024_003C_003E8__locals77.item.ADCLAKLLJGA(EMEFIJFHKEM);
		CS_0024_003C_003E8__locals77.item.GIEADHDPGBM((GameObject go, PointerEventData eventData, int numDeltaSpeed) =>
		{
			if (!(CS_0024_003C_003E8__locals77._003C_003E4__this.ALGBDPDHMAF >= 1f))
			{
				CS_0024_003C_003E8__locals77.item.KKHAKPAOKLN(JMIBAFKJDJF: true);
				uint num = (uint)Math.Min(numDeltaSpeed, CS_0024_003C_003E8__locals77.data.Value);
				if (!CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH.ContainsKey(CS_0024_003C_003E8__locals77.data.Key))
				{
					CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH.Add(CS_0024_003C_003E8__locals77.data.Key, 0u);
					CS_0024_003C_003E8__locals77.item.DAMHKOBHHGM(num, CS_0024_003C_003E8__locals77.data.Value);
				}
				else if (CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key] >= CS_0024_003C_003E8__locals77.data.Value)
				{
					CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key] = (uint)CS_0024_003C_003E8__locals77.data.Value;
					return;
				}
				CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key] = (uint)Math.Min(CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key] + num, CS_0024_003C_003E8__locals77.data.Value);
				long num2 = ((Singleton<CBKFICBBIIB>.Instance.LNPOPBEFFDP != 0 && Singleton<CBKFICBBIIB>.Instance.FEFEDPMMKCH == CS_0024_003C_003E8__locals77._003C_003E4__this.EPKCNLCKBAA.OMPKIALFHKL) ? Singleton<CBKFICBBIIB>.Instance.ABPLBJCBFAJ : CS_0024_003C_003E8__locals77._003C_003E4__this.EPKCNLCKBAA.GNJKHHNHNDO.KEBPCGHDCNO);
				HIDAINNGJCG dataById = LKPKEOCIFAI.CNACEGOHHBG.GetDataById(CS_0024_003C_003E8__locals77.data.Key);
				double val = Math.Ceiling(Math.Max(0.0, 1.0 * (double)CS_0024_003C_003E8__locals77._003C_003E4__this.GBABMABCIOM.EGNKMFPPLDL - (double)num2) / (1.0 * (double)dataById.EGNKMFPPLDL));
				CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key] = (uint)Math.Min(CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key], val);
				CS_0024_003C_003E8__locals77._003C_003E4__this.IJKGHACDMJA();
				CS_0024_003C_003E8__locals77.item.DAMHKOBHHGM(CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key], CS_0024_003C_003E8__locals77.data.Value);
			}
		});
		CS_0024_003C_003E8__locals77.item.FJKEEHAEEPM((GameObject go, PointerEventData eventdata) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		}, (GameObject go, PointerEventData eventData) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		});
		CS_0024_003C_003E8__locals77.item.BHJCFLHOJKN((GameObject go, PointerEventData eventData, int numDeltaSpeed) =>
		{
			if (CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH.ContainsKey(CS_0024_003C_003E8__locals77.data.Key))
			{
				if (CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key] >= numDeltaSpeed)
				{
					CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key] = (uint)Math.Max(0L, CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key] - numDeltaSpeed);
					CS_0024_003C_003E8__locals77._003C_003E4__this.IJKGHACDMJA();
					CS_0024_003C_003E8__locals77.item.DAMHKOBHHGM(CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key], CS_0024_003C_003E8__locals77.data.Value);
				}
				else
				{
					CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH.Remove(CS_0024_003C_003E8__locals77.data.Key);
					CS_0024_003C_003E8__locals77.item.KKHAKPAOKLN(JMIBAFKJDJF: false);
					CS_0024_003C_003E8__locals77._003C_003E4__this.IJKGHACDMJA();
					CS_0024_003C_003E8__locals77.item.DAMHKOBHHGM(0u, CS_0024_003C_003E8__locals77.data.Value);
				}
			}
		});
		CS_0024_003C_003E8__locals77.item.NKIIDOOHOBB(() =>
		{
			if (CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH.ContainsKey(CS_0024_003C_003E8__locals77.data.Key))
			{
				if (CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key] > 1)
				{
					CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key]--;
					CS_0024_003C_003E8__locals77.item.DAMHKOBHHGM(CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals77.data.Key], CS_0024_003C_003E8__locals77.data.Value);
				}
				else
				{
					CS_0024_003C_003E8__locals77._003C_003E4__this.MNHJHPIOMFH.Remove(CS_0024_003C_003E8__locals77.data.Key);
					CS_0024_003C_003E8__locals77.item.KKHAKPAOKLN(JMIBAFKJDJF: false);
					CS_0024_003C_003E8__locals77.item.DAMHKOBHHGM(0u, CS_0024_003C_003E8__locals77.data.Value);
				}
				CS_0024_003C_003E8__locals77._003C_003E4__this.IJKGHACDMJA();
			}
		});
		CS_0024_003C_003E8__locals77.item.FBIEDOCDLAP((GameObject go, PointerEventData eventdata) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		}, (GameObject go, PointerEventData eventdata) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		});
	}

	private void PMHPNGHHMKA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KJFKOMLDANH();
		LBCCEJJHPBL();
		KNLOEPNJDIK.SetTrigger("Switch_In");
		FEICKKOMCGA(MCHCBNJDIDL: false, 0.5f);
	}

	[CompilerGenerated]
	private void COIMMLOBKLN(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP != -1000001)
		{
			return;
		}
		GBCJFEMEKNH();
		Singleton<EEDEOLNDCFF>.Instance.JDBNGLNILAF(GNPEIJIEMJM: true);
		HGOHECHPDNE();
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.2f, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
			Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = true;
			Singleton<FBMILMFLJFI>.Instance.ODCADDIBDKM((IMHOCDOPHBO s) =>
			{
				//IL_0001: Invalid comparison between Unknown and I4
				//IL_0008: Invalid comparison between Unknown and I4
				if ((int)/*Error near IL_0006: Stack underflow*/ != 3)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000a: Stack underflow*/ > ((/*Error near IL_0008: Stack underflow*/ == /*Error near IL_0008: Stack underflow*/) ? 1 : 0))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000f: Read out of bounds.*/;
			});
		});
	}

	[CompilerGenerated]
	private void EIOCGKDCODD(object BPHHALPPCME)
	{
		MKADPBIMGGE.JHPBPHNNDNB();
	}

	[CompilerGenerated]
	private void OADFGAHLCDL(GameObject PJIBLJBPEAO)
	{
		Singleton<CBKFICBBIIB>.Instance.GLFKIMOBKFA(EPKCNLCKBAA.OMPKIALFHKL, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				GBCJFEMEKNH();
				Singleton<EEDEOLNDCFF>.Instance.JDBNGLNILAF(GNPEIJIEMJM: true);
				HGOHECHPDNE();
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.2f, () =>
				{
					Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
					Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = true;
					Singleton<FBMILMFLJFI>.Instance.ODCADDIBDKM((IMHOCDOPHBO s) =>
					{
						//IL_0001: Invalid comparison between Unknown and I4
						//IL_0008: Invalid comparison between Unknown and I4
						if ((int)/*Error near IL_0006: Stack underflow*/ != 3)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_000a: Stack underflow*/ > ((/*Error near IL_0008: Stack underflow*/ == /*Error near IL_0008: Stack underflow*/) ? 1 : 0))
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_000f: Read out of bounds.*/;
					});
				});
			}
		});
	}

	private void FJNHIPFPBME()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			AODHLDHKILD = true;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormGiftPanel);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			HAKHMKADMOO = 0f;
			AODHLDHKILD = true;
			if (!(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is BHCPPIICEPK))
			{
				Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
			}
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		};
		AFEODGDFMED.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(CDMHCAJBMCM.gameObject).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormGiftGetDialog);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (MNHJHPIOMFH.Count == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(300047));
			}
			else
			{
				NCHMHKEICNC = FDFENBKFLKN.FillAmount;
				Singleton<CBKFICBBIIB>.Instance.FOCLEFFEIPI(EPKCNLCKBAA.OMPKIALFHKL, MNHJHPIOMFH, (int IHIJNGMLPPK) =>
				{
					if (IHIJNGMLPPK == -1000001)
					{
						object[] lCHDHKPOFMB = new object[2]
						{
							(int)Math.Round(BALGGKCLLOI),
							IMDKKKAALGF
						};
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormLoveIncreaseTipsDialog, lCHDHKPOFMB);
						MNHJHPIOMFH.Clear();
						JOMPLHOIDNC();
						IJKGHACDMJA();
						IMJLAEFPMAB.Play();
					}
				});
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(BLBFNBOAPIC.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (KDMKGKOMNGF != null)
			{
				HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(KDMKGKOMNGF.AKLDKDNDKIP);
				OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.IHCHOJFOAAJ);
				Singleton<CBKFICBBIIB>.Instance.FEFEDPMMKCH = EPKCNLCKBAA.OMPKIALFHKL;
				Singleton<CBKFICBBIIB>.Instance.LNPOPBEFFDP = EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP;
				Singleton<CBKFICBBIIB>.Instance.GPMMANACECE = EPKCNLCKBAA.GNJKHHNHNDO.HJHIMCMNHJD;
				Singleton<CBKFICBBIIB>.Instance.FJDOFNAHGKO = EPKCNLCKBAA.GNJKHHNHNDO.AOOEAKNIMKB;
				Singleton<CBKFICBBIIB>.Instance.ABPLBJCBFAJ = EPKCNLCKBAA.GNJKHHNHNDO.KEBPCGHDCNO;
				Singleton<CBKFICBBIIB>.Instance.LAECOJEMGMH = true;
				StageOther fAGMGGJEEDO = new StageOther
				{
					Together = new AKCLGDJAINA
					{
						OMPKIALFHKL = EPKCNLCKBAA.OMPKIALFHKL,
						IKFEJIEOGIP = EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP
					}
				};
				LoggerHelper.Info($"[Lounge Gift] 好感赠礼界面，开始进入战斗！ IsLoveVowBattleBack = {Singleton<CBKFICBBIIB>.Instance.LAECOJEMGMH}," + $"GunId = {EPKCNLCKBAA.OMPKIALFHKL}, LoveLevel = {EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP}");
				Singleton<FBMILMFLJFI>.Instance.LCEPIDMNNDK(dataById, hBPIDIGCCAA, fAGMGGJEEDO);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(MEEOOJNKHAI.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (KDMKGKOMNGF != null)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormChrLoveDemandDialog, KDMKGKOMNGF);
			}
		};
		if (BLLEKMGFBIM != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(BLLEKMGFBIM).onClick = (GameObject PJIBLJBPEAO) =>
			{
				Singleton<CBKFICBBIIB>.Instance.GLFKIMOBKFA(EPKCNLCKBAA.OMPKIALFHKL, (int CLPIBAHMDDP) =>
				{
					if (CLPIBAHMDDP == -1000001)
					{
						GBCJFEMEKNH();
						Singleton<EEDEOLNDCFF>.Instance.JDBNGLNILAF(GNPEIJIEMJM: true);
						HGOHECHPDNE();
						Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.2f, () =>
						{
							Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
							Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = true;
							Singleton<FBMILMFLJFI>.Instance.ODCADDIBDKM((IMHOCDOPHBO s) =>
							{
								//IL_0001: Invalid comparison between Unknown and I4
								//IL_0008: Invalid comparison between Unknown and I4
								if ((int)/*Error near IL_0006: Stack underflow*/ != 3)
								{
									/*Error: Invalid branch target*/;
								}
								if ((int)/*Error near IL_000a: Stack underflow*/ > ((/*Error near IL_0008: Stack underflow*/ == /*Error near IL_0008: Stack underflow*/) ? 1 : 0))
								{
									/*Error: Invalid branch target*/;
								}
								if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
								/*Error near IL_000f: Read out of bounds.*/;
							});
						});
					}
				});
			};
		}
		if (GLIKJEEEFHH != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(GLIKJEEEFHH).onClick = (GameObject PJIBLJBPEAO) =>
			{
				GBCJFEMEKNH();
				HGOHECHPDNE();
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.2f, () =>
				{
					Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
					Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = true;
					Singleton<FBMILMFLJFI>.Instance.ODCADDIBDKM((IMHOCDOPHBO s) =>
					{
						//IL_0001: Invalid comparison between Unknown and I4
						//IL_0008: Invalid comparison between Unknown and I4
						if ((int)/*Error near IL_0006: Stack underflow*/ != 3)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_000a: Stack underflow*/ > ((/*Error near IL_0008: Stack underflow*/ == /*Error near IL_0008: Stack underflow*/) ? 1 : 0))
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_000f: Read out of bounds.*/;
					});
				});
			};
		}
		MHCKECCEIAH.DCCGIKDBLPO(IEJLLEMLGBL.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (!Singleton<CBKFICBBIIB>.Instance.LIMEBACAPIC(EPKCNLCKBAA.OMPKIALFHKL))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103051));
			}
			else if (EPKCNLCKBAA != null)
			{
				if (EPKCNLCKBAA.CKFLHHDEGKC())
				{
					if (!EGEOGAPBBNG)
					{
						EGEOGAPBBNG = true;
						HGOHECHPDNE();
						Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.2f, () =>
						{
							Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = true;
							Singleton<FBMILMFLJFI>.Instance.ODCADDIBDKM((IMHOCDOPHBO s) =>
							{
								Singleton<FBMILMFLJFI>.Instance.HPGFOLDMPGP()?.NGMJEEHJKGB(HEPFKLCBIDB.IMLEBFEAGAJ.Replay);
							});
						});
					}
				}
				else
				{
					if (Singleton<CBKFICBBIIB>.Instance.NPPHENJKDIA())
					{
						HDNOCBKKKCH.gameObject.SetActive(value: false);
						Singleton<CBKFICBBIIB>.Instance.OLPHDPFJFCM(EPKCNLCKBAA.OMPKIALFHKL, 1);
					}
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormVowRewardDialog);
				}
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(NFDNEGGGONC.gameObject).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormLoveRewardDialog, true);
		};
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Square, HAEGLHJDGDA, OCIFBHCGKJD);
	}

	[CompilerGenerated]
	private void EPNGDONKLAF(GameObject MDLJCPCEJCM)
	{
		if (KDMKGKOMNGF != null)
		{
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(KDMKGKOMNGF.AKLDKDNDKIP);
			OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.IHCHOJFOAAJ);
			Singleton<CBKFICBBIIB>.Instance.FEFEDPMMKCH = EPKCNLCKBAA.OMPKIALFHKL;
			Singleton<CBKFICBBIIB>.Instance.LNPOPBEFFDP = EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP;
			Singleton<CBKFICBBIIB>.Instance.GPMMANACECE = EPKCNLCKBAA.GNJKHHNHNDO.HJHIMCMNHJD;
			Singleton<CBKFICBBIIB>.Instance.FJDOFNAHGKO = EPKCNLCKBAA.GNJKHHNHNDO.AOOEAKNIMKB;
			Singleton<CBKFICBBIIB>.Instance.ABPLBJCBFAJ = EPKCNLCKBAA.GNJKHHNHNDO.KEBPCGHDCNO;
			Singleton<CBKFICBBIIB>.Instance.LAECOJEMGMH = true;
			StageOther fAGMGGJEEDO = new StageOther
			{
				Together = new AKCLGDJAINA
				{
					OMPKIALFHKL = EPKCNLCKBAA.OMPKIALFHKL,
					IKFEJIEOGIP = EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP
				}
			};
			LoggerHelper.Info($"[Lounge Gift] 好感赠礼界面，开始进入战斗！ IsLoveVowBattleBack = {Singleton<CBKFICBBIIB>.Instance.LAECOJEMGMH}," + $"GunId = {EPKCNLCKBAA.OMPKIALFHKL}, LoveLevel = {EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP}");
			Singleton<FBMILMFLJFI>.Instance.LCEPIDMNNDK(dataById, hBPIDIGCCAA, fAGMGGJEEDO);
		}
	}

	[CompilerGenerated]
	private void OCDCNJPBFNC(GameObject MDLJCPCEJCM)
	{
		AODHLDHKILD = true;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormGiftPanel);
	}

	public void NMJCDHGMOGI(MJHJCPICCOD OIAPNLFMIFI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0003: Stack underflow*/% /*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0008: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		_ = /*Error near IL_0023: Stack underflow*/% /*Error near IL_0023: Stack underflow*/;
		/*Error near IL_0023: Not a type handle*/;
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		JONHEBCFHHF CS_0024_003C_003E8__locals37 = new JONHEBCFHHF();
		CS_0024_003C_003E8__locals37._003C_003E4__this = this;
		CS_0024_003C_003E8__locals37.data = IJLKAHFLKHJ.get_Item(JFDBEBMJNEE);
		CS_0024_003C_003E8__locals37.item = (MJHJCPICCOD)FDMMKGKDJHI.DMLAAAJAFLL;
		LuaBindingNew component = CS_0024_003C_003E8__locals37.item.HOODHEPCCMM.GetComponent<LuaBindingNew>();
		CS_0024_003C_003E8__locals37.item.HOODHEPCCMM.GGIKAPJFCNL<HIDInputBindPage>().ActiveMode = CHPMMABNCFI.NavigableGrid;
		component.BOMPAAMLPKN();
		component.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT, component.JOKJKBCBJAG("mBtn_Select").transform, null, PPMBNIEFEDN.Common_RT).FJFIIBJLFCG(1f, 0.1f, null).IBOHKCGAMCM(HCPNCOKEFED, HDKNJHPKAJF);
		component.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT, component.JOKJKBCBJAG("mBtn_DromReduce").transform, null, PPMBNIEFEDN.Common_LT).FJFIIBJLFCG(1f, 0.1f, null).IBOHKCGAMCM(HCPNCOKEFED, HDKNJHPKAJF);
		CS_0024_003C_003E8__locals37.item.KKHAKPAOKLN(MNHJHPIOMFH.ContainsKey(CS_0024_003C_003E8__locals37.data.Key));
		CS_0024_003C_003E8__locals37.item.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals37.data.Key), CS_0024_003C_003E8__locals37.data.Value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
		{
			if (!CS_0024_003C_003E8__locals37.item.FMBHABKBHNA())
			{
				if (CS_0024_003C_003E8__locals37._003C_003E4__this.ALGBDPDHMAF >= 1f)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(300046));
				}
				else
				{
					if (CS_0024_003C_003E8__locals37._003C_003E4__this.MNHJHPIOMFH.ContainsKey(CS_0024_003C_003E8__locals37.data.Key))
					{
						if (CS_0024_003C_003E8__locals37._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals37.data.Key] < CS_0024_003C_003E8__locals37.data.Value)
						{
							CS_0024_003C_003E8__locals37._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals37.data.Key]++;
							CS_0024_003C_003E8__locals37.item.DAMHKOBHHGM(CS_0024_003C_003E8__locals37._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals37.data.Key], CS_0024_003C_003E8__locals37.data.Value);
						}
					}
					else
					{
						CS_0024_003C_003E8__locals37._003C_003E4__this.MNHJHPIOMFH[CS_0024_003C_003E8__locals37.data.Key] = 1u;
						CS_0024_003C_003E8__locals37.item.DAMHKOBHHGM(1u, CS_0024_003C_003E8__locals37.data.Value);
					}
					CS_0024_003C_003E8__locals37.item.KKHAKPAOKLN(JMIBAFKJDJF: true);
					CS_0024_003C_003E8__locals37._003C_003E4__this.IJKGHACDMJA();
				}
			}
		}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		CS_0024_003C_003E8__locals37.item.CIDOEJIEPNH(Singleton<CBKFICBBIIB>.Instance.OICOKIPIFCC(EPKCNLCKBAA.OMPKIALFHKL, CS_0024_003C_003E8__locals37.data.Key));
		if (MNHJHPIOMFH.ContainsKey(CS_0024_003C_003E8__locals37.data.Key))
		{
			CS_0024_003C_003E8__locals37.item.DAMHKOBHHGM(MNHJHPIOMFH[CS_0024_003C_003E8__locals37.data.Key], CS_0024_003C_003E8__locals37.data.Value);
		}
		CKHOCNFCGCO(CS_0024_003C_003E8__locals37.item, CS_0024_003C_003E8__locals37.data);
	}

	[CompilerGenerated]
	private void JOKIFBOIJDI(GameObject MDLJCPCEJCM)
	{
		if (MNHJHPIOMFH.Count == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(300047));
			return;
		}
		NCHMHKEICNC = FDFENBKFLKN.FillAmount;
		Singleton<CBKFICBBIIB>.Instance.FOCLEFFEIPI(EPKCNLCKBAA.OMPKIALFHKL, MNHJHPIOMFH, (int IHIJNGMLPPK) =>
		{
			if (IHIJNGMLPPK == -1000001)
			{
				object[] lCHDHKPOFMB = new object[2]
				{
					(int)Math.Round(BALGGKCLLOI),
					IMDKKKAALGF
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormLoveIncreaseTipsDialog, lCHDHKPOFMB);
				MNHJHPIOMFH.Clear();
				JOMPLHOIDNC();
				IJKGHACDMJA();
				IMJLAEFPMAB.Play();
			}
		});
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		PMOLCIHHPJO();
	}

	[CompilerGenerated]
	private void GEBMHGDBHAE(int IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK == -1000001)
		{
			object[] lCHDHKPOFMB = new object[2]
			{
				(int)Math.Round(BALGGKCLLOI),
				IMDKKKAALGF
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormLoveIncreaseTipsDialog, lCHDHKPOFMB);
			MNHJHPIOMFH.Clear();
			JOMPLHOIDNC();
			IJKGHACDMJA();
			IMJLAEFPMAB.Play();
		}
	}

	[CompilerGenerated]
	private void EOICBNOBOIC(GameObject MDLJCPCEJCM)
	{
		HAKHMKADMOO = 0f;
		AODHLDHKILD = true;
		if (!(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is BHCPPIICEPK))
		{
			Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
		}
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	[CompilerGenerated]
	private void KBGCAPKOAOB()
	{
		LECNNBLJJMF kDMKGKOMNGF = KDMKGKOMNGF;
		if (kDMKGKOMNGF != null && kDMKGKOMNGF.ONGNCEJOLOF == 2 && Singleton<CBKFICBBIIB>.Instance.DDMLJDALPEN() < 0)
		{
			KECMOMBLHJL.CJCFMJDCPML((uint)LKPKEOCIFAI.NFHGNKKDPII.EIIHEBIJDJJ, (Action LBMGENDDBAI, bool FFCKJDNJJJE) =>
			{
				Singleton<CBKFICBBIIB>.Instance.LFAFPLGDOGJ(1);
				LMJOPKHDGEF();
			});
		}
	}

	private void KJFKOMLDANH()
	{
		EPKCNLCKBAA = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		GBABMABCIOM = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP);
		NCHMHKEICNC = (float)EPKCNLCKBAA.GNJKHHNHNDO.KEBPCGHDCNO / (float)GBABMABCIOM.KEBPCGHDCNO;
	}

	private void OCIFBHCGKJD()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	[CompilerGenerated]
	private void BGOLJBENMHA(object BPNAMLNEDMJ)
	{
		if (KNLOEPNJDIK.enabled)
		{
			ILHNFGAMHIB();
			KNLOEPNJDIK.SetTrigger("GrpGiftSend_FadeIn");
		}
	}
}
