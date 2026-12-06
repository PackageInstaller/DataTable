using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ILJEKCDGKIH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FMFOMPLLEDH
	{
		public uint OCLLANFAOGG;

		public uint FELJPPCKCLO;

		public bool BDPHNALGEOO;

		public List<uint> LLGLALOLEBM = new List<uint>();
	}

	public enum OGMALBLHPMA
	{
		TopLeft,
		TopRight,
		BottomLeft,
		BottomRight
	}

	[CompilerGenerated]
	private sealed class MOAHNBMEJNI
	{
		public Vector4 originVec;

		public ILJEKCDGKIH _003C_003E4__this;

		public MOAHNBMEJNI()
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

		internal void FEAGBHKJHNF(int o)
		{
			_003C_003E4__this.HNPCJAFLNBG(originVec);
			_003C_003E4__this.PHEDJHINPJN();
		}
	}

	public RectTransform DBNELKLCPJD;

	public List<RectTransform> AMIFGHKPOHL = new List<RectTransform>();

	private List<AGOFPLGPKPD> FPMAMMPFBMA = new List<AGOFPLGPKPD>();

	private float ICJENHPMLOK = 500f;

	private static float PPNAMPIEHND = 888f;

	private static float AHDKEEBAGKJ = 1000f;

	private static float KKIOCNPGCBC = 904f;

	private static float GCOPCDCFAIB = 1000f;

	private static float ONHIOFGPLLD = 540f;

	private static float HEMBEDMECFP = 1.7777778f;

	private static float CPOMGKMMJEC = 0.5625f;

	private int KCAMJEAFNJO;

	private FMFOMPLLEDH PMPAIBDPJIO;

	private uint KBBMBDNJLMF;

	private uint HBOENMIAGPO;

	private bool JJEHMODFGAB;

	private int HNFCKOLFBFE;

	private Texture2D KBHCMCKLDII;

	private OGMALBLHPMA EJONMBKLLEP;

	private Vector2 EGLLJCKBFGM;

	private Camera IGDNDKGPKKB;

	private Vector3 GJHICFJGMGD;

	private Vector2 AHFJLCIGNMA;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Button GDAFPBPJKPG;

	private GFButton JBFMOOFOICK;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private GFButton AMEMFIKGCEL;

	private GFButton HLBCLDBCECP;

	private GFButton FEMLMBNDBHM;

	private Button CMKCEKIGAPK;

	private Button FPJMHHCLHBJ;

	private ScrollListChild MBPHBAAFNMB;

	private ScrollListChild IHGNPIOEJLF;

	private ScrollListChild LAGHCLALKGD;

	private ScrollListChild MMHNFEINGJA;

	private ScrollListChild OJJAIEMCBLC;

	private RectTransform OKNMLADMMDD;

	private RectTransform DPEOMOLNNAC;

	private RectTransform FAPLEAFGKAL;

	private RectTransform IFOCPIPFHJJ;

	private RectTransform BFDHPPGNGGI;

	private RawImage AGBPKDGNFLL;

	private RectTransform EOPNBNLBOEJ;

	private RectTransform JGONCOGFHBK;

	private float BCPMMGBKNKH
	{
		get
		{
			if (!JJEHMODFGAB)
			{
				return AHDKEEBAGKJ;
			}
			return PPNAMPIEHND;
		}
	}

	private float HFCGBPLALGK
	{
		get
		{
			if (!JJEHMODFGAB)
			{
				return GCOPCDCFAIB;
			}
			return KKIOCNPGCBC;
		}
	}

	[CompilerGenerated]
	private void DCBKPGPJKIM(BaseEventData DMLAAAJAFLL)
	{
		BJBFLKCMOIG((PointerEventData)DMLAAAJAFLL);
	}

	private Vector2 OBDAKOHJOGM(Vector2 JIHAKLJLEHM)
	{
		float x = JIHAKLJLEHM.x;
		float y = JIHAKLJLEHM.y;
		if (JIHAKLJLEHM.x >= BCPMMGBKNKH / 2f)
		{
			x = BCPMMGBKNKH / 2f;
		}
		if (JIHAKLJLEHM.x <= (0f - BCPMMGBKNKH) / 2f)
		{
			x = (0f - BCPMMGBKNKH) / 2f;
		}
		if (JIHAKLJLEHM.y >= ICJENHPMLOK / 2f)
		{
			y = ICJENHPMLOK / 2f;
		}
		if (JIHAKLJLEHM.y <= (0f - ICJENHPMLOK) / 2f)
		{
			y = (0f - ICJENHPMLOK) / 2f;
		}
		return new Vector2(x, y);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (KBHCMCKLDII != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(KBHCMCKLDII);
		}
	}

	private static Vector3 OLLAEOFHPFF(Vector3[] OAFJKNEONNM, OGMALBLHPMA PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			OGMALBLHPMA.TopLeft => OAFJKNEONNM[1], 
			OGMALBLHPMA.TopRight => OAFJKNEONNM[2], 
			OGMALBLHPMA.BottomLeft => OAFJKNEONNM[0], 
			OGMALBLHPMA.BottomRight => OAFJKNEONNM[3], 
			_ => OAFJKNEONNM[0], 
		};
	}

	private void BJBFLKCMOIG(PointerEventData IKDKPBFGCLO)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(DBNELKLCPJD, IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out var localPoint);
		EGLLJCKBFGM = localPoint;
	}

	private void FMNECJNAINL()
	{
		HNFCKOLFBFE = ((HNFCKOLFBFE != 0) ? (--HNFCKOLFBFE) : (PMPAIBDPJIO.LLGLALOLEBM.Count - 1));
		KBBMBDNJLMF = PMPAIBDPJIO.LLGLALOLEBM.get_Item(HNFCKOLFBFE);
		EAEGCPODGGF();
		if (JJEHMODFGAB)
		{
			CIBHPGLLHOD(KBBMBDNJLMF);
		}
		else
		{
			BCGDPHBCPAN(KBBMBDNJLMF);
		}
		PHEDJHINPJN();
		JFLANOGJDIH(KBBMBDNJLMF, KCAMJEAFNJO == 0);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		HNFDMIENHJF(KCAMJEAFNJO);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		PMPAIBDPJIO = (FMFOMPLLEDH)MMCIMBBDCPD.CEGOMBCLFEM;
		KBBMBDNJLMF = PMPAIBDPJIO.OCLLANFAOGG;
		HBOENMIAGPO = PMPAIBDPJIO.FELJPPCKCLO;
		JJEHMODFGAB = PMPAIBDPJIO.BDPHNALGEOO;
		CABFAEFNFJI();
		OBBJDPPBNKJ();
		GFBICKLOKOH();
		AEKOIHBMCMD();
		if (JJEHMODFGAB)
		{
			CIBHPGLLHOD(PMPAIBDPJIO.OCLLANFAOGG);
		}
		else
		{
			BCGDPHBCPAN(PMPAIBDPJIO.OCLLANFAOGG);
		}
		HBACGGGLJHI();
		PHEDJHINPJN();
		EAEGCPODGGF();
	}

	private Vector2 BHABOGHDINN(Vector3 MJKKFAGFKPA)
	{
		Vector3 vector = IGDNDKGPKKB.WorldToScreenPoint(MJKKFAGFKPA);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(DBNELKLCPJD, vector, IGDNDKGPKKB, out var localPoint);
		return localPoint;
	}

	[CompilerGenerated]
	private void GFKPADFFKEE(BaseEventData DMLAAAJAFLL)
	{
		JMJIJEDCCEE((PointerEventData)DMLAAAJAFLL);
	}

	private static void JBBOHAIBAIC(RectTransform APGDOBGPBLP, Vector2 AGCHGFEOICG)
	{
		APGDOBGPBLP.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, AGCHGFEOICG.x);
		APGDOBGPBLP.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, AGCHGFEOICG.y);
	}

	private void HFKKINKICKP(PointerEventData IKDKPBFGCLO)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(DBNELKLCPJD, IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out var localPoint);
		EGLLJCKBFGM = OBDAKOHJOGM(localPoint);
		GJHICFJGMGD = BFDHPPGNGGI.localPosition;
	}

	private void HNPCJAFLNBG(Vector4 FEHOCNAHJDJ)
	{
		Vector2 vector = new Vector2(BCPMMGBKNKH / 2f, ICJENHPMLOK / 2f);
		BFDHPPGNGGI.sizeDelta = new Vector2(FEHOCNAHJDJ.z - FEHOCNAHJDJ.x, FEHOCNAHJDJ.w - FEHOCNAHJDJ.y);
		BFDHPPGNGGI.localPosition = new Vector2((FEHOCNAHJDJ.z + FEHOCNAHJDJ.x) / 2f, (FEHOCNAHJDJ.w + FEHOCNAHJDJ.y) / 2f) - vector;
		BFGEOJCDCFD();
	}

	private void AOKDLINNJKN(OGMALBLHPMA OMFCJJOLNDJ, RectTransform APGDOBGPBLP, float DIHHJDJLNJH = 1.7777778f)
	{
		float x = DBNELKLCPJD.transform.lossyScale.x;
		Vector3[] array = new Vector3[4];
		APGDOBGPBLP.GetWorldCorners(array);
		Vector3 vector = OLLAEOFHPFF(array, OMFCJJOLNDJ);
		Vector2 aGCHGFEOICG = JNDBDIMAGPL(APGDOBGPBLP, OMFCJJOLNDJ, DIHHJDJLNJH);
		float num;
		float num2;
		if (DIHHJDJLNJH >= 1f)
		{
			num = AHFJLCIGNMA.x;
			num2 = AHFJLCIGNMA.y;
		}
		else
		{
			num = AHFJLCIGNMA.y;
			num2 = AHFJLCIGNMA.x;
		}
		if (aGCHGFEOICG.x < num)
		{
			aGCHGFEOICG.x = num;
			aGCHGFEOICG.y = aGCHGFEOICG.x / DIHHJDJLNJH;
		}
		if (aGCHGFEOICG.y < num2)
		{
			aGCHGFEOICG.y = num2;
			aGCHGFEOICG.x = aGCHGFEOICG.y * DIHHJDJLNJH;
		}
		JBBOHAIBAIC(APGDOBGPBLP, aGCHGFEOICG);
		APGDOBGPBLP.GetWorldCorners(array);
		Vector3 vector2 = OLLAEOFHPFF(array, OMFCJJOLNDJ);
		Vector3 vector3 = (vector - vector2) / x;
		APGDOBGPBLP.anchoredPosition += (Vector2)vector3;
	}

	private static Vector2 JNDBDIMAGPL(RectTransform APGDOBGPBLP, OGMALBLHPMA PAPJDGEPNMB, float HIEIONGJBHK)
	{
		Rect rect = APGDOBGPBLP.rect;
		if (rect.height * HIEIONGJBHK < rect.width)
		{
			return new Vector2(rect.height * HIEIONGJBHK, rect.height);
		}
		return new Vector2(rect.width, rect.width / HIEIONGJBHK);
	}

	private void EGNGBMICLFP()
	{
		Vector4 vector = KAILHPCBGGM();
		if (JJEHMODFGAB)
		{
			Singleton<JOLLHDEEDJL>.Instance.KMBAKDKBDNL(HBOENMIAGPO, KBBMBDNJLMF, KCAMJEAFNJO == 0, vector);
		}
		else
		{
			Singleton<JOLLHDEEDJL>.Instance.BPFCJBLCBBN(HBOENMIAGPO, KBBMBDNJLMF, KCAMJEAFNJO == 0, vector);
		}
	}

	private void EAEGCPODGGF()
	{
		for (int i = 0; i < PMPAIBDPJIO.LLGLALOLEBM.Count; i++)
		{
			if (KBBMBDNJLMF == PMPAIBDPJIO.LLGLALOLEBM.get_Item(i))
			{
				HNFCKOLFBFE = i;
				break;
			}
		}
		bool jLDANEKNAAH = Singleton<JOLLHDEEDJL>.Instance.JKCKOJMEAHE(HBOENMIAGPO, KBBMBDNJLMF, JJEHMODFGAB);
		EOPNBNLBOEJ.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void MKIEDFCCCKJ()
	{
		HNFCKOLFBFE = ((HNFCKOLFBFE != PMPAIBDPJIO.LLGLALOLEBM.Count - 1) ? (++HNFCKOLFBFE) : 0);
		KBBMBDNJLMF = PMPAIBDPJIO.LLGLALOLEBM.get_Item(HNFCKOLFBFE);
		EAEGCPODGGF();
		if (JJEHMODFGAB)
		{
			CIBHPGLLHOD(KBBMBDNJLMF);
		}
		else
		{
			BCGDPHBCPAN(KBBMBDNJLMF);
		}
		PHEDJHINPJN();
		JFLANOGJDIH(KBBMBDNJLMF, KCAMJEAFNJO == 0);
	}

	[CompilerGenerated]
	private void ADNIOAJNBHJ(BaseEventData DMLAAAJAFLL)
	{
		HFKKINKICKP((PointerEventData)DMLAAAJAFLL);
	}

	private void EKNPHIDDGCP()
	{
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(801212), (object BPNAMLNEDMJ) =>
		{
			MOAHNBMEJNI CS_0024_003C_003E8__locals8 = new MOAHNBMEJNI();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			bool cPBPMHOFGBB = KCAMJEAFNJO == 0;
			CS_0024_003C_003E8__locals8.originVec = Singleton<JOLLHDEEDJL>.Instance.MMCKJEIBPAO(KBBMBDNJLMF, cPBPMHOFGBB, JJEHMODFGAB);
			if (JJEHMODFGAB)
			{
				Singleton<JOLLHDEEDJL>.Instance.KMBAKDKBDNL(HBOENMIAGPO, KBBMBDNJLMF, cPBPMHOFGBB, CS_0024_003C_003E8__locals8.originVec);
				HNPCJAFLNBG(CS_0024_003C_003E8__locals8.originVec);
				PHEDJHINPJN();
			}
			else
			{
				Singleton<JOLLHDEEDJL>.Instance.BPFCJBLCBBN(HBOENMIAGPO, KBBMBDNJLMF, KCAMJEAFNJO == 0, CS_0024_003C_003E8__locals8.originVec, (int o) =>
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.HNPCJAFLNBG(CS_0024_003C_003E8__locals8.originVec);
					CS_0024_003C_003E8__locals8._003C_003E4__this.PHEDJHINPJN();
				});
			}
		});
	}

	private void NLDOADIGHNG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private Vector4 KAILHPCBGGM()
	{
		Vector3 localPosition = BFDHPPGNGGI.localPosition;
		Vector2 sizeDelta = BFDHPPGNGGI.sizeDelta;
		float x = localPosition.x + BCPMMGBKNKH / 2f - sizeDelta.x / 2f;
		float y = localPosition.y + ICJENHPMLOK / 2f - sizeDelta.y / 2f;
		float z = localPosition.x + BCPMMGBKNKH / 2f + sizeDelta.x / 2f;
		float w = localPosition.y + ICJENHPMLOK / 2f + sizeDelta.y / 2f;
		return new Vector4(x, y, z, w);
	}

	private void CIBHPGLLHOD(uint ILBGHLHDPAO)
	{
		if (KBHCMCKLDII != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(KBHCMCKLDII);
			Object.Destroy(KBHCMCKLDII);
		}
		KBHCMCKLDII = new Texture2D(1, 1);
		Singleton<JOLLHDEEDJL>.Instance.CBBNJLPIBDF(ILBGHLHDPAO, KBHCMCKLDII, NAEIHCMFEEE: true);
		AGBPKDGNFLL.texture = KBHCMCKLDII;
	}

	private void AEKOIHBMCMD()
	{
		MBPHBAAFNMB.PNIJEOPHBEE();
		List<int> list = new List<int> { 801207, 801208 };
		for (int i = 0; i <= 1; i++)
		{
			Transform iIHMKDNGOAA = MBPHBAAFNMB.JBJILGPFMHJ();
			FADFLBJMJCN dMLAAAJAFLL = new FADFLBJMJCN
			{
				JGHOMMNALCB = i,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(list.get_Item(i)),
				BPNKIHNBAED = JANJCJEIHJC
			};
			AGOFPLGPKPD aGOFPLGPKPD = new AGOFPLGPKPD(iIHMKDNGOAA, dMLAAAJAFLL);
			aGOFPLGPKPD.LIFGEAPPCNK(i != 0);
			FPMAMMPFBMA.Add(aGOFPLGPKPD);
		}
	}

	private void MOBAEGCMJAJ()
	{
		bool flag = Singleton<JOLLHDEEDJL>.Instance.JKCKOJMEAHE(HBOENMIAGPO, KBBMBDNJLMF, JJEHMODFGAB);
		if (flag)
		{
			Singleton<JOLLHDEEDJL>.Instance.JNIALFBLEHI(HBOENMIAGPO, KBBMBDNJLMF, JJEHMODFGAB);
		}
		else if (!Singleton<JOLLHDEEDJL>.Instance.LDHBHGLPMFE(HBOENMIAGPO, KBBMBDNJLMF, JJEHMODFGAB))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(801205));
			return;
		}
		EOPNBNLBOEJ.KJKHOEOBEPE(!flag);
	}

	private void JMJIJEDCCEE(PointerEventData IKDKPBFGCLO)
	{
		int num = -1;
		for (int i = 0; i < AMIFGHKPOHL.Count; i++)
		{
			if (IKDKPBFGCLO.pointerDrag.transform.Equals(AMIFGHKPOHL.get_Item(i)))
			{
				num = i;
			}
		}
		if (num != -1)
		{
			EJONMBKLLEP = (OGMALBLHPMA)num;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(DBNELKLCPJD, IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out var localPoint);
			Vector2 lNMBPJHDCHD = localPoint - EGLLJCKBFGM;
			JFNAJOODHDI(lNMBPJHDCHD, localPoint);
			BFGEOJCDCFD();
		}
	}

	private void IFCJOCBBOOK()
	{
		EGNGBMICLFP();
		FPJMHHCLHBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public ILJEKCDGKIH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
	}

	private void GLKHMOMLCAO(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.pointerDrag.transform.Equals(BFDHPPGNGGI))
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(DBNELKLCPJD, IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out var localPoint);
			BFDHPPGNGGI.localPosition = (Vector2)GJHICFJGMGD;
			Vector2 vector = AAKALPDKOAM(BFDHPPGNGGI, DBNELKLCPJD, localPoint - EGLLJCKBFGM);
			BFDHPPGNGGI.localPosition = (Vector2)GJHICFJGMGD + vector;
			BFGEOJCDCFD();
		}
	}

	private void PHEDJHINPJN()
	{
		FEMLMBNDBHM.KJKHOEOBEPE(JLDANEKNAAH: false);
		HLBCLDBCECP.KJKHOEOBEPE(JLDANEKNAAH: false);
		CMKCEKIGAPK.KJKHOEOBEPE(JLDANEKNAAH: false);
		FPJMHHCLHBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		NDHJMEADGPD.KJKHOEOBEPE(JLDANEKNAAH: true);
		NMLPJKFKOEG.KJKHOEOBEPE(JLDANEKNAAH: true);
		BFDHPPGNGGI.IDHJKFFKNME(JLDANEKNAAH: true);
		BFDHPPGNGGI.GetComponent<Image>().raycastTarget = true;
		if (!JJEHMODFGAB)
		{
			NBJLFPDCGEO dataById = LKPKEOCIFAI.CGBMHPKFHMB.GetDataById(KBBMBDNJLMF);
			MDPHBEDHNFI.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
	}

	[CompilerGenerated]
	private void GKDBMMNOJEK(BaseEventData DMLAAAJAFLL)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	private void JANJCJEIHJC(int IEILGMKCPBD)
	{
		for (int i = 0; i <= 1; i++)
		{
			FPMAMMPFBMA.get_Item(i).LIFGEAPPCNK(IEILGMKCPBD != i);
		}
		HNFDMIENHJF(IEILGMKCPBD);
	}

	private void GFBICKLOKOH()
	{
		DBNELKLCPJD = AGBPKDGNFLL.rectTransform;
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(801210);
		IHGNPIOEJLF.PNIJEOPHBEE();
		LAGHCLALKGD.PNIJEOPHBEE();
		MMHNFEINGJA.PNIJEOPHBEE();
		OJJAIEMCBLC.PNIJEOPHBEE();
		AMIFGHKPOHL.Add(IHGNPIOEJLF.JBJILGPFMHJ().AJCPPGBMDJO());
		AMIFGHKPOHL.Add(LAGHCLALKGD.JBJILGPFMHJ().AJCPPGBMDJO());
		AMIFGHKPOHL.Add(MMHNFEINGJA.JBJILGPFMHJ().AJCPPGBMDJO());
		AMIFGHKPOHL.Add(OJJAIEMCBLC.JBJILGPFMHJ().AJCPPGBMDJO());
		IGDNDKGPKKB = MLLNNPOCEDM.transform.GetComponentInParent<Canvas>().worldCamera;
		PHOIKOHKGDI();
		JJEMEFDDIIO();
		PHEDJHINPJN();
		DBNELKLCPJD.parent.AJCPPGBMDJO().sizeDelta = new Vector2(BCPMMGBKNKH, ICJENHPMLOK);
		DBNELKLCPJD.parent.parent.AJCPPGBMDJO().sizeDelta = new Vector2(HFCGBPLALGK, ONHIOFGPLLD);
	}

	private void LJIININCEDN(Transform PPJGFEAOAKE, int JFDBEBMJNEE)
	{
		Transform transform = PPJGFEAOAKE.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_ImgIcon");
		switch ((OGMALBLHPMA)JFDBEBMJNEE)
		{
		case OGMALBLHPMA.TopLeft:
			transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
			break;
		case OGMALBLHPMA.TopRight:
			transform.localRotation = Quaternion.Euler(new Vector3(0f, 180f, 0f));
			break;
		case OGMALBLHPMA.BottomLeft:
			transform.localRotation = Quaternion.Euler(new Vector3(0f, 180f, 0f));
			break;
		case OGMALBLHPMA.BottomRight:
			transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
			break;
		}
	}

	private void FLKHFKCODLD()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBF*/;
	}

	private void BFGEOJCDCFD()
	{
		Rect rect = BFDHPPGNGGI.rect;
		Vector3 localPosition = BFDHPPGNGGI.localPosition;
		float x = DBNELKLCPJD.parent.localScale.x;
		Vector3 vector = MLLNNPOCEDM.transform.InverseTransformPoint(DBNELKLCPJD.position);
		Vector4 value = new Vector4(localPosition.x * x + vector.x, localPosition.y * x + vector.y, 0f, 0f);
		Image component = JGONCOGFHBK.GetComponent<Image>();
		Material material = component.material;
		component.type = Image.Type.Tiled;
		material.SetVector("_Center", value);
		material.SetFloat("_Width", rect.width * x);
		material.SetFloat("_Height", rect.height * x);
	}

	[CompilerGenerated]
	private void PMGBLKNFOLA(BaseEventData DMLAAAJAFLL)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JBFMOOFOICK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close_1");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		AMEMFIKGCEL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnChoose");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cancel");
		FEMLMBNDBHM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Save");
		CMKCEKIGAPK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Crop");
		FPJMHHCLHBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Revert");
		MBPHBAAFNMB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopBtn");
		IHGNPIOEJLF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Crop1");
		LAGHCLALKGD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Crop2");
		MMHNFEINGJA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Crop3");
		OJJAIEMCBLC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Crop4");
		OKNMLADMMDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine1");
		DPEOMOLNNAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine2");
		FAPLEAFGKAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine3");
		IFOCPIPFHJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine4");
		BFDHPPGNGGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DragRect");
		AGBPKDGNFLL = EBPOFLJGDIC.GMBACJEEACH<RawImage>("mImg_CGPicture");
		EOPNBNLBOEJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgChoose");
		JGONCOGFHBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CGPicture");
	}

	[CompilerGenerated]
	private void MHKMGKFGFPL(object BPNAMLNEDMJ)
	{
		MOAHNBMEJNI CS_0024_003C_003E8__locals8 = new MOAHNBMEJNI();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		bool cPBPMHOFGBB = KCAMJEAFNJO == 0;
		CS_0024_003C_003E8__locals8.originVec = Singleton<JOLLHDEEDJL>.Instance.MMCKJEIBPAO(KBBMBDNJLMF, cPBPMHOFGBB, JJEHMODFGAB);
		if (JJEHMODFGAB)
		{
			Singleton<JOLLHDEEDJL>.Instance.KMBAKDKBDNL(HBOENMIAGPO, KBBMBDNJLMF, cPBPMHOFGBB, CS_0024_003C_003E8__locals8.originVec);
			HNPCJAFLNBG(CS_0024_003C_003E8__locals8.originVec);
			PHEDJHINPJN();
		}
		else
		{
			Singleton<JOLLHDEEDJL>.Instance.BPFCJBLCBBN(HBOENMIAGPO, KBBMBDNJLMF, KCAMJEAFNJO == 0, CS_0024_003C_003E8__locals8.originVec, (int o) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.HNPCJAFLNBG(CS_0024_003C_003E8__locals8.originVec);
				CS_0024_003C_003E8__locals8._003C_003E4__this.PHEDJHINPJN();
			});
		}
	}

	private void JJEMEFDDIIO()
	{
		for (int i = 0; i < AMIFGHKPOHL.Count; i++)
		{
			RectTransform rectTransform = AMIFGHKPOHL.get_Item(i);
			LJIININCEDN(rectTransform, i);
			EventTrigger eventTrigger = rectTransform.gameObject.PLEEIGGKEIJ<EventTrigger>();
			eventTrigger.triggers.Clear();
			EventTrigger.Entry entry = new EventTrigger.Entry
			{
				eventID = EventTriggerType.Drag
			};
			entry.callback.RemoveAllListeners();
			entry.callback.AddListener((BaseEventData DMLAAAJAFLL) =>
			{
				JMJIJEDCCEE((PointerEventData)DMLAAAJAFLL);
			});
			eventTrigger.triggers.Add(entry);
			EventTrigger.Entry entry2 = new EventTrigger.Entry
			{
				eventID = EventTriggerType.PointerDown
			};
			entry2.callback.RemoveAllListeners();
			entry2.callback.AddListener((BaseEventData DMLAAAJAFLL) =>
			{
				BJBFLKCMOIG((PointerEventData)DMLAAAJAFLL);
			});
			eventTrigger.triggers.Add(entry2);
			EventTrigger.Entry entry3 = new EventTrigger.Entry
			{
				eventID = EventTriggerType.PointerUp
			};
			entry3.callback.RemoveAllListeners();
			entry3.callback.AddListener((BaseEventData DMLAAAJAFLL) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBC*/;
			});
			eventTrigger.triggers.Add(entry3);
		}
	}

	private void HBACGGGLJHI()
	{
		HLBCLDBCECP.ABKMCKCGHPF(FLKHFKCODLD);
		GDAFPBPJKPG.ABKMCKCGHPF(NLDOADIGHNG);
		JBFMOOFOICK.ABKMCKCGHPF(NLDOADIGHNG);
		AMEMFIKGCEL.ABKMCKCGHPF(MOBAEGCMJAJ);
		CMKCEKIGAPK.ABKMCKCGHPF(GFCHLHBBHHD);
		FPJMHHCLHBJ.ABKMCKCGHPF(EKNPHIDDGCP);
		NDHJMEADGPD.ABKMCKCGHPF(FMNECJNAINL);
		NMLPJKFKOEG.ABKMCKCGHPF(MKIEDFCCCKJ);
	}

	private Vector2 AAKALPDKOAM(RectTransform IIFNEBFEMAN, RectTransform NMMILDIJDLE, Vector2 LNMBPJHDCHD)
	{
		Rect rect = NMMILDIJDLE.rect;
		Vector3[] array = new Vector3[4];
		IIFNEBFEMAN.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			array[i] = NMMILDIJDLE.InverseTransformPoint(array[i]);
		}
		Vector3[] array2 = new Vector3[4];
		for (int j = 0; j < 4; j++)
		{
			array2[j] = array[j] + (Vector3)LNMBPJHDCHD;
		}
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		Vector3[] array3 = array2;
		for (int k = 0; k < array3.Length; k++)
		{
			Vector3 vector = array3[k];
			num = Mathf.Min(num, vector.x);
			num2 = Mathf.Max(num2, vector.x);
			num3 = Mathf.Min(num3, vector.y);
			num4 = Mathf.Max(num4, vector.y);
		}
		Vector2 zero = Vector2.zero;
		if (num2 > rect.xMax)
		{
			zero.x = rect.xMax - num2;
		}
		else if (num < rect.xMin)
		{
			zero.x = rect.xMin - num;
		}
		if (num4 > rect.yMax)
		{
			zero.y = rect.yMax - num4;
		}
		else if (num3 < rect.yMin)
		{
			zero.y = rect.yMin - num3;
		}
		return LNMBPJHDCHD + zero;
	}

	private void PHOIKOHKGDI()
	{
		EventTrigger eventTrigger = BFDHPPGNGGI.gameObject.PLEEIGGKEIJ<EventTrigger>();
		eventTrigger.triggers.Clear();
		EventTrigger.Entry entry = new EventTrigger.Entry
		{
			eventID = EventTriggerType.Drag
		};
		entry.callback.RemoveAllListeners();
		entry.callback.AddListener((BaseEventData DMLAAAJAFLL) =>
		{
			GLKHMOMLCAO((PointerEventData)DMLAAAJAFLL);
		});
		eventTrigger.triggers.Add(entry);
		EventTrigger.Entry entry2 = new EventTrigger.Entry
		{
			eventID = EventTriggerType.PointerDown
		};
		entry2.callback.RemoveAllListeners();
		entry2.callback.AddListener((BaseEventData DMLAAAJAFLL) =>
		{
			HFKKINKICKP((PointerEventData)DMLAAAJAFLL);
		});
		eventTrigger.triggers.Add(entry2);
		EventTrigger.Entry entry3 = new EventTrigger.Entry
		{
			eventID = EventTriggerType.PointerUp
		};
		entry3.callback.RemoveAllListeners();
		entry3.callback.AddListener((BaseEventData DMLAAAJAFLL) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xBC*/;
		});
		eventTrigger.triggers.Add(entry3);
	}

	private void BCGDPHBCPAN(uint ILBGHLHDPAO)
	{
		NBJLFPDCGEO dataById = LKPKEOCIFAI.CGBMHPKFHMB.GetDataById(ILBGHLHDPAO);
		string fMEGPAFPPMG = dataById.PAAGKCEAOCH;
		if (dataById.CEFNODENJHB != 0)
		{
			fMEGPAFPPMG = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD != 1) ? (dataById.PAAGKCEAOCH + "_Male") : (dataById.PAAGKCEAOCH + "_Female"));
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.FGLAHPHKOAM(fMEGPAFPPMG);
		AGBPKDGNFLL.texture = sprite.texture;
		if (KBHCMCKLDII != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(KBHCMCKLDII);
		}
		KBHCMCKLDII = sprite.texture;
	}

	private void GFCHLHBBHHD()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBF*/;
	}

	private void OBBJDPPBNKJ()
	{
		string[] array = LKPKEOCIFAI.IHMIGPPBMCB.PIABGPDBNAC.Split(',');
		float x = (float)int.Parse(array[0]) / 2048f * BCPMMGBKNKH;
		float y = (float)int.Parse(array[1]) / 1024f * ICJENHPMLOK;
		AHFJLCIGNMA = new Vector2(x, y);
	}

	private void HNFDMIENHJF(int OFIODIIEEBC)
	{
		KCAMJEAFNJO = OFIODIIEEBC;
		JFLANOGJDIH(KBBMBDNJLMF, OFIODIIEEBC == 0);
	}

	private void JFLANOGJDIH(uint ILBGHLHDPAO, bool CPBPMHOFGBB)
	{
		Vector4 vector = Singleton<JOLLHDEEDJL>.Instance.EHEJBBIMHHP(HBOENMIAGPO, ILBGHLHDPAO, CPBPMHOFGBB, JJEHMODFGAB);
		ICGIBJMKKJL.HCACLDKOOCC("vector4:{0}", vector);
		if (CPBPMHOFGBB)
		{
			if (vector.z - vector.x <= vector.w - vector.y)
			{
				float num = (BCPMMGBKNKH - ICJENHPMLOK * HEMBEDMECFP) / 2f;
				vector = new Vector4(num, 0f, BCPMMGBKNKH - num, ICJENHPMLOK);
			}
		}
		else if (vector.z - vector.x >= vector.w - vector.y)
		{
			float num2 = (BCPMMGBKNKH - ICJENHPMLOK * CPOMGKMMJEC) / 2f;
			vector = new Vector4(num2, 0f, BCPMMGBKNKH - num2, ICJENHPMLOK);
		}
		HNPCJAFLNBG(vector);
	}

	[CompilerGenerated]
	private void JHEHLIEEIHO(BaseEventData DMLAAAJAFLL)
	{
		GLKHMOMLCAO((PointerEventData)DMLAAAJAFLL);
	}

	private void JFNAJOODHDI(Vector2 LNMBPJHDCHD, Vector2 BALAKJNDDGI)
	{
		Vector2 vector = Vector2.zero;
		OGMALBLHPMA oMFCJJOLNDJ = OGMALBLHPMA.BottomLeft;
		switch (EJONMBKLLEP)
		{
		case OGMALBLHPMA.TopRight:
			vector = BHABOGHDINN(AMIFGHKPOHL.get_Item(2).transform.position);
			BALAKJNDDGI = EGLLJCKBFGM + LNMBPJHDCHD;
			oMFCJJOLNDJ = OGMALBLHPMA.BottomLeft;
			break;
		case OGMALBLHPMA.BottomRight:
			vector = BHABOGHDINN(AMIFGHKPOHL.get_Item(0).transform.position);
			BALAKJNDDGI = EGLLJCKBFGM + LNMBPJHDCHD;
			oMFCJJOLNDJ = OGMALBLHPMA.TopLeft;
			break;
		case OGMALBLHPMA.TopLeft:
			vector = BHABOGHDINN(AMIFGHKPOHL.get_Item(3).transform.position);
			BALAKJNDDGI = EGLLJCKBFGM + LNMBPJHDCHD;
			oMFCJJOLNDJ = OGMALBLHPMA.BottomRight;
			break;
		case OGMALBLHPMA.BottomLeft:
			vector = BHABOGHDINN(AMIFGHKPOHL.get_Item(1).transform.position);
			BALAKJNDDGI = EGLLJCKBFGM + LNMBPJHDCHD;
			oMFCJJOLNDJ = OGMALBLHPMA.TopRight;
			break;
		}
		BALAKJNDDGI = OBDAKOHJOGM(BALAKJNDDGI);
		BFDHPPGNGGI.localPosition = (BALAKJNDDGI + vector) / 2f;
		BFDHPPGNGGI.sizeDelta = new Vector2(Mathf.Abs((BALAKJNDDGI - vector).x), Mathf.Abs((BALAKJNDDGI - vector).y));
		AOKDLINNJKN(oMFCJJOLNDJ, BFDHPPGNGGI, (KCAMJEAFNJO == 0) ? HEMBEDMECFP : CPOMGKMMJEC);
	}
}
