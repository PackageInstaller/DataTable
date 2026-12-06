using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using MICASDK;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MGIHJPLMNAG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class PGEBGNGBDFE
	{
		public int lackCountOne;

		public int lackCountTen;

		public Dictionary<uint, uint> costMapOne;

		public Dictionary<uint, uint> costMapTen;

		public ScrollListChild scrollListChildOne;

		public ScrollListChild scrollListChildTen;

		public bool isNormal;

		public MGIHJPLMNAG _003C_003E4__this;

		public int[] indices;

		internal void LCPKMPHDOBB(int lack)
		{
			lackCountOne = lack;
		}

		internal void DLOCNKHODNO(uint itemId, bool isBasicTicket, bool isOne, Color color)
		{
			Dictionary<uint, uint> dictionary = (isOne ? costMapOne : costMapTen);
			ScrollListChild scrollListChild = (isOne ? scrollListChildOne : scrollListChildTen);
			if (scrollListChild == null)
			{
				LoggerHelper.Info("[UIGachaMainPanel] scrollListChild == null!!! 请更新美术仓与代码仓至最新后再行尝试");
				return;
			}
			int num = -1;
			List<JANGJPBDIHK> list;
			if (isNormal)
			{
				list = (isOne ? _003C_003E4__this.MMHHJBMNFPB : _003C_003E4__this.DAKCECCEOOJ);
				num = ((!isOne) ? 1 : 0);
			}
			else
			{
				list = (isOne ? _003C_003E4__this.ONMKCEGOHFD : _003C_003E4__this.GCGBEOKCLPA);
				num = (isOne ? 2 : 3);
			}
			dictionary.TryGetValue(itemId, out var value);
			if (isBasicTicket)
			{
				value += (uint)(isOne ? lackCountOne : lackCountTen);
			}
			if (value != 0)
			{
				int num2 = indices[num];
				if (num2 >= list.Count)
				{
					list.Add(new JANGJPBDIHK(scrollListChild.GHHMGPGKEBD()));
				}
				list.get_Item(num2).PKBKGFGNFBL(itemId, (int)value, color);
				list.get_Item(num2).AGHHMENBCAK(IDJOLHPECMD: true);
				indices[num]++;
			}
		}

		internal void OKKKICDBAEJ(int lack)
		{
			lackCountTen = lack;
		}

		public PGEBGNGBDFE()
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
	private sealed class GICMLLOEPDI
	{
		public MGIHJPLMNAG _003C_003E4__this;

		public EPDEPFDGKEI data;

		public IECBCGLGBGM gachaUp;

		public GICMLLOEPDI()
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

		internal void MIJLNFBCMOD(object o)
		{
			_003C_003E4__this.OKDDFIBONLK.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			_003C_003E4__this.NCOKOLEJANH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			_003C_003E4__this.NCFPKOCHFPD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			_003C_003E4__this.HFHHCDLPMDB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			HNPDKPBBNJF.EJIOKCJNFOL(_003C_003E4__this.IOFLPOIDKJN, data.NLCEOGLCJCH == 6);
			_003C_003E4__this.ONLDEJINHBA(data);
			if (data.OLHCEDOOEKK != 0L)
			{
				_003C_003E4__this.LPCCHIDGNFF.GMBABDPHHIL(data.OLHCEDOOEKK);
			}
			_003C_003E4__this.NLOLDCCPDKI.text = data.FJMAKMNILDC;
			_003C_003E4__this.HHPKODDDDIA.text = data.MOLMKCBPIAH;
			_003C_003E4__this.LPCCHIDGNFF.gameObject.KLCJCELOAKB(data.OLHCEDOOEKK != 0);
			_003C_003E4__this.MDBKFKGEJPO.gameObject.KLCJCELOAKB(data.OLHCEDOOEKK != 0);
			uint num = ((data.NLCEOGLCJCH == 6) ? gachaUp.LCHBPNMACIJ : data.JNEHDFNPICI);
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num);
			if (dataById != null)
			{
				if (data.NLCEOGLCJCH == 6)
				{
					_003C_003E4__this.NLOLDCCPDKI.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
				}
				MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(dataById.FEEFMPNHIOM);
				if (dataById2 != null)
				{
					_003C_003E4__this.BJCAFADOGCO.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
					_003C_003E4__this.PMEOOJGIODJ.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById2.HJANMMINPGN + "_S");
				}
			}
			NJEACMNLNFB nJEACMNLNFB = EOICOPLMKAL.OFFPMOOCPEH(num);
			_003C_003E4__this.JLJOHOMBBEP.sprite = APCFNMEIDEM.EHPGOAAHIPF(nJEACMNLNFB.HJANMMINPGN + "_W");
			_003C_003E4__this.JLJOHOMBBEP.KJKHOEOBEPE(JLDANEKNAAH: false);
			_003C_003E4__this.OIKMIKGHPGD.text = EOICOPLMKAL.GADCCEIEKJH(num);
			_003C_003E4__this.BFMFECADMMB = null;
		}
	}

	[CompilerGenerated]
	private sealed class ILAIPGFFKAA
	{
		public bool isCalledFromTicketBought;

		public MGIHJPLMNAG _003C_003E4__this;

		public MessageBoxAction _003C_003E9__1;

		public FPMEMJGMAJF _003C_003E9__3;

		public MessageBoxAction _003C_003E9__2;

		internal void GFJIIELCOGF(object ret)
		{
			_003C_003E4__this.NELAGANGELA = false;
			if ((int)ret == -1000001)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(_003C_003E4__this.AOIAFIJENDI.MBLMHLDEJFD);
				Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(oIJFLKHENML.CGAJBPEBJML, 1u, (int errorCode) =>
				{
					_003C_003E4__this.JPJKNPNCHDD();
				});
			}
		}

		internal void OAFENMDLHFG(int lack)
		{
			if (lack == 0 || isCalledFromTicketBought)
			{
				return;
			}
			_003C_003E4__this.NELAGANGELA = true;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGashaponExchangeDialog, new KGPFIFEDMAG.AFJLPMOOODD(KGPFIFEDMAG.MICAIOCOGJG.Gacha, _003C_003E4__this.AOIAFIJENDI.CNDOPKAALBE, 1, _003C_003E4__this.OLNPFAHJDMN, (object o) =>
			{
				_003C_003E4__this.NELAGANGELA = false;
			}, (object ret) =>
			{
				_003C_003E4__this.NELAGANGELA = false;
				if ((int)ret == -1000001)
				{
					OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(_003C_003E4__this.AOIAFIJENDI.MBLMHLDEJFD);
					Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(oIJFLKHENML.CGAJBPEBJML, 1u, (int errorCode) =>
					{
						_003C_003E4__this.JPJKNPNCHDD();
					});
				}
			}));
		}

		public ILAIPGFFKAA()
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

		internal void ONCIHCGOINK(int errorCode)
		{
			_003C_003E4__this.JPJKNPNCHDD();
		}

		internal void PLKHJINNBFJ(object o)
		{
			_003C_003E4__this.NELAGANGELA = false;
		}
	}

	[CompilerGenerated]
	private sealed class IPPGFLCMMBM
	{
		public int lack;

		public MGIHJPLMNAG _003C_003E4__this;

		public IPPGFLCMMBM()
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

		internal void CGEJIIGCHNC(object ret)
		{
			_003C_003E4__this.NELAGANGELA = false;
			if ((int)ret != -1000001)
			{
				return;
			}
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(_003C_003E4__this.AOIAFIJENDI.MBLMHLDEJFD);
			Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(oIJFLKHENML.CGAJBPEBJML, (uint)lack, (int JENJHNLHGFO) =>
			{
				if (JENJHNLHGFO.PDGJBGCPCDD())
				{
					_003C_003E4__this.MEIKNKKOEPM();
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class AMJLMAJEFNL
	{
		public MGIHJPLMNAG _003C_003E4__this;

		public int rank;

		public AMJLMAJEFNL()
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

		internal void AOMJCBAGBGA(object o)
		{
			_003C_003E4__this.MEJHAJOCDNN.EHHMHAEIKBK(0f, rank);
			_003C_003E4__this.AEHJBBANGFP = null;
			Singleton<MessageSystemEx>.Instance.SendMessage(120006u, null);
		}
	}

	private int JEEJEINCEHB;

	private int CBBAKJHGBMD;

	private EPDEPFDGKEI AOIAFIJENDI;

	private OPAIOHOAACK FHFPLOCGPND;

	private bool NELAGANGELA;

	private bool DNCHLGPNFBO = true;

	private bool BLHNJHGKCPH;

	private bool HOODPHCHHCC;

	private bool JKIODHKLOMK;

	private DNJBEJGCEKM GAPJKBDNFGJ;

	private DNJBEJGCEKM KBCMPNHLDFB;

	private NNHPJALHDNM MEJHAJOCDNN;

	private PlayableDirector POFHCIADEBN;

	private List<NCCIEPHBFDK> HBGEGDEBLMF = new List<NCCIEPHBFDK>();

	private AJKNCHEJGEA BFMFECADMMB;

	private AJKNCHEJGEA EOAENEJFIHG;

	private AJKNCHEJGEA AEHJBBANGFP;

	private Dictionary<string, GameObject> HJOPCEBJBLN = new Dictionary<string, GameObject>();

	private OCGIHANOCDH CNCOLMNEMIE;

	private List<JANGJPBDIHK> MMHHJBMNFPB = new List<JANGJPBDIHK>();

	private List<JANGJPBDIHK> DAKCECCEOOJ = new List<JANGJPBDIHK>();

	private List<JANGJPBDIHK> ONMKCEGOHFD = new List<JANGJPBDIHK>();

	private List<JANGJPBDIHK> GCGBEOKCLPA = new List<JANGJPBDIHK>();

	private LuaBindingNew EBPOFLJGDIC;

	private Animator EOBHELMIIEL;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private GFButton FMLDKOBFDNF;

	private GFButton NJDPCBMPECC;

	private Image NNOMAIIGAEC;

	private Text DGMNGLLFJCC;

	private Text PNHLEJNIGAJ;

	private Text DHMHLHOBDDG;

	private Text DGFNKNNGACG;

	private Text IBEIENEOLHK;

	private Text IDHJDKMFPLG;

	private Text EBEEGOJPHKN;

	private Text AEAEMNGPIFA;

	private Text MDPHBEDHNFI;

	private RectTransform LAAFPKIIJNJ;

	private RectTransform DOONCMBDFGM;

	private RectTransform EOHKIBBGMPJ;

	private RectTransform PEJCMBNKEPN;

	private RectTransform KFNGKILPOML;

	private RectTransform CJGPINKOFDF;

	private RectTransform OAIHKNEAOPB;

	private Button KFBKCEAEOEP;

	private RectTransform CFKKFOLDPOO;

	private RectTransform NCOKOLEJANH;

	private RectTransform OCEALFGBKCK;

	private GFButton NAOJFEMEPIJ;

	private Text NLOLDCCPDKI;

	private GFButton FEOMMLNPOCK;

	private GFButton KOALFILJDEK;

	private Text JELPFKFDOPO;

	private CriSimpleVideoPlayer KEKOEHNMDFF;

	private Text HHPKODDDDIA;

	private RectTransform HFHHCDLPMDB;

	private Button LHMNPIDIJIE;

	private RectTransform KPLMBLGFGHB;

	private RectTransform DHEAJHMJKHD;

	private Image DFPEIJKODBM;

	private Text HIJHBOIFDKF;

	private RectTransform JHKIKNJKKJP;

	private Text KLDJONFHKHM;

	private GFButton HEBIDPCCMKM;

	private RectTransform JIOHEHAHCEB;

	private UICountdown MDBKFKGEJPO;

	private UICountdown LPCCHIDGNFF;

	private Text NGKBJFMIKIF;

	private GFButton NFNOIBLACGO;

	private Text PEMJEHFCJID;

	private RectTransform ODDAPEMABAE;

	private RectTransform OKDDFIBONLK;

	private Text MBBBBAPGLKO;

	private Text IBIIMNELODA;

	private Text NPDPFIFDNLB;

	private GFButton EDFJHDIIOOL;

	private RectTransform JBBAJDGAAGO;

	private RectTransform MGIMPJGCFGO;

	private RectTransform EOGMHGGPDGB;

	private RectTransform FIILBPENNDM;

	private Image JLJOHOMBBEP;

	private Text BJCAFADOGCO;

	private Text OIKMIKGHPGD;

	private RectTransform MKHIDAGGAKH;

	private RectTransform NCFPKOCHFPD;

	private Text FBBLKHMNBON;

	private UICountdown ENMEPIFCPBE;

	private Text KANJBPJFHMH;

	private GFButton GLPHHJCHKMA;

	private GFButton IOFLPOIDKJN;

	private RectTransform DIABMICAFJC;

	private RectTransform GHBGCOHOGHK;

	private GFButton HNJFBCHBHPC;

	private RectTransform CJOJDCBCGLM;

	private RectTransform NEFEMADHKGK;

	private GFButton BEJNDBHAMEJ;

	private RectTransform MFILCCAMDPM;

	private RectTransform CPNFNODDHEH;

	private Text JCBHEFCGCJP;

	private Text ECHMJJDOLGF;

	private RectTransform HNKEIHBENOF;

	private RectTransform FEFJKCBOKKL;

	private RectTransform OHLEGOOEALF;

	private Image CAPIANDFFDO;

	private Image IDFEKHNJFPC;

	private GFButton PKGLNGCDFJC;

	private RectTransform FPPEFFDIGMM;

	private Image PMEOOJGIODJ;

	private RectTransform KEHGLNKGCKO;

	private RectTransform OKCCEGOBNDK;

	private GFButton FFPAFPJDLEO;

	private RectTransform AHEDELPKHIO;

	private RectTransform NEMOOHGHDEO;

	private RectTransform CLHDGNLJFPI;

	private Text LHNCHBAJLGM;

	private Image AHMAPFFNAEH;

	private RectTransform OFJILCPMJGM;

	private RectTransform JOKBBOOFHOD;

	private RectTransform FADLIAOMDFA;

	private ScrollListChild EJBAFIEOODL;

	private ScrollListChild DICPGCHAKJE;

	private ScrollListChild IBJKAEEHJOP;

	private ScrollListChild EMHKDKCBKPM;

	private ScrollListChild OJJMHNLFEDL;

	private void HMEDFPFPEAH()
	{
		JOOIAKEOBAJ = false;
		Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: false);
		MLLNNPOCEDM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
	}

	public MGIHJPLMNAG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
	}

	[CompilerGenerated]
	private void LCFEDNGHPPJ(int FBALCCPOKGO)
	{
		NELAGANGELA = false;
	}

	private void ODEBDCDNHJF()
	{
		CNCOLMNEMIE?.MHEEICBDOEE();
	}

	private void CPNACODMMHN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HOODPHCHHCC = true;
		IJBFKKNGPOP();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BLHNJHGKCPH = false;
		FHFPLOCGPND = Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL;
		APEHCDKOCDL();
		if (AOIAFIJENDI != null && (AOIAFIJENDI.NLCEOGLCJCH == 3 || AOIAFIJENDI.NLCEOGLCJCH == 6))
		{
			ONLDEJINHBA(AOIAFIJENDI);
		}
		KCCOCKNGGJB();
		if (DNCHLGPNFBO)
		{
			DNCHLGPNFBO = false;
		}
		if (AOIAFIJENDI.NLCEOGLCJCH != 3 && AOIAFIJENDI.NLCEOGLCJCH != 5 && AOIAFIJENDI.NLCEOGLCJCH != 6)
		{
			EOBHELMIIEL.SetTrigger("Switch");
		}
	}

	private void IJBFKKNGPOP()
	{
		MEJHAJOCDNN = Singleton<FBMILMFLJFI>.Instance.ADBKNJLDDFI();
		if (MEJHAJOCDNN != null)
		{
			CABFAEFNFJI();
			if (GAPJKBDNFGJ != null)
			{
				CADAGJPPKLL(GAPJKBDNFGJ);
				GAPJKBDNFGJ = null;
			}
		}
	}

	private void HJCPADLPHLE(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaOptionalDialog);
		}
	}

	private void KCCOCKNGGJB()
	{
		HOODPHCHHCC = Singleton<FBMILMFLJFI>.Instance.PAEJLGHJDOM();
		if (HOODPHCHHCC)
		{
			IJBFKKNGPOP();
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.AddListener(1448u, CPNACODMMHN);
		}
	}

	private void MEBGPKLLOPA(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA && HOODPHCHHCC)
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(5003);
		}
	}

	private void JANJCJEIHJC(NCCIEPHBFDK OIAPNLFMIFI)
	{
		if (BFMFECADMMB != null)
		{
			return;
		}
		JEEJEINCEHB = OIAPNLFMIFI.JGHOMMNALCB;
		foreach (NCCIEPHBFDK item in HBGEGDEBLMF)
		{
			item.NKKEJDKGIKJ(OIAPNLFMIFI.JGHOMMNALCB == item.JGHOMMNALCB);
		}
		PELHFINLPCK(OIAPNLFMIFI.KAALFCONENL);
		if (OIAPNLFMIFI.KAALFCONENL.NLCEOGLCJCH != 3 && OIAPNLFMIFI.KAALFCONENL.NLCEOGLCJCH != 5 && OIAPNLFMIFI.KAALFCONENL.NLCEOGLCJCH != 6)
		{
			if (DNCHLGPNFBO)
			{
				DNCHLGPNFBO = false;
			}
			EOBHELMIIEL.SetTrigger("Switch");
		}
		Singleton<HAICIEFCEOB>.Instance.FMAPFICEPLO(OIAPNLFMIFI.KAALFCONENL.CNDOPKAALBE);
		APEHCDKOCDL();
		HPODPLIIACH();
		PAOGIHIPEPD sender = new PAOGIHIPEPD(522u, 0u, 0u, OIAPNLFMIFI.KAALFCONENL.CNDOPKAALBE);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.OnTabSwitched, sender, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(301083u, LODPNJFOIBN.UIGachaMainPanel, OIAPNLFMIFI.BNMGLCDJFAD());
	}

	private void NDBPHFFBFKD(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA)
		{
			JOCEBALPAIE.HMNDAHPLALB lCHDHKPOFMB = new JOCEBALPAIE.HMNDAHPLALB(AOIAFIJENDI.CNDOPKAALBE);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGashaponWeaponSelUpDialog, lCHDHKPOFMB);
		}
	}

	private void HPODPLIIACH()
	{
		CNCOLMNEMIE?.AGHHMENBCAK(IDJOLHPECMD: false);
		CNCOLMNEMIE?.AGHHMENBCAK(Singleton<HAICIEFCEOB>.Instance.LABJAOOPEEP() && Singleton<HAICIEFCEOB>.Instance.JLBJDKJIILK(AOIAFIJENDI?.CNDOPKAALBE ?? 0));
	}

	private void HHNCJLOLOIJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (AOIAFIJENDI != null && AOIAFIJENDI.CNDOPKAALBE == num)
		{
			if (!HOODPHCHHCC)
			{
				GAPJKBDNFGJ = DKMPBDOFJNA;
			}
			else
			{
				CADAGJPPKLL(DKMPBDOFJNA);
			}
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (!Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD)
		{
			return;
		}
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
		{
			Vector2 vector = HNPDKPBBNJF.LMCJEDNDHFI(CFKKFOLDPOO.gameObject);
			Vector2 vector2 = HNPDKPBBNJF.LMCJEDNDHFI(CFKKFOLDPOO.transform.parent.gameObject);
			if (vector.y > vector2.y)
			{
				CFKKFOLDPOO.transform.localPosition = new Vector3(CFKKFOLDPOO.transform.localPosition.x, CFKKFOLDPOO.transform.localPosition.y + vector.y - vector2.y, 0f);
			}
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			if (MMCIMBBDCPD.CEGOMBCLFEM is bool && (bool)MMCIMBBDCPD.CEGOMBCLFEM)
			{
				JEEJEINCEHB = 0;
			}
			else if (MMCIMBBDCPD.CEGOMBCLFEM is Array array)
			{
				int[] array2 = array as int[];
				if (array2.Length >= 2)
				{
					CBBAKJHGBMD = array2[1];
				}
			}
		}
		CABFAEFNFJI();
		EAIELJDFLDI();
		IEFJJDIPBFP.JPCFHINBFMJ.LPGHBBNLIFA(MDBOOEDJLKF: true);
		JKIODHKLOMK = false;
		PEFEECLIDJG();
		DNCHLGPNFBO = true;
		ONEMONIFOFJ();
		NAEILJLDEPP();
		APEHCDKOCDL();
	}

	private void JEICBFLEANK(GameObject PJIBLJBPEAO)
	{
		if (NELAGANGELA || !HOODPHCHHCC || AOIAFIJENDI.FCFICLIHHCC == 0)
		{
			return;
		}
		uint num = AOIAFIJENDI.FCFICLIHHCC;
		if (AOIAFIJENDI.NLCEOGLCJCH == 7)
		{
			IECBCGLGBGM iECBCGLGBGM = Singleton<HAICIEFCEOB>.Instance.EJPMLIBEKFI(AOIAFIJENDI.CNDOPKAALBE);
			if (iECBCGLGBGM != null && iECBCGLGBGM.LCHBPNMACIJ != 0)
			{
				num = iECBCGLGBGM.LCHBPNMACIJ;
			}
		}
		KBFHKGOLKCE.BAOOBAKNEIN(new KCDMAMEOMKH.NBLICLCCCJK
		{
			EICKOKPLAJM = num,
			EDAIHHBPMAL = KCDMAMEOMKH.BELKMBONICL.GachaPreview
		});
	}

	private void PELHFINLPCK(EPDEPFDGKEI DMLAAAJAFLL)
	{
		GICMLLOEPDI CS_0024_003C_003E8__locals87 = new GICMLLOEPDI();
		CS_0024_003C_003E8__locals87._003C_003E4__this = this;
		CS_0024_003C_003E8__locals87.data = DMLAAAJAFLL;
		AOIAFIJENDI = CS_0024_003C_003E8__locals87.data;
		AAMABGFABMM();
		CPNFNODDHEH.KJKHOEOBEPE(JLDANEKNAAH: false);
		CS_0024_003C_003E8__locals87.gachaUp = Singleton<HAICIEFCEOB>.Instance.EJPMLIBEKFI(CS_0024_003C_003E8__locals87.data.CNDOPKAALBE);
		PPFOGGEBJNC pPFOGGEBJNC = HOMJKCMHFCE.LEODJLJAABK(CS_0024_003C_003E8__locals87.data.CNDOPKAALBE);
		bool flag = CS_0024_003C_003E8__locals87.gachaUp != null && CS_0024_003C_003E8__locals87.gachaUp.LCHBPNMACIJ != 0;
		OCEALFGBKCK.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 3 || ((CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 6) & flag))
		{
			OCEALFGBKCK.KJKHOEOBEPE(JLDANEKNAAH: true);
			BFMFECADMMB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object o) =>
			{
				CS_0024_003C_003E8__locals87._003C_003E4__this.OKDDFIBONLK.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				CS_0024_003C_003E8__locals87._003C_003E4__this.NCOKOLEJANH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				CS_0024_003C_003E8__locals87._003C_003E4__this.NCFPKOCHFPD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				CS_0024_003C_003E8__locals87._003C_003E4__this.HFHHCDLPMDB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				HNPDKPBBNJF.EJIOKCJNFOL(CS_0024_003C_003E8__locals87._003C_003E4__this.IOFLPOIDKJN, CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 6);
				CS_0024_003C_003E8__locals87._003C_003E4__this.ONLDEJINHBA(CS_0024_003C_003E8__locals87.data);
				if (CS_0024_003C_003E8__locals87.data.OLHCEDOOEKK != 0L)
				{
					CS_0024_003C_003E8__locals87._003C_003E4__this.LPCCHIDGNFF.GMBABDPHHIL(CS_0024_003C_003E8__locals87.data.OLHCEDOOEKK);
				}
				CS_0024_003C_003E8__locals87._003C_003E4__this.NLOLDCCPDKI.text = CS_0024_003C_003E8__locals87.data.FJMAKMNILDC;
				CS_0024_003C_003E8__locals87._003C_003E4__this.HHPKODDDDIA.text = CS_0024_003C_003E8__locals87.data.MOLMKCBPIAH;
				CS_0024_003C_003E8__locals87._003C_003E4__this.LPCCHIDGNFF.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals87.data.OLHCEDOOEKK != 0);
				CS_0024_003C_003E8__locals87._003C_003E4__this.MDBKFKGEJPO.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals87.data.OLHCEDOOEKK != 0);
				uint num3 = ((CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 6) ? CS_0024_003C_003E8__locals87.gachaUp.LCHBPNMACIJ : CS_0024_003C_003E8__locals87.data.JNEHDFNPICI);
				PCODPEIDJAH dataById7 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num3);
				if (dataById7 != null)
				{
					if (CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 6)
					{
						CS_0024_003C_003E8__locals87._003C_003E4__this.NLOLDCCPDKI.text = dataById7.MOLMKCBPIAH.EFBNCCHMFCE;
					}
					MDMJDHJHNHF dataById8 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(dataById7.FEEFMPNHIOM);
					if (dataById8 != null)
					{
						CS_0024_003C_003E8__locals87._003C_003E4__this.BJCAFADOGCO.text = dataById8.LOFOELMBDBM.EFBNCCHMFCE;
						CS_0024_003C_003E8__locals87._003C_003E4__this.PMEOOJGIODJ.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById8.HJANMMINPGN + "_S");
					}
				}
				NJEACMNLNFB nJEACMNLNFB = EOICOPLMKAL.OFFPMOOCPEH(num3);
				CS_0024_003C_003E8__locals87._003C_003E4__this.JLJOHOMBBEP.sprite = APCFNMEIDEM.EHPGOAAHIPF(nJEACMNLNFB.HJANMMINPGN + "_W");
				CS_0024_003C_003E8__locals87._003C_003E4__this.JLJOHOMBBEP.KJKHOEOBEPE(JLDANEKNAAH: false);
				CS_0024_003C_003E8__locals87._003C_003E4__this.OIKMIKGHPGD.text = EOICOPLMKAL.GADCCEIEKJH(num3);
				CS_0024_003C_003E8__locals87._003C_003E4__this.BFMFECADMMB = null;
			});
		}
		else
		{
			OKDDFIBONLK.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 5);
			NCFPKOCHFPD.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 6);
			NCOKOLEJANH.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH != 5 && CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH != 6);
			if (CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 5)
			{
				IBIIMNELODA.text = CS_0024_003C_003E8__locals87.data.MOLMKCBPIAH;
				bool flag2 = pPFOGGEBJNC.FNLAIPODABP.Count > 0;
				OKCCEGOBNDK.KJKHOEOBEPE(flag2);
				OFJILCPMJGM.KJKHOEOBEPE(!flag2 | flag);
				if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals87.data.JKBFIAPPDKF.CAKFAJDEBIG) && !HJOPCEBJBLN.ContainsKey(CS_0024_003C_003E8__locals87.data.JKBFIAPPDKF.CAKFAJDEBIG))
				{
					GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>("Assets/_UI/Gashapon/NoviceGacha/" + CS_0024_003C_003E8__locals87.data.JKBFIAPPDKF.CAKFAJDEBIG + ".prefab");
					if (gameObject != null)
					{
						HJOPCEBJBLN.Add(CS_0024_003C_003E8__locals87.data.JKBFIAPPDKF.CAKFAJDEBIG, UnityEngine.Object.Instantiate(gameObject, JOKBBOOFHOD));
					}
				}
				foreach (KeyValuePair<string, GameObject> item in HJOPCEBJBLN)
				{
					item.Value.KJKHOEOBEPE(item.Key == CS_0024_003C_003E8__locals87.data.JKBFIAPPDKF.CAKFAJDEBIG);
				}
				if (flag2)
				{
					AHEDELPKHIO.KJKHOEOBEPE(!flag);
					NEMOOHGHDEO.KJKHOEOBEPE(flag);
					if (flag)
					{
						uint num = CS_0024_003C_003E8__locals87.gachaUp.LCHBPNMACIJ;
						PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num);
						LHNCHBAJLGM.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
						AHMAPFFNAEH.sprite = Singleton<JIHMNDGPNMF>.Instance.NGOEMBEOPEN("Avatar_Half_" + dataById.KDOFGHLOOCC);
					}
				}
			}
			else if (CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 6)
			{
				if (CS_0024_003C_003E8__locals87.data.OLHCEDOOEKK != 0L)
				{
					ENMEPIFCPBE.GMBABDPHHIL(CS_0024_003C_003E8__locals87.data.OLHCEDOOEKK);
				}
				FBBLKHMNBON.text = CS_0024_003C_003E8__locals87.data.MOLMKCBPIAH;
				KANJBPJFHMH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(440037), CS_0024_003C_003E8__locals87.data.AMHINKGEENA.ToString(), "0");
				FPPEFFDIGMM.KJKHOEOBEPE(JLDANEKNAAH: true);
				if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals87.data.JKBFIAPPDKF.CAKFAJDEBIG) && FPPEFFDIGMM.childCount == 0)
				{
					GameObject gameObject2 = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>("Assets/_UI/Gashapon/SelectAvatar/" + CS_0024_003C_003E8__locals87.data.JKBFIAPPDKF.CAKFAJDEBIG + ".prefab");
					if (gameObject2 != null)
					{
						UnityEngine.Object.Instantiate(gameObject2, FPPEFFDIGMM);
					}
				}
				KEHGLNKGCKO.KJKHOEOBEPE(CS_0024_003C_003E8__locals87.data.JKBFIAPPDKF.ABMBNMGLFFH == 0);
			}
			else
			{
				PEMJEHFCJID.text = $"{Mathf.Min(LKPKEOCIFAI.HJEOEEHIBHG.IIKPAPEACPB, Singleton<HAICIEFCEOB>.Instance.PEOLAACDBOE)}/{LKPKEOCIFAI.HJEOEEHIBHG.IIKPAPEACPB}";
				JBBAJDGAAGO.gameObject.KLCJCELOAKB(Singleton<HAICIEFCEOB>.Instance.PEOLAACDBOE >= LKPKEOCIFAI.HJEOEEHIBHG.IIKPAPEACPB);
				MGIMPJGCFGO.gameObject.KLCJCELOAKB(Singleton<HAICIEFCEOB>.Instance.PEOLAACDBOE >= LKPKEOCIFAI.HJEOEEHIBHG.IIKPAPEACPB);
				ODDAPEMABAE.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 1 && !Singleton<HAICIEFCEOB>.Instance.HOPFGCLOKJK);
				if (CS_0024_003C_003E8__locals87.data.OLHCEDOOEKK != 0L)
				{
					MDBKFKGEJPO.GMBABDPHHIL(CS_0024_003C_003E8__locals87.data.OLHCEDOOEKK);
				}
				if ((CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 7) & flag)
				{
					AGCFGEGKAGE dataById2 = LKPKEOCIFAI.HIOJGMIFDBI.GetDataById(CS_0024_003C_003E8__locals87.gachaUp.LCHBPNMACIJ);
					if (dataById2 != null)
					{
						NNOMAIIGAEC.sprite = APCFNMEIDEM.AHPLGKIEBKA("GashaponPic", dataById2.IFNONMEJKOE);
					}
				}
				else
				{
					NNOMAIIGAEC.sprite = APCFNMEIDEM.AHPLGKIEBKA("GashaponPic", CS_0024_003C_003E8__locals87.data.IFNONMEJKOE);
				}
				MDPHBEDHNFI.text = CS_0024_003C_003E8__locals87.data.MOLMKCBPIAH;
				_ = string.Empty;
				if (CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 7 || CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 4)
				{
					uint num2 = (((CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 7) & flag) ? CS_0024_003C_003E8__locals87.gachaUp.LCHBPNMACIJ : CS_0024_003C_003E8__locals87.data.FCFICLIHHCC);
					EJNIMGOPKGL dataById3 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(num2);
					KLDJONFHKHM.text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
				}
				else if (CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 1)
				{
					MFILCCAMDPM.KJKHOEOBEPE(JLDANEKNAAH: false);
					CPNFNODDHEH.KJKHOEOBEPE(LKPKEOCIFAI.HJEOEEHIBHG.ABACBLLJBJO == 1);
					HNKEIHBENOF.KJKHOEOBEPE(!flag);
					if (flag)
					{
						OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals87.gachaUp.LCHBPNMACIJ);
						CAPIANDFFDO.transform.parent.KJKHOEOBEPE(dataById4.PAPJDGEPNMB == 10);
						IDFEKHNJFPC.transform.parent.KJKHOEOBEPE(dataById4.PAPJDGEPNMB == 20);
						if (dataById4.PAPJDGEPNMB == 10)
						{
							PCODPEIDJAH dataById5 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(CS_0024_003C_003E8__locals87.gachaUp.LCHBPNMACIJ);
							CAPIANDFFDO.sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB("Icon/Avatar/Avatar_Half_" + dataById5.CLPIBAHMDDP);
						}
						else if (dataById4.PAPJDGEPNMB == 20)
						{
							EJNIMGOPKGL dataById6 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(CS_0024_003C_003E8__locals87.gachaUp.LCHBPNMACIJ);
							IDFEKHNJFPC.sprite = APCFNMEIDEM.OMHIIHAEJCI(dataById6.NOAHFPNCGBI);
						}
						JCBHEFCGCJP.text = dataById4.LOFOELMBDBM.EFBNCCHMFCE;
					}
					else
					{
						CAPIANDFFDO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
						IDFEKHNJFPC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
						JCBHEFCGCJP.text = HOMJKCMHFCE.OEFJKLGKDEC(107084);
					}
				}
				bool flag3 = CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 7 && !flag;
				HNPDKPBBNJF.EJIOKCJNFOL(BEJNDBHAMEJ, (CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 7) & flag);
				NEFEMADHKGK.gameObject.KLCJCELOAKB(!flag3);
				CJOJDCBCGLM.gameObject.KLCJCELOAKB(!flag3);
				DIABMICAFJC.gameObject.KLCJCELOAKB(flag3);
				GHBGCOHOGHK.gameObject.KLCJCELOAKB(flag3);
				JHKIKNJKKJP.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 4 || ((CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 7) & flag));
				EOGMHGGPDGB.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 1);
				AEAEMNGPIFA.text = CS_0024_003C_003E8__locals87.data.GKAJGGPDEPI + "-" + CS_0024_003C_003E8__locals87.data.CIHOBLAFLGL;
				LPCCHIDGNFF.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals87.data.OLHCEDOOEKK != 0);
				MDBKFKGEJPO.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals87.data.OLHCEDOOEKK != 0);
			}
		}
		bool flag4 = (CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 6 && !flag) || (CS_0024_003C_003E8__locals87.data.NLCEOGLCJCH == 7 && !flag);
		MKHIDAGGAKH.gameObject.KLCJCELOAKB(!flag4);
		NGKBJFMIKIF.text = IKGGLHFGFJJ();
		APEHCDKOCDL();
		Singleton<HAICIEFCEOB>.Instance.GBBNMGLJJOP();
	}

	private void CADAGJPPKLL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		AMJLMAJEFNL CS_0024_003C_003E8__locals10 = new AMJLMAJEFNL();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		NELAGANGELA = false;
		if (MEJHAJOCDNN == null)
		{
			return;
		}
		MEJHAJOCDNN.DEPLAHHMPCB();
		KBCMPNHLDFB = IHIJNGMLPPK;
		RepeatedField<PGCEMCDNEJI> repeatedField = IHIJNGMLPPK.NGKDJOAJPGD as RepeatedField<PGCEMCDNEJI>;
		CS_0024_003C_003E8__locals10.rank = 3;
		if (repeatedField != null)
		{
			foreach (PGCEMCDNEJI item in repeatedField)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.HFECNFHCGGM);
				if (oIJFLKHENML.LLHOLOLDGHL >= 5)
				{
					CS_0024_003C_003E8__locals10.rank = 5;
				}
				else if (oIJFLKHENML.LLHOLOLDGHL >= 4 && CS_0024_003C_003E8__locals10.rank == 3)
				{
					CS_0024_003C_003E8__locals10.rank = 4;
				}
			}
		}
		if (AEHJBBANGFP != null)
		{
			AEHJBBANGFP.OFCHJEBIIKP();
			AEHJBBANGFP = null;
		}
		AEHJBBANGFP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(10f, (object o) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.MEJHAJOCDNN.EHHMHAEIKBK(0f, CS_0024_003C_003E8__locals10.rank);
			CS_0024_003C_003E8__locals10._003C_003E4__this.AEHJBBANGFP = null;
			Singleton<MessageSystemEx>.Instance.SendMessage(120006u, null);
		}, IHIJNGMLPPK);
		Singleton<MGBNOPPFPEK>.Instance.KCDNADCLGOC();
		int num = UnityEngine.Random.Range(1, 1000);
		POFHCIADEBN = MEJHAJOCDNN.NNDDCJIPOIA(CS_0024_003C_003E8__locals10.rank == 5 && num <= LKPKEOCIFAI.HJEOEEHIBHG.ONGPPFIKLPC, AOIAFIJENDI.CNDOPKAALBE, GIBNNKFIPBH: true);
		POFHCIADEBN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		POFHCIADEBN.Play();
		HGOHECHPDNE();
		CGBMGEDJEOK.FHDBJEBELGP(77);
		GMGBEMGBALK.EAOPHKOBHBM lCHDHKPOFMB = new GMGBEMGBALK.EAOPHKOBHBM(GMGBEMGBALK.AGFDCMAILDC.AirportAnim, MEJHAJOCDNN, POFHCIADEBN, CS_0024_003C_003E8__locals10.rank, repeatedField);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaSkipPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	[CompilerGenerated]
	private void CFIPLDIKCAE(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO.PDGJBGCPCDD())
		{
			MEIKNKKOEPM();
		}
	}

	private void DJIKKKFIAJE(Dictionary<uint, uint> JHNHGDPCHHB)
	{
		NELAGANGELA = true;
		Singleton<HAICIEFCEOB>.Instance.GNEAJIAJPJK(AOIAFIJENDI.CNDOPKAALBE, JHNHGDPCHHB, (int FBALCCPOKGO) =>
		{
			NELAGANGELA = false;
		});
	}

	[CompilerGenerated]
	private void HOEHKLNBEFD(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
	}

	[CompilerGenerated]
	private void EBDKJKBKMMK(object BPHHALPPCME)
	{
		NELAGANGELA = false;
	}

	private void HGLLOKCPLEN(GameObject PJIBLJBPEAO)
	{
		if (NELAGANGELA || !HOODPHCHHCC || AOIAFIJENDI.JNEHDFNPICI == 0)
		{
			return;
		}
		int item = (int)AOIAFIJENDI.JNEHDFNPICI;
		if (AOIAFIJENDI.NLCEOGLCJCH == 6)
		{
			IECBCGLGBGM iECBCGLGBGM = Singleton<HAICIEFCEOB>.Instance.EJPMLIBEKFI(AOIAFIJENDI.CNDOPKAALBE);
			if (iECBCGLGBGM != null && iECBCGLGBGM.LCHBPNMACIJ != 0)
			{
				item = (int)iECBCGLGBGM.LCHBPNMACIJ;
			}
		}
		List<int> aAKOKEIHKDG = new List<int>
		{
			item,
			4,
			(int)AOIAFIJENDI.CNDOPKAALBE
		};
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void AAMABGFABMM()
	{
		string text = "";
		string text2 = $"{AOIAFIJENDI.JKBFIAPPDKF.FLJLLILPOHI},{AOIAFIJENDI.MBLMHLDEJFD}:{AOIAFIJENDI.KEAADGMADJC},{HOMJKCMHFCE.AHPLILOIMNG(522).KLPGHIAFNLC}";
		if (!MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			text2 = text + "," + text2;
		}
		IEFJJDIPBFP.JPCFHINBFMJ.AEPHPDAIKNC(text2);
		IEFJJDIPBFP.JPCFHINBFMJ.KEJPNJJNEFB();
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1148u, KMEGBMDHFDP);
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, APEHCDKOCDL);
		Singleton<MessageSystemEx>.Instance.AddListener(2020u, APEHCDKOCDL);
		Singleton<MessageSystemEx>.Instance.AddListener(120001u, HHNCJLOLOIJ);
		Singleton<MessageSystemEx>.Instance.AddListener(1211u, NPMNAGMKHEL);
		Singleton<MessageSystemEx>.Instance.AddListener(1602u, BMIMIFLBKPF);
		Singleton<MessageSystemEx>.Instance.AddListener(120010u, NEDLPDCNKLB);
		Singleton<MessageSystemEx>.Instance.AddListener(1378u, MJHBANMAHJN);
		MLMKNPCIAIB(42202u, (DNJBEJGCEKM message) =>
		{
			if (Singleton<HAICIEFCEOB>.Instance.LABJAOOPEEP() && Singleton<HAICIEFCEOB>.Instance.LNJKGBOJJID() != 0)
			{
				if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIGashaponRewardTipsDialog))
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(42201u, null);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGashaponRewardTipsDialog);
				}
			}
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		BLHNJHGKCPH = true;
		KEKOEHNMDFF.OFCHJEBIIKP();
	}

	private void NAEILJLDEPP()
	{
		ODEBDCDNHJF();
		CNCOLMNEMIE = new OCGIHANOCDH(EJBAFIEOODL.GHHMGPGKEBD());
		MIEEJCBKFPH();
		FADLIAOMDFA.KJKHOEOBEPE(JLDANEKNAAH: true);
		CNCOLMNEMIE?.AGHHMENBCAK(Singleton<HAICIEFCEOB>.Instance.LABJAOOPEEP() && Singleton<HAICIEFCEOB>.Instance.JLBJDKJIILK(AOIAFIJENDI?.CNDOPKAALBE ?? 0));
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = NNHIIEKMBGE;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = FFIHABJCMFF;
		MHCKECCEIAH.DCCGIKDBLPO(KFBKCEAEOEP).onClick = OEOPMDLNFED;
		MHCKECCEIAH.DCCGIKDBLPO(LHMNPIDIJIE).onClick = MEBGPKLLOPA;
		MHCKECCEIAH.DCCGIKDBLPO(NFNOIBLACGO).onClick = HJCPADLPHLE;
		MHCKECCEIAH.DCCGIKDBLPO(NAOJFEMEPIJ).onClick = HGLLOKCPLEN;
		MHCKECCEIAH.DCCGIKDBLPO(HEBIDPCCMKM).onClick = JEICBFLEANK;
		MHCKECCEIAH.DCCGIKDBLPO(GLPHHJCHKMA).onClick = NEGOCOLBEAH;
		MHCKECCEIAH.DCCGIKDBLPO(FFPAFPJDLEO).onClick = NEGOCOLBEAH;
		MHCKECCEIAH.DCCGIKDBLPO(CLHDGNLJFPI).onClick = NEGOCOLBEAH;
		MHCKECCEIAH.DCCGIKDBLPO(IOFLPOIDKJN).onClick = NEGOCOLBEAH;
		MHCKECCEIAH.DCCGIKDBLPO(HNJFBCHBHPC).onClick = NDBPHFFBFKD;
		MHCKECCEIAH.DCCGIKDBLPO(BEJNDBHAMEJ).onClick = NDBPHFFBFKD;
		MHCKECCEIAH.DCCGIKDBLPO(PKGLNGCDFJC).onClick = AGJFMPAHGIP;
		MHCKECCEIAH.DCCGIKDBLPO(NJDPCBMPECC).onClick = (GameObject BPHHALPPCME) =>
		{
			if (!NELAGANGELA && !CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				MEIKNKKOEPM();
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(EDFJHDIIOOL).onClick = (GameObject BPHHALPPCME) =>
		{
			if (!NELAGANGELA && !CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				MEIKNKKOEPM();
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(KOALFILJDEK).onClick = (GameObject BPHHALPPCME) =>
		{
			if (!NELAGANGELA && !CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				MEIKNKKOEPM();
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(FMLDKOBFDNF).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(FEOMMLNPOCK).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF6*/;
		};
	}

	private void MEIKNKKOEPM(bool FFMJILNIBDN = false)
	{
		if (EAKAPKHCFPK())
		{
			int bOGPDIFEPMG = ((AOIAFIJENDI.NLCEOGLCJCH == 5) ? 8 : Singleton<HAICIEFCEOB>.Instance.OOOGFDLMIFC());
			if (Singleton<HAICIEFCEOB>.Instance.BPEKBJFKJHO(bOGPDIFEPMG, AOIAFIJENDI.JKBFIAPPDKF, (int AMFFOKNDHDO) =>
			{
				IPPGFLCMMBM CS_0024_003C_003E8__locals8 = new IPPGFLCMMBM();
				CS_0024_003C_003E8__locals8._003C_003E4__this = this;
				CS_0024_003C_003E8__locals8.lack = AMFFOKNDHDO;
				if (CS_0024_003C_003E8__locals8.lack != 0)
				{
					NELAGANGELA = true;
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGashaponExchangeDialog, new KGPFIFEDMAG.AFJLPMOOODD(KGPFIFEDMAG.MICAIOCOGJG.Gacha, AOIAFIJENDI.CNDOPKAALBE, CS_0024_003C_003E8__locals8.lack, EKEBAFMOLAM, (object BPHHALPPCME) =>
					{
						NELAGANGELA = false;
					}, (object ret) =>
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.NELAGANGELA = false;
						if ((int)ret == -1000001)
						{
							OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals8._003C_003E4__this.AOIAFIJENDI.MBLMHLDEJFD);
							Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(oIJFLKHENML.CGAJBPEBJML, (uint)CS_0024_003C_003E8__locals8.lack, (int JENJHNLHGFO) =>
							{
								if (JENJHNLHGFO.PDGJBGCPCDD())
								{
									CS_0024_003C_003E8__locals8._003C_003E4__this.MEIKNKKOEPM();
								}
							});
						}
					}));
				}
			}, out var IMKPLHNLGFA))
			{
				DJIKKKFIAJE(IMKPLHNLGFA);
			}
		}
	}

	private void MJHBANMAHJN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NELAGANGELA = false;
	}

	private string IKGGLHFGFJJ()
	{
		List<string> list = new List<string>
		{
			"A", "B", "C", "D", "E", "H", "K", "M", "N", "P",
			"R", "S", "V", "Y"
		};
		return $"{list.get_Item(UnityEngine.Random.Range(1, 14))}{UnityEngine.Random.Range(100, 999)}-{UnityEngine.Random.Range(100, 999)}-{UnityEngine.Random.Range(100, 999)}";
	}

	[CompilerGenerated]
	private void CPAFOICABFF(int FBALCCPOKGO)
	{
		NELAGANGELA = false;
	}

	private void LILLIBNDLGM(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		NCCIEPHBFDK nCCIEPHBFDK = HBGEGDEBLMF.get_Item(JEEJEINCEHB);
		Text text = ((AOIAFIJENDI.JNEHDFNPICI == 0) ? DGMNGLLFJCC : JELPFKFDOPO);
		if (AOIAFIJENDI.NLCEOGLCJCH != 5 && AOIAFIJENDI.NLCEOGLCJCH != 6 && AOIAFIJENDI.NLCEOGLCJCH != 7)
		{
			text.text = HOMJKCMHFCE.CEKDGPMKOLP(107008, nCCIEPHBFDK.KAALFCONENL.AMHINKGEENA.ToString());
		}
		else if (AOIAFIJENDI.NLCEOGLCJCH == 6 || AOIAFIJENDI.NLCEOGLCJCH == 7)
		{
			IECBCGLGBGM iECBCGLGBGM = Singleton<HAICIEFCEOB>.Instance.EJPMLIBEKFI(nCCIEPHBFDK.KAALFCONENL.CNDOPKAALBE);
			int num = ((iECBCGLGBGM != null && (iECBCGLGBGM == null || iECBCGLGBGM.FDDLILPKBME)) ? 1 : 0);
			text.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(440037), nCCIEPHBFDK.KAALFCONENL.AMHINKGEENA.ToString(), num.ToString());
		}
		else
		{
			MBBBBAPGLKO.text = HOMJKCMHFCE.OEFJKLGKDEC(260016);
			HIJHBOIFDKF.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(103005)} {$"{AOIAFIJENDI.GMBBBCJOBAB - Singleton<HAICIEFCEOB>.Instance.PGBAGBPBCHP(AOIAFIJENDI.CNDOPKAALBE)}/{AOIAFIJENDI.GMBBBCJOBAB}"}";
		}
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA && HOODPHCHHCC)
		{
			JEEJEINCEHB = 0;
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}
	}

	[CompilerGenerated]
	private void EAFIPPDNBHJ(GameObject BPHHALPPCME)
	{
		if (!NELAGANGELA && !CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			MEIKNKKOEPM();
		}
	}

	[CompilerGenerated]
	private void LECDKAGBBBC(object BPHHALPPCME)
	{
		Vector2 vector = HNPDKPBBNJF.LMCJEDNDHFI(CFKKFOLDPOO.gameObject);
		Vector2 vector2 = HNPDKPBBNJF.LMCJEDNDHFI(CFKKFOLDPOO.transform.parent.gameObject);
		if (vector.y > vector2.y)
		{
			CFKKFOLDPOO.transform.localPosition = new Vector3(CFKKFOLDPOO.transform.localPosition.x, CFKKFOLDPOO.transform.localPosition.y + vector.y - vector2.y, 0f);
		}
	}

	private void OLNPFAHJDMN(object FBALCCPOKGO)
	{
		if ((int)FBALCCPOKGO == -1000001)
		{
			JPJKNPNCHDD();
			APEHCDKOCDL();
		}
		else
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(120143), HOMJKCMHFCE.OEFJKLGKDEC(107071), MessageBox.MNHIMMPCGOE.eMidBtn);
			NELAGANGELA = false;
		}
	}

	private void BMIMIFLBKPF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JKIODHKLOMK = true;
	}

	private void ONEMONIFOFJ()
	{
		List<EPDEPFDGKEI> list = Singleton<HAICIEFCEOB>.Instance.LDIBIJPAEDJ();
		ScrollListChild scrollListChild = CFKKFOLDPOO.GGIKAPJFCNL<ScrollListChild>();
		if (scrollListChild != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				EPDEPFDGKEI ePDEPFDGKEI = list.get_Item(i);
				NCCIEPHBFDK nCCIEPHBFDK = new NCCIEPHBFDK(scrollListChild.GHHMGPGKEBD());
				nCCIEPHBFDK.PKBKGFGNFBL(i, ePDEPFDGKEI, JANJCJEIHJC);
				HBGEGDEBLMF.Add(nCCIEPHBFDK);
				if (CBBAKJHGBMD != 0 && ePDEPFDGKEI.CNDOPKAALBE == CBBAKJHGBMD)
				{
					JEEJEINCEHB = i;
					CBBAKJHGBMD = 0;
				}
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(CFKKFOLDPOO);
		if (HBGEGDEBLMF.Count > 0)
		{
			if (JEEJEINCEHB >= HBGEGDEBLMF.Count)
			{
				JEEJEINCEHB = 0;
			}
			EBPOFLJGDIC.DHNDPMHPEJB(CFKKFOLDPOO.transform);
			EBPOFLJGDIC.JDDIIOKDCEM(CFKKFOLDPOO, HBGEGDEBLMF.get_Item(JEEJEINCEHB).IIOABMACGMK, MJCHDMEICGH: true);
			JANJCJEIHJC(HBGEGDEBLMF.get_Item(JEEJEINCEHB));
		}
	}

	private bool EAKAPKHCFPK()
	{
		if (Singleton<BPFIACAHPME>.Instance.PCJKOPCIGGJ().Count + 10 > LKPKEOCIFAI.NFHGNKKDPII.JJPHDHBBFDD)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(107075));
			NELAGANGELA = false;
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private void IILDJJCFONK(int AMFFOKNDHDO)
	{
		IPPGFLCMMBM CS_0024_003C_003E8__locals8 = new IPPGFLCMMBM();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.lack = AMFFOKNDHDO;
		if (CS_0024_003C_003E8__locals8.lack == 0)
		{
			return;
		}
		NELAGANGELA = true;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGashaponExchangeDialog, new KGPFIFEDMAG.AFJLPMOOODD(KGPFIFEDMAG.MICAIOCOGJG.Gacha, AOIAFIJENDI.CNDOPKAALBE, CS_0024_003C_003E8__locals8.lack, EKEBAFMOLAM, (object BPHHALPPCME) =>
		{
			NELAGANGELA = false;
		}, (object ret) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.NELAGANGELA = false;
			if ((int)ret == -1000001)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals8._003C_003E4__this.AOIAFIJENDI.MBLMHLDEJFD);
				Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(oIJFLKHENML.CGAJBPEBJML, (uint)CS_0024_003C_003E8__locals8.lack, (int JENJHNLHGFO) =>
				{
					if (JENJHNLHGFO.PDGJBGCPCDD())
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.MEIKNKKOEPM();
					}
				});
			}
		}));
	}

	private void AGJFMPAHGIP(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA)
		{
			FCPFJMCFCGM.CAKHNMMAANH lCHDHKPOFMB = new FCPFJMCFCGM.CAKHNMMAANH(AOIAFIJENDI.CNDOPKAALBE);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGashaponOrderUpDialog, lCHDHKPOFMB);
		}
	}

	private void APEHCDKOCDL(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		HEJHIJMKHOD();
		LILLIBNDLGM(DKMPBDOFJNA);
		MIEEJCBKFPH();
	}

	[CompilerGenerated]
	private void FJDGLBJNAJP(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL != OPAIOHOAACK.Gacha && HOODPHCHHCC && !BLHNJHGKCPH)
		{
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Gacha);
		}
		if (AOIAFIJENDI == null || AOIAFIJENDI.OLHCEDOOEKK == 0L || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() <= AOIAFIJENDI.OLHCEDOOEKK)
		{
			return;
		}
		JEEJEINCEHB = 1;
		foreach (NCCIEPHBFDK item in HBGEGDEBLMF)
		{
			item.MHEEICBDOEE();
		}
		HBGEGDEBLMF.Clear();
		ONEMONIFOFJ();
		Singleton<MessageSystemEx>.Instance.SendMessage(42203u);
	}

	private void NEDLPDCNKLB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM != null && Convert.ToUInt32(DKMPBDOFJNA.PGLIFEADPLM) == AOIAFIJENDI.CNDOPKAALBE)
		{
			PELHFINLPCK(AOIAFIJENDI);
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BLHNJHGKCPH = false;
		NELAGANGELA = false;
		if (JKIODHKLOMK)
		{
			JKIODHKLOMK = false;
			LoggerHelper.Info("isGetSSR");
			if (GameRoot.Instance.ChannelType == PlatformSetting.ChannelType.HaoPlay)
			{
				LoggerHelper.Info("isGetSSR HaoPlay");
				HAICIEFCEOB.CMNOLNILEEG();
			}
			else if (HAICIEFCEOB.KCEFMFILNGE())
			{
				if (Application.platform == RuntimePlatform.Android)
				{
					LoggerHelper.Info("isGetSSR IsNeedRequestPreview Android");
					HAICIEFCEOB.CMNOLNILEEG();
				}
				else
				{
					LoggerHelper.Info("isGetSSR IsNeedRequestPreview IOS");
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComMobileRatingDialog);
				}
			}
		}
		KCCOCKNGGJB();
		if (!HBGEGDEBLMF.get_Item(JEEJEINCEHB).KAALFCONENL.CPFDFBDLDFF)
		{
			foreach (NCCIEPHBFDK item in HBGEGDEBLMF)
			{
				item.MHEEICBDOEE();
			}
			HBGEGDEBLMF.Clear();
			ONEMONIFOFJ();
		}
		else
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(CFKKFOLDPOO);
			if (HBGEGDEBLMF.Count > 0)
			{
				if (JEEJEINCEHB >= HBGEGDEBLMF.Count)
				{
					JEEJEINCEHB = 0;
				}
				JANJCJEIHJC(HBGEGDEBLMF.get_Item(JEEJEINCEHB));
			}
		}
		NCCIEPHBFDK nCCIEPHBFDK = HBGEGDEBLMF.get_Item(JEEJEINCEHB);
		PELHFINLPCK(nCCIEPHBFDK.KAALFCONENL);
		if (nCCIEPHBFDK.KAALFCONENL.NLCEOGLCJCH != 3 && nCCIEPHBFDK.KAALFCONENL.NLCEOGLCJCH != 5 && nCCIEPHBFDK.KAALFCONENL.NLCEOGLCJCH != 6)
		{
			EOBHELMIIEL.SetTrigger("Switch");
		}
		HMEDFPFPEAH();
		if (HBGEGDEBLMF.get_Item(JEEJEINCEHB).KAALFCONENL.CPFDFBDLDFF)
		{
			EBPOFLJGDIC.DHNDPMHPEJB(CFKKFOLDPOO.transform);
			EBPOFLJGDIC.JDDIIOKDCEM(CFKKFOLDPOO, HBGEGDEBLMF.get_Item(JEEJEINCEHB).IIOABMACGMK, MJCHDMEICGH: true);
		}
	}

	private void EKEBAFMOLAM(object FBALCCPOKGO)
	{
		if ((int)FBALCCPOKGO == -1000001)
		{
			MEIKNKKOEPM(FFMJILNIBDN: true);
			APEHCDKOCDL();
		}
		else
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(120143), HOMJKCMHFCE.OEFJKLGKDEC(107071), MessageBox.MNHIMMPCGOE.eMidBtn);
			NELAGANGELA = false;
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		ODDAPEMABAE.gameObject.KLCJCELOAKB(AOIAFIJENDI.NLCEOGLCJCH == 1 && !Singleton<HAICIEFCEOB>.Instance.HOPFGCLOKJK);
		KCCOCKNGGJB();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		FMLDKOBFDNF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_OrderOne");
		NJDPCBMPECC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_OrderTen");
		NNOMAIIGAEC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Banner");
		DGMNGLLFJCC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftTime");
		PNHLEJNIGAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_OrderOneName");
		DHMHLHOBDDG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_OrderTenName");
		DGFNKNNGACG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PickUpChr1Name");
		IBEIENEOLHK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PickUpChr2Name");
		IDHJDKMFPLG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PickUpWeapon1Name");
		EBEEGOJPHKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PickUpWeapon2Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		LAAFPKIIJNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chr");
		DOONCMBDFGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrAttribute1");
		EOHKIBBGMPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrAttribute2");
		PEJCMBNKEPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Date");
		KFNGKILPOML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Weapon");
		CJGPINKOFDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponAttribute1");
		OAIHKNEAOPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponAttribute2");
		KFBKCEAEOEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ShopMobile");
		CFKKFOLDPOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mContent_LeftTabMobile");
		NCOKOLEJANH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpOrder");
		OCEALFGBKCK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUp");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		NLOLDCCPDKI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UpName");
		FEOMMLNPOCK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_UpOne");
		KOALFILJDEK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_UpTen");
		JELPFKFDOPO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UpLeftTime");
		KEKOEHNMDFF = EBPOFLJGDIC.GMBACJEEACH<CriSimpleVideoPlayer>("mVideo_Bg");
		HHPKODDDDIA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UpTitle");
		HFHHCDLPMDB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PreviewRedpoint");
		LHMNPIDIJIE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Shop");
		KPLMBLGFGHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Discount");
		DHEAJHMJKHD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Newbie");
		DFPEIJKODBM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_One");
		HIJHBOIFDKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NewbieLeft");
		JHKIKNJKKJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWeaponName");
		KLDJONFHKHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponName");
		HEBIDPCCMKM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WeaponPreview");
		JIOHEHAHCEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponRedPoint");
		MDBKFKGEJPO = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mCount_Order");
		LPCCHIDGNFF = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mCount_Up");
		NGKBJFMIKIF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RandomNum");
		NFNOIBLACGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_OptionReward");
		PEMJEHFCJID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_OptionNum");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
		MBBBBAPGLKO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftTimeNew");
		IBIIMNELODA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleNew");
		NPDPFIFDNLB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TenNumNew");
		EDFJHDIIOOL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_OrderTenNew");
		JBBAJDGAAGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OptionalRedPoint");
		MGIMPJGCFGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OptionalRedPointFx");
		EOGMHGGPDGB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpListDuty");
		FIILBPENNDM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Duty");
		JLJOHOMBBEP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Duty");
		BJCAFADOGCO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DutyName");
		OIKMIKGHPGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DutyFeature");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		NCFPKOCHFPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SelectAvatar");
		FBBLKHMNBON = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelectName");
		ENMEPIFCPBE = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mCount_Select");
		KANJBPJFHMH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelectCounter");
		GLPHHJCHKMA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SelectAvatar");
		IOFLPOIDKJN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SwitchUp");
		DIABMICAFJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponUp");
		GHBGCOHOGHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponUpHint");
		HNJFBCHBHPC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WeaponUp");
		CJOJDCBCGLM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponConsume");
		NEFEMADHKGK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponAction");
		BEJNDBHAMEJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SwitchWeaponUp");
		MFILCCAMDPM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OrderDuty");
		CPNFNODDHEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OrderUp");
		JCBHEFCGCJP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_OrderUpName");
		ECHMJJDOLGF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_OrderUpInfo");
		HNKEIHBENOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OrderUpNone");
		FEFJKCBOKKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OrderUpChr");
		OHLEGOOEALF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OrderUpWeapon");
		CAPIANDFFDO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_OrderUpChr");
		IDFEKHNJFPC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_OrderUpWeapon");
		PKGLNGCDFJC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_OrderUp");
		FPPEFFDIGMM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPicture");
		PMEOOJGIODJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Element");
		KEHGLNKGCKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bg");
		OKCCEGOBNDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewbieSelectNode");
		FFPAFPJDLEO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_NewbieSelect");
		AHEDELPKHIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewbieSelectBtn");
		NEMOOHGHDEO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewbieSwitchNode");
		CLHDGNLJFPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_NewbieSwitch");
		LHNCHBAJLGM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NewbieSelectName");
		AHMAPFFNAEH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NewbieSelectIcon");
		OFJILCPMJGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRightNew");
		JOKBBOOFHOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPicture_New");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		EJBAFIEOODL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Reward");
		DICPGCHAKJE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_NormalOne");
		IBJKAEEHJOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_NormalTen");
		EMHKDKCBKPM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_UpOne");
		OJJMHNLFEDL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_UpTen");
	}

	[CompilerGenerated]
	private void IFEHHELJDBC(GameObject BPHHALPPCME)
	{
		if (!NELAGANGELA && !CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			MEIKNKKOEPM();
		}
	}

	private void NPMNAGMKHEL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (POFHCIADEBN != null)
		{
			POFHCIADEBN.initialTime = 18.0;
			POFHCIADEBN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		}
	}

	private void ONLDEJINHBA(EPDEPFDGKEI IDPFLGLLMFL)
	{
		string text = "";
		if (IDPFLGLLMFL.NLCEOGLCJCH != 6)
		{
			text = IDPFLGLLMFL.NGJGPIPFKIA;
		}
		else
		{
			IECBCGLGBGM iECBCGLGBGM = Singleton<HAICIEFCEOB>.Instance.EJPMLIBEKFI(IDPFLGLLMFL.CNDOPKAALBE);
			if (iECBCGLGBGM == null || (iECBCGLGBGM != null && iECBCGLGBGM.LCHBPNMACIJ == 0))
			{
				return;
			}
			AGCFGEGKAGE dataById = LKPKEOCIFAI.HIOJGMIFDBI.GetDataById(iECBCGLGBGM.LCHBPNMACIJ);
			if (dataById != null)
			{
				text = dataById.NGJGPIPFKIA;
			}
		}
		string lJOKKHADJFE = "GunGet/" + text + ".usm";
		KEKOEHNMDFF.OEPFMFBLPKH(lJOKKHADJFE);
	}

	private void FMGILPNDNMA(Dictionary<uint, uint> JHNHGDPCHHB)
	{
		NELAGANGELA = true;
		Singleton<HAICIEFCEOB>.Instance.JPKIIJDFLKE(AOIAFIJENDI.CNDOPKAALBE, JHNHGDPCHHB, (int FBALCCPOKGO) =>
		{
			NELAGANGELA = false;
		});
	}

	[CompilerGenerated]
	private void AONELBMJLFA(GameObject BPHHALPPCME)
	{
		if (!NELAGANGELA && !CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			MEIKNKKOEPM();
		}
	}

	private void HEJHIJMKHOD()
	{
		PGEBGNGBDFE CS_0024_003C_003E8__locals26 = new PGEBGNGBDFE();
		CS_0024_003C_003E8__locals26._003C_003E4__this = this;
		bool flag = AOIAFIJENDI.NLCEOGLCJCH == 5;
		CS_0024_003C_003E8__locals26.isNormal = AOIAFIJENDI.JNEHDFNPICI == 0;
		int bOGPDIFEPMG = 1;
		int bOGPDIFEPMG2 = (flag ? 8 : 10);
		CS_0024_003C_003E8__locals26.lackCountOne = 0;
		CS_0024_003C_003E8__locals26.lackCountTen = 0;
		Singleton<HAICIEFCEOB>.Instance.BPEKBJFKJHO(bOGPDIFEPMG, AOIAFIJENDI.JKBFIAPPDKF, (int lack) =>
		{
			CS_0024_003C_003E8__locals26.lackCountOne = lack;
		}, out CS_0024_003C_003E8__locals26.costMapOne);
		Singleton<HAICIEFCEOB>.Instance.BPEKBJFKJHO(bOGPDIFEPMG2, AOIAFIJENDI.JKBFIAPPDKF, (int lack) =>
		{
			CS_0024_003C_003E8__locals26.lackCountTen = lack;
		}, out CS_0024_003C_003E8__locals26.costMapTen);
		CS_0024_003C_003E8__locals26.scrollListChildOne = (CS_0024_003C_003E8__locals26.isNormal ? DICPGCHAKJE : EMHKDKCBKPM);
		CS_0024_003C_003E8__locals26.scrollListChildTen = (CS_0024_003C_003E8__locals26.isNormal ? IBJKAEEHJOP : OJJMHNLFEDL);
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(AOIAFIJENDI.MBLMHLDEJFD);
		CS_0024_003C_003E8__locals26.indices = new int[4];
		Color color = (CS_0024_003C_003E8__locals26.isNormal ? OGHFECDKBND.IMGCEMFKKDC : OGHFECDKBND.JPDCCPKBBJJ("EFEFEF"));
		Color pKGCJACBLPD = OGHFECDKBND.PKGCJACBLPD;
		foreach (uint item in AOIAFIJENDI.JKBFIAPPDKF.AEADJFDDBCP)
		{
			CS_0024_003C_003E8__locals26.DLOCNKHODNO(item, isBasicTicket: false, isOne: false, color);
			CS_0024_003C_003E8__locals26.DLOCNKHODNO(item, isBasicTicket: false, isOne: true, color);
		}
		CS_0024_003C_003E8__locals26.DLOCNKHODNO(oIJFLKHENML.IHCHOJFOAAJ, isBasicTicket: true, isOne: true, (CS_0024_003C_003E8__locals26.lackCountOne > 0) ? pKGCJACBLPD : color);
		CS_0024_003C_003E8__locals26.DLOCNKHODNO(oIJFLKHENML.IHCHOJFOAAJ, isBasicTicket: true, isOne: false, (CS_0024_003C_003E8__locals26.lackCountTen > 0) ? pKGCJACBLPD : color);
		for (int num = CS_0024_003C_003E8__locals26.indices[0]; num < MMHHJBMNFPB.Count; num++)
		{
			MMHHJBMNFPB.get_Item(num).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int num2 = CS_0024_003C_003E8__locals26.indices[1]; num2 < DAKCECCEOOJ.Count; num2++)
		{
			DAKCECCEOOJ.get_Item(num2).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int num3 = CS_0024_003C_003E8__locals26.indices[2]; num3 < ONMKCEGOHFD.Count; num3++)
		{
			ONMKCEGOHFD.get_Item(num3).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int num4 = CS_0024_003C_003E8__locals26.indices[3]; num4 < GCGBEOKCLPA.Count; num4++)
		{
			GCGBEOKCLPA.get_Item(num4).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		if (CS_0024_003C_003E8__locals26.isNormal)
		{
			NPDPFIFDNLB.color = ((CS_0024_003C_003E8__locals26.lackCountTen > 0) ? pKGCJACBLPD : OGHFECDKBND.JPDCCPKBBJJ("EFEFEF"));
		}
		if (flag)
		{
			NPDPFIFDNLB.text = "×8";
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1148u, KMEGBMDHFDP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, APEHCDKOCDL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2020u, APEHCDKOCDL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1448u, CPNACODMMHN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(120001u, HHNCJLOLOIJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1211u, NPMNAGMKHEL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1602u, BMIMIFLBKPF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(120010u, NEDLPDCNKLB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1378u, MJHBANMAHJN);
		NELAGANGELA = false;
		FHFPLOCGPND = OPAIOHOAACK.None;
		foreach (NCCIEPHBFDK item in HBGEGDEBLMF)
		{
			item.MHEEICBDOEE();
		}
		ODEBDCDNHJF();
		foreach (JANGJPBDIHK item2 in MMHHJBMNFPB)
		{
			item2.MHEEICBDOEE();
		}
		MMHHJBMNFPB.Clear();
		foreach (JANGJPBDIHK item3 in DAKCECCEOOJ)
		{
			item3.MHEEICBDOEE();
		}
		DAKCECCEOOJ.Clear();
		foreach (JANGJPBDIHK item4 in ONMKCEGOHFD)
		{
			item4.MHEEICBDOEE();
		}
		ONMKCEGOHFD.Clear();
		foreach (JANGJPBDIHK item5 in GCGBEOKCLPA)
		{
			item5.MHEEICBDOEE();
		}
		GCGBEOKCLPA.Clear();
		HBGEGDEBLMF.Clear();
		if (BFMFECADMMB != null)
		{
			BFMFECADMMB.OFCHJEBIIKP();
			BFMFECADMMB = null;
		}
		if (AEHJBBANGFP != null)
		{
			AEHJBBANGFP.OFCHJEBIIKP();
			AEHJBBANGFP = null;
		}
		if (EOAENEJFIHG != null)
		{
			EOAENEJFIHG.OFCHJEBIIKP();
			EOAENEJFIHG = null;
		}
		if (MEJHAJOCDNN != null)
		{
			MEJHAJOCDNN.KFLIDJDIOIC(JLDANEKNAAH: false);
			MEJHAJOCDNN.OOEDHPKCPPJ();
		}
		MEJHAJOCDNN = null;
		Singleton<FBMILMFLJFI>.Instance.LOMMDGKGONB(OPAIOHOAACK.Gacha);
	}

	private void OEOPMDLNFED(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA && HOODPHCHHCC && AOIAFIJENDI != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaProbabilityDetailsDialog, AOIAFIJENDI);
		}
	}

	private void NEGOCOLBEAH(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA)
		{
			HJOAJIFEAKM.MPCNJAACAOF lCHDHKPOFMB = new HJOAJIFEAKM.MPCNJAACAOF(AOIAFIJENDI.CNDOPKAALBE);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGashaponChrSelUpDialog, lCHDHKPOFMB);
		}
	}

	private void JPJKNPNCHDD(bool FFMJILNIBDN = false)
	{
		ILAIPGFFKAA CS_0024_003C_003E8__locals10 = new ILAIPGFFKAA();
		CS_0024_003C_003E8__locals10.isCalledFromTicketBought = FFMJILNIBDN;
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		if (EAKAPKHCFPK() && Singleton<HAICIEFCEOB>.Instance.BPEKBJFKJHO(Singleton<HAICIEFCEOB>.Instance.BCCHPFGFIJC(), AOIAFIJENDI.JKBFIAPPDKF, (int lack) =>
		{
			if (lack != 0 && !CS_0024_003C_003E8__locals10.isCalledFromTicketBought)
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.NELAGANGELA = true;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGashaponExchangeDialog, new KGPFIFEDMAG.AFJLPMOOODD(KGPFIFEDMAG.MICAIOCOGJG.Gacha, CS_0024_003C_003E8__locals10._003C_003E4__this.AOIAFIJENDI.CNDOPKAALBE, 1, CS_0024_003C_003E8__locals10._003C_003E4__this.OLNPFAHJDMN, (object o) =>
				{
					CS_0024_003C_003E8__locals10._003C_003E4__this.NELAGANGELA = false;
				}, (object ret) =>
				{
					CS_0024_003C_003E8__locals10._003C_003E4__this.NELAGANGELA = false;
					if ((int)ret == -1000001)
					{
						OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals10._003C_003E4__this.AOIAFIJENDI.MBLMHLDEJFD);
						Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(oIJFLKHENML.CGAJBPEBJML, 1u, (int errorCode) =>
						{
							CS_0024_003C_003E8__locals10._003C_003E4__this.JPJKNPNCHDD();
						});
					}
				}));
			}
		}, out var IMKPLHNLGFA))
		{
			FMGILPNDNMA(IMKPLHNLGFA);
		}
	}

	private void HGOHECHPDNE()
	{
		JOOIAKEOBAJ = true;
		Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
		MLLNNPOCEDM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
	}

	private void KMEGBMDHFDP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NELAGANGELA = false;
	}

	private void MIEEJCBKFPH()
	{
		CNCOLMNEMIE?.OOBMAFNFHCM();
	}

	private void NNHIIEKMBGE(GameObject PJIBLJBPEAO)
	{
		if (!NELAGANGELA && HOODPHCHHCC)
		{
			FHFPLOCGPND = OPAIOHOAACK.None;
			JEEJEINCEHB = 0;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}
}
