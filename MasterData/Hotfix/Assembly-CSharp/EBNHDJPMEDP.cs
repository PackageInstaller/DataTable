using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Lobby.Darkov.BadgeDisplay;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EBNHDJPMEDP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class NDHINJPODMP
	{
		public readonly DarkovBadgeDisplayBinding IACIIGHNBGN;

		public NDHINJPODMP(DarkovBadgeDisplayBinding NFOHEPHCHGM)
		{
			IACIIGHNBGN = NFOHEPHCHGM;
		}
	}

	private sealed class KPFDBLGFJKG : global::EDELCGCIDME<NPBOBPCDFKG>
	{
		[CompilerGenerated]
		private sealed class JLPPIJDAENA
		{
			public KPFDBLGFJKG _003C_003E4__this;

			public bool ascend;

			public JLPPIJDAENA()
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

			internal int LAHGCCKLGOD(NPBOBPCDFKG left, NPBOBPCDFKG right)
			{
				int num = _003C_003E4__this.LCHJEOPGGJH.EOBFHOBHCEC(right.HFECNFHCGGM).CompareTo(_003C_003E4__this.LCHJEOPGGJH.EOBFHOBHCEC(left.HFECNFHCGGM));
				if (num != 0)
				{
					return num;
				}
				num = _003C_003E4__this.LCHJEOPGGJH.CMCJKNLCJNA.Contains(right.HFECNFHCGGM).CompareTo(_003C_003E4__this.LCHJEOPGGJH.CMCJKNLCJNA.Contains(left.HFECNFHCGGM));
				if (num != 0)
				{
					return num;
				}
				num = left.IILPPJKCLIO.CompareTo(right.IILPPJKCLIO);
				if (num == 0)
				{
					num = left.HFECNFHCGGM.CompareTo(right.HFECNFHCGGM);
				}
				if (!ascend)
				{
					return -num;
				}
				return num;
			}
		}

		private readonly EBNHDJPMEDP LCHJEOPGGJH;

		public string MOLMKCBPIAH => HOMJKCMHFCE.OEFJKLGKDEC(220068);

		public void JDFJOKBIIHK(List<NPBOBPCDFKG> JPFCMHEDDEJ, bool JOOGCPECIOF)
		{
			JLPPIJDAENA CS_0024_003C_003E8__locals7 = new JLPPIJDAENA();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			CS_0024_003C_003E8__locals7.ascend = JOOGCPECIOF;
			JPFCMHEDDEJ.Sort((NPBOBPCDFKG left, NPBOBPCDFKG right) =>
			{
				int num = CS_0024_003C_003E8__locals7._003C_003E4__this.LCHJEOPGGJH.EOBFHOBHCEC(right.HFECNFHCGGM).CompareTo(CS_0024_003C_003E8__locals7._003C_003E4__this.LCHJEOPGGJH.EOBFHOBHCEC(left.HFECNFHCGGM));
				if (num != 0)
				{
					return num;
				}
				num = CS_0024_003C_003E8__locals7._003C_003E4__this.LCHJEOPGGJH.CMCJKNLCJNA.Contains(right.HFECNFHCGGM).CompareTo(CS_0024_003C_003E8__locals7._003C_003E4__this.LCHJEOPGGJH.CMCJKNLCJNA.Contains(left.HFECNFHCGGM));
				if (num != 0)
				{
					return num;
				}
				num = left.IILPPJKCLIO.CompareTo(right.IILPPJKCLIO);
				if (num == 0)
				{
					num = left.HFECNFHCGGM.CompareTo(right.HFECNFHCGGM);
				}
				return (!CS_0024_003C_003E8__locals7.ascend) ? (-num) : num;
			});
		}

		public KPFDBLGFJKG(EBNHDJPMEDP DOOKDDOEPED)
		{
			LCHJEOPGGJH = DOOKDDOEPED;
		}
	}

	[CompilerGenerated]
	private sealed class FEDJOKGFFPN
	{
		public EBNHDJPMEDP _003C_003E4__this;

		public NPBOBPCDFKG badge;

		public FEDJOKGFFPN()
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

		internal void BICOMKGPMGH()
		{
			_003C_003E4__this.MIEILJDFAGB(badge.HFECNFHCGGM);
		}
	}

	[CompilerGenerated]
	private sealed class NLPFKIIDPNA
	{
		public EBNHDJPMEDP _003C_003E4__this;

		public uint itemId;

		internal void APJOCNDOBMA(Vector3 mousePos, RectTransform _)
		{
			_003C_003E4__this.KANBBLAALAF(mousePos);
		}

		public NLPFKIIDPNA()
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

		internal void OCCELKEECGE(Vector3 mousePos, RectTransform _)
		{
			_003C_003E4__this.KOJFBJPFFGN(mousePos);
		}

		internal bool JMOFOIHEFCH(Vector3 mousePos, RectTransform _)
		{
			return _003C_003E4__this.FGPFNHBPAPL(itemId, mousePos);
		}
	}

	[CompilerGenerated]
	private sealed class BABFJMCOFIA
	{
		public NPBOBPCDFKG badge;

		public BABFJMCOFIA()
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

		internal bool GAMMFANOGKC(NPBOBPCDFKG current)
		{
			if (current.HFECNFHCGGM == badge.HFECNFHCGGM && current.IILPPJKCLIO == badge.IILPPJKCLIO)
			{
				return current.DBHNGFBALDP == badge.DBHNGFBALDP;
			}
			return false;
		}
	}

	private readonly List<NPBOBPCDFKG> NCNJFKCBDFO = new List<NPBOBPCDFKG>();

	private readonly List<NPBOBPCDFKG> FINJGJHBGMA = new List<NPBOBPCDFKG>();

	private readonly List<uint> MENEJEDGKNK = new List<uint>();

	private readonly HashSet<uint> CMCJKNLCJNA = new HashSet<uint>();

	private readonly List<RaycastResult> ILMLGGNEKAL = new List<RaycastResult>();

	private readonly RaycastHit[] BNPKJFJIMOE = new RaycastHit[32];

	private ComScreenItemV2LobbyMedal LMEBHCGBOKB;

	private DarkovBadgeDisplayBinding LHEBNPAEMOH;

	private LLHCECNLDLK CLFOFPABCMD;

	private uint IBDMAOKLCIM;

	private int EEJEGNMHOIJ;

	private bool INBOFCJAMME;

	private GameObject LICEONKPNPP;

	private GameObject MNKKIPGFCFH;

	private uint NCEMKMBFCGF;

	private uint KOLMJMAIAGJ;

	private uint HBFNICPDKFF;

	private DarkovBadgeSlotBinding JLJKEDAHEFA;

	private bool JIIBHAKPEFK;

	private bool LLDHIMNEFMJ;

	private uint CPCCEGHFPAE;

	private Vector2 ALKAOCMPJJH;

	private bool AGJCGDHPLFN;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IGFEIKOHBKA;

	private GFButton PBBPMAPEJMO;

	private GFButton LGABHCHHAKH;

	private Animator KOOFJIAGBEM;

	private Text ODBKPPCJABF;

	private GFButton ACMEHDJELIO;

	private GFButton MJJFIFEMOPC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform NFKIDPLLFGA;

	private ScrollListChild EIOLKJPFNDD;

	private GFButton AFEBKGEKMKP;

	private GFButton GIPGHLKAIJL;

	private Button NLHEFBAELJH;

	private Animator KNLOEPNJDIK;

	private RectTransform GFMFPCNNDGK;

	private RectTransform PJJNHPIECEM;

	private RectTransform OAJKAKAPMMP;

	private BAOKGOCAALM DJGKFNMBIFP
	{
		get
		{
			if (CLFOFPABCMD.MKFKIGOPDGB != NLILMJNEKPD.Edit)
			{
				if (CLFOFPABCMD.MKFKIGOPDGB != NLILMJNEKPD.Saving)
				{
					return null;
				}
				return CLFOFPABCMD.MLDPFJOOIAO;
			}
			return CLFOFPABCMD.ABJIMKGPDBK;
		}
	}

	private POCCCDAJGKG HHPMINALEPF(POCCCDAJGKG IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA.OIONPMGFGGK == 0)
		{
			return POCCCDAJGKG.LFEJBIAGOFG(LHEBNPAEMOH.ACMKDNJAOPM);
		}
		List<KeyValuePair<uint, uint>> list = new List<KeyValuePair<uint, uint>>();
		foreach (MDLIGFFKGIA item in IMJEPJKHLDA.KDJHGPCBHLB())
		{
			if (LHEBNPAEMOH.NGHAKBKGOLE(item.DCPIPPLDOFG, out var _))
			{
				list.Add(new KeyValuePair<uint, uint>(item.DCPIPPLDOFG, item.HFECNFHCGGM));
			}
		}
		return POCCCDAJGKG.HPBALHJKEFM(LHEBNPAEMOH.ACMKDNJAOPM, list);
	}

	[CompilerGenerated]
	private void AHOGOHHKNAP(GameObject NAPOICNDPCB)
	{
		LONJFMMHMNP();
	}

	[CompilerGenerated]
	private void FOJBCIMFGAK(GameObject NAPOICNDPCB)
	{
		GBGBHCHEPJI();
	}

	private void JOBLADBALGN()
	{
		foreach (LoopGridViewItem item in CMKMNMPAKDE.MPMPDFCPKKC())
		{
			MJHJCPICCOD mJHJCPICCOD = (MJHJCPICCOD)item.DMLAAAJAFLL;
			uint num = FINJGJHBGMA.get_Item(item.CKBCDPFIMLH).HFECNFHCGGM;
			mJHJCPICCOD.KAEKFEPMOGF(num == IBDMAOKLCIM);
			mJHJCPICCOD.NKKEJDKGIKJ(EOBFHOBHCEC(num));
			mJHJCPICCOD.OLFBJKKJLAN(CMCJKNLCJNA.Contains(num));
		}
	}

	private void LONJFMMHMNP()
	{
		FAPOJPEPEMC();
		if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit)
		{
			if (CLFOFPABCMD.JMABBFMKMEF)
			{
				MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(410007), (object NAPOICNDPCB) =>
				{
					MIGAMNKENKK();
				}, (object NAPOICNDPCB) =>
				{
					HPLIGMJNDKD();
				}, (object _) =>
				{
				});
			}
			else
			{
				HPLIGMJNDKD();
			}
		}
		else if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Preview)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyESMedalShowPanel);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		bool flag = CLFOFPABCMD.ABJIMKGPDBK != null && CMKMNMPAKDE.gameObject.activeInHierarchy;
		if (flag && !AGJCGDHPLFN)
		{
			BBAHFHJFANH();
			CMKMNMPAKDE.HCGEOCMKBIB();
		}
		AGJCGDHPLFN = flag;
		JBGJLHEDADO();
		if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() != this)
		{
			if (LICEONKPNPP != null || CPCCEGHFPAE != 0)
			{
				FAPOJPEPEMC();
			}
			ALIKPLAMFKF(null);
		}
		else
		{
			if (CLFOFPABCMD.MKFKIGOPDGB != NLILMJNEKPD.Edit || (LICEONKPNPP != null && KOLMJMAIAGJ == 0))
			{
				return;
			}
			Vector2 vector = Input.mousePosition;
			if (Input.GetMouseButtonDown(0))
			{
				PMMIEBHFCJB(vector, out var LIIAEDJDEMG);
				CPCCEGHFPAE = LIIAEDJDEMG?.DCPIPPLDOFG ?? 0;
				ALKAOCMPJJH = vector;
				if (CPCCEGHFPAE != 0)
				{
					MIEILJDFAGB(CLFOFPABCMD.ABJIMKGPDBK.DINABJJDKJM(CPCCEGHFPAE));
				}
			}
			if (Input.GetMouseButton(0))
			{
				if (CPCCEGHFPAE != 0 && LICEONKPNPP == null && (vector - ALKAOCMPJJH).sqrMagnitude >= (float)(EventSystem.current.pixelDragThreshold * EventSystem.current.pixelDragThreshold))
				{
					IJNLPJCDCBC(CPCCEGHFPAE, vector);
				}
				if (KOLMJMAIAGJ != 0)
				{
					KOJFBJPFFGN(vector);
				}
			}
			if (Input.GetMouseButtonUp(0))
			{
				CPCCEGHFPAE = 0u;
				if (KOLMJMAIAGJ != 0)
				{
					KANBBLAALAF(vector);
				}
			}
		}
	}

	private void JMFOJLFLLIG()
	{
		ButtonEventTriggerListener.GMBACJEEACH(ACMEHDJELIO.gameObject).onClick = (GameObject NAPOICNDPCB) =>
		{
			JCOEABCHAPO();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MJJFIFEMOPC.gameObject).onClick = (GameObject NAPOICNDPCB) =>
		{
			LMPNHPDFABF();
		};
		ButtonEventTriggerListener.GMBACJEEACH(LGABHCHHAKH.gameObject).onClick = (GameObject NAPOICNDPCB) =>
		{
			LLAACOPBBOG();
		};
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject NAPOICNDPCB) =>
		{
			LONJFMMHMNP();
		};
		ButtonEventTriggerListener.GMBACJEEACH(IGFEIKOHBKA.gameObject).onClick = (GameObject NAPOICNDPCB) =>
		{
			GBGBHCHEPJI();
		};
		ButtonEventTriggerListener.GMBACJEEACH(PBBPMAPEJMO.gameObject).onClick = (GameObject NAPOICNDPCB) =>
		{
			FHPOMBLNMHI();
		};
		ButtonEventTriggerListener.GMBACJEEACH(AFEBKGEKMKP.gameObject).onClick = (GameObject NAPOICNDPCB) =>
		{
			EOLFMBJAGPG();
		};
		ButtonEventTriggerListener.GMBACJEEACH(GIPGHLKAIJL.gameObject).onClick = (GameObject NAPOICNDPCB) =>
		{
			OCCIGKOMOFO();
		};
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		FAPOJPEPEMC();
	}

	private void IHAOPELFLOP()
	{
		KOOFJIAGBEM.SetBool("Save", CLFOFPABCMD.JMABBFMKMEF);
		JILNNIIGDOA();
		JOBLADBALGN();
		GGDJLKKNEHB();
		KKINNHHGBHC();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JEDMLNAMCIJ(CLFOFPABCMD.ABJIMKGPDBK != null);
		IPPHGLHMOEI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
		EEJEGNMHOIJ = ELCLECKEIGP.GKNNCBJCCNG().Count;
		INBOFCJAMME = Singleton<ELCLECKEIGP>.Instance.MPGMELHCDOP.OIONPMGFGGK == 0;
		CLFOFPABCMD = new LLHCECNLDLK(HHPMINALEPF(Singleton<ELCLECKEIGP>.Instance.MPGMELHCDOP));
		NCNJFKCBDFO.AddRange(Singleton<ELCLECKEIGP>.Instance.FNOJPDJNBPP());
		BEGODMCLDOM();
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
		GHIJHNBBEBK();
		JMFOJLFLLIG();
		LHEBNPAEMOH.OKNGHGBOJFD = true;
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.DarkovBadgeDisplayChanged, JKFNIEPGKLA);
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, JGDDCHLJMDM);
		IPPHGLHMOEI();
	}

	private void BBAHFHJFANH()
	{
		if (CLFOFPABCMD.ABJIMKGPDBK == null || !CMKMNMPAKDE.gameObject.activeInHierarchy)
		{
			return;
		}
		bool flag = MENEJEDGKNK.Count != FINJGJHBGMA.Count;
		int num = 0;
		while (!flag && num < FINJGJHBGMA.Count)
		{
			flag = MENEJEDGKNK.get_Item(num) != FINJGJHBGMA.get_Item(num).HFECNFHCGGM;
			num++;
		}
		if (!flag)
		{
			JOBLADBALGN();
			return;
		}
		MENEJEDGKNK.Clear();
		foreach (NPBOBPCDFKG item in FINJGJHBGMA)
		{
			MENEJEDGKNK.Add(item.HFECNFHCGGM);
		}
		CMKMNMPAKDE.NDHGHLJMJKB = FINJGJHBGMA.Count;
		CMKMNMPAKDE.FFBODONHIOJ();
	}

	[CompilerGenerated]
	private void KKADOOKOGHA(object NAPOICNDPCB)
	{
		MIGAMNKENKK();
	}

	private void JILNNIIGDOA()
	{
		PKNHMMCJLOD(null);
		if (DJGKFNMBIFP == null)
		{
			LHEBNPAEMOH.DLIJGDDBLJC(CLFOFPABCMD.AOKHNOKFMIC);
			return;
		}
		foreach (uint item in LHEBNPAEMOH.ACMKDNJAOPM)
		{
			LHEBNPAEMOH.NGHAKBKGOLE(item, out var LIIAEDJDEMG);
			LIIAEDJDEMG.DLIPLDLNNPG(DJGKFNMBIFP.DINABJJDKJM(item));
		}
		ALIKPLAMFKF(JLJKEDAHEFA);
	}

	private void KKINNHHGBHC()
	{
		int num = DJGKFNMBIFP?.LCBAEAOCNBB ?? CLFOFPABCMD.AOKHNOKFMIC.LCBAEAOCNBB;
		foreach (MDLIGFFKGIA item in Singleton<ELCLECKEIGP>.Instance.MPGMELHCDOP.KDJHGPCBHLB())
		{
			if (!LHEBNPAEMOH.NGHAKBKGOLE(item.DCPIPPLDOFG, out var _))
			{
				num++;
			}
		}
		ODBKPPCJABF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(805101), num, EEJEGNMHOIJ);
	}

	private void HPLIGMJNDKD()
	{
		if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit)
		{
			LLDHIMNEFMJ = false;
			FAPOJPEPEMC();
			CLFOFPABCMD.GBBCLIOLOLP();
			if (!INBOFCJAMME)
			{
				CLFOFPABCMD.ELCEMOJCLKK(HHPMINALEPF(Singleton<ELCLECKEIGP>.Instance.MPGMELHCDOP));
			}
			IBDMAOKLCIM = 0u;
			JEDMLNAMCIJ(LNFCHLKALPB: false);
			LHEBNPAEMOH.HLMJIIBNJIL(KGLHBNLBMMA: false);
			IPPHGLHMOEI();
		}
	}

	[CompilerGenerated]
	private void FEBNPNCNNII(GameObject NAPOICNDPCB)
	{
		LLAACOPBBOG();
	}

	private void GKCJBNCPILI(POCCCDAJGKG MJCKAFAFJCH)
	{
		if (CLFOFPABCMD.GKCJBNCPILI(MJCKAFAFJCH))
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(805108));
			if (LLDHIMNEFMJ && CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit)
			{
				HPLIGMJNDKD();
				return;
			}
			LLDHIMNEFMJ = false;
			IPPHGLHMOEI();
		}
	}

	[CompilerGenerated]
	private void DOJOGDBJHOA(GameObject NAPOICNDPCB)
	{
		LMPNHPDFABF();
	}

	public EBNHDJPMEDP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		LHEBNPAEMOH = ((NDHINJPODMP)BLBAOLKJKLI.CEGOMBCLFEM).IACIIGHNBGN;
	}

	private void KFPHNKPNIPP(LoopGridViewItem HPPBJHDCLJE)
	{
		HPPBJHDCLJE.DMLAAAJAFLL = new MJHJCPICCOD(HPPBJHDCLJE.transform);
	}

	[CompilerGenerated]
	private void PCBGNGECIJE(object NAPOICNDPCB)
	{
		HPLIGMJNDKD();
	}

	private void FHPOMBLNMHI()
	{
		if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit)
		{
			FAPOJPEPEMC();
			POCCCDAJGKG oNFDHAEHFAB = CLFOFPABCMD.ABJIMKGPDBK.AKOKGHPMGBB();
			if (LAJBECCFFBI.EBLBPCCMANG(CLFOFPABCMD.ABJIMKGPDBK, NCNJFKCBDFO, out var _) == LKDIGOJNGBN.Success)
			{
				EHIFMFIOBLP(CLFOFPABCMD.ABJIMKGPDBK);
				IHAOPELFLOP();
				BEPKBONGJLK(oNFDHAEHFAB, CLFOFPABCMD.ABJIMKGPDBK);
			}
			else
			{
				PDOCNHDPILG.LMNJKPJOPIG(805104);
			}
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		FEDJOKGFFPN CS_0024_003C_003E8__locals9 = new FEDJOKGFFPN();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		MJHJCPICCOD mJHJCPICCOD = (MJHJCPICCOD)HPPBJHDCLJE.DMLAAAJAFLL;
		CS_0024_003C_003E8__locals9.badge = FINJGJHBGMA.get_Item(JFDBEBMJNEE);
		bool jJBLGHEKMCD = EOBFHOBHCEC(CS_0024_003C_003E8__locals9.badge.HFECNFHCGGM);
		mJHJCPICCOD.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals9.badge.HFECNFHCGGM), 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.MIEILJDFAGB(CS_0024_003C_003E8__locals9.badge.HFECNFHCGGM);
		}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		mJHJCPICCOD.KAEKFEPMOGF(CS_0024_003C_003E8__locals9.badge.HFECNFHCGGM == IBDMAOKLCIM);
		mJHJCPICCOD.NKKEJDKGIKJ(jJBLGHEKMCD);
		mJHJCPICCOD.OLFBJKKJLAN(CMCJKNLCJNA.Contains(CS_0024_003C_003E8__locals9.badge.HFECNFHCGGM));
		mJHJCPICCOD.HMHGNCFBPGC(JNFINIOCLBP: true);
		BFJABHGNHOL(mJHJCPICCOD, CS_0024_003C_003E8__locals9.badge.HFECNFHCGGM);
	}

	[CompilerGenerated]
	private void LAMGGMFMPKB(GameObject NAPOICNDPCB)
	{
		JCOEABCHAPO();
	}

	private void EOLFMBJAGPG()
	{
		if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit && IBDMAOKLCIM != 0)
		{
			FAPOJPEPEMC();
			uint CBJNDIILHBB;
			if (CLFOFPABCMD.ABJIMKGPDBK.FALDEJNLHKM() == 0)
			{
				PDOCNHDPILG.LMNJKPJOPIG(805110);
			}
			else if (LAJBECCFFBI.LPICCBCBJKN(CLFOFPABCMD.ABJIMKGPDBK, IBDMAOKLCIM, out CBJNDIILHBB) == LKDIGOJNGBN.Success)
			{
				IHAOPELFLOP();
				LHEBNPAEMOH.IFOJEBBCDIM(CBJNDIILHBB);
			}
		}
	}

	[CompilerGenerated]
	private void EBFPLIGDJHI(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO != 0 && CLFOFPABCMD.LHIBOAEHCMA())
		{
			LLDHIMNEFMJ = false;
			IPPHGLHMOEI();
		}
	}

	private void GGDJLKKNEHB()
	{
		bool flag = CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit || CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Saving;
		bool interactable = CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit;
		bool flag2 = flag && IBDMAOKLCIM != 0 && DJGKFNMBIFP.OJAMAMJGGOG(IBDMAOKLCIM, out var _);
		GIPGHLKAIJL.KJKHOEOBEPE(flag2);
		GIPGHLKAIJL.interactable = interactable;
		AFEBKGEKMKP.KJKHOEOBEPE(flag && IBDMAOKLCIM != 0 && !flag2);
		AFEBKGEKMKP.interactable = interactable;
		OAJKAKAPMMP.KJKHOEOBEPE(CLFOFPABCMD.ABJIMKGPDBK != null && IBDMAOKLCIM == 0 && NCNJFKCBDFO.Count > 0);
	}

	private void FAPOJPEPEMC()
	{
		PKNHMMCJLOD(null);
		LHEBNPAEMOH.EEGBGOHJHHB(DOPNDNCHIAB: false);
		if (LICEONKPNPP != null)
		{
			LHEBNPAEMOH.CBGGFLJDPEM.CICMOFAGFOI(LobbyOutlineEffectController.HIDFBKMHOLG.Scan, LICEONKPNPP.transform);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LICEONKPNPP);
		}
		if (HBFNICPDKFF != 0 && LHEBNPAEMOH.NGHAKBKGOLE(HBFNICPDKFF, out var LIIAEDJDEMG))
		{
			LIIAEDJDEMG.FCFANABFKOH(KGLHBNLBMMA: true);
		}
		LICEONKPNPP = null;
		NCEMKMBFCGF = 0u;
		KOLMJMAIAGJ = 0u;
		HBFNICPDKFF = 0u;
		JLJKEDAHEFA = null;
		JIIBHAKPEFK = false;
		CPCCEGHFPAE = 0u;
		ALIKPLAMFKF(null);
	}

	private void BFJABHGNHOL(MJHJCPICCOD OIAPNLFMIFI, uint KOKKEMABOMA)
	{
		NLPFKIIDPNA CS_0024_003C_003E8__locals6 = new NLPFKIIDPNA();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.itemId = KOKKEMABOMA;
		Canvas componentInParent = OIAPNLFMIFI.HOODHEPCCMM.GetComponentInParent<Canvas>();
		if (!(componentInParent == null))
		{
			LobbyEditCustomizeItemDragHelper lobbyEditCustomizeItemDragHelper = OIAPNLFMIFI.HOODHEPCCMM.gameObject.GGIKAPJFCNL<LobbyEditCustomizeItemDragHelper>();
			lobbyEditCustomizeItemDragHelper.FAPNHBHGNOO(OIAPNLFMIFI.CKGMOEGALKN, componentInParent.GetComponent<RectTransform>(), (Vector3 mousePos, RectTransform _) => CS_0024_003C_003E8__locals6._003C_003E4__this.FGPFNHBPAPL(CS_0024_003C_003E8__locals6.itemId, mousePos), (Vector3 mousePos, RectTransform _) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.KOJFBJPFFGN(mousePos);
			}, (Vector3 mousePos, RectTransform _) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.KANBBLAALAF(mousePos);
			}, HHAKNPJINAK: true, DICPODIAGPI: false);
			lobbyEditCustomizeItemDragHelper.onCancelDrag = FAPOJPEPEMC;
		}
	}

	private void IPPHGLHMOEI()
	{
		FINJGJHBGMA.Clear();
		if (LMEBHCGBOKB != null)
		{
			LMEBHCGBOKB.ELJBEGGFCNM(NCNJFKCBDFO);
			FINJGJHBGMA.AddRange((List<NPBOBPCDFKG>)LMEBHCGBOKB.FNOOFEDENDP());
		}
		if (IBDMAOKLCIM != 0 && !FINJGJHBGMA.Exists((NPBOBPCDFKG MLDHHNPMHBE) =>
		{
			//IL_0005: Invalid comparison between I4 and Unknown
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (5 <= (int)/*Error near IL_0003: ldloca 59 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000c: Unknown opcode: 0xCC*/;
		}))
		{
			FAPOJPEPEMC();
			IBDMAOKLCIM = 0u;
			ALIKPLAMFKF(null);
		}
		KNLOEPNJDIK.SetBool("Edit", CLFOFPABCMD.ABJIMKGPDBK != null);
		ACMEHDJELIO.interactable = CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Preview;
		MJJFIFEMOPC.interactable = CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Preview;
		NLHEFBAELJH.interactable = CLFOFPABCMD.MKFKIGOPDGB != NLILMJNEKPD.Saving;
		CMKMNMPAKDE.KJKHOEOBEPE(FINJGJHBGMA.Count > 0);
		NFKIDPLLFGA.KJKHOEOBEPE(FINJGJHBGMA.Count == 0);
		EIOLKJPFNDD.KJKHOEOBEPE(NCNJFKCBDFO.Count > 0);
		LGABHCHHAKH.interactable = CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit;
		KOOFJIAGBEM.SetBool("Save", LGABHCHHAKH.interactable && CLFOFPABCMD.JMABBFMKMEF);
		IGFEIKOHBKA.interactable = CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit;
		PBBPMAPEJMO.interactable = CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit;
		JILNNIIGDOA();
		BBAHFHJFANH();
		GGDJLKKNEHB();
		KKINNHHGBHC();
	}

	[CompilerGenerated]
	private bool KCOPDHBIKLI(NPBOBPCDFKG MLDHHNPMHBE)
	{
		//IL_0005: Invalid comparison between I4 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (5 <= (int)/*Error near IL_0003: ldloca 59 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Unknown opcode: 0xCC*/;
	}

	private void JCOEABCHAPO()
	{
		if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Preview)
		{
			POCCCDAJGKG pOCCCDAJGKG = CLFOFPABCMD.AOKHNOKFMIC;
			BAOKGOCAALM bAOKGOCAALM = pOCCCDAJGKG.CGFAJKMLKDE();
			if (LAJBECCFFBI.EBLBPCCMANG(bAOKGOCAALM, NCNJFKCBDFO, out var _) == LKDIGOJNGBN.Success && CLFOFPABCMD.GFMHIJCACFP(bAOKGOCAALM))
			{
				EHIFMFIOBLP(bAOKGOCAALM);
				JILNNIIGDOA();
				BEPKBONGJLK(pOCCCDAJGKG, bAOKGOCAALM);
				HDJJFNDMHDN(bAOKGOCAALM);
				IPPHGLHMOEI();
			}
			else
			{
				PDOCNHDPILG.LMNJKPJOPIG(805104);
			}
		}
	}

	private void AEADGEIGHOD(Vector3 OPADFCOKLIM)
	{
		LICEONKPNPP.transform.position = OPADFCOKLIM;
		LICEONKPNPP.SetActive(value: true);
	}

	[CompilerGenerated]
	private void GFNJKBOIHJH(object NAPOICNDPCB)
	{
		if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit)
		{
			LAJBECCFFBI.KDHBOCEPDEK(CLFOFPABCMD.ABJIMKGPDBK);
			IHAOPELFLOP();
		}
	}

	private void KANBBLAALAF(Vector2 DILIKHBKLAM)
	{
		if (LICEONKPNPP == null || CLFOFPABCMD.MKFKIGOPDGB != NLILMJNEKPD.Edit || Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() != this)
		{
			FAPOJPEPEMC();
			return;
		}
		KOJFBJPFFGN(DILIKHBKLAM);
		bool flag = false;
		uint num = 0u;
		uint num2 = 0u;
		if (JIIBHAKPEFK)
		{
			if (((KOLMJMAIAGJ == 0) ? LAJBECCFFBI.ICDEOFCLEKL(CLFOFPABCMD.ABJIMKGPDBK, NCEMKMBFCGF, JLJKEDAHEFA.DCPIPPLDOFG) : LAJBECCFFBI.DNBOHNFKPLL(CLFOFPABCMD.ABJIMKGPDBK, KOLMJMAIAGJ, JLJKEDAHEFA.DCPIPPLDOFG)) == LKDIGOJNGBN.Success)
			{
				flag = true;
				num = JLJKEDAHEFA.DCPIPPLDOFG;
				if (KOLMJMAIAGJ != 0 && CLFOFPABCMD.ABJIMKGPDBK.DINABJJDKJM(KOLMJMAIAGJ) != 0)
				{
					num2 = KOLMJMAIAGJ;
				}
			}
		}
		else if (KOLMJMAIAGJ != 0)
		{
			flag = LAJBECCFFBI.LHDFLEHCJIC(CLFOFPABCMD.ABJIMKGPDBK, KOLMJMAIAGJ, out var _) == LKDIGOJNGBN.Success;
		}
		FAPOJPEPEMC();
		if (flag)
		{
			IHAOPELFLOP();
			if (num != 0)
			{
				LHEBNPAEMOH.IFOJEBBCDIM(num);
			}
			if (num2 != 0)
			{
				LHEBNPAEMOH.IFOJEBBCDIM(num2);
			}
		}
	}

	private void PKNHMMCJLOD(GameObject FPGEFLMBLHH)
	{
		if (!(MNKKIPGFCFH == FPGEFLMBLHH))
		{
			if (MNKKIPGFCFH != null)
			{
				LHEBNPAEMOH.CBGGFLJDPEM.CICMOFAGFOI(LobbyOutlineEffectController.HIDFBKMHOLG.Outline, MNKKIPGFCFH.transform);
			}
			MNKKIPGFCFH = FPGEFLMBLHH;
			if (MNKKIPGFCFH != null)
			{
				LHEBNPAEMOH.CBGGFLJDPEM.MLCBIPNBJLE(LobbyOutlineEffectController.HIDFBKMHOLG.Outline, MNKKIPGFCFH.transform);
			}
		}
	}

	private void JEDMLNAMCIJ(bool LNFCHLKALPB)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(LNFCHLKALPB ? LHEBNPAEMOH.AODCKHADIAE : LHEBNPAEMOH.CEKJJBLDMDB, null, LNFCHLKALPB ? 30f : 45f, NLHFONJEAHK: false, AMCPGMLCHMJ: false, FJKFFLNMCMA: false);
	}

	private void MIEILJDFAGB(uint KOKKEMABOMA)
	{
		if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit && IBDMAOKLCIM != KOKKEMABOMA)
		{
			IBDMAOKLCIM = KOKKEMABOMA;
			if (CMCJKNLCJNA.Remove(KOKKEMABOMA))
			{
				PGCDLFJOLEL.HOFNHGOGACB("DarkovBadgeSeen_{0}", true, KOKKEMABOMA);
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/DarkovBadge");
			}
			JOBLADBALGN();
			GGDJLKKNEHB();
			ALIKPLAMFKF(null);
		}
	}

	[CompilerGenerated]
	private void NPGJIALMIDP(GameObject NAPOICNDPCB)
	{
		FHPOMBLNMHI();
	}

	private void MIGAMNKENKK()
	{
		if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit)
		{
			if (!CLFOFPABCMD.JMABBFMKMEF)
			{
				HPLIGMJNDKD();
				return;
			}
			LLDHIMNEFMJ = true;
			LLAACOPBBOG();
		}
	}

	private void GFGICIPIEKC(uint KOKKEMABOMA, uint LLADFPGGGAH, Vector2 DILIKHBKLAM)
	{
		FAPOJPEPEMC();
		MIEILJDFAGB(KOKKEMABOMA);
		NCEMKMBFCGF = KOKKEMABOMA;
		KOLMJMAIAGJ = LLADFPGGGAH;
		KCECAPEFGIJ dataById = LKPKEOCIFAI.FPEAHFMGDOC.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			FAPOJPEPEMC();
			return;
		}
		LICEONKPNPP = Singleton<JIHMNDGPNMF>.Instance.DHEMOHEABAG(dataById.HHGDHMBOPGH);
		if (LICEONKPNPP == null)
		{
			FAPOJPEPEMC();
			return;
		}
		OCPKOJOMJJE.IBHLNCGFODE(LICEONKPNPP, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		Collider[] componentsInChildren = LICEONKPNPP.GetComponentsInChildren<Collider>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		LICEONKPNPP.transform.SetParent(null);
		LICEONKPNPP.transform.rotation = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.rotation * Quaternion.Euler(0f, 180f, 0f);
		LICEONKPNPP.transform.localScale = Vector3.one;
		LICEONKPNPP.SetActive(value: false);
		if (CLFOFPABCMD.ABJIMKGPDBK.OJAMAMJGGOG(KOKKEMABOMA, out HBFNICPDKFF) && LHEBNPAEMOH.NGHAKBKGOLE(HBFNICPDKFF, out var LIIAEDJDEMG))
		{
			LIIAEDJDEMG.FCFANABFKOH(KGLHBNLBMMA: false);
		}
		LHEBNPAEMOH.EEGBGOHJHHB(DOPNDNCHIAB: true);
		KOJFBJPFFGN(DILIKHBKLAM);
	}

	[CompilerGenerated]
	private void PPNDILABNOH(GameObject NAPOICNDPCB)
	{
		EOLFMBJAGPG();
	}

	private bool PMMIEBHFCJB(Vector2 DILIKHBKLAM, out DarkovBadgeSlotBinding LIIAEDJDEMG)
	{
		LIIAEDJDEMG = null;
		if (PDAHFGLBFLC(DILIKHBKLAM))
		{
			return false;
		}
		float num = float.MaxValue;
		int num2 = Physics.RaycastNonAlloc(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.ScreenPointToRay(DILIKHBKLAM), BNPKJFJIMOE, 1000f, KBEBLHEANKM.AJNBOICKLOG());
		for (int i = 0; i < num2; i++)
		{
			RaycastHit raycastHit = BNPKJFJIMOE[i];
			if (LHEBNPAEMOH.KGBHEOFHLAO(raycastHit.collider, out var LIIAEDJDEMG2) && raycastHit.distance < num)
			{
				LIIAEDJDEMG = LIIAEDJDEMG2;
				num = raycastHit.distance;
			}
		}
		return LIIAEDJDEMG != null;
	}

	private void JGDDCHLJMDM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IReadOnlyList<NPBOBPCDFKG> readOnlyList = Singleton<ELCLECKEIGP>.Instance.FNOJPDJNBPP();
		if (readOnlyList.Count != NCNJFKCBDFO.Count || readOnlyList.Any((NPBOBPCDFKG MLDHHNPMHBE) =>
		{
			BABFJMCOFIA CS_0024_003C_003E8__locals4 = new BABFJMCOFIA();
			CS_0024_003C_003E8__locals4.badge = MLDHHNPMHBE;
			return !NCNJFKCBDFO.Exists((NPBOBPCDFKG current) => current.HFECNFHCGGM == CS_0024_003C_003E8__locals4.badge.HFECNFHCGGM && current.IILPPJKCLIO == CS_0024_003C_003E8__locals4.badge.IILPPJKCLIO && current.DBHNGFBALDP == CS_0024_003C_003E8__locals4.badge.DBHNGFBALDP);
		}))
		{
			FAPOJPEPEMC();
			NCNJFKCBDFO.Clear();
			NCNJFKCBDFO.AddRange(readOnlyList);
			BEGODMCLDOM();
			if (LMEBHCGBOKB == null)
			{
				GHIJHNBBEBK();
			}
			if (!NCNJFKCBDFO.Exists((NPBOBPCDFKG MLDHHNPMHBE) =>
			{
				//IL_0005: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (5 <= (int)/*Error near IL_0003: ldloca 59 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000c: Unknown opcode: 0xCC*/;
			}))
			{
				IBDMAOKLCIM = 0u;
			}
			IPPHGLHMOEI();
		}
	}

	private bool PDAHFGLBFLC(Vector2 DILIKHBKLAM)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() != this)
		{
			return true;
		}
		ILMLGGNEKAL.Clear();
		PointerEventData eventData = new PointerEventData(EventSystem.current)
		{
			position = DILIKHBKLAM
		};
		EventSystem.current.RaycastAll(eventData, ILMLGGNEKAL);
		foreach (RaycastResult item in ILMLGGNEKAL)
		{
			Transform transform = item.gameObject.transform;
			if (transform.IsChildOf(GFMFPCNNDGK) || transform.IsChildOf(PJJNHPIECEM) || transform.IsChildOf(NLHEFBAELJH.transform))
			{
				return true;
			}
		}
		return false;
	}

	private bool IACMLPCLBBJ(Vector2 DILIKHBKLAM, out DarkovBadgeSlotBinding GNMLPKLPIDN, out RaycastHit NNMHBDEFDPA)
	{
		GNMLPKLPIDN = null;
		NNMHBDEFDPA = default;
		bool flag = PDAHFGLBFLC(DILIKHBKLAM);
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		int num3 = Physics.RaycastNonAlloc(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.ScreenPointToRay(DILIKHBKLAM), BNPKJFJIMOE, 1000f, KBEBLHEANKM.AJNBOICKLOG());
		for (int i = 0; i < num3; i++)
		{
			RaycastHit raycastHit = BNPKJFJIMOE[i];
			if (!flag && LHEBNPAEMOH.DJLILDFCBMB(raycastHit.collider, out var LIIAEDJDEMG) && raycastHit.distance < num2)
			{
				GNMLPKLPIDN = LIIAEDJDEMG;
				num2 = raycastHit.distance;
			}
			else if (raycastHit.collider == LHEBNPAEMOH.AMHIOPNELOF && raycastHit.distance < num)
			{
				NNMHBDEFDPA = raycastHit;
				num = raycastHit.distance;
			}
		}
		return num < float.MaxValue;
	}

	private void IJNLPJCDCBC(uint LLADFPGGGAH, Vector2 DILIKHBKLAM)
	{
		uint num = CLFOFPABCMD.ABJIMKGPDBK.DINABJJDKJM(LLADFPGGGAH);
		if (num != 0)
		{
			GFGICIPIEKC(num, LLADFPGGGAH, DILIKHBKLAM);
		}
	}

	private void LMPNHPDFABF()
	{
		if (CLFOFPABCMD.LMPNHPDFABF())
		{
			IBDMAOKLCIM = 0u;
			JEDMLNAMCIJ(LNFCHLKALPB: true);
			LHEBNPAEMOH.HLMJIIBNJIL(KGLHBNLBMMA: true);
			IPPHGLHMOEI();
		}
	}

	private void LLAACOPBBOG()
	{
		if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit)
		{
			FAPOJPEPEMC();
			if (!CLFOFPABCMD.JMABBFMKMEF)
			{
				PDOCNHDPILG.LMNJKPJOPIG(805109);
			}
			else if (CLFOFPABCMD.EJGAIKJDBGK())
			{
				HDJJFNDMHDN(CLFOFPABCMD.MLDPFJOOIAO);
				IPPHGLHMOEI();
			}
		}
	}

	private bool EOBFHOBHCEC(uint KOKKEMABOMA)
	{
		uint CBJNDIILHBB;
		if (DJGKFNMBIFP == null)
		{
			return CLFOFPABCMD.AOKHNOKFMIC.OJAMAMJGGOG(KOKKEMABOMA, out CBJNDIILHBB);
		}
		return DJGKFNMBIFP.OJAMAMJGGOG(KOKKEMABOMA, out CBJNDIILHBB);
	}

	private void JBGJLHEDADO()
	{
		if (CLFOFPABCMD.MKFKIGOPDGB != NLILMJNEKPD.Edit || Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() != this)
		{
			PKNHMMCJLOD(null);
			return;
		}
		if (LICEONKPNPP != null)
		{
			PKNHMMCJLOD(LICEONKPNPP.activeInHierarchy ? LICEONKPNPP : null);
			return;
		}
		PMMIEBHFCJB(Input.mousePosition, out var LIIAEDJDEMG);
		PKNHMMCJLOD(LIIAEDJDEMG?.OPOJFBGPFHI);
	}

	private void KOJFBJPFFGN(Vector2 DILIKHBKLAM)
	{
		if (!(LICEONKPNPP == null))
		{
			bool flag = IACMLPCLBBJ(DILIKHBKLAM, out var GNMLPKLPIDN, out var NNMHBDEFDPA);
			JLJKEDAHEFA = GNMLPKLPIDN;
			JIIBHAKPEFK = GNMLPKLPIDN != null;
			ALIKPLAMFKF(GNMLPKLPIDN);
			if (flag)
			{
				AEADGEIGHOD(NNMHBDEFDPA.point);
			}
			else
			{
				LICEONKPNPP.SetActive(value: false);
			}
			if (JIIBHAKPEFK)
			{
				LHEBNPAEMOH.CBGGFLJDPEM.MLCBIPNBJLE(LobbyOutlineEffectController.HIDFBKMHOLG.Scan, LICEONKPNPP.transform);
			}
			else
			{
				LHEBNPAEMOH.CBGGFLJDPEM.CICMOFAGFOI(LobbyOutlineEffectController.HIDFBKMHOLG.Scan, LICEONKPNPP.transform);
			}
			JBGJLHEDADO();
		}
	}

	private void BEGODMCLDOM()
	{
		CMCJKNLCJNA.Clear();
		foreach (NPBOBPCDFKG item in NCNJFKCBDFO)
		{
			if (!PGCDLFJOLEL.HMJGALHBBFB("DarkovBadgeSeen_{0}", false, item.HFECNFHCGGM))
			{
				CMCJKNLCJNA.Add(item.HFECNFHCGGM);
			}
		}
	}

	private bool FGPFNHBPAPL(uint KOKKEMABOMA, Vector2 DILIKHBKLAM)
	{
		if (CLFOFPABCMD.MKFKIGOPDGB != NLILMJNEKPD.Edit)
		{
			return false;
		}
		GFGICIPIEKC(KOKKEMABOMA, 0u, DILIKHBKLAM);
		return LICEONKPNPP != null;
	}

	private void EHIFMFIOBLP(BAOKGOCAALM KCIPCCIDDNC)
	{
		bool flag = false;
		foreach (MDLIGFFKGIA item in KCIPCCIDDNC.KDJHGPCBHLB())
		{
			if (CMCJKNLCJNA.Remove(item.HFECNFHCGGM))
			{
				PGCDLFJOLEL.HOFNHGOGACB("DarkovBadgeSeen_{0}", true, item.HFECNFHCGGM);
				flag = true;
			}
		}
		if (flag)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/DarkovBadge");
		}
	}

	private void JKFNIEPGKLA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		POCCCDAJGKG pOCCCDAJGKG = Singleton<ELCLECKEIGP>.Instance.MPGMELHCDOP;
		if (pOCCCDAJGKG.OIONPMGFGGK > 0)
		{
			INBOFCJAMME = false;
		}
		bool flag = default;
		int num;
		if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Saving)
		{
			object obj;
			if ((obj = DKMPBDOFJNA.NGKDJOAJPGD) is bool)
			{
				flag = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (flag ? 1u : 0u)) != 0)
		{
			GKCJBNCPILI(HHPMINALEPF(pOCCCDAJGKG));
		}
		else if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Preview)
		{
			INBOFCJAMME = pOCCCDAJGKG.OIONPMGFGGK == 0;
			CLFOFPABCMD.ELCEMOJCLKK(HHPMINALEPF(pOCCCDAJGKG));
			IPPHGLHMOEI();
		}
	}

	private void HDJJFNDMHDN(BAOKGOCAALM KCIPCCIDDNC)
	{
		if (INBOFCJAMME)
		{
			GKCJBNCPILI(KCIPCCIDDNC.AKOKGHPMGBB());
			return;
		}
		Singleton<ELCLECKEIGP>.Instance.KIFNJPCHOHE(KCIPCCIDDNC, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO != 0 && CLFOFPABCMD.LHIBOAEHCMA())
			{
				LLDHIMNEFMJ = false;
				IPPHGLHMOEI();
			}
		});
	}

	private void GBGBHCHEPJI()
	{
		if (CLFOFPABCMD.MKFKIGOPDGB != NLILMJNEKPD.Edit)
		{
			return;
		}
		FAPOJPEPEMC();
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(805120), (object NAPOICNDPCB) =>
		{
			if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit)
			{
				LAJBECCFFBI.KDHBOCEPDEK(CLFOFPABCMD.ABJIMKGPDBK);
				IHAOPELFLOP();
			}
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		IGFEIKOHBKA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Clear");
		PBBPMAPEJMO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Put");
		LGABHCHHAKH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnSave");
		KOOFJIAGBEM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BtnSave");
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
		ACMEHDJELIO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Placement");
		MJJFIFEMOPC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Edit");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		AFEBKGEKMKP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Put2");
		GIPGHLKAIJL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Clear2");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GFMFPCNNDGK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBtn");
		PJJNHPIECEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMedal");
		OAJKAKAPMMP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EditHint");
	}

	private void OCCIGKOMOFO()
	{
		FAPOJPEPEMC();
		if (CLFOFPABCMD.MKFKIGOPDGB == NLILMJNEKPD.Edit && IBDMAOKLCIM != 0 && LAJBECCFFBI.OCGCACDGDFN(CLFOFPABCMD.ABJIMKGPDBK, IBDMAOKLCIM, out var _) == LKDIGOJNGBN.Success)
		{
			IHAOPELFLOP();
		}
	}

	private void GHIJHNBBEBK()
	{
		if (NCNJFKCBDFO.Count != 0)
		{
			LMEBHCGBOKB = Singleton<NNHAJKKJGGJ>.Instance.BNEMMGPLHEI(EIOLKJPFNDD.gameObject, NCNJFKCBDFO, IPPHGLHMOEI, MLLNNPOCEDM, new KPFDBLGFJKG(this));
		}
	}

	private void BEPKBONGJLK(POCCCDAJGKG ONFDHAEHFAB, BAOKGOCAALM GHPJOLJEHEB)
	{
		foreach (uint item in LHEBNPAEMOH.ACMKDNJAOPM)
		{
			if (ONFDHAEHFAB.DINABJJDKJM(item) == 0 && GHPJOLJEHEB.DINABJJDKJM(item) != 0)
			{
				LHEBNPAEMOH.IFOJEBBCDIM(item);
			}
		}
	}

	[CompilerGenerated]
	private bool BFPPKOKFPMB(NPBOBPCDFKG MLDHHNPMHBE)
	{
		BABFJMCOFIA CS_0024_003C_003E8__locals4 = new BABFJMCOFIA();
		CS_0024_003C_003E8__locals4.badge = MLDHHNPMHBE;
		return !NCNJFKCBDFO.Exists((NPBOBPCDFKG current) => current.HFECNFHCGGM == CS_0024_003C_003E8__locals4.badge.HFECNFHCGGM && current.IILPPJKCLIO == CS_0024_003C_003E8__locals4.badge.IILPPJKCLIO && current.DBHNGFBALDP == CS_0024_003C_003E8__locals4.badge.DBHNGFBALDP);
	}

	protected override void FALCDMCOLAO()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: true);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.DarkovBadgeDisplayChanged, JKFNIEPGKLA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, JGDDCHLJMDM);
		LMEBHCGBOKB?.MHEEICBDOEE();
		EIOLKJPFNDD.PNIJEOPHBEE();
		FAPOJPEPEMC();
		LHEBNPAEMOH.CBGGFLJDPEM.KGMHJINBNED(PMEJBFJKOLB: false);
		CLFOFPABCMD.ENGADFKMDHK();
		LHEBNPAEMOH.DLIJGDDBLJC(INBOFCJAMME ? CLFOFPABCMD.AOKHNOKFMIC : HHPMINALEPF(Singleton<ELCLECKEIGP>.Instance.MPGMELHCDOP));
		LHEBNPAEMOH.HLMJIIBNJIL(KGLHBNLBMMA: false);
		LHEBNPAEMOH.HOAMBMPKFCK();
		LHEBNPAEMOH.OKNGHGBOJFD = false;
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private bool CNPHBCFBCIE(NPBOBPCDFKG MLDHHNPMHBE)
	{
		//IL_0005: Invalid comparison between I4 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (5 <= (int)/*Error near IL_0003: ldloca 59 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Unknown opcode: 0xCC*/;
	}

	private void ALIKPLAMFKF(DarkovBadgeSlotBinding BAJJJCIGIFN)
	{
		foreach (uint item in LHEBNPAEMOH.ACMKDNJAOPM)
		{
			LHEBNPAEMOH.NGHAKBKGOLE(item, out var LIIAEDJDEMG);
			LIIAEDJDEMG.DNIOJKPPCDI(LIIAEDJDEMG == BAJJJCIGIFN);
		}
	}

	[CompilerGenerated]
	private void AKFPJKDGBIL(GameObject NAPOICNDPCB)
	{
		OCCIGKOMOFO();
	}
}
