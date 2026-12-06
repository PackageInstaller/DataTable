using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DPGGMDJGCNH
{
	public class NGNBONFJDOP : MonoBehaviour
	{
		public static bool needOpenThisFrame;

		public static bool suppressOutsideClose;

		private DPGGMDJGCNH CMHLAFCIICK;

		private RectTransform PKGAOFPIOOB;

		private bool CHAKJEBOGMN;

		private int FDMKODEDHFA = -1;

		public static void AAEBMKKMFAG()
		{
			suppressOutsideClose = false;
		}

		public static void KANHFJCBDEN(DPGGMDJGCNH CMHLAFCIICK)
		{
			if (CMHLAFCIICK != null && !(CMHLAFCIICK.IIOABMACGMK == null))
			{
				NGNBONFJDOP component = CMHLAFCIICK.IIOABMACGMK.gameObject.GetComponent<NGNBONFJDOP>();
				if (component != null)
				{
					UnityEngine.Object.DestroyImmediate(component);
				}
			}
		}

		public static void PCDNAJECDNE(DPGGMDJGCNH CMHLAFCIICK)
		{
			if (CMHLAFCIICK != null && !(CMHLAFCIICK.IIOABMACGMK == null))
			{
				NGNBONFJDOP component = CMHLAFCIICK.IIOABMACGMK.gameObject.GetComponent<NGNBONFJDOP>();
				if (!(component == null))
				{
					component.CHAKJEBOGMN = false;
					component.FDMKODEDHFA = -1;
				}
			}
		}

		private void LateUpdate()
		{
			if (needOpenThisFrame)
			{
				needOpenThisFrame = false;
				CHAKJEBOGMN = false;
				FDMKODEDHFA = -1;
			}
			else if (suppressOutsideClose)
			{
				CHAKJEBOGMN = false;
				FDMKODEDHFA = -1;
			}
			else
			{
				if (CMHLAFCIICK == null || PKGAOFPIOOB == null)
				{
					return;
				}
				if (CMHLAFCIICK.IIOABMACGMK == null || !CMHLAFCIICK.IIOABMACGMK.gameObject.activeInHierarchy)
				{
					CHAKJEBOGMN = false;
					FDMKODEDHFA = -1;
					return;
				}
				if (Singleton<KOOODOBOGBA>.Instance != null)
				{
					KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
					if (mCCHHLJGDBF != null && mCCHHLJGDBF.MLLNNPOCEDM != null && !CMHLAFCIICK.IIOABMACGMK.IsChildOf(mCCHHLJGDBF.MLLNNPOCEDM.transform))
					{
						return;
					}
				}
				Camera cam = ((Singleton<KOOODOBOGBA>.Instance != null) ? Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera : null);
				if (PNHECEOGICM(out var HOCCILHDMBC))
				{
					if (!RectTransformUtility.RectangleContainsScreenPoint(PKGAOFPIOOB, HOCCILHDMBC, cam))
					{
						CHAKJEBOGMN = true;
						FDMKODEDHFA = -1;
					}
					else
					{
						CHAKJEBOGMN = false;
						FDMKODEDHFA = -1;
					}
				}
				ADGLOHILCHB();
			}
		}

		private void ADGLOHILCHB()
		{
			if (CHAKJEBOGMN && !HBLGPHGPOMK())
			{
				if (FDMKODEDHFA < 0)
				{
					FDMKODEDHFA = Time.frameCount;
				}
				else if (FDMKODEDHFA < Time.frameCount)
				{
					CHAKJEBOGMN = false;
					FDMKODEDHFA = -1;
					CMHLAFCIICK.OBBAHOMKLNP();
					UnityEngine.Object.DestroyImmediate(this);
				}
			}
		}

		public static void ONEPOFDOPDA(DPGGMDJGCNH CMHLAFCIICK)
		{
			suppressOutsideClose = true;
			needOpenThisFrame = true;
			PCDNAJECDNE(CMHLAFCIICK);
		}

		private static bool HBLGPHGPOMK()
		{
			if (Input.touchCount > 0)
			{
				TouchPhase phase = Input.GetTouch(0).phase;
				if (phase != TouchPhase.Ended)
				{
					return phase != TouchPhase.Canceled;
				}
				return false;
			}
			return Input.GetMouseButton(0);
		}

		private static bool PNHECEOGICM(out Vector2 HOCCILHDMBC)
		{
			HOCCILHDMBC = default;
			if (Input.touchCount > 0)
			{
				Touch touch = Input.GetTouch(0);
				if (touch.phase != TouchPhase.Began)
				{
					return false;
				}
				HOCCILHDMBC = touch.position;
				return true;
			}
			HOCCILHDMBC = Input.mousePosition;
			return Input.GetMouseButtonDown(0);
		}

		public static void BGIDCEDPNAH(DPGGMDJGCNH CMHLAFCIICK)
		{
			if (CMHLAFCIICK != null && !(CMHLAFCIICK.IIOABMACGMK == null))
			{
				NGNBONFJDOP nGNBONFJDOP = CMHLAFCIICK.IIOABMACGMK.gameObject.GetComponent<NGNBONFJDOP>();
				if (nGNBONFJDOP == null)
				{
					nGNBONFJDOP = CMHLAFCIICK.IIOABMACGMK.gameObject.AddComponent<NGNBONFJDOP>();
				}
				nGNBONFJDOP.CMHLAFCIICK = CMHLAFCIICK;
				nGNBONFJDOP.PKGAOFPIOOB = CMHLAFCIICK.IIOABMACGMK as RectTransform;
			}
		}
	}

	[CompilerGenerated]
	private sealed class MGNFHFLMDIH
	{
		public Animator btnAni;

		public int switchAniInt;

		internal void DPDOGNMCIKM(object o)
		{
			btnAni.OEBMANJKJOO("Switch", switchAniInt);
		}

		public MGNFHFLMDIH()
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
	private sealed class APIIEKHDAAJ
	{
		public HJIDLMLOJGF fromSlotType;

		public int bagIndex;

		public uint cfgId;

		public DPGGMDJGCNH _003C_003E4__this;

		public APIIEKHDAAJ()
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

		internal void CJNEHLDCEKN(int ret)
		{
			if (ret == -1000001 && fromSlotType == HJIDLMLOJGF.Repo)
			{
				OMNKJEGBDFA.ABJPPMHNAEH(bagIndex, cfgId);
			}
			_003C_003E4__this.OBBAHOMKLNP();
		}
	}

	[CompilerGenerated]
	private sealed class OEPKDGLEHFH
	{
		public uint cfgId;

		public DPGGMDJGCNH _003C_003E4__this;

		public OEPKDGLEHFH()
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

		internal void KHPBLPEAHGH(int ret)
		{
			if (ret == -1000001)
			{
				ANKHKMGHHOB.CFJINNKOLEE(cfgId);
				_003C_003E4__this.OBBAHOMKLNP();
			}
		}
	}

	private Action FLIODCDEODJ;

	private Action MLJEGLKJHFE;

	private Func<bool> DPIKDNCJBOA;

	private Func<bool> ELLBKBJGEHE;

	private NJEDNGHNLKB GCLDCHDIKDK;

	private OIJFLKHENML OEDJAIAEONJ;

	private CMEANPILAEG ADLMBONPCGK;

	private HJIDLMLOJGF KMGKMBGJOCK;

	private uint MFKPKHGPOCK;

	private ANKHKMGHHOB.JJPPFNCJNIA GDKMOCDCIAP;

	private CBCLKFGOEII FNAEAIBOKJK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ABPELBDGDDL;

	private RectTransform EECDCFHJGBL;

	private GFButton GIADCIMOELD;

	private Button MDOKDHOMPNJ;

	private Button JIPIJINAPFN;

	private Button NKFADPMEOMF;

	private Image GCLAMIDCKEG;

	private Image NAIBMBBMOOF;

	private Image NOMPGFAIBHJ;

	private Image DFBCEHFBDAB;

	private RectTransform LJOOLLOBHDA;

	private Image NOHICNIAIBO;

	private Text HHOHDFNMJFG;

	private RectTransform JMDKPCJELNJ;

	private Image JHNBBBMIOLM;

	[CompilerGenerated]
	private void BEBGINNMJFH(GameObject NAPOICNDPCB)
	{
		CEEGHMMNPFN();
	}

	public bool NFPCBJLKFBL()
	{
		if (IIOABMACGMK != null)
		{
			return IIOABMACGMK.gameObject.activeSelf;
		}
		return false;
	}

	private void BINGEPPMHPI()
	{
		if (GIADCIMOELD != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GIADCIMOELD).onClick = (GameObject NAPOICNDPCB) =>
			{
				CEEGHMMNPFN();
			};
		}
		if (MDOKDHOMPNJ != null)
		{
			MDOKDHOMPNJ.onClick.RemoveListener(LCJDGCDACKA);
			MDOKDHOMPNJ.onClick.AddListener(LCJDGCDACKA);
		}
		if (JIPIJINAPFN != null)
		{
			JIPIJINAPFN.onClick.RemoveListener(PJDBLAMJACN);
			JIPIJINAPFN.onClick.AddListener(PJDBLAMJACN);
		}
		if (NKFADPMEOMF != null)
		{
			NKFADPMEOMF.onClick.RemoveListener(PJFFDNECLML);
			NKFADPMEOMF.onClick.AddListener(PJFFDNECLML);
		}
	}

	private void EDCDDBDGCMD()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
		{
			OBBAHOMKLNP();
		};
		MHCKECCEIAH.DCCGIKDBLPO(GIADCIMOELD).onClick = (GameObject BPHHALPPCME) =>
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			MHJIIPMGNOD.CHBGNCFKLDH(0);
			FNAEAIBOKJK?.AGHHMENBCAK(IDJOLHPECMD: true);
			if (FNAEAIBOKJK != null && GDKMOCDCIAP != ANKHKMGHHOB.JJPPFNCJNIA.Compare)
			{
				CBCLKFGOEII.BFKCFDMPDIA.BGIDCEDPNAH(FNAEAIBOKJK);
			}
		};
		if (OEDJAIAEONJ.NLCEOGLCJCH == 307 && KMGKMBGJOCK == HJIDLMLOJGF.WeaponBullet)
		{
			JIPIJINAPFN.EJIOKCJNFOL(JMIBAFKJDJF: false);
			bool flag = GCLDCHDIKDK != null && GCLDCHDIKDK.PLOJGEPEHHL > 0;
			if (flag)
			{
				Text text = NKFADPMEOMF.transform.Find("Root/GrpText/Text_Name")?.GetComponent<Text>();
				if (text != null)
				{
					text.text = HOMJKCMHFCE.OEFJKLGKDEC(2001042);
				}
				MHCKECCEIAH.DCCGIKDBLPO(NKFADPMEOMF).onClick = (GameObject BPHHALPPCME) =>
				{
					EPHIFJIPCIC();
				};
			}
			NKFADPMEOMF.EJIOKCJNFOL(flag);
			return;
		}
		if (KMGKMBGJOCK == HJIDLMLOJGF.Fast)
		{
			JIPIJINAPFN.EJIOKCJNFOL(JMIBAFKJDJF: false);
			NKFADPMEOMF.EJIOKCJNFOL(JMIBAFKJDJF: false);
			return;
		}
		Text text2 = JIPIJINAPFN.transform.Find("Root/GrpText/Text_Name")?.GetComponent<Text>();
		if (text2 != null)
		{
			text2.text = HOMJKCMHFCE.OEFJKLGKDEC(2001003);
		}
		if (Singleton<MHJIIPMGNOD>.Instance.NAJEJFKNOED() && Singleton<MHJIIPMGNOD>.Instance.GPMGMFNALJD(KMGKMBGJOCK, (int)MFKPKHGPOCK, DDLLACOCJJM.DarkovStoreBaseshop))
		{
			JIPIJINAPFN.EJIOKCJNFOL(JMIBAFKJDJF: true);
			MHCKECCEIAH.DCCGIKDBLPO(JIPIJINAPFN).onClick = (GameObject BPHHALPPCME) =>
			{
				ANKHKMGHHOB.JBJIFDFCKBA(GCLDCHDIKDK.LPPNHNIELOA);
				OBBAHOMKLNP();
				EEDOPBBPJBL.KHEKKIGBBLK kHEKKIGBBLK = EEDOPBBPJBL.KHEKKIGBBLK.CBPPBBIJIFP(EEDOPBBPJBL.KDIDNGECNOF.Sell, GCLDCHDIKDK.MEGFONCMLPG, KMGKMBGJOCK);
				if (kHEKKIGBBLK.IHHJKGEPLHP != null)
				{
					kHEKKIGBBLK.IHHJKGEPLHP.OIKBFMLJKEL = (int)MFKPKHGPOCK;
				}
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideStorePanel, kHEKKIGBBLK);
			};
		}
		else
		{
			JIPIJINAPFN.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		Text text3 = NKFADPMEOMF.transform.Find("Root/GrpText/Text_Name")?.GetComponent<Text>();
		if (text3 != null)
		{
			text3.text = HOMJKCMHFCE.OEFJKLGKDEC(2001007);
		}
		NKFADPMEOMF.EJIOKCJNFOL(OEDJAIAEONJ.NLCEOGLCJCH != 337 && KMGKMBGJOCK != HJIDLMLOJGF.WeaponBullet && OEDJAIAEONJ.NLCEOGLCJCH != 323 && OEDJAIAEONJ.NLCEOGLCJCH != 341);
		MHCKECCEIAH.DCCGIKDBLPO(NKFADPMEOMF).onClick = (GameObject BPHHALPPCME) =>
		{
			APIIEKHDAAJ CS_0024_003C_003E8__locals9 = new APIIEKHDAAJ();
			CS_0024_003C_003E8__locals9._003C_003E4__this = this;
			ANKHKMGHHOB.MLBDIJOEAFN(GCLDCHDIKDK.LPPNHNIELOA);
			CS_0024_003C_003E8__locals9.fromSlotType = KMGKMBGJOCK;
			CS_0024_003C_003E8__locals9.cfgId = GCLDCHDIKDK.LPPNHNIELOA;
			ulong kDPAHBCGJBA = 0uL;
			if (KMGKMBGJOCK == HJIDLMLOJGF.ExclusiveWeapon)
			{
				NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.IDECKPPHHHJ(GCLDCHDIKDK, out var _);
				if (nJEDNGHNLKB != null)
				{
					kDPAHBCGJBA = nJEDNGHNLKB.MEGFONCMLPG;
				}
			}
			CS_0024_003C_003E8__locals9.bagIndex = 0;
			CS_0024_003C_003E8__locals9.bagIndex = Singleton<MHJIIPMGNOD>.Instance.KBCCIBLDPNP(GCLDCHDIKDK, MFKPKHGPOCK, KMGKMBGJOCK, (int ret) =>
			{
				if (ret == -1000001 && CS_0024_003C_003E8__locals9.fromSlotType == HJIDLMLOJGF.Repo)
				{
					OMNKJEGBDFA.ABJPPMHNAEH(CS_0024_003C_003E8__locals9.bagIndex, CS_0024_003C_003E8__locals9.cfgId);
				}
				CS_0024_003C_003E8__locals9._003C_003E4__this.OBBAHOMKLNP();
			}, kDPAHBCGJBA);
		};
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ABPELBDGDDL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Money");
		EECDCFHJGBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMoney");
		GIADCIMOELD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Expand");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		JIPIJINAPFN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtn1");
		NKFADPMEOMF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtn2");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		NAIBMBBMOOF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityBg");
		NOMPGFAIBHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AdvanceGunBg");
		DFBCEHFBDAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityMoneyLine");
		LJOOLLOBHDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPlugin");
		NOHICNIAIBO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PluginIcon");
		HHOHDFNMJFG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PluginEquip");
		JMDKPCJELNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconPlugin");
		JHNBBBMIOLM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconPlugin");
	}

	public RectTransform EDICDGJFIHB()
	{
		return IIOABMACGMK as RectTransform;
	}

	private void PJFFDNECLML()
	{
		ELLBKBJGEHE?.Invoke();
	}

	[CompilerGenerated]
	private void DFDEKJKJOGB(GameObject BPHHALPPCME)
	{
		EPHIFJIPCIC();
	}

	[CompilerGenerated]
	private void HHMACBJJMGA(GameObject BPHHALPPCME)
	{
		OBBAHOMKLNP();
	}

	[CompilerGenerated]
	private void MLDNFANEMFE(GameObject BPHHALPPCME)
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
		MHJIIPMGNOD.CHBGNCFKLDH(0);
		FNAEAIBOKJK?.AGHHMENBCAK(IDJOLHPECMD: true);
		if (FNAEAIBOKJK != null && GDKMOCDCIAP != ANKHKMGHHOB.JJPPFNCJNIA.Compare)
		{
			CBCLKFGOEII.BFKCFDMPDIA.BGIDCEDPNAH(FNAEAIBOKJK);
		}
	}

	private void PJDBLAMJACN()
	{
		DPIKDNCJBOA?.Invoke();
	}

	public void MHEEICBDOEE()
	{
	}

	public void OBBAHOMKLNP()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
		ANKHKMGHHOB.LAHMHDINGOE();
	}

	public void GDOLDBCKKMG(HIHIFAFGBPG NHLEBPEOJLC, LHNHANMHCHG ILFBBKBKMHB, LHNHANMHCHG MOHPFNNKNDI, bool CLODDCNNONI = true)
	{
		DPIKDNCJBOA = ILFBBKBKMHB.LFOBCGNGCPB;
		ELLBKBJGEHE = MOHPFNNKNDI.LFOBCGNGCPB;
		JMCLGMJHPHJ(NHLEBPEOJLC, CLODDCNNONI);
		DIDAPNPCKHN(ILFBBKBKMHB, MOHPFNNKNDI);
	}

	[CompilerGenerated]
	private void HHNKKHBLJLC(GameObject BPHHALPPCME)
	{
		APIIEKHDAAJ CS_0024_003C_003E8__locals9 = new APIIEKHDAAJ();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		ANKHKMGHHOB.MLBDIJOEAFN(GCLDCHDIKDK.LPPNHNIELOA);
		CS_0024_003C_003E8__locals9.fromSlotType = KMGKMBGJOCK;
		CS_0024_003C_003E8__locals9.cfgId = GCLDCHDIKDK.LPPNHNIELOA;
		ulong kDPAHBCGJBA = 0uL;
		if (KMGKMBGJOCK == HJIDLMLOJGF.ExclusiveWeapon)
		{
			NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.IDECKPPHHHJ(GCLDCHDIKDK, out var _);
			if (nJEDNGHNLKB != null)
			{
				kDPAHBCGJBA = nJEDNGHNLKB.MEGFONCMLPG;
			}
		}
		CS_0024_003C_003E8__locals9.bagIndex = 0;
		CS_0024_003C_003E8__locals9.bagIndex = Singleton<MHJIIPMGNOD>.Instance.KBCCIBLDPNP(GCLDCHDIKDK, MFKPKHGPOCK, KMGKMBGJOCK, (int ret) =>
		{
			if (ret == -1000001 && CS_0024_003C_003E8__locals9.fromSlotType == HJIDLMLOJGF.Repo)
			{
				OMNKJEGBDFA.ABJPPMHNAEH(CS_0024_003C_003E8__locals9.bagIndex, CS_0024_003C_003E8__locals9.cfgId);
			}
			CS_0024_003C_003E8__locals9._003C_003E4__this.OBBAHOMKLNP();
		}, kDPAHBCGJBA);
	}

	[CompilerGenerated]
	private void LBGIIJGDOJG(GameObject BPHHALPPCME)
	{
		ANKHKMGHHOB.JBJIFDFCKBA(GCLDCHDIKDK.LPPNHNIELOA);
		OBBAHOMKLNP();
		EEDOPBBPJBL.KHEKKIGBBLK kHEKKIGBBLK = EEDOPBBPJBL.KHEKKIGBBLK.CBPPBBIJIFP(EEDOPBBPJBL.KDIDNGECNOF.Sell, GCLDCHDIKDK.MEGFONCMLPG, KMGKMBGJOCK);
		if (kHEKKIGBBLK.IHHJKGEPLHP != null)
		{
			kHEKKIGBBLK.IHHJKGEPLHP.OIKBFMLJKEL = (int)MFKPKHGPOCK;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideStorePanel, kHEKKIGBBLK);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (IIOABMACGMK == null)
		{
			return;
		}
		bool activeSelf = IIOABMACGMK.gameObject.activeSelf;
		Animator component = IIOABMACGMK.GetComponent<Animator>();
		if (!IDJOLHPECMD)
		{
			NGNBONFJDOP.needOpenThisFrame = false;
			NGNBONFJDOP.KANHFJCBDEN(this);
			if (activeSelf)
			{
				if (component != null)
				{
					component.keepAnimatorControllerStateOnDisable = true;
				}
				IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
			return;
		}
		NGNBONFJDOP.needOpenThisFrame = true;
		NGNBONFJDOP.PCDNAJECDNE(this);
		NGNBONFJDOP.BGIDCEDPNAH(this);
		if (!activeSelf)
		{
			if (component != null)
			{
				component.Rebind();
			}
			IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			if (component != null)
			{
				component.keepAnimatorControllerStateOnDisable = true;
			}
		}
	}

	private void KEGLPCAPNIB()
	{
		JMDKPCJELNJ.EJIOKCJNFOL(JMIBAFKJDJF: true);
		int num = MHJIIPMGNOD.MMFFBDCCLGP(GCLDCHDIKDK.LPPNHNIELOA);
		if (num >= 0)
		{
			JHNBBBMIOLM.NOKAKOLECDM(MHJIIPMGNOD.GILPHDGMGHH(MHJIIPMGNOD.FFIMEKEICML(num)));
		}
	}

	private void EPHIFJIPCIC()
	{
		OEPKDGLEHFH CS_0024_003C_003E8__locals4 = new OEPKDGLEHFH();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (GCLDCHDIKDK == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals4.cfgId = GCLDCHDIKDK.LPPNHNIELOA;
		if (!Singleton<MHJIIPMGNOD>.Instance.CIGKLEIKNEM(HJIDLMLOJGF.Bag, GCLDCHDIKDK.LPPNHNIELOA, GCLDCHDIKDK.PLOJGEPEHHL, KMGKMBGJOCK, MFKPKHGPOCK))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2001033));
			return;
		}
		Singleton<MHJIIPMGNOD>.Instance.CFCAHOGICMM(GCLDCHDIKDK, MFKPKHGPOCK, KMGKMBGJOCK, HJIDLMLOJGF.Bag, HBGEGBEDIFP: false, (int ret) =>
		{
			if (ret == -1000001)
			{
				ANKHKMGHHOB.CFJINNKOLEE(CS_0024_003C_003E8__locals4.cfgId);
				CS_0024_003C_003E8__locals4._003C_003E4__this.OBBAHOMKLNP();
			}
		}, 0uL);
	}

	public void PKBKGFGNFBL(NJEDNGHNLKB GCLDCHDIKDK, HJIDLMLOJGF KMGKMBGJOCK, uint MFKPKHGPOCK, ANKHKMGHHOB.JJPPFNCJNIA GDKMOCDCIAP, CBCLKFGOEII FNAEAIBOKJK)
	{
		BFGDLCJNHGK(GCLDCHDIKDK, KMGKMBGJOCK, MFKPKHGPOCK, GDKMOCDCIAP, FNAEAIBOKJK);
		if (GDKMOCDCIAP != ANKHKMGHHOB.JJPPFNCJNIA.Compare)
		{
			NGNBONFJDOP.BGIDCEDPNAH(this);
		}
	}

	private void JMCLGMJHPHJ(HIHIFAFGBPG NHLEBPEOJLC, bool CLODDCNNONI)
	{
		OIJFLKHENML oIJFLKHENML = (NHLEBPEOJLC.AFFJPPPMDLD ? HOMJKCMHFCE.OMFPOKKFHHO(NHLEBPEOJLC.KOKKEMABOMA) : null);
		CMEANPILAEG cMEANPILAEG = (NHLEBPEOJLC.AFFJPPPMDLD ? LKPKEOCIFAI.AAADHKPKHFM.GetDataById(NHLEBPEOJLC.KOKKEMABOMA) : null);
		DCLHIBHKHKB.IADCEMBKBHK(oIJFLKHENML?.LOFOELMBDBM?.EFBNCCHMFCE ?? string.Empty);
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF(cMEANPILAEG?.HJANMMINPGN));
		GCLAMIDCKEG.KJKHOEOBEPE(!string.IsNullOrEmpty(cMEANPILAEG?.HJANMMINPGN));
		uint num = ((NHLEBPEOJLC.AFFJPPPMDLD && cMEANPILAEG != null) ? ((uint)(Mathf.Max(0, (int)cMEANPILAEG.NBCBPAOLOCN) * Mathf.Max(0, NHLEBPEOJLC.INBEPFFJIJG))) : 0u);
		bool flag = CLODDCNNONI && num != 0 && !OOJHJOOEOGN.HLJCNGGINLH(NHLEBPEOJLC.KOKKEMABOMA) && !OOJHJOOEOGN.HDJCHJMLFLD(NHLEBPEOJLC.KOKKEMABOMA);
		EECDCFHJGBL?.KJKHOEOBEPE(flag);
		ABPELBDGDDL.IADCEMBKBHK(flag ? num.ToString() : string.Empty);
		Button jIPIJINAPFN = JIPIJINAPFN;
		if ((object)jIPIJINAPFN != null)
		{
			jIPIJINAPFN.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		Button nKFADPMEOMF = NKFADPMEOMF;
		if ((object)nKFADPMEOMF != null)
		{
			nKFADPMEOMF.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		LJOOLLOBHDA.EJIOKCJNFOL(JMIBAFKJDJF: false);
		DFBCEHFBDAB.color = APCFNMEIDEM.DIEPFFBDJAJ(oIJFLKHENML?.LLHOLOLDGHL ?? 1);
		NAIBMBBMOOF.color = APCFNMEIDEM.DIEPFFBDJAJ(oIJFLKHENML?.LLHOLOLDGHL ?? 1);
		bool flag2 = oIJFLKHENML != null && LKPKEOCIFAI.LJMPJECCEHB.GetDataById(NHLEBPEOJLC.KOKKEMABOMA, ignoreEmpty: true) != null;
		EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AdvanceGunBg")?.KJKHOEOBEPE(flag2);
		EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AdvanceGunLine")?.KJKHOEOBEPE(flag2);
		NAIBMBBMOOF.KJKHOEOBEPE(!flag2);
		DFBCEHFBDAB.KJKHOEOBEPE(!flag2);
		if (oIJFLKHENML == null || oIJFLKHENML.NLCEOGLCJCH != 305 || !NHLEBPEOJLC.AFFJPPPMDLD)
		{
			return;
		}
		KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(NHLEBPEOJLC.KOKKEMABOMA);
		if (dataById == null)
		{
			return;
		}
		HNIMGGOKOGD dataById2 = LKPKEOCIFAI.DPENCAIPCFP.GetDataById(dataById.NLCEOGLCJCH);
		if (dataById2 == null)
		{
			return;
		}
		if (ColorUtility.TryParseHtmlString(dataById2.BHMNLFMPAIH ? "#f3f87a" : "#6b6e73", out var color))
		{
			JHNBBBMIOLM.color = color;
		}
		if (dataById2.BHMNLFMPAIH)
		{
			LJOOLLOBHDA.EJIOKCJNFOL(JMIBAFKJDJF: true);
			if (NHLEBPEOJLC.MLMJINPDLGI == 0)
			{
				HHOHDFNMJFG.text = HOMJKCMHFCE.OEFJKLGKDEC(2012007);
			}
			else
			{
				HHOHDFNMJFG.text = HOMJKCMHFCE.OEFJKLGKDEC(2012008);
				OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(NHLEBPEOJLC.MLMJINPDLGI);
				NOHICNIAIBO.color = APCFNMEIDEM.DIEPFFBDJAJ(dataById3?.LLHOLOLDGHL ?? 1);
			}
			switch (dataById.NLCEOGLCJCH)
			{
			case 1u:
				NOHICNIAIBO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Helmet_S"));
				break;
			case 2u:
				NOHICNIAIBO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Armor_S"));
				break;
			case 3u:
				NOHICNIAIBO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Bag_S"));
				break;
			}
		}
	}

	private void LCJDGCDACKA()
	{
		MLJEGLKJHFE?.Invoke();
	}

	private static void GEBCPJLHHOM(Button IGFOELMFLOP, int KFHKDLHKMLC, int CHJCAAIMHGB)
	{
		MGNFHFLMDIH CS_0024_003C_003E8__locals6 = new MGNFHFLMDIH();
		CS_0024_003C_003E8__locals6.switchAniInt = CHJCAAIMHGB;
		UITemplate component = IGFOELMFLOP.GetComponent<UITemplate>();
		if (component == null || component.Texts.Length == 0)
		{
			return;
		}
		component.Texts[0].IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC));
		CS_0024_003C_003E8__locals6.btnAni = IGFOELMFLOP.GetComponent<Animator>();
		if (!(CS_0024_003C_003E8__locals6.btnAni == null))
		{
			CS_0024_003C_003E8__locals6.btnAni.keepAnimatorControllerStateOnDisable = true;
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
			{
				CS_0024_003C_003E8__locals6.btnAni.OEBMANJKJOO("Switch", CS_0024_003C_003E8__locals6.switchAniInt);
			});
		}
	}

	private void DIDAPNPCKHN(LHNHANMHCHG ILFBBKBKMHB, LHNHANMHCHG MOHPFNNKNDI)
	{
		KBLOLONNHLN(JIPIJINAPFN, ILFBBKBKMHB);
		KBLOLONNHLN(NKFADPMEOMF, MOHPFNNKNDI);
	}

	public DPGGMDJGCNH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private static void KBLOLONNHLN(Button IGFOELMFLOP, LHNHANMHCHG EKKHGACDHMG)
	{
		if (!(IGFOELMFLOP == null))
		{
			IGFOELMFLOP.transform.KJKHOEOBEPE(EKKHGACDHMG.AFFJPPPMDLD);
			IGFOELMFLOP.transform.parent.KJKHOEOBEPE(EKKHGACDHMG.AFFJPPPMDLD);
			IGFOELMFLOP.interactable = EKKHGACDHMG.AFFJPPPMDLD;
			switch (EKKHGACDHMG.MOMEFAKPFBL)
			{
			case 2001001:
				GEBCPJLHHOM(IGFOELMFLOP, 2001001, 0);
				break;
			case 2001007:
				GEBCPJLHHOM(IGFOELMFLOP, 2001007, 1);
				break;
			case 2001005:
				GEBCPJLHHOM(IGFOELMFLOP, 2001005, 2);
				break;
			case 2001006:
				GEBCPJLHHOM(IGFOELMFLOP, 2001006, 1);
				break;
			case 2001008:
				GEBCPJLHHOM(IGFOELMFLOP, 2001008, 1);
				break;
			case 2001004:
			case 2001042:
				GEBCPJLHHOM(IGFOELMFLOP, EKKHGACDHMG.MOMEFAKPFBL, 0);
				break;
			case 2001002:
				GEBCPJLHHOM(IGFOELMFLOP, 2001002, 2);
				break;
			}
		}
	}

	private void CEEGHMMNPFN()
	{
		FLIODCDEODJ?.Invoke();
	}

	public void BLGGIJPAAEP(bool IDJOLHPECMD)
	{
		if (IIOABMACGMK == null)
		{
			return;
		}
		NGNBONFJDOP.KANHFJCBDEN(this);
		bool activeSelf = IIOABMACGMK.gameObject.activeSelf;
		Animator component = IIOABMACGMK.GetComponent<Animator>();
		if (!IDJOLHPECMD)
		{
			if (activeSelf)
			{
				if (component != null)
				{
					component.keepAnimatorControllerStateOnDisable = true;
				}
				IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
		}
		else if (!activeSelf)
		{
			if (component != null)
			{
				component.Rebind();
			}
			IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			if (component != null)
			{
				component.keepAnimatorControllerStateOnDisable = true;
			}
		}
	}

	private void PPLLHILLAJP()
	{
		if (OEDJAIAEONJ == null || ADLMBONPCGK == null || GCLDCHDIKDK == null)
		{
			return;
		}
		DCLHIBHKHKB.text = OEDJAIAEONJ.MOLMKCBPIAH.EFBNCCHMFCE;
		uint num = 0u;
		if (GCLDCHDIKDK.PLOJGEPEHHL > 0 && KMGKMBGJOCK != HJIDLMLOJGF.WeaponBullet && KMGKMBGJOCK != HJIDLMLOJGF.Fast)
		{
			num = ADLMBONPCGK.CHHIFEHHAJM * (uint)GCLDCHDIKDK.PLOJGEPEHHL;
		}
		EECDCFHJGBL.EJIOKCJNFOL(num != 0);
		ABPELBDGDDL.text = num.ToString();
		GCLAMIDCKEG.KJKHOEOBEPE(!MFOJJCADFLK.FNGCCMMKDEK(ADLMBONPCGK.HJANMMINPGN));
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF(ADLMBONPCGK.HJANMMINPGN));
		NAIBMBBMOOF.color = APCFNMEIDEM.DIEPFFBDJAJ(OEDJAIAEONJ.LLHOLOLDGHL);
		DFBCEHFBDAB.color = APCFNMEIDEM.DIEPFFBDJAJ(OEDJAIAEONJ.LLHOLOLDGHL);
		NOMPGFAIBHJ.KJKHOEOBEPE(Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(GCLDCHDIKDK.LPPNHNIELOA));
		LJOOLLOBHDA.EJIOKCJNFOL(JMIBAFKJDJF: false);
		JMDKPCJELNJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
		if (OEDJAIAEONJ.NLCEOGLCJCH == 318)
		{
			KEGLPCAPNIB();
		}
		if (OEDJAIAEONJ.NLCEOGLCJCH != 305 || GCLDCHDIKDK.NMKNFHAPBBA == null)
		{
			return;
		}
		KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(GCLDCHDIKDK.LPPNHNIELOA);
		if (dataById == null)
		{
			return;
		}
		HNIMGGOKOGD dataById2 = LKPKEOCIFAI.DPENCAIPCFP.GetDataById(dataById.NLCEOGLCJCH);
		if (dataById2 == null || !dataById2.BHMNLFMPAIH)
		{
			return;
		}
		LJOOLLOBHDA.EJIOKCJNFOL(JMIBAFKJDJF: true);
		bool flag = GCLDCHDIKDK.NMKNFHAPBBA.PNJDHEGNJDL.Count > 0 && GCLDCHDIKDK.NMKNFHAPBBA.PNJDHEGNJDL[0] != 0;
		switch (dataById.NLCEOGLCJCH)
		{
		case 1u:
			NOHICNIAIBO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Helmet_S"));
			break;
		case 2u:
			NOHICNIAIBO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Armor_S"));
			break;
		case 3u:
			NOHICNIAIBO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Bag_S"));
			break;
		}
		if (!flag)
		{
			HHOHDFNMJFG.text = HOMJKCMHFCE.OEFJKLGKDEC(2012007);
			if (ColorUtility.TryParseHtmlString("#45494d", out var color))
			{
				NOHICNIAIBO.color = color;
			}
		}
		else
		{
			HHOHDFNMJFG.text = HOMJKCMHFCE.OEFJKLGKDEC(2012008);
			if (ColorUtility.TryParseHtmlString("#f9f9f9", out var color2))
			{
				NOHICNIAIBO.color = color2;
			}
		}
	}

	public void CGGAMBBBGKK(HIHIFAFGBPG NHLEBPEOJLC, Action NKBBGNNBMEN, Action OBEDKLNBJGK, LHNHANMHCHG ILFBBKBKMHB, LHNHANMHCHG MOHPFNNKNDI, bool CLODDCNNONI = true, bool LHNKHAINFPP = false)
	{
		FLIODCDEODJ = NKBBGNNBMEN;
		MLJEGLKJHFE = OBEDKLNBJGK;
		GDOLDBCKKMG(NHLEBPEOJLC, ILFBBKBKMHB, MOHPFNNKNDI, CLODDCNNONI);
		BINGEPPMHPI();
		Animator component = IIOABMACGMK.GetComponent<Animator>();
		if (component != null)
		{
			if (LHNKHAINFPP)
			{
				component.Rebind();
			}
			else
			{
				component.keepAnimatorControllerStateOnDisable = true;
			}
		}
	}

	public void BFGDLCJNHGK(NJEDNGHNLKB GCLDCHDIKDK, HJIDLMLOJGF KMGKMBGJOCK, uint MFKPKHGPOCK, ANKHKMGHHOB.JJPPFNCJNIA GDKMOCDCIAP, CBCLKFGOEII FNAEAIBOKJK)
	{
		if (GCLDCHDIKDK == null)
		{
			return;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(GCLDCHDIKDK.LPPNHNIELOA);
		if (oIJFLKHENML != null)
		{
			CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(GCLDCHDIKDK.LPPNHNIELOA);
			if (dataById == null)
			{
				LoggerHelper.Error($"item {GCLDCHDIKDK.LPPNHNIELOA} is not dark zone item!");
				return;
			}
			this.GCLDCHDIKDK = GCLDCHDIKDK;
			OEDJAIAEONJ = oIJFLKHENML;
			ADLMBONPCGK = dataById;
			this.KMGKMBGJOCK = KMGKMBGJOCK;
			this.MFKPKHGPOCK = MFKPKHGPOCK;
			this.GDKMOCDCIAP = GDKMOCDCIAP;
			this.FNAEAIBOKJK = FNAEAIBOKJK;
			NGNBONFJDOP.PCDNAJECDNE(this);
			NGNBONFJDOP.needOpenThisFrame = true;
			PPLLHILLAJP();
			EDCDDBDGCMD();
		}
	}
}
