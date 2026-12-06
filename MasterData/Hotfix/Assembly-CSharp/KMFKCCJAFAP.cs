using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using Lobby.World.Cameras;
using LogEngine;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KMFKCCJAFAP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, IDEHOABKLNI
{
	public enum AKIJNCNPJOJ
	{
		Sticker,
		Ornament,
		Bg
	}

	[CompilerGenerated]
	private sealed class NEMKDAJPELE
	{
		public bool completed;

		public KMFKCCJAFAP _003C_003E4__this;

		public bool cameraEnabled;

		public FPMEMJGMAJF callback;

		internal void BCDIPHMFCJP(int code)
		{
			if (!completed)
			{
				completed = true;
				_003C_003E4__this.LOECCHIDGFI = false;
				if (!_003C_003E4__this.ADKJDILGEMJ)
				{
					_003C_003E4__this.NBGDMGDLJHG();
					_003C_003E4__this.KBGKMJOPBEB.MDJHNFDFDJD = true;
					_003C_003E4__this.KMJPPMMOFNO?.MHBINBAAJID(cameraEnabled);
					callback?.Invoke(code);
				}
			}
		}

		public NEMKDAJPELE()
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
	private sealed class LIJEFJPODIO
	{
		public KMFKCCJAFAP _003C_003E4__this;

		public bool isRefreshUI;

		internal void AHKPGDFCCLM()
		{
			if (!_003C_003E4__this.ADKJDILGEMJ)
			{
				_003C_003E4__this.MPCNKJNKGOL();
				_003C_003E4__this.MJAHAIKPDJH();
				_003C_003E4__this.AEPHKJEPMDL();
				_003C_003E4__this.GNCAFMHOCFD.AGHHMENBCAK(IDJOLHPECMD: false);
				Singleton<EFGLCGLPMEC>.Instance.PBGKNEIEPPO();
				if (isRefreshUI)
				{
					_003C_003E4__this.BLKBIBGOEMD();
					_003C_003E4__this.NEBBFPAAHJM?.JMDMJDDOAGB(_003C_003E4__this.EFMCGMDCKID);
					_003C_003E4__this.MJGOCHOKMLE.OOBMAFNFHCM();
				}
			}
		}

		public LIJEFJPODIO()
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

	private FreeStickerWall PNOEAJPOEFP;

	private bool OOKFJDBLBKH;

	private float NCDKAKMGGND;

	private bool FACMIAMNBLG;

	private bool EMLFPHJEAOP;

	private bool IFAABONAJBH;

	private int OLGOLOKBCCI;

	private Vector2 BBGAJKOFONK;

	private Vector2 MDCLJAOMKJJ;

	private bool PCMLDLDHGMK;

	private Quaternion IOKAFLEMGKB;

	private int JGPFNBLEMEG;

	private int JADCLJAJPOO;

	private Vector2 CHPINOELJOK;

	private Vector2 KCEELEJFJME;

	private Transform BOGJLNHDLLA;

	private GameObject FLEBINICBKJ;

	[CompilerGenerated]
	private StickerClickDragItem GFEOKKENIHD__BackingField;

	private List<int> INILDKGJODO = new List<int>();

	private bool PELJEMBPFBD;

	private bool GAOAFJINKPJ;

	private HashSet<int> IDFOCGBAMBA = new HashSet<int>();

	private HashSet<int> BLCFEPLGLJA = new HashSet<int>();

	private HashSet<int> FIPKJMDJKML = new HashSet<int>();

	private HashSet<int> KKLKDAHAPPO = new HashSet<int>();

	private HashSet<int> JBKAPGJNDKI = new HashSet<int>();

	private List<Vector4> IPCFLCIKIDH = new List<Vector4>();

	private StickerWall GJFAMFFNEFE;

	private BEJOBBHMBNI ABLGJFIPPCB;

	private Task<bool> KLMJHBMDNAM;

	private bool HMGCHJHCGHC;

	private float LGLJHDCIBON;

	private readonly Dictionary<GameObject, bool> CMBMAAEFGJB = new Dictionary<GameObject, bool>();

	private bool FOKOEKGLGND;

	private bool KJGMPLDAFJM;

	private Dictionary<uint, bool> BNOKNIFFDEA = new Dictionary<uint, bool>();

	private Dictionary<uint, int> KKIMHFHPBKD = new Dictionary<uint, int>();

	private Dictionary<uint, List<int>> CJNIOIODECD = new Dictionary<uint, List<int>>();

	private Dictionary<uint, uint> JPONIALDAJA = new Dictionary<uint, uint>();

	private HashSet<int> FDNKKNIPKAO = new HashSet<int>();

	private OJPIABCICAG MJGOCHOKMLE;

	private HAKMCOKBHNH NEBBFPAAHJM;

	private MKDIJCKBMCI IPMDLOJFCDJ;

	private MKDIJCKBMCI EOEEBMDBBIE;

	private MKDIJCKBMCI KDMHBKPMBNF;

	private IBLDPOHLPNP GNCAFMHOCFD;

	private LobbyCameraCustomWallController KMJPPMMOFNO;

	private CinemachineVirtualCamera JDKGCOHHGOL;

	private bool JNGJLPECAED;

	private FOEFIBOMCCE AIHBKAEDBOP;

	private bool LNEGCDGKKGK;

	private bool ENENBFAECJC;

	private uint EFMCGMDCKID;

	private uint OOJOGCOECGI;

	private uint DGNEALAMHBK;

	private bool ADKJDILGEMJ;

	private bool LOECCHIDGFI;

	public const int GFMKBECOHGE = 2;

	public const int KPFFEEKOGHO = 4;

	private bool PHJHCBMHGOB;

	private float BAJLNAKBHOJ = 1f;

	private KEPIBIMHCML KBGKMJOPBEB;

	private LMPJLICDLDP LDIKBKAHNPI;

	private JDKNFEKDHEN MOKJPLPAGJD;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button BMLMIFEDDJJ;

	private Button LNBEALKKNHP;

	private Button LGABHCHHAKH;

	private Button PJDDLGLHGFC;

	private Button LEDMAFIMOLA;

	private ScrollListChild PLGEHJLANJF;

	private ScrollListChild AAMOLIHKPHB;

	private RectTransform MKCMNILBLIG;

	private ScrollListChild AJJIKIHLGMM;

	private Button NFLLJBBMFFD;

	private RectTransform PJDBBBALLCE;

	private GFButton MEINNPALLAK;

	private GFButton DODANKLOPFJ;

	private Slider OONEBGHJFBO;

	private StickerClickDragItem FMDJOJPABLJ
	{
		[CompilerGenerated]
		get
		{
			return GFEOKKENIHD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GFEOKKENIHD__BackingField = value;
		}
	}

	private bool KFKFBMIJCDI => OOJOGCOECGI == 10115;

	private uint AAGKNELGGCM
	{
		get
		{
			if (!(FMDJOJPABLJ != null))
			{
				return 0u;
			}
			return FMDJOJPABLJ.FHIOIPCEOKC;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		ADKJDILGEMJ = false;
		HMGCHJHCGHC = false;
		OOJOGCOECGI = (uint)MMCIMBBDCPD.CEGOMBCLFEM;
		foreach (BEJOBBHMBNI item in LKPKEOCIFAI.BIGAMEPBFIF.GetList())
		{
			if (item.ONFNKGIOIAH == OOJOGCOECGI)
			{
				DGNEALAMHBK = item.HIJHNIKPIGO;
				break;
			}
		}
		NEGDOCECGPM();
		Singleton<EFGLCGLPMEC>.Instance.LEMLFJMPKBJ(OOJOGCOECGI);
		CABFAEFNFJI();
		NLHEFBAELJH.ABKMCKCGHPF(() =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
		LGABHCHHAKH.interactable = false;
		BMLMIFEDDJJ.interactable = false;
		LNBEALKKNHP.interactable = false;
		CPABNECANMF(KeyCode.Escape, NLHEFBAELJH);
		KLMJHBMDNAM = Singleton<EFGLCGLPMEC>.Instance.HPMNJEFJFLC();
		LGLJHDCIBON = Time.unscaledTime;
	}

	private void BMJAKLPHCOB()
	{
		if (LOECCHIDGFI || ADKJDILGEMJ)
		{
			return;
		}
		CPMKPINNICO();
		GNCAFMHOCFD.AMCIGPCBILG();
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(801810);
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, (object BPNAMLNEDMJ) =>
		{
			if (!LOECCHIDGFI && !ADKJDILGEMJ)
			{
				KBGKMJOPBEB.NAANBCEJJOI();
				BNOKNIFFDEA.Clear();
				KKIMHFHPBKD.Clear();
				CJNIOIODECD.Clear();
				JPONIALDAJA.Clear();
				FDNKKNIPKAO.Clear();
				if (KIHLGBAHLNJ())
				{
					EFMCGMDCKID = 1u;
				}
				MJAHAIKPDJH();
				AEPHKJEPMDL();
				GNCAFMHOCFD.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
				BLKBIBGOEMD();
				MJGOCHOKMLE.OOBMAFNFHCM();
			}
		});
		GNCAFMHOCFD.AGHHMENBCAK(IDJOLHPECMD: false);
	}

	private void GFKGIILPHFO()
	{
		if (!LOECCHIDGFI && !ADKJDILGEMJ)
		{
			BAJLNAKBHOJ = OONEBGHJFBO.value + 1f;
			if (BAJLNAKBHOJ > 7f)
			{
				BAJLNAKBHOJ = 7f;
			}
			KMJPPMMOFNO.OJGONOHKPHM(BAJLNAKBHOJ);
			OONEBGHJFBO.value = BAJLNAKBHOJ;
			GNCAFMHOCFD.AMCIGPCBILG();
		}
	}

	[CompilerGenerated]
	private void HNIBJDFIGFN(float IMBDBDFDNLH)
	{
		PNOEAJPOEFP.OONOPAJNACL?.FLKHFKCODLD();
		KMJPPMMOFNO?.OJGONOHKPHM(IMBDBDFDNLH);
	}

	private void ABPPAMJFEID(float LNCKHOIOCCK)
	{
		if (!ADKJDILGEMJ && !(KMJPPMMOFNO == null))
		{
			PNOEAJPOEFP?.OONOPAJNACL?.FLKHFKCODLD();
			CPMKPINNICO();
			OONEBGHJFBO.SetValueWithoutNotify(KMJPPMMOFNO.KFIOAMLOCID);
		}
	}

	private void BLKBIBGOEMD()
	{
		if (LGABHCHHAKH != null)
		{
			BLKBIBGOEMD(KBPGBPCCFPN());
		}
	}

	private void BLKBIBGOEMD(bool MOPLDPGABFP)
	{
		if (LGABHCHHAKH != null)
		{
			LGABHCHHAKH.GetComponentInChildren<Animator>().SetBool("Bool", MOPLDPGABFP);
		}
	}

	private void AEPHKJEPMDL()
	{
		EJMJEEIHKKG dataById = LKPKEOCIFAI.HFPBGIKHJCB.GetDataById(EFMCGMDCKID, ignoreEmpty: true);
		if (dataById != null)
		{
			GJFAMFFNEFE.FBOBIBIEIMN(dataById.PAPJDGEPNMB);
		}
	}

	private void MBMBONNEJFA()
	{
		if (LDIKBKAHNPI == null)
		{
			return;
		}
		int num = 0;
		foreach (FreeStickerWall.JPFGGEFGCEG item in PNOEAJPOEFP.Items)
		{
			if (item.CMGJMNLMCPC)
			{
				num++;
			}
		}
		LDIKBKAHNPI.IIOOPLIACDJ(num);
	}

	public KMFKCCJAFAP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
	}

	private void DFLIFMABNED(float IMBDBDFDNLH)
	{
		if (!LOECCHIDGFI && !ADKJDILGEMJ)
		{
			CPMKPINNICO();
			if (KMJPPMMOFNO != null)
			{
				KMJPPMMOFNO.OJGONOHKPHM(IMBDBDFDNLH);
			}
		}
	}

	[CompilerGenerated]
	private void DEDCJLGMLLK(object BPHHALPPCME)
	{
		if (!FACMIAMNBLG)
		{
			bool dOPNDNCHIAB = PNOEAJPOEFP.OONOPAJNACL.MDJHNFDFDJD;
			PNOEAJPOEFP.OONOPAJNACL.OCHEEHEMFOP(DOPNDNCHIAB: false);
			PNOEAJPOEFP.NIJCKENBIHJ();
			PNOEAJPOEFP.OONOPAJNACL.OCHEEHEMFOP(dOPNDNCHIAB);
		}
	}

	private void MCLNHILCCIO()
	{
		if (FACMIAMNBLG)
		{
			return;
		}
		PNOEAJPOEFP.OONOPAJNACL?.FLKHFKCODLD();
		if (!GPHNCCINFNN())
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			return;
		}
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(630019), async (object BPHHALPPCME) =>
		{
			if (await HPOELDDEBJB())
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		}, (object BPHHALPPCME) =>
		{
			if (!FACMIAMNBLG)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		}, (object o) =>
		{
		}, DJPEMAKFHAK: HOMJKCMHFCE.OEFJKLGKDEC(620076), ANDIBPAPCOP: HOMJKCMHFCE.OEFJKLGKDEC(620075));
	}

	private unsafe void PDPKOMICDPF(int IEILGMKCPBD)
	{
		if (FACMIAMNBLG || !PNOEAJPOEFP.AFFJPPPMDLD)
		{
			return;
		}
		OLGOLOKBCCI = IEILGMKCPBD;
		PNOEAJPOEFP.OONOPAJNACL.OCHEEHEMFOP(JNGJLPECAED && IEILGMKCPBD != 2);
		PLGEHJLANJF.KJKHOEOBEPE(IEILGMKCPBD == 0);
		AJJIKIHLGMM.KJKHOEOBEPE(IEILGMKCPBD == 1);
		AAMOLIHKPHB.KJKHOEOBEPE(IEILGMKCPBD == 2);
		IPMDLOJFCDJ.OnSelect(IEILGMKCPBD == 0);
		EOEEBMDBBIE.OnSelect(IEILGMKCPBD == 1);
		KDMHBKPMBNF.OnSelect(IEILGMKCPBD == 2);
		if (IEILGMKCPBD == 2)
		{
			if (NEBBFPAAHJM != null)
			{
				return;
			}
			EFMCGMDCKID = PNOEAJPOEFP.BKGGEFEJHCM;
			NEBBFPAAHJM = new HAKMCOKBHNH(AAMOLIHKPHB.JBJILGPFMHJ(), GJFAMFFNEFE, EFMCGMDCKID, (uint IMBDBDFDNLH) =>
			{
				if (!FACMIAMNBLG)
				{
					PNOEAJPOEFP.HBHNKIMMHJF(IMBDBDFDNLH);
				}
			});
			NEBBFPAAHJM.DGKNOHCAKID();
			return;
		}
		GJFAMFFNEFE.AEPHKJEPMDL(PNOEAJPOEFP.BKGGEFEJHCM);
		if (IEILGMKCPBD == 0)
		{
			if (LDIKBKAHNPI == null)
			{
				LDIKBKAHNPI = new LMPJLICDLDP(PLGEHJLANJF.JBJILGPFMHJ(), DGNEALAMHBK, (Transform IMJEPJKHLDA) =>
				{
					//IL_0003: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unsupported input type for neg.
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0009: Invalid comparison between Unknown and I4
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					checked
					{
						if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/- *unchecked((float*)(nint)/*Error near IL_0003: Stack underflow*/))
						{
							/*Error: Invalid branch target*/;
						}
					}
					if ((int)/*Error near IL_000b: Stack underflow*/ > (int)checked((sbyte)unchecked(-(/*Error near IL_0007: Stack underflow*/ * /*Error near IL_0007: Stack underflow*/))))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_000e: Stack underflow*/% /*Error near IL_000e: Stack underflow*/;
					/*Error near IL_000e: Unknown opcode: 0xED*/;
				});
			}
			MBMBONNEJFA();
			MJGOCHOKMLE = LDIKBKAHNPI;
		}
		else
		{
			if (MOKJPLPAGJD == null)
			{
				MOKJPLPAGJD = new JDKNFEKDHEN(AJJIKIHLGMM.JBJILGPFMHJ(), DGNEALAMHBK, (Transform IMJEPJKHLDA) =>
				{
					//IL_0003: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unsupported input type for neg.
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0009: Invalid comparison between Unknown and I4
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					checked
					{
						if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/- *unchecked((float*)(nint)/*Error near IL_0003: Stack underflow*/))
						{
							/*Error: Invalid branch target*/;
						}
					}
					if ((int)/*Error near IL_000b: Stack underflow*/ > (int)checked((sbyte)unchecked(-(/*Error near IL_0007: Stack underflow*/ * /*Error near IL_0007: Stack underflow*/))))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_000e: Stack underflow*/% /*Error near IL_000e: Stack underflow*/;
					/*Error near IL_000e: Unknown opcode: 0xED*/;
				});
			}
			MJGOCHOKMLE = MOKJPLPAGJD;
		}
		GNCAFMHOCFD = MJGOCHOKMLE.OAJFEEJEEPH;
		PNOEAJPOEFP.OONOPAJNACL.BGHDKLHLGAE(GNCAFMHOCFD);
		PNOEAJPOEFP.OONOPAJNACL.DNGOOEBKGBL(MJGOCHOKMLE.NMABAIJHEKO, PBJHLBAFNMG: false);
		MJGOCHOKMLE.OOBMAFNFHCM();
	}

	private void NABFBPHDIDG()
	{
		if (LOECCHIDGFI || ADKJDILGEMJ)
		{
			return;
		}
		CPMKPINNICO();
		GNCAFMHOCFD.AMCIGPCBILG();
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(801811);
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, (object BPNAMLNEDMJ) =>
		{
			if (!LOECCHIDGFI && !ADKJDILGEMJ)
			{
				HLDEFGFBPNC(NIOLAEOEJKD: true);
			}
		});
	}

	private bool KIHLGBAHLNJ()
	{
		return LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(DGNEALAMHBK).HMIKCKAJHOM;
	}

	private void NNHIIEKMBGE()
	{
		if (LOECCHIDGFI || ADKJDILGEMJ)
		{
			return;
		}
		CPMKPINNICO();
		KMJPPMMOFNO?.LPENANFBGAC();
		string text = HOMJKCMHFCE.OEFJKLGKDEC(630019);
		GNCAFMHOCFD.AMCIGPCBILG();
		if (KBPGBPCCFPN())
		{
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), text, (object BPNAMLNEDMJ) =>
			{
				if (FDNKKNIPKAO.Count > 0)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(801809));
				}
				else
				{
					FEJIPBKHJIJ((int BPHHALPPCME) =>
					{
						if (BPHHALPPCME == -1000001)
						{
							PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(801807));
							Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
						}
					});
				}
			}, (object BPHHALPPCME) =>
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}, (object o) =>
			{
			}, DJPEMAKFHAK: HOMJKCMHFCE.OEFJKLGKDEC(620076), ANDIBPAPCOP: HOMJKCMHFCE.OEFJKLGKDEC(620075));
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	[CompilerGenerated]
	private async void IBGGPPBHGKG(object BPHHALPPCME)
	{
		if (await HPOELDDEBJB())
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	private void JIDEHBJMPCK()
	{
		FDNKKNIPKAO.Clear();
		List<int> range = KONEOPKKJJB();
		FDNKKNIPKAO.AddRange(range);
		foreach (List<int> value in CJNIOIODECD.Values)
		{
			foreach (int item in value.Where((int JCMPGFFGENB) => !FDNKKNIPKAO.Contains(JCMPGFFGENB)))
			{
				JBKAPGJNDKI.Add(item);
			}
		}
		FIPKJMDJKML.AddRange(FDNKKNIPKAO);
	}

	public void JPBHBJMEBGO()
	{
		if (!LOECCHIDGFI && !ADKJDILGEMJ && !(FMDJOJPABLJ == null))
		{
			List<int> aBDKGCIHPBL = GJFAMFFNEFE.JNJGIJOGCCP(FMDJOJPABLJ.transform.localPosition, FMDJOJPABLJ);
			int num = (KKIMHFHPBKD.get_Item(AAGKNELGGCM) * 3 + 90 + 360) % 360;
			KKIMHFHPBKD.set_Item(AAGKNELGGCM, num / 3);
			List<int> list = KBGKMJOPBEB.GGDMELOKNON(aBDKGCIHPBL, FMDJOJPABLJ.OKDGMCINKEF, FMDJOJPABLJ.KIOGICOKJEK);
			KBGKMJOPBEB.LNHFOPEHOLL(num, FMDJOJPABLJ, list);
			JHOCKKGGJHB(list, KGHALEJKLIN: true);
			GHEDJFOMMGL(FMDJOJPABLJ, IHEKCGGONFF: false);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!HMGCHJHCGHC)
		{
			NLKKHHHMINM();
			return;
		}
		JGAEHLFCCGB();
		if (PNOEAJPOEFP != null)
		{
			JBGCKPGFLIK();
		}
	}

	public uint FKJPOBHCLGH(int GNGJHBFEKMI)
	{
		foreach (KeyValuePair<uint, List<int>> item in CJNIOIODECD)
		{
			if (item.Value.Contains(GNGJHBFEKMI))
			{
				return item.Key;
			}
		}
		return 0u;
	}

	[CompilerGenerated]
	private void NCNDLBJNGMD(int BPHHALPPCME)
	{
		if (BPHHALPPCME == -1000001)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(801807));
			BLKBIBGOEMD();
		}
	}

	private void PLGMMNNFEPG()
	{
		AJJIKIHLGMM.PNIJEOPHBEE();
		if (MOKJPLPAGJD == null)
		{
			MOKJPLPAGJD = new JDKNFEKDHEN(AJJIKIHLGMM.JBJILGPFMHJ(), DGNEALAMHBK, GKBBHMFOLNH);
		}
		MOKJPLPAGJD.AGHHMENBCAK(IDJOLHPECMD: true);
		MJGOCHOKMLE = MOKJPLPAGJD;
		GNCAFMHOCFD = MJGOCHOKMLE.OAJFEEJEEPH;
		GNCAFMHOCFD.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
		GNCAFMHOCFD.NMOMHHPIHIB(this);
		CPONKGKKNDD();
	}

	private void JBGCKPGFLIK()
	{
		if (FACMIAMNBLG)
		{
			return;
		}
		if (!PNOEAJPOEFP.AFFJPPPMDLD)
		{
			if (OOKFJDBLBKH)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
			else if (GJFAMFFNEFE != null && GJFAMFFNEFE.CPIMAJLHEIL)
			{
				if (!PNOEAJPOEFP.DPKIFEBIKEK(GJFAMFFNEFE, ABLGJFIPPCB, IPCFLCIKIDH))
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
					return;
				}
				KCEELEJFJME = GJFAMFFNEFE.MHPACOAEGAP;
				CHPINOELJOK = GJFAMFFNEFE.BDLCFMBLHMN;
				OOKFJDBLBKH = true;
				EMLFPHJEAOP = Singleton<EFGLCGLPMEC>.Instance.CGKIBGDAJOO(DGNEALAMHBK);
				PNOEAJPOEFP.BEKADFGFLPC();
				PNOEAJPOEFP.OONOPAJNACL = new LGNNECOBCMJ(PNOEAJPOEFP);
				PNOEAJPOEFP.DMHBIJDDLPH += () =>
				{
					EHDDBCBICBJ();
					MBMBONNEJFA();
					MJGOCHOKMLE?.OOBMAFNFHCM();
					if (EFMCGMDCKID != PNOEAJPOEFP.BKGGEFEJHCM)
					{
						EFMCGMDCKID = PNOEAJPOEFP.BKGGEFEJHCM;
						NEBBFPAAHJM?.JMDMJDDOAGB(EFMCGMDCKID);
					}
				};
				EHDDBCBICBJ();
				PDPKOMICDPF(((ABLGJFIPPCB.PAPJDGEPNMB & 2) == 0) ? (((ABLGJFIPPCB.PAPJDGEPNMB & 4) != 0) ? 1 : 2) : 0);
				ALJJDKJCKCB();
			}
			else if (Time.unscaledTime - NCDKAKMGGND > 10f)
			{
				UnityEngine.Debug.LogError("[FreeSticker] Legacy wall did not become ready.");
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		}
		else if (EMLFPHJEAOP && !IFAABONAJBH && JNGJLPECAED)
		{
			IFAABONAJBH = true;
			HPOELDDEBJB(IJLNGLMKLGF: true);
		}
		else
		{
			PNOEAJPOEFP.OONOPAJNACL.Update();
		}
	}

	private void MPCPNJGOBMN(uint IACBOPKHPAB)
	{
		if (!LOECCHIDGFI && !ADKJDILGEMJ)
		{
			EFMCGMDCKID = IACBOPKHPAB;
			BLKBIBGOEMD();
		}
	}

	private async Task<bool> HPOELDDEBJB(bool IJLNGLMKLGF = false)
	{
		if (FACMIAMNBLG || !PNOEAJPOEFP.AFFJPPPMDLD)
		{
			return false;
		}
		PNOEAJPOEFP.OONOPAJNACL?.FLKHFKCODLD();
		if (!IJLNGLMKLGF && !EMLFPHJEAOP && !GPHNCCINFNN())
		{
			EHDDBCBICBJ();
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(801808));
			return false;
		}
		int num = 0;
		int num2 = 0;
		foreach (FreeStickerWall.JPFGGEFGCEG item in PNOEAJPOEFP.Items)
		{
			if (item.CMGJMNLMCPC)
			{
				if (item.MDOEPDEILIN.handmadeGuid == 0)
				{
					num2++;
				}
				num++;
			}
		}
		string text = EFGLCGLPMEC.NKGDDMCFEHJ(PNOEAJPOEFP.FELJPPCKCLO, num2, num - num2);
		if (text != null)
		{
			if (!IJLNGLMKLGF)
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
			return false;
		}
		string text2 = PNOEAJPOEFP.BEKADFGFLPC();
		if (text2 != null)
		{
			if (!IJLNGLMKLGF)
			{
				PDOCNHDPILG.DLPJCGHFIBL(text2);
			}
			return false;
		}
		EFGLCGLPMEC.FFHPMIIIBDM dMLAAAJAFLL;
		try
		{
			dMLAAAJAFLL = PNOEAJPOEFP.COGOLDOCAIF();
		}
		catch (Exception)
		{
			if (!IJLNGLMKLGF)
			{
				PDOCNHDPILG.DLPJCGHFIBL(LCHIIKEKINL.GLPHGBFGOAC);
			}
			return false;
		}
		bool cameraControlEnabled = KMJPPMMOFNO != null && KMJPPMMOFNO.FBLDPGKFLKJ;
		KMJPPMMOFNO?.MHBINBAAJID(NMBFAHLNFFF: false);
		FACMIAMNBLG = true;
		LGABHCHHAKH.interactable = false;
		bool wasEnabled = PNOEAJPOEFP.OONOPAJNACL.MDJHNFDFDJD;
		PNOEAJPOEFP.OONOPAJNACL.OCHEEHEMFOP(DOPNDNCHIAB: false, KGDEIOGMOMH: false);
		try
		{
			if (!(await Singleton<EFGLCGLPMEC>.Instance.DBOICAHIKNN(PNOEAJPOEFP.FELJPPCKCLO, dMLAAAJAFLL, IJLNGLMKLGF)))
			{
				_ = IJLNGLMKLGF;
				return false;
			}
			if (ADKJDILGEMJ)
			{
				return false;
			}
			if (!Singleton<EFGLCGLPMEC>.Instance.KAGBODCPFGB(PNOEAJPOEFP.FELJPPCKCLO, out var DMLAAAJAFLL))
			{
				throw new InvalidOperationException("Missing confirmed free wall snapshot.");
			}
			PNOEAJPOEFP.JFMHFAMPINL(Singleton<EFGLCGLPMEC>.Instance.NHMNLHNGJLE(OOJOGCOECGI, PNOEAJPOEFP.OCIPEFDNGOB, DMLAAAJAFLL));
			EMLFPHJEAOP = false;
			if (!IJLNGLMKLGF)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(801807));
			}
			return true;
		}
		catch (Exception)
		{
			if (!IJLNGLMKLGF && !ADKJDILGEMJ)
			{
				PDOCNHDPILG.DLPJCGHFIBL(LCHIIKEKINL.GLPHGBFGOAC);
			}
			return false;
		}
		finally
		{
			FACMIAMNBLG = false;
			if (!ADKJDILGEMJ)
			{
				LGABHCHHAKH.interactable = true;
				PNOEAJPOEFP.OONOPAJNACL.OCHEEHEMFOP(wasEnabled, KGDEIOGMOMH: false);
				if (KMJPPMMOFNO != null && KMJPPMMOFNO.OOHBLBIMLHK == AIHBKAEDBOP)
				{
					KMJPPMMOFNO.MHBINBAAJID(cameraControlEnabled);
				}
				EHDDBCBICBJ();
			}
		}
	}

	[CompilerGenerated]
	private void OJNLNBBJJMJ()
	{
		EHDDBCBICBJ();
		MBMBONNEJFA();
		MJGOCHOKMLE?.OOBMAFNFHCM();
		if (EFMCGMDCKID != PNOEAJPOEFP.BKGGEFEJHCM)
		{
			EFMCGMDCKID = PNOEAJPOEFP.BKGGEFEJHCM;
			NEBBFPAAHJM?.JMDMJDDOAGB(EFMCGMDCKID);
		}
	}

	public void GJCOODMPONI()
	{
		if (!LOECCHIDGFI && !ADKJDILGEMJ && !(FMDJOJPABLJ == null))
		{
			FMDJOJPABLJ.LLEMFCMBEJC();
			if (!BNOKNIFFDEA.ContainsKey(AAGKNELGGCM))
			{
				BNOKNIFFDEA.Add(AAGKNELGGCM, value: true);
			}
			else
			{
				BNOKNIFFDEA.set_Item(AAGKNELGGCM, !BNOKNIFFDEA.get_Item(AAGKNELGGCM));
			}
			GHEDJFOMMGL(FMDJOJPABLJ, IHEKCGGONFF: false);
		}
	}

	private void CPONKGKKNDD()
	{
		KEPIBIMHCML.AKALGKLJLEO oHOBGIGFMNL = new KEPIBIMHCML.AKALGKLJLEO
		{
			GPMOMHMKOAA = MJGOCHOKMLE.OAJFEEJEEPH,
			BGEJNLCOECM = KCEELEJFJME,
			BDLCFMBLHMN = CHPINOELJOK,
			HBGMFPIEBEO = JGPFNBLEMEG,
			EIDIBPDDAPG = JADCLJAJPOO,
			FBEGCMMLNEF = KFKFBMIJCDI,
			JLJKNOEBJDD = IPCFLCIKIDH,
			HEAHOBHLNAP = MJGOCHOKMLE.NMABAIJHEKO,
			OINIGOKEKHL = GJFAMFFNEFE,
			GKBBHMFOLNH = GKBBHMFOLNH
		};
		KBGKMJOPBEB = new KEPIBIMHCML(oHOBGIGFMNL, this);
		KBGKMJOPBEB.ADJNHKNABFA(MJGOCHOKMLE.NMABAIJHEKO);
	}

	[CompilerGenerated]
	private void IBJDKOKEFAJ()
	{
		OONEBGHJFBO.value++;
	}

	public void JHOCKKGGJHB(List<int> HBDKKFGMGKK, bool KGHALEJKLIN)
	{
		BLCFEPLGLJA.Clear();
		FIPKJMDJKML.Clear();
		KKLKDAHAPPO.Clear();
		JBKAPGJNDKI.Clear();
		if (CJNIOIODECD.TryGetValue(AAGKNELGGCM, out var value))
		{
			foreach (int item in value)
			{
				KKLKDAHAPPO.Add(item);
			}
			CJNIOIODECD.Remove(AAGKNELGGCM);
			IDFOCGBAMBA.Clear();
			IDFOCGBAMBA.AddRange(HBDKKFGMGKK);
			JIDEHBJMPCK();
		}
		foreach (int item2 in IDFOCGBAMBA)
		{
			if (HBDKKFGMGKK.Contains(item2))
			{
				continue;
			}
			switch (LNNOAFIDNEL(item2))
			{
			case EPFKIBBIEGH.Conflict:
				if (!KGHALEJKLIN)
				{
					FIPKJMDJKML.Add(item2);
				}
				else
				{
					JBKAPGJNDKI.Add(item2);
				}
				break;
			case EPFKIBBIEGH.Occupied:
				JBKAPGJNDKI.Add(item2);
				break;
			case EPFKIBBIEGH.Empty:
				KKLKDAHAPPO.Add(item2);
				break;
			}
		}
		foreach (int item3 in HBDKKFGMGKK)
		{
			EPFKIBBIEGH ePFKIBBIEGH = LNNOAFIDNEL(item3);
			if (ePFKIBBIEGH == EPFKIBBIEGH.Occupied || ePFKIBBIEGH == EPFKIBBIEGH.Conflict || ePFKIBBIEGH == EPFKIBBIEGH.Ban || HBDKKFGMGKK.Count < FMDJOJPABLJ.OKDGMCINKEF * FMDJOJPABLJ.KIOGICOKJEK)
			{
				FIPKJMDJKML.AddRange(HBDKKFGMGKK);
				break;
			}
			if (!KGHALEJKLIN)
			{
				BLCFEPLGLJA.Add(item3);
			}
			else
			{
				KKLKDAHAPPO.Add(item3);
			}
		}
		IDFOCGBAMBA.Clear();
		if (KGHALEJKLIN)
		{
			IFCJOCBBOOK(HBDKKFGMGKK);
		}
		else
		{
			IDFOCGBAMBA.AddRange(HBDKKFGMGKK);
		}
		GJFAMFFNEFE.HACILHOMKHL(KKLKDAHAPPO, StickerWall.LOPEHHEBDFN.Normal);
		GJFAMFFNEFE.HACILHOMKHL(JBKAPGJNDKI, StickerWall.LOPEHHEBDFN.Disable);
		GJFAMFFNEFE.HACILHOMKHL(BLCFEPLGLJA, StickerWall.LOPEHHEBDFN.Green);
		GJFAMFFNEFE.HACILHOMKHL(FIPKJMDJKML, StickerWall.LOPEHHEBDFN.Red);
	}

	private bool GPHNCCINFNN()
	{
		if (OOKFJDBLBKH && PNOEAJPOEFP.AFFJPPPMDLD)
		{
			if (!PNOEAJPOEFP.LIBPPNCJFJB)
			{
				return Singleton<EFGLCGLPMEC>.Instance.LIMPIOHCNAI(DGNEALAMHBK);
			}
			return true;
		}
		return false;
	}

	private void MJAHAIKPDJH()
	{
		for (int i = 0; i < JGPFNBLEMEG * JADCLJAJPOO; i++)
		{
			GJFAMFFNEFE.HACILHOMKHL(i, StickerWall.LOPEHHEBDFN.Normal);
		}
		foreach (KeyValuePair<uint, List<int>> item in CJNIOIODECD)
		{
			GJFAMFFNEFE.HACILHOMKHL(item.Value, StickerWall.LOPEHHEBDFN.Disable);
		}
	}

	public void MCBFENJDEBG()
	{
		if (!LOECCHIDGFI && !ADKJDILGEMJ)
		{
			if (FMDJOJPABLJ == null)
			{
				KBGKMJOPBEB.BKFAADMNDOC();
				return;
			}
			GHEDJFOMMGL(FMDJOJPABLJ, IHEKCGGONFF: true);
			JHOCKKGGJHB(new List<int>(), KGHALEJKLIN: true);
			KBGKMJOPBEB.ECDMOIJILLJ(FMDJOJPABLJ);
			MJGOCHOKMLE.OOBMAFNFHCM();
		}
	}

	[CompilerGenerated]
	private bool KLFOKMHHNFK(int JCMPGFFGENB)
	{
		return !FDNKKNIPKAO.Contains(JCMPGFFGENB);
	}

	private void JBNGFCDMHFG()
	{
		PELJEMBPFBD = false;
		if (ADKJDILGEMJ)
		{
			return;
		}
		foreach (Vector4 item in IPCFLCIKIDH)
		{
			GJFAMFFNEFE.DBHDAHGKLGJ(item);
		}
		GAOAFJINKPJ = true;
		if (ENENBFAECJC)
		{
			GJFAMFFNEFE.IIAIJCBILNP();
		}
		else
		{
			GJFAMFFNEFE.AFEEOBPBGOD();
		}
		foreach (KeyValuePair<uint, List<int>> item2 in CJNIOIODECD)
		{
			foreach (int item3 in item2.Value)
			{
				StickerWall.LOPEHHEBDFN mCCHMMOGJOO = ((LNNOAFIDNEL(item3) == EPFKIBBIEGH.Conflict) ? StickerWall.LOPEHHEBDFN.Red : StickerWall.LOPEHHEBDFN.Disable);
				GJFAMFFNEFE.HACILHOMKHL(item3, mCCHMMOGJOO);
			}
		}
	}

	private void FFEPNPHCNMN()
	{
		PLGEHJLANJF.PNIJEOPHBEE();
		if (LDIKBKAHNPI == null)
		{
			LDIKBKAHNPI = new LMPJLICDLDP(PLGEHJLANJF.JBJILGPFMHJ(), DGNEALAMHBK, GKBBHMFOLNH);
		}
		LDIKBKAHNPI.AGHHMENBCAK(IDJOLHPECMD: true);
		MJGOCHOKMLE = LDIKBKAHNPI;
		GNCAFMHOCFD = MJGOCHOKMLE.OAJFEEJEEPH;
		GNCAFMHOCFD.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
		GNCAFMHOCFD.NMOMHHPIHIB(this);
		CPONKGKKNDD();
	}

	private void JGAEHLFCCGB()
	{
		if (ADKJDILGEMJ || JNGJLPECAED || JDKGCOHHGOL == null)
		{
			return;
		}
		CinemachineBrain cinemachineBrain = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr?.CBGJLGPFBLK?.cameraBrain;
		if (!(cinemachineBrain == null) && !cinemachineBrain.IsBlending && cinemachineBrain.ActiveVirtualCamera == JDKGCOHHGOL)
		{
			JNGJLPECAED = true;
			if (PNOEAJPOEFP != null)
			{
				PNOEAJPOEFP.OONOPAJNACL?.OCHEEHEMFOP(OLGOLOKBCCI != 2);
			}
			else if (ENENBFAECJC)
			{
				OEPJNJFHJBJ();
			}
		}
	}

	[CompilerGenerated]
	private void JCBMDKDKIII(object BPHHALPPCME)
	{
		if (!FACMIAMNBLG)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	private void CPMKPINNICO()
	{
		if (PCMLDLDHGMK && FMDJOJPABLJ != null)
		{
			FMDJOJPABLJ.transform.localRotation = IOKAFLEMGKB;
			KKIMHFHPBKD.set_Item(AAGKNELGGCM, FMDJOJPABLJ.OMPDNEFANPI());
			GHEDJFOMMGL(FMDJOJPABLJ, IHEKCGGONFF: false);
		}
		PCMLDLDHGMK = false;
		KBGKMJOPBEB?.POJBKOAOGJB();
	}

	[CompilerGenerated]
	private void CPGEKGJGJDF(object BPNAMLNEDMJ)
	{
		if (!LOECCHIDGFI && !ADKJDILGEMJ)
		{
			KBGKMJOPBEB.NAANBCEJJOI();
			BNOKNIFFDEA.Clear();
			KKIMHFHPBKD.Clear();
			CJNIOIODECD.Clear();
			JPONIALDAJA.Clear();
			FDNKKNIPKAO.Clear();
			if (KIHLGBAHLNJ())
			{
				EFMCGMDCKID = 1u;
			}
			MJAHAIKPDJH();
			AEPHKJEPMDL();
			GNCAFMHOCFD.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
			BLKBIBGOEMD();
			MJGOCHOKMLE.OOBMAFNFHCM();
		}
	}

	private void IIKIKMAJAEK()
	{
		IPMDLOJFCDJ = new MKDIJCKBMCI(PJDDLGLHGFC.transform);
		IPMDLOJFCDJ.KAIHDIGCGBC(AKIJNCNPJOJ.Sticker, PMPNPPPDKON);
		KDMHBKPMBNF = new MKDIJCKBMCI(LEDMAFIMOLA.transform);
		KDMHBKPMBNF.KAIHDIGCGBC(AKIJNCNPJOJ.Bg, CCMJKAEFMBP);
		EOEEBMDBBIE = new MKDIJCKBMCI(NFLLJBBMFFD.transform);
		EOEEBMDBBIE.KAIHDIGCGBC(AKIJNCNPJOJ.Ornament, GPJOFJLPBPJ);
	}

	private void OMLFINJCHHG()
	{
		if (ABLGJFIPPCB != null)
		{
			GJFAMFFNEFE = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(OOJOGCOECGI)?.GBNCDMBLKMC().GetComponentInChildren<StickerWall>();
			if (GJFAMFFNEFE != null)
			{
				GJFAMFFNEFE.INHEGHDNBEN(CDIKAACJEDN: true);
				KCEELEJFJME = GJFAMFFNEFE.MHPACOAEGAP;
				CHPINOELJOK = GJFAMFFNEFE.BDLCFMBLHMN;
				GJFAMFFNEFE.AFEEOBPBGOD();
			}
		}
	}

	public EPFKIBBIEGH LNNOAFIDNEL(int GNGJHBFEKMI)
	{
		if (INILDKGJODO.Contains(GNGJHBFEKMI))
		{
			return EPFKIBBIEGH.Ban;
		}
		if (FDNKKNIPKAO.Contains(GNGJHBFEKMI))
		{
			return EPFKIBBIEGH.Conflict;
		}
		foreach (List<int> value in CJNIOIODECD.Values)
		{
			if (value.Contains(GNGJHBFEKMI))
			{
				return EPFKIBBIEGH.Occupied;
			}
		}
		return EPFKIBBIEGH.Empty;
	}

	[CompilerGenerated]
	private void IEPEAGJPPON(uint IMBDBDFDNLH)
	{
		if (!FACMIAMNBLG)
		{
			PNOEAJPOEFP.HBHNKIMMHJF(IMBDBDFDNLH);
		}
	}

	public void FGDCPAKJOIM(PointerEventData IKDKPBFGCLO)
	{
		if (!LOECCHIDGFI && PCMLDLDHGMK && !(FMDJOJPABLJ == null))
		{
			PCMLDLDHGMK = false;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GJMJHADOJFE(KBMCMMKGLBK: false);
			KKIMHFHPBKD.set_Item(AAGKNELGGCM, FMDJOJPABLJ.OMPDNEFANPI());
			GNCAFMHOCFD.KCNDDCGBCNK(FMDJOJPABLJ.IKFKMEDHPLI);
			GHEDJFOMMGL(FMDJOJPABLJ, IHEKCGGONFF: false);
		}
	}

	private void AIDMMNNKKAC()
	{
		AAMOLIHKPHB.PNIJEOPHBEE();
		if (NEBBFPAAHJM == null)
		{
			NEBBFPAAHJM = new HAKMCOKBHNH(AAMOLIHKPHB.JBJILGPFMHJ(), GJFAMFFNEFE, EFMCGMDCKID, MPCPNJGOBMN);
		}
		NEBBFPAAHJM.AGHHMENBCAK(IDJOLHPECMD: true);
		NEBBFPAAHJM.DGKNOHCAKID();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		MJGOCHOKMLE?.OCGBNEPLMLC();
	}

	private void NLKKHHHMINM()
	{
		if (ADKJDILGEMJ)
		{
			return;
		}
		if (KLMJHBMDNAM != null)
		{
			if (!KLMJHBMDNAM.IsCompleted)
			{
				return;
			}
			if (KLMJHBMDNAM.IsFaulted || KLMJHBMDNAM.IsCanceled || !KLMJHBMDNAM.Result)
			{
				ADKJDILGEMJ = true;
				PDOCNHDPILG.DLPJCGHFIBL(LCHIIKEKINL.CDDLNIODIEJ);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				return;
			}
			KLMJHBMDNAM = null;
			LGLJHDCIBON = Time.unscaledTime;
		}
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(OOJOGCOECGI)?.GBNCDMBLKMC();
		StickerWall stickerWall = ((gameObject != null) ? gameObject.GetComponentInChildren<StickerWall>(includeInactive: true) : null);
		if (stickerWall != null && stickerWall.CPIMAJLHEIL)
		{
			IOGPKAFBBPN();
		}
		else if (!(Time.unscaledTime - LGLJHDCIBON < 10f))
		{
			ADKJDILGEMJ = true;
			PDOCNHDPILG.DLPJCGHFIBL(LCHIIKEKINL.CDDLNIODIEJ);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	[CompilerGenerated]
	private void EMPGKPAPIHB()
	{
		PDPKOMICDPF(0);
	}

	[Conditional("UNITY_EDITOR")]
	private void PPGCLLCBPIF()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (FreeStickerWall.JPFGGEFGCEG item in PNOEAJPOEFP.Items)
		{
			if (item.CMGJMNLMCPC)
			{
				FreeStickerPlacement mDOEPDEILIN = item.MDOEPDEILIN;
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\n[{0}] handmadeId={1}, handmadeGuid={2}, mirror={3}, rotation={4:G9}, x={5:G9}, y={6:G9}", num++, mDOEPDEILIN.configId, mDOEPDEILIN.handmadeGuid, mDOEPDEILIN.mirror, mDOEPDEILIN.rotation, mDOEPDEILIN.localPosition.x, mDOEPDEILIN.localPosition.y);
			}
		}
		LoggerHelper.Info(string.Format(CultureInfo.InvariantCulture, "[FreeSticker] Save draft: furnitureId={0}, wallId={1}, count={2}, coordinates=wall-local{3}", OOJOGCOECGI, PNOEAJPOEFP.FELJPPCKCLO, num, stringBuilder));
	}

	private void BHPBLDNGLLD()
	{
		if (LOECCHIDGFI || ADKJDILGEMJ)
		{
			return;
		}
		CPMKPINNICO();
		KMJPPMMOFNO?.LPENANFBGAC();
		GNCAFMHOCFD.AMCIGPCBILG();
		if (KBPGBPCCFPN())
		{
			if (FDNKKNIPKAO.Count > 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(801809));
			}
			else
			{
				FEJIPBKHJIJ((int BPHHALPPCME) =>
				{
					if (BPHHALPPCME == -1000001)
					{
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(801807));
						BLKBIBGOEMD();
					}
				});
			}
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(801808));
		}
		GNCAFMHOCFD.AGHHMENBCAK(IDJOLHPECMD: false);
	}

	[CompilerGenerated]
	private async void PPPBDJEDACF()
	{
		await HPOELDDEBJB();
	}

	private void HBACGGGLJHI()
	{
		NLHEFBAELJH.onClick.RemoveAllListeners();
		NLHEFBAELJH.ABKMCKCGHPF(NNHIIEKMBGE);
		BMLMIFEDDJJ.onClick.RemoveAllListeners();
		BMLMIFEDDJJ.onClick.AddListener(BMJAKLPHCOB);
		LNBEALKKNHP.onClick.RemoveAllListeners();
		LNBEALKKNHP.onClick.AddListener(NABFBPHDIDG);
		LGABHCHHAKH.onClick.RemoveAllListeners();
		LGABHCHHAKH.onClick.AddListener(BHPBLDNGLLD);
		PJDDLGLHGFC.onClick.RemoveAllListeners();
		PJDDLGLHGFC.onClick.AddListener(PMPNPPPDKON);
		LEDMAFIMOLA.onClick.RemoveAllListeners();
		LEDMAFIMOLA.onClick.AddListener(CCMJKAEFMBP);
		MEINNPALLAK.ABKMCKCGHPF(GFKGIILPHFO);
		DODANKLOPFJ.ABKMCKCGHPF(MMHCOLADDLK);
		NFLLJBBMFFD.ABKMCKCGHPF(GPJOFJLPBPJ);
		OONEBGHJFBO.onValueChanged.RemoveAllListeners();
		OONEBGHJFBO.onValueChanged.AddListener(DFLIFMABNED);
		CPABNECANMF(KeyCode.Escape, NLHEFBAELJH);
		BEJOBBHMBNI dataById = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(DGNEALAMHBK);
		bool jLDANEKNAAH = (dataById.PAPJDGEPNMB & 2) != 0;
		bool jLDANEKNAAH2 = (dataById.PAPJDGEPNMB & 4) != 0;
		PJDDLGLHGFC.transform.parent.KJKHOEOBEPE(jLDANEKNAAH);
		NFLLJBBMFFD.transform.parent.KJKHOEOBEPE(jLDANEKNAAH2);
		LEDMAFIMOLA.transform.parent.KJKHOEOBEPE(dataById.LOKCGPJKDHA);
	}

	public void KOLCBCMFNIL(bool EKPLKIGMJEJ)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GJMJHADOJFE(EKPLKIGMJEJ);
	}

	[CompilerGenerated]
	private void FMOKDAPACOD(object BPHHALPPCME)
	{
		if (!FACMIAMNBLG)
		{
			PNOEAJPOEFP.ABHFBNLBLKE();
			EHDDBCBICBJ();
		}
	}

	[CompilerGenerated]
	private void IFPICPPMDMJ(object BPNAMLNEDMJ)
	{
		if (!LOECCHIDGFI && !ADKJDILGEMJ)
		{
			HLDEFGFBPNC(NIOLAEOEJKD: true);
		}
	}

	public void CKIFFKJBKHI(StickerClickDragItem OIAPNLFMIFI)
	{
		FMDJOJPABLJ = OIAPNLFMIFI;
	}

	private void OEPJNJFHJBJ()
	{
		if (GJFAMFFNEFE == null || ADKJDILGEMJ || PELJEMBPFBD)
		{
			return;
		}
		if (GAOAFJINKPJ)
		{
			GJFAMFFNEFE.IIAIJCBILNP();
			return;
		}
		PELJEMBPFBD = true;
		GJFAMFFNEFE.PCJPBHDMCNE(JBNGFCDMHFG, () => !ADKJDILGEMJ && GAOAFJINKPJ && ENENBFAECJC);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		BMLMIFEDDJJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnClear");
		LNBEALKKNHP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReset");
		LGABHCHHAKH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSave");
		PJDDLGLHGFC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Stickers");
		LEDMAFIMOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Bg");
		PLGEHJLANJF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpStickers");
		AAMOLIHKPHB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBg");
		MKCMNILBLIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LobbyTouchPad");
		AJJIKIHLGMM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpOrnament");
		NFLLJBBMFFD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Ornament");
		PJDBBBALLCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpResize");
		MEINNPALLAK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Increase");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reduce");
		OONEBGHJFBO = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_GrpSlider");
	}

	[CompilerGenerated]
	private void EHCBNLDEFOF()
	{
		PDPKOMICDPF(2);
	}

	[CompilerGenerated]
	private void KIBEHINGOME()
	{
		PDPKOMICDPF(1);
	}

	private void NJALDOHKJOP()
	{
		AIONAEBCJBC();
		OMLFINJCHHG();
	}

	private bool IAJOMOLOBFC()
	{
		OOKFJDBLBKH = false;
		EMLFPHJEAOP = false;
		IFAABONAJBH = false;
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(OOJOGCOECGI)?.GBNCDMBLKMC();
		if (!FreeStickerWall.GDALJEFHABG(DGNEALAMHBK))
		{
			return false;
		}
		CABFAEFNFJI();
		PNOEAJPOEFP = gameObject.GetComponent<FreeStickerWall>();
		if (PNOEAJPOEFP == null)
		{
			PNOEAJPOEFP = gameObject.AddComponent<FreeStickerWall>();
		}
		GJFAMFFNEFE = gameObject.GetComponentInChildren<StickerWall>(includeInactive: true);
		AIONAEBCJBC();
		NCDKAKMGGND = Time.unscaledTime;
		NLHEFBAELJH.ABKMCKCGHPF(MCLNHILCCIO);
		CPABNECANMF(KeyCode.Escape, NLHEFBAELJH);
		LGABHCHHAKH.interactable = true;
		LGABHCHHAKH.ABKMCKCGHPF(async () =>
		{
			await HPOELDDEBJB();
		});
		BMLMIFEDDJJ.ABKMCKCGHPF(() =>
		{
			if (!FACMIAMNBLG && PNOEAJPOEFP.AFFJPPPMDLD)
			{
				MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(801810), (object BPHHALPPCME) =>
				{
					if (!FACMIAMNBLG)
					{
						bool dOPNDNCHIAB = PNOEAJPOEFP.OONOPAJNACL.MDJHNFDFDJD;
						PNOEAJPOEFP.OONOPAJNACL.OCHEEHEMFOP(DOPNDNCHIAB: false);
						PNOEAJPOEFP.NIJCKENBIHJ();
						PNOEAJPOEFP.OONOPAJNACL.OCHEEHEMFOP(dOPNDNCHIAB);
					}
				});
			}
		});
		LNBEALKKNHP.ABKMCKCGHPF(() =>
		{
			if (!FACMIAMNBLG && OOKFJDBLBKH)
			{
				MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(801811), (object BPHHALPPCME) =>
				{
					if (!FACMIAMNBLG)
					{
						PNOEAJPOEFP.ABHFBNLBLKE();
						EHDDBCBICBJ();
					}
				});
			}
		});
		IPMDLOJFCDJ = new MKDIJCKBMCI(PJDDLGLHGFC.transform);
		IPMDLOJFCDJ.KAIHDIGCGBC(AKIJNCNPJOJ.Sticker, () =>
		{
			PDPKOMICDPF(0);
		});
		EOEEBMDBBIE = new MKDIJCKBMCI(NFLLJBBMFFD.transform);
		EOEEBMDBBIE.KAIHDIGCGBC(AKIJNCNPJOJ.Ornament, () =>
		{
			PDPKOMICDPF(1);
		});
		KDMHBKPMBNF = new MKDIJCKBMCI(LEDMAFIMOLA.transform);
		KDMHBKPMBNF.KAIHDIGCGBC(AKIJNCNPJOJ.Bg, () =>
		{
			PDPKOMICDPF(2);
		});
		PJDDLGLHGFC.transform.parent.KJKHOEOBEPE((ABLGJFIPPCB.PAPJDGEPNMB & 2) != 0);
		NFLLJBBMFFD.transform.parent.KJKHOEOBEPE((ABLGJFIPPCB.PAPJDGEPNMB & 4) != 0);
		LEDMAFIMOLA.transform.parent.KJKHOEOBEPE(ABLGJFIPPCB.LOKCGPJKDHA);
		MEINNPALLAK.ABKMCKCGHPF(() =>
		{
			OONEBGHJFBO.value++;
		});
		DODANKLOPFJ.ABKMCKCGHPF(() =>
		{
			OONEBGHJFBO.value--;
		});
		OONEBGHJFBO.onValueChanged.RemoveAllListeners();
		OONEBGHJFBO.onValueChanged.AddListener((float IMBDBDFDNLH) =>
		{
			PNOEAJPOEFP.OONOPAJNACL?.FLKHFKCODLD();
			KMJPPMMOFNO?.OJGONOHKPHM(IMBDBDFDNLH);
		});
		EHDDBCBICBJ();
		return true;
	}

	public float MMKHDCDGAFJ()
	{
		if (!(KMJPPMMOFNO != null))
		{
			return 1f;
		}
		return KMJPPMMOFNO.MMKHDCDGAFJ();
	}

	private void GPJOFJLPBPJ()
	{
		if (LOECCHIDGFI || ADKJDILGEMJ)
		{
			return;
		}
		CPMKPINNICO();
		PLGMMNNFEPG();
		AAMOLIHKPHB.KJKHOEOBEPE(JLDANEKNAAH: false);
		AJJIKIHLGMM.KJKHOEOBEPE(JLDANEKNAAH: true);
		PLGEHJLANJF.KJKHOEOBEPE(JLDANEKNAAH: false);
		BEJOBBHMBNI dataById = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(DGNEALAMHBK);
		if (dataById != null && dataById.LOKCGPJKDHA)
		{
			AEPHKJEPMDL();
		}
		MJGOCHOKMLE.OOBMAFNFHCM();
		ENENBFAECJC = true;
		if (JNGJLPECAED)
		{
			OEPJNJFHJBJ();
		}
		GNCAFMHOCFD.AMCIGPCBILG();
		foreach (KeyValuePair<uint, List<int>> item in CJNIOIODECD)
		{
			foreach (int item2 in item.Value)
			{
				if (LNNOAFIDNEL(item2) == EPFKIBBIEGH.Conflict)
				{
					GJFAMFFNEFE?.HACILHOMKHL(item2, StickerWall.LOPEHHEBDFN.Red);
				}
				else
				{
					GJFAMFFNEFE?.HACILHOMKHL(item2, StickerWall.LOPEHHEBDFN.Disable);
				}
			}
		}
		KDMHBKPMBNF.OnSelect(GFDABLKFBKG: false);
		IPMDLOJFCDJ.OnSelect(GFDABLKFBKG: false);
		EOEEBMDBBIE.OnSelect(GFDABLKFBKG: true);
	}

	[CompilerGenerated]
	private void KEBACAACFLI(object BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void GKBBHMFOLNH(Transform PPJGFEAOAKE)
	{
		KBGKMJOPBEB.ADJNHKNABFA(PPJGFEAOAKE);
	}

	private void IOGPKAFBBPN()
	{
		HBOFFMCBFLO(KeyCode.Escape);
		LGABHCHHAKH.interactable = true;
		BMLMIFEDDJJ.interactable = true;
		LNBEALKKNHP.interactable = true;
		HMGCHJHCGHC = true;
		if (!IAJOMOLOBFC())
		{
			NJALDOHKJOP();
			MPCNKJNKGOL();
			CABFAEFNFJI();
			HBACGGGLJHI();
			IIKIKMAJAEK();
			if (ALJJDKJCKCB())
			{
				KMGHBBAGGOH();
			}
		}
	}

	[CompilerGenerated]
	private void KHNNLPHBOHL(int BPHHALPPCME)
	{
		if (BPHHALPPCME == -1000001)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(801807));
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	public void BPDGKJGCMMO(PointerEventData IKDKPBFGCLO)
	{
		if (!LOECCHIDGFI && PCMLDLDHGMK && !(FMDJOJPABLJ == null))
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(GNCAFMHOCFD.MKHIDAGGAKH.AJCPPGBMDJO(), IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out var localPoint);
			float num = CKGOHEAIACG.JDDFCHBNJGK(MDCLJAOMKJJ, BBGAJKOFONK, localPoint);
			int num2 = KKIMHFHPBKD.get_Item(AAGKNELGGCM) + (int)num;
			KBGKMJOPBEB.AGKCMHGFOHA((float)num2 * 3f, FMDJOJPABLJ);
		}
	}

	private void MMHCOLADDLK()
	{
		if (!LOECCHIDGFI && !ADKJDILGEMJ)
		{
			BAJLNAKBHOJ = OONEBGHJFBO.value - 1f;
			if (BAJLNAKBHOJ < 1f)
			{
				BAJLNAKBHOJ = 1f;
			}
			KMJPPMMOFNO.OJGONOHKPHM(BAJLNAKBHOJ);
			OONEBGHJFBO.value = BAJLNAKBHOJ;
			GNCAFMHOCFD.AMCIGPCBILG();
		}
	}

	public void BJFKKLHCIPI()
	{
		if (LOECCHIDGFI || ADKJDILGEMJ || FMDJOJPABLJ == null || !CJNIOIODECD.TryGetValue(AAGKNELGGCM, out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			if (FDNKKNIPKAO.Contains(item))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(801813));
				return;
			}
		}
		KBGKMJOPBEB.IPAOFNFIJCD(FMDJOJPABLJ);
		GHEDJFOMMGL(FMDJOJPABLJ, IHEKCGGONFF: false);
	}

	private void CCMJKAEFMBP()
	{
		if (!LOECCHIDGFI && !ADKJDILGEMJ)
		{
			CPMKPINNICO();
			GNCAFMHOCFD.AMCIGPCBILG();
			AAMOLIHKPHB.KJKHOEOBEPE(JLDANEKNAAH: true);
			AJJIKIHLGMM.KJKHOEOBEPE(JLDANEKNAAH: false);
			PLGEHJLANJF.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (!PHJHCBMHGOB)
			{
				PHJHCBMHGOB = true;
				AIDMMNNKKAC();
			}
			ENENBFAECJC = false;
			GJFAMFFNEFE.AFEEOBPBGOD();
			IPMDLOJFCDJ.OnSelect(GFDABLKFBKG: false);
			KDMHBKPMBNF.OnSelect(GFDABLKFBKG: true);
			EOEEBMDBBIE.OnSelect(GFDABLKFBKG: false);
		}
	}

	[CompilerGenerated]
	private void NMPFGDOJOIG()
	{
		OONEBGHJFBO.value--;
	}

	private bool KBPGBPCCFPN()
	{
		if (Singleton<EFGLCGLPMEC>.Instance.LIMPIOHCNAI(DGNEALAMHBK))
		{
			return true;
		}
		uint num = Singleton<EFGLCGLPMEC>.Instance.DKPJKOJKKOA(OOJOGCOECGI);
		num = ((num == 0) ? 1u : num);
		if (num != EFMCGMDCKID && KIHLGBAHLNJ())
		{
			return true;
		}
		List<uint> list = Singleton<EFGLCGLPMEC>.Instance.CCEHDGGKLHE(OOJOGCOECGI);
		if (list.Count != JPONIALDAJA.Count)
		{
			return true;
		}
		foreach (uint value2 in JPONIALDAJA.Values)
		{
			if (!list.Contains(value2))
			{
				return true;
			}
		}
		Dictionary<int, uint> dictionary = Singleton<EFGLCGLPMEC>.Instance.DAKFGJNLEMJ(OOJOGCOECGI);
		foreach (KeyValuePair<int, uint> item in dictionary)
		{
			if (item.Key < 0 || item.Key >= list.Count || !JPONIALDAJA.TryGetValue(item.Value, out var value) || value != list.get_Item(item.Key))
			{
				return true;
			}
		}
		foreach (KeyValuePair<uint, uint> item2 in JPONIALDAJA)
		{
			StickerClickDragItem stickerClickDragItem = GJFAMFFNEFE.NEPICPPLLFL(item2.Key);
			if (stickerClickDragItem != null && stickerClickDragItem.OKLIOBFOMNI && !dictionary.ContainsValue(item2.Key))
			{
				return true;
			}
		}
		return false;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		LNEGCDGKKGK = true;
		if (AIHBKAEDBOP == null && HMGCHJHCGHC && (PNOEAJPOEFP == null || OOKFJDBLBKH))
		{
			ALJJDKJCKCB();
		}
	}

	[CompilerGenerated]
	private bool CBFODOCBIJE()
	{
		if (!ADKJDILGEMJ && GAOAFJINKPJ)
		{
			return ENENBFAECJC;
		}
		return false;
	}

	[CompilerGenerated]
	private unsafe void IGFPNPHFLGH(Transform IMJEPJKHLDA)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unsupported input type for neg.
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/- *unchecked((float*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ > (int)checked((sbyte)unchecked(-(/*Error near IL_0007: Stack underflow*/ * /*Error near IL_0007: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000e: Stack underflow*/% /*Error near IL_000e: Stack underflow*/;
		/*Error near IL_000e: Unknown opcode: 0xED*/;
	}

	[CompilerGenerated]
	private void ALNBCGABLBG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void HLDEFGFBPNC(bool NIOLAEOEJKD, bool NINHIAKHIOK = false)
	{
		LIJEFJPODIO CS_0024_003C_003E8__locals12 = new LIJEFJPODIO();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.isRefreshUI = NIOLAEOEJKD;
		if (!KBPGBPCCFPN() && !NINHIAKHIOK)
		{
			return;
		}
		Dictionary<int, uint> eHOJMDFBEBP = Singleton<EFGLCGLPMEC>.Instance.DAKFGJNLEMJ(OOJOGCOECGI);
		GJFAMFFNEFE.BHBBNHFOFGN(OOJOGCOECGI, Singleton<EFGLCGLPMEC>.Instance.CCEHDGGKLHE(OOJOGCOECGI), eHOJMDFBEBP, POFJCOOKJGE: false, () =>
		{
			if (!CS_0024_003C_003E8__locals12._003C_003E4__this.ADKJDILGEMJ)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.MPCNKJNKGOL();
				CS_0024_003C_003E8__locals12._003C_003E4__this.MJAHAIKPDJH();
				CS_0024_003C_003E8__locals12._003C_003E4__this.AEPHKJEPMDL();
				CS_0024_003C_003E8__locals12._003C_003E4__this.GNCAFMHOCFD.AGHHMENBCAK(IDJOLHPECMD: false);
				Singleton<EFGLCGLPMEC>.Instance.PBGKNEIEPPO();
				if (CS_0024_003C_003E8__locals12.isRefreshUI)
				{
					CS_0024_003C_003E8__locals12._003C_003E4__this.BLKBIBGOEMD();
					CS_0024_003C_003E8__locals12._003C_003E4__this.NEBBFPAAHJM?.JMDMJDDOAGB(CS_0024_003C_003E8__locals12._003C_003E4__this.EFMCGMDCKID);
					CS_0024_003C_003E8__locals12._003C_003E4__this.MJGOCHOKMLE.OOBMAFNFHCM();
				}
			}
		});
	}

	private void NEGDOCECGPM()
	{
		LobbyHelper lobbyHelper = MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
		AFNAEDFAIAI roomMgr = lobbyHelper.RoomMgr;
		CMBMAAEFGJB.Clear();
		GameObject[] array = new GameObject[8]
		{
			roomMgr.DFHOKNMLNEA,
			roomMgr.GAKOGNJOLLG,
			roomMgr.JCLMCLNMAKE,
			roomMgr.BPKHPPEIBDM,
			roomMgr.INBIMCAGHBC,
			roomMgr.FLLCAMFFDPP,
			lobbyHelper.EventManager.EJMHAJEAJJK,
			lobbyHelper.PartyManager.CDAJKAKDJLP?.gameObject
		};
		foreach (GameObject gameObject in array)
		{
			if (gameObject != null)
			{
				CMBMAAEFGJB.set_Item(gameObject, gameObject.activeSelf);
			}
		}
		FOKOEKGLGND = lobbyHelper.ModelMgr.NFPCBJLKFBL;
		KJGMPLDAFJM = true;
		roomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
		roomMgr.DMEFFBKPJNO(KGLHBNLBMMA: false);
		lobbyHelper.ModelMgr.AGHPPJKMKIN(HAMJCPFIONN: false);
	}

	private bool ALJJDKJCKCB()
	{
		if (!LNEGCDGKKGK)
		{
			return true;
		}
		try
		{
			BEJOBBHMBNI aBLGJFIPPCB = ABLGJFIPPCB;
			Vector2 vector = GJFAMFFNEFE.CFDNPCDMCCJ;
			Matrix4x4 fMJIBNDGDCI = ((PNOEAJPOEFP != null) ? PNOEAJPOEFP.MEEDMDMIPFM.localToWorldMatrix : (GJFAMFFNEFE.transform.localToWorldMatrix * Matrix4x4.Translate(Vector3.forward * 0.11f)));
			Rect dFADCJIPDON = ((PNOEAJPOEFP != null) ? new Rect(Vector2.zero, vector) : new Rect(-vector * 0.5f, vector));
			float num = (float)aBLGJFIPPCB.OFFKMIPILKK;
			float b = (float)aBLGJFIPPCB.HNHPBGHEDKC;
			AIHBKAEDBOP = FOEFIBOMCCE.OJACCAHGIGM(fMJIBNDGDCI, dFADCJIPDON, new Vector3((float)aBLGJFIPPCB.OOKLCMJGCLA[0], (float)aBLGJFIPPCB.OOKLCMJGCLA[1], (float)aBLGJFIPPCB.OOKLCMJGCLA[2]), Quaternion.Euler((float)aBLGJFIPPCB.AAGMOAFGJPH[0], (float)aBLGJFIPPCB.AAGMOAFGJPH[1], (float)aBLGJFIPPCB.AAGMOAFGJPH[2]), num, Mathf.Max(num, b), Mathf.Min(num, b));
			AIHBKAEDBOP.FELJPPCKCLO = DGNEALAMHBK;
			AIHBKAEDBOP.GLBBIANBAJM = ((!(PNOEAJPOEFP != null)) ? new Transform[1] { GJFAMFFNEFE.transform } : new Transform[2] { GJFAMFFNEFE.transform, PNOEAJPOEFP.MEEDMDMIPFM });
			BBBAAHIGCHN cameraMgr = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr;
			KMJPPMMOFNO = cameraMgr.BEOJCLEMJJL(AIHBKAEDBOP);
			JDKGCOHHGOL = cameraMgr.CBGJLGPFBLK.customWallCamera;
			if (KMJPPMMOFNO == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(LCHIIKEKINL.CDDLNIODIEJ);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				return false;
			}
			if (PNOEAJPOEFP?.OONOPAJNACL != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GJMJHADOJFE(!PNOEAJPOEFP.OONOPAJNACL.MDJHNFDFDJD);
			}
			JNGJLPECAED = false;
			KMJPPMMOFNO.KDOALKIJCAA += ABPPAMJFEID;
			OONEBGHJFBO.minValue = 1f;
			OONEBGHJFBO.maxValue = 7f;
			OONEBGHJFBO.SetValueWithoutNotify(KMJPPMMOFNO.KFIOAMLOCID);
			return true;
		}
		catch (ArgumentException ex)
		{
			UnityEngine.Debug.LogError("[CustomWallCamera] Invalid wall camera configuration: " + ex.Message);
			PDOCNHDPILG.DLPJCGHFIBL(LCHIIKEKINL.CDDLNIODIEJ);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			return false;
		}
	}

	protected override void FALCDMCOLAO()
	{
		ADKJDILGEMJ = true;
		KMJPPMMOFNO?.LPENANFBGAC();
		AHNGKMJOOAF();
		base.FALCDMCOLAO();
		Singleton<EFGLCGLPMEC>.Instance.KAOLPFCPBDH();
		HCLPDAINDCM();
		if (!HMGCHJHCGHC)
		{
			ADKJDILGEMJ = true;
			KLMJHBMDNAM = null;
			HBOFFMCBFLO(KeyCode.Escape);
			return;
		}
		if (PNOEAJPOEFP != null)
		{
			PLEEOCEIBAL();
			return;
		}
		HLDEFGFBPNC(NIOLAEOEJKD: false, NINHIAKHIOK: true);
		ADKJDILGEMJ = true;
		KBGKMJOPBEB.GCOIBHGFMOC();
		BNOKNIFFDEA.Clear();
		KKIMHFHPBKD.Clear();
		CJNIOIODECD.Clear();
		GJFAMFFNEFE?.AFEEOBPBGOD();
		LDIKBKAHNPI?.MHEEICBDOEE();
		MOKJPLPAGJD?.MHEEICBDOEE();
		GJFAMFFNEFE?.AFEEOBPBGOD();
		NEBBFPAAHJM?.MHEEICBDOEE();
		if (!KFKFBMIJCDI && ABLGJFIPPCB != null && ABLGJFIPPCB.LOKCGPJKDHA)
		{
			uint iACBOPKHPAB = Singleton<EFGLCGLPMEC>.Instance.DKPJKOJKKOA(OOJOGCOECGI);
			GJFAMFFNEFE?.AEPHKJEPMDL(iACBOPKHPAB);
		}
		GJFAMFFNEFE?.INHEGHDNBEN(CDIKAACJEDN: false);
		HBOFFMCBFLO(KeyCode.Escape);
		Singleton<EFGLCGLPMEC>.Instance.PBGKNEIEPPO();
	}

	private List<int> KONEOPKKJJB()
	{
		List<int> list = new List<int>();
		List<uint> list2 = CJNIOIODECD.Keys.ToList();
		list2.Sort((uint x, uint y) => (x % 1000).CompareTo(y % 1000));
		for (int num = 0; num < list2.Count; num++)
		{
			uint key = list2.get_Item(num);
			List<int> list3 = CJNIOIODECD.get_Item(key);
			bool flag = false;
			for (int num2 = num + 1; num2 < list2.Count; num2++)
			{
				uint key2 = list2.get_Item(num2);
				foreach (int item in list3)
				{
					if (CJNIOIODECD.TryGetValue(key2, out var value) && value.Contains(item))
					{
						list.AddRange(list3);
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		return list;
	}

	[CompilerGenerated]
	private unsafe void GEIFEMAJJHI(Transform IMJEPJKHLDA)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unsupported input type for neg.
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/- *unchecked((float*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ > (int)checked((sbyte)unchecked(-(/*Error near IL_0007: Stack underflow*/ * /*Error near IL_0007: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000e: Stack underflow*/% /*Error near IL_000e: Stack underflow*/;
		/*Error near IL_000e: Unknown opcode: 0xED*/;
	}

	private void MPCNKJNKGOL()
	{
		try
		{
			CJNIOIODECD.Clear();
			BNOKNIFFDEA.Clear();
			KKIMHFHPBKD.Clear();
			FDNKKNIPKAO.Clear();
			JPONIALDAJA.Clear();
			if (KIHLGBAHLNJ())
			{
				EFMCGMDCKID = Singleton<EFGLCGLPMEC>.Instance.DKPJKOJKKOA(OOJOGCOECGI);
				EFMCGMDCKID = ((EFMCGMDCKID == 0) ? 1u : EFMCGMDCKID);
			}
			List<uint> list = Singleton<EFGLCGLPMEC>.Instance.CCEHDGGKLHE(OOJOGCOECGI);
			List<uint> list2 = GJFAMFFNEFE.MKJGEFDBGBP();
			for (int i = 0; i < list.Count; i++)
			{
				uint num = list.get_Item(i);
				uint key = list2.get_Item(i);
				bool value = CKGOHEAIACG.CMDOKBJCAHA(num);
				ushort value2 = CKGOHEAIACG.AJDEBIJLBLE(num);
				List<int> JPFCMHEDDEJ = new List<int>();
				CKGOHEAIACG.OHPNPCKCCGG(num, JGPFNBLEMEG, KFKFBMIJCDI, ref JPFCMHEDDEJ);
				CJNIOIODECD.set_Item(key, JPFCMHEDDEJ);
				BNOKNIFFDEA.set_Item(key, value);
				KKIMHFHPBKD.set_Item(key, (int)value2);
				JPONIALDAJA.Add(key, num);
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	private void AHNGKMJOOAF()
	{
		LNEGCDGKKGK = false;
		if (KMJPPMMOFNO != null)
		{
			KMJPPMMOFNO.KDOALKIJCAA -= ABPPAMJFEID;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBFFBBNBAED(AIHBKAEDBOP);
		AIHBKAEDBOP = null;
		KMJPPMMOFNO = null;
		JDKGCOHHGOL = null;
		JNGJLPECAED = false;
	}

	public void CEDGMMGKKFF(Transform IEELGIJIDAL)
	{
		KMJPPMMOFNO?.CEDGMMGKKFF(IEELGIJIDAL);
	}

	private void KMGHBBAGGOH()
	{
		BEJOBBHMBNI dataById = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(DGNEALAMHBK);
		bool flag = (dataById.PAPJDGEPNMB & 2) != 0;
		bool flag2 = (dataById.PAPJDGEPNMB & 4) != 0;
		if (flag)
		{
			PMPNPPPDKON();
		}
		else if (flag2)
		{
			GPJOFJLPBPJ();
		}
		else
		{
			CCMJKAEFMBP();
		}
	}

	private void IFCJOCBBOOK(List<int> HBDKKFGMGKK)
	{
		FDNKKNIPKAO.AddRange(FIPKJMDJKML);
		if (!CJNIOIODECD.TryGetValue(AAGKNELGGCM, out var value))
		{
			value = new List<int>();
		}
		value.Clear();
		value.AddRange(HBDKKFGMGKK);
		foreach (int item in value)
		{
			if (FDNKKNIPKAO.Contains(item))
			{
				FIPKJMDJKML.Add(item);
			}
			else
			{
				JBKAPGJNDKI.Add(item);
			}
		}
		if (HBDKKFGMGKK.Count > 0)
		{
			CJNIOIODECD.set_Item(AAGKNELGGCM, value);
			StickerClickDragItem stickerClickDragItem = GJFAMFFNEFE.NEPICPPLLFL(AAGKNELGGCM);
			if (!KKIMHFHPBKD.ContainsKey(AAGKNELGGCM))
			{
				KKIMHFHPBKD.set_Item(AAGKNELGGCM, stickerClickDragItem.OMPDNEFANPI());
			}
			if (!BNOKNIFFDEA.ContainsKey(AAGKNELGGCM))
			{
				BNOKNIFFDEA.set_Item(AAGKNELGGCM, stickerClickDragItem.NCMCLFHLBLP());
			}
			GHEDJFOMMGL(FMDJOJPABLJ, IHEKCGGONFF: false);
		}
		else
		{
			GHEDJFOMMGL(FMDJOJPABLJ, IHEKCGGONFF: true);
		}
		MJGOCHOKMLE.OOBMAFNFHCM();
	}

	private void GHEDJFOMMGL(StickerClickDragItem JBIGMJPBOBK, bool IHEKCGGONFF)
	{
		uint num = JBIGMJPBOBK.FHIOIPCEOKC;
		if (IHEKCGGONFF)
		{
			JPONIALDAJA.Remove(num);
			BLKBIBGOEMD();
			return;
		}
		bool gOHFOOOKGFM = BNOKNIFFDEA.get_Item(num);
		ushort iELCECJECBE = (ushort)(CJNIOIODECD.get_Item(num).First() + 1);
		ushort lLKOLAIIBDB = (ushort)KKIMHFHPBKD.get_Item(num);
		uint num2 = EFGLCGLPMEC.DMIEJBNMABN(num);
		if (JBIGMJPBOBK.OKLIOBFOMNI)
		{
			num2 = JBIGMJPBOBK.GCOIMLPPGIH;
		}
		uint value = CKGOHEAIACG.PGEKHOOALDI((ushort)num2, iELCECJECBE, gOHFOOOKGFM, lLKOLAIIBDB);
		JPONIALDAJA.set_Item(num, value);
		BLKBIBGOEMD();
	}

	public void FHDEKAPOBLL(PointerEventData IKDKPBFGCLO)
	{
		if (!LOECCHIDGFI && !ADKJDILGEMJ && !(FMDJOJPABLJ == null))
		{
			PCMLDLDHGMK = true;
			IOKAFLEMGKB = FMDJOJPABLJ.transform.localRotation;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GJMJHADOJFE(KBMCMMKGLBK: true);
			GNCAFMHOCFD.AMCIGPCBILG(MIDDKNKLIJC: true);
			MDCLJAOMKJJ = Vector3.zero;
			KKIMHFHPBKD.set_Item(AAGKNELGGCM, FMDJOJPABLJ.OMPDNEFANPI());
			RectTransformUtility.ScreenPointToLocalPointInRectangle(GNCAFMHOCFD.MKHIDAGGAKH.AJCPPGBMDJO(), IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out BBGAJKOFONK);
		}
	}

	private void AIONAEBCJBC()
	{
		foreach (BEJOBBHMBNI item in LKPKEOCIFAI.BIGAMEPBFIF.GetList())
		{
			if (item.ONFNKGIOIAH == OOJOGCOECGI)
			{
				ABLGJFIPPCB = item;
			}
		}
		if (ABLGJFIPPCB == null)
		{
			return;
		}
		JGPFNBLEMEG = (int)ABLGJFIPPCB.ACGJHBKHKPJ[0];
		JADCLJAJPOO = (int)ABLGJFIPPCB.ACGJHBKHKPJ[1];
		if (ABLGJFIPPCB.IFPMPLJBFFC.Length != 0)
		{
			try
			{
				string[] array = ABLGJFIPPCB.IFPMPLJBFFC.Split('|');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(';');
					float x = 0f;
					float y = 0f;
					float z = 0f;
					float w = 0f;
					for (int j = 0; j < array2.Length; j++)
					{
						string[] array3 = array2[j].Split(',');
						if (j == 0)
						{
							x = int.Parse(array3[0]);
							y = int.Parse(array3[1]);
						}
						else
						{
							z = int.Parse(array3[0]);
							w = int.Parse(array3[1]);
						}
					}
					IPCFLCIKIDH.Add(new Vector4(x, y, z, w));
				}
			}
			catch (Exception message)
			{
				UnityEngine.Debug.LogError(message);
			}
		}
		CKDPBPPJAEA();
	}

	private void EHDDBCBICBJ()
	{
		BLKBIBGOEMD(GPHNCCINFNN());
	}

	[CompilerGenerated]
	private void GLIKKGDFCHP(object BPNAMLNEDMJ)
	{
		if (FDNKKNIPKAO.Count > 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(801809));
			return;
		}
		FEJIPBKHJIJ((int BPHHALPPCME) =>
		{
			if (BPHHALPPCME == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(801807));
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		});
	}

	[CompilerGenerated]
	private void LGDCDGBDFAA()
	{
		if (FACMIAMNBLG || !OOKFJDBLBKH)
		{
			return;
		}
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(801811), (object BPHHALPPCME) =>
		{
			if (!FACMIAMNBLG)
			{
				PNOEAJPOEFP.ABHFBNLBLKE();
				EHDDBCBICBJ();
			}
		});
	}

	private void CKDPBPPJAEA()
	{
		INILDKGJODO.Clear();
		foreach (Vector4 item in IPCFLCIKIDH)
		{
			for (int i = (int)item.x - 1; (float)i <= item.z - 1f; i++)
			{
				for (int j = (int)item.y - 1; (float)j <= item.w - 1f; j++)
				{
					INILDKGJODO.Add(i * JGPFNBLEMEG + j);
				}
			}
		}
	}

	private void FEJIPBKHJIJ(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NEMKDAJPELE CS_0024_003C_003E8__locals13 = new NEMKDAJPELE();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.callback = JJKNCOLEFOO;
		if (LOECCHIDGFI || ADKJDILGEMJ)
		{
			return;
		}
		CPMKPINNICO();
		uint eFMCGMDCKID = EFMCGMDCKID;
		CS_0024_003C_003E8__locals13.cameraEnabled = KMJPPMMOFNO != null && KMJPPMMOFNO.FBLDPGKFLKJ;
		LOECCHIDGFI = true;
		KBGKMJOPBEB.MDJHNFDFDJD = false;
		KMJPPMMOFNO?.MHBINBAAJID(NMBFAHLNFFF: false);
		OOCBIHBMDFA();
		CS_0024_003C_003E8__locals13.completed = false;
		FPMEMJGMAJF fPMEMJGMAJF = (int code) =>
		{
			if (!CS_0024_003C_003E8__locals13.completed)
			{
				CS_0024_003C_003E8__locals13.completed = true;
				CS_0024_003C_003E8__locals13._003C_003E4__this.LOECCHIDGFI = false;
				if (!CS_0024_003C_003E8__locals13._003C_003E4__this.ADKJDILGEMJ)
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.NBGDMGDLJHG();
					CS_0024_003C_003E8__locals13._003C_003E4__this.KBGKMJOPBEB.MDJHNFDFDJD = true;
					CS_0024_003C_003E8__locals13._003C_003E4__this.KMJPPMMOFNO?.MHBINBAAJID(CS_0024_003C_003E8__locals13.cameraEnabled);
					CS_0024_003C_003E8__locals13.callback?.Invoke(code);
				}
			}
		};
		try
		{
			Singleton<EFGLCGLPMEC>.Instance.IEFNENFAEOJ(DGNEALAMHBK, JPONIALDAJA, GJFAMFFNEFE, eFMCGMDCKID, fPMEMJGMAJF);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("[LobbyEdit] Failed to save grid wall: " + ex);
			fPMEMJGMAJF(-1000002);
		}
	}

	private void PLEEOCEIBAL()
	{
		ADKJDILGEMJ = true;
		PNOEAJPOEFP.CIHOBLAFLGL();
		if (GJFAMFFNEFE != null)
		{
			GJFAMFFNEFE.KFANEAJHHFD();
		}
		LDIKBKAHNPI?.MHEEICBDOEE();
		MOKJPLPAGJD?.MHEEICBDOEE();
		NEBBFPAAHJM?.MHEEICBDOEE();
		HBOFFMCBFLO(KeyCode.Escape);
	}

	private void PMPNPPPDKON()
	{
		if (LOECCHIDGFI || ADKJDILGEMJ)
		{
			return;
		}
		CPMKPINNICO();
		FFEPNPHCNMN();
		AAMOLIHKPHB.KJKHOEOBEPE(JLDANEKNAAH: false);
		AJJIKIHLGMM.KJKHOEOBEPE(JLDANEKNAAH: false);
		PLGEHJLANJF.KJKHOEOBEPE(JLDANEKNAAH: true);
		BEJOBBHMBNI dataById = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(DGNEALAMHBK);
		if (dataById != null && dataById.LOKCGPJKDHA)
		{
			AEPHKJEPMDL();
		}
		MJGOCHOKMLE?.OOBMAFNFHCM();
		ENENBFAECJC = true;
		if (JNGJLPECAED)
		{
			OEPJNJFHJBJ();
		}
		GNCAFMHOCFD.AMCIGPCBILG();
		foreach (KeyValuePair<uint, List<int>> item in CJNIOIODECD)
		{
			foreach (int item2 in item.Value)
			{
				if (LNNOAFIDNEL(item2) == EPFKIBBIEGH.Conflict)
				{
					GJFAMFFNEFE?.HACILHOMKHL(item2, StickerWall.LOPEHHEBDFN.Red);
				}
				else
				{
					GJFAMFFNEFE?.HACILHOMKHL(item2, StickerWall.LOPEHHEBDFN.Disable);
				}
			}
		}
		KDMHBKPMBNF.OnSelect(GFDABLKFBKG: false);
		IPMDLOJFCDJ.OnSelect(GFDABLKFBKG: true);
		EOEEBMDBBIE.OnSelect(GFDABLKFBKG: false);
	}

	private void HCLPDAINDCM()
	{
		if (!KJGMPLDAFJM)
		{
			return;
		}
		KJGMPLDAFJM = false;
		foreach (KeyValuePair<GameObject, bool> item in CMBMAAEFGJB)
		{
			if (item.Key != null)
			{
				item.Key.SetActive(item.Value);
			}
		}
		CMBMAAEFGJB.Clear();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.AGHPPJKMKIN(FOKOEKGLGND);
	}

	[CompilerGenerated]
	private void GCPNJIADCFD()
	{
		if (FACMIAMNBLG || !PNOEAJPOEFP.AFFJPPPMDLD)
		{
			return;
		}
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(801810), (object BPHHALPPCME) =>
		{
			if (!FACMIAMNBLG)
			{
				bool dOPNDNCHIAB = PNOEAJPOEFP.OONOPAJNACL.MDJHNFDFDJD;
				PNOEAJPOEFP.OONOPAJNACL.OCHEEHEMFOP(DOPNDNCHIAB: false);
				PNOEAJPOEFP.NIJCKENBIHJ();
				PNOEAJPOEFP.OONOPAJNACL.OCHEEHEMFOP(dOPNDNCHIAB);
			}
		});
	}
}
