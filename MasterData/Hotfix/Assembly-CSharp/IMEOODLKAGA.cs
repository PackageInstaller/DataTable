using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IMEOODLKAGA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GONFDDBMHLP
	{
		public uint EICKOKPLAJM;

		public uint GLMHFKJLMDP;

		public Action AODAODMGHCN;

		public GONFDDBMHLP()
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

	private const float DHHADBEIODN = 1.2f;

	private uint EICKOKPLAJM;

	private uint GLMHFKJLMDP;

	private Action AODAODMGHCN;

	private readonly List<LEEEKGHLBBM> EEFOAJHNBGM = new List<LEEEKGHLBBM>();

	private readonly List<JABKMOBAKDN> IACCBHBNPOA = new List<JABKMOBAKDN>();

	private readonly List<CBCGPNPIKAL> LPAGBDHPLJP = new List<CBCGPNPIKAL>();

	private readonly List<CBLLAKOPDFI> LJPPMKNENJE = new List<CBLLAKOPDFI>();

	private JABKMOBAKDN DNLNLMKHHNM;

	private JABKMOBAKDN CGKPIAFMKHO;

	private int MJCAJHJGEEN;

	private AJKNCHEJGEA EFAIGMCHBIF;

	private AJKNCHEJGEA PKIDGNDCHDM;

	private bool CCAKKDHNAOI;

	private bool HAHNJGOEIAN;

	private bool KHMKALGNHPD;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private ScrollRectWrap IHBIDHMDHJO;

	private ScrollListChild JONNFALONAJ;

	private ScrollListChild LJKCPCANBMM;

	private Image MBIFLIHKJOB;

	private Text JHCIEFBJLGH;

	private Button MCKMLCMGICI;

	private ScrollListChild FMFIOOOADGL;

	private GFButton NAFNJJIPCHJ;

	private GFButton AMPCBDPPEJL;

	private Animator ANPJFHDAHJG;

	private Animator CAAKCLPPDEN;

	private Button GNPDMNBEOFB;

	private Button FELONKMAJPF;

	private uint PFABFAFCGAI()
	{
		if (MJCAJHJGEEN < 0 || MJCAJHJGEEN >= IACCBHBNPOA.Count)
		{
			return 0u;
		}
		return IACCBHBNPOA.get_Item(MJCAJHJGEEN).JJDBINEHHEK;
	}

	[CompilerGenerated]
	private void IOIMILDHJAO(GameObject BPHHALPPCME)
	{
		MIIJGCLCGNE();
	}

	private void LIBGJONFFPN()
	{
		foreach (CBLLAKOPDFI item in LJPPMKNENJE)
		{
			item?.MHEEICBDOEE();
		}
		LJPPMKNENJE.Clear();
	}

	public IMEOODLKAGA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is GONFDDBMHLP gONFDDBMHLP)
		{
			EICKOKPLAJM = gONFDDBMHLP.EICKOKPLAJM;
			GLMHFKJLMDP = gONFDDBMHLP.GLMHFKJLMDP;
			AODAODMGHCN = gONFDDBMHLP.AODAODMGHCN;
		}
	}

	private int PNPCBPADPHK()
	{
		int result = 0;
		for (int i = 0; i < IACCBHBNPOA.Count; i++)
		{
			if (LIBPKEOHEOP(IACCBHBNPOA.get_Item(i).JJDBINEHHEK))
			{
				result = i;
			}
		}
		return result;
	}

	private void PFPJIFAMBCB()
	{
		EEFOAJHNBGM.Clear();
		OMMCFKCOEDG dataById = LKPKEOCIFAI.LMDKGGNJGKN.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById?.BJHIGAPDGBP == null)
		{
			return;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			LEEEKGHLBBM dataById2 = LKPKEOCIFAI.AOOPPGKFMBD.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 != null)
			{
				EEFOAJHNBGM.Add(dataById2);
			}
		}
	}

	private void NAGKJHMEFBB(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			IHBIDHMDHJO.BAKMEAMJNJG(0, IBNEEGGFFAD: true, 0.5f);
			JFDBEBMJNEE = 0;
		}
		if (JFDBEBMJNEE >= IACCBHBNPOA.Count)
		{
			IHBIDHMDHJO.BAKMEAMJNJG(IACCBHBNPOA.Count - 1, IBNEEGGFFAD: true, 0.5f);
			JFDBEBMJNEE = IACCBHBNPOA.Count - 1;
		}
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= IACCBHBNPOA.Count)
		{
			LoggerHelper.Error($"invalid index {JFDBEBMJNEE}, levelItems count {IACCBHBNPOA.Count}");
			return;
		}
		if (MJCAJHJGEEN != JFDBEBMJNEE)
		{
			if (MJCAJHJGEEN >= 0 && MJCAJHJGEEN < IACCBHBNPOA.Count)
			{
				IACCBHBNPOA.get_Item(MJCAJHJGEEN).JKDLKCHHEPE();
			}
			MJCAJHJGEEN = JFDBEBMJNEE;
		}
		IACCBHBNPOA.get_Item(JFDBEBMJNEE).IJGHNMOIMIA();
		CJOMNLOPOEJ(IACCBHBNPOA.get_Item(JFDBEBMJNEE).JJDBINEHHEK);
		PPPPEEDGOND();
	}

	[CompilerGenerated]
	private void JJPAAINEAKM(object BPHHALPPCME)
	{
		if (!HAHNJGOEIAN)
		{
			OBBAHOMKLNP();
			AODAODMGHCN?.Invoke();
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(2028022));
		}
	}

	private static void OBOIDHFGFCJ(Button ILBHDFODPJI, bool ECACABAAFDJ)
	{
		if (!(ILBHDFODPJI == null))
		{
			ILBHDFODPJI.transform.parent.EJIOKCJNFOL(ECACABAAFDJ);
		}
	}

	[CompilerGenerated]
	private void GBOFFJCHNHF(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void DAOKNGCPECL(GameObject BPHHALPPCME)
	{
		PJCPJAHBOAC(1);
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

	[CompilerGenerated]
	private void DFLHINNAIGF(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			CCAKKDHNAOI = false;
			if (MCKMLCMGICI != null)
			{
				MCKMLCMGICI.interactable = true;
			}
		}
		else
		{
			if (HAHNJGOEIAN)
			{
				return;
			}
			for (int i = 0; i < LJPPMKNENJE.Count; i++)
			{
				LJPPMKNENJE.get_Item(i)?.LOMGOKAOOAP();
			}
			PKIDGNDCHDM?.OFCHJEBIIKP();
			PKIDGNDCHDM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.2f, (object BPHHALPPCME) =>
			{
				if (!HAHNJGOEIAN)
				{
					OBBAHOMKLNP();
					AODAODMGHCN?.Invoke();
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(2028022));
				}
			});
		}
	}

	protected override void ALOHINJCNFG()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	private void JIKLIEJMLCP(bool KGLHBNLBMMA)
	{
		if (!(IHBIDHMDHJO?.content == null))
		{
			CanvasGroup component = IHBIDHMDHJO.content.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = (KGLHBNLBMMA ? 1 : 0);
			}
			else
			{
				IHBIDHMDHJO.content.KJKHOEOBEPE(KGLHBNLBMMA);
			}
		}
	}

	private void OHJHKICPBJK()
	{
		foreach (CBCGPNPIKAL item in LPAGBDHPLJP)
		{
			item?.MHEEICBDOEE();
		}
		LPAGBDHPLJP.Clear();
	}

	private void HIKBLMGNBEH(uint BCKJAFJBHIA)
	{
		LIBGJONFFPN();
		if (FMFIOOOADGL == null)
		{
			return;
		}
		uint num = HBFABOLNBGM(EICKOKPLAJM);
		List<uint> list = new List<uint>();
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		for (int i = 0; i < EEFOAJHNBGM.Count; i++)
		{
			LEEEKGHLBBM lEEEKGHLBBM = EEFOAJHNBGM.get_Item(i);
			if (lEEEKGHLBBM.JJDBINEHHEK > num && lEEEKGHLBBM.JJDBINEHHEK <= BCKJAFJBHIA)
			{
				GCKFKDLKPDF(lEEEKGHLBBM.AGOLBFBAIEN, list, dictionary);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			uint num2 = list.get_Item(j);
			uint num3 = dictionary.get_Item(num2);
			if (num3 != 0)
			{
				KPNIDJECOML kPNIDJECOML = (KPNIDJECOML)num2;
				int num4 = MHJIIPMGNOD.FMFEJKHHCAE(EICKOKPLAJM, kPNIDJECOML);
				int iMBDBDFDNLH = num4 + (int)num3;
				HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(num2, ignoreEmpty: true);
				string mNCLPFDDMCC = ((dataById != null && dataById.LNCOPPOEFLL != null) ? dataById.LNCOPPOEFLL.EFBNCCHMFCE : string.Empty);
				CBLLAKOPDFI cBLLAKOPDFI = new CBLLAKOPDFI(FMFIOOOADGL.GHHMGPGKEBD());
				cBLLAKOPDFI.PKBKGFGNFBL(mNCLPFDDMCC, MHJIIPMGNOD.CBLFCCPEIII(kPNIDJECOML, num4), MHJIIPMGNOD.CBLFCCPEIII(kPNIDJECOML, iMBDBDFDNLH));
				LJPPMKNENJE.Add(cBLLAKOPDFI);
			}
		}
	}

	private void IIBLNPCBHIH(uint BCKJAFJBHIA)
	{
		bool flag = LIBPKEOHEOP(BCKJAFJBHIA);
		OBOIDHFGFCJ(FELONKMAJPF, !flag);
		OBOIDHFGFCJ(MCKMLCMGICI, flag);
	}

	[CompilerGenerated]
	private void FGKOKLGHHIH(GameObject BPHHALPPCME)
	{
		MAJACLPAIFC();
	}

	private bool LIBPKEOHEOP(uint BCKJAFJBHIA)
	{
		MOOGCFCPKAN(BCKJAFJBHIA, out var BICHLBNJLDL, out var EDHNICGGLIA, out var OHPOBJEJKKA);
		uint iHCHOJFOAAJ = MHJIIPMGNOD.EFLHGEEMCOH();
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) < OHPOBJEJKKA)
		{
			return false;
		}
		for (int i = 0; i < BICHLBNJLDL.Count; i++)
		{
			uint num = BICHLBNJLDL.get_Item(i);
			if (Singleton<MHJIIPMGNOD>.Instance.LEMMOOEPCDK(num) < EDHNICGGLIA.get_Item(num))
			{
				return false;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private void AICEEMDNOKM(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private static uint HBFABOLNBGM(uint EICKOKPLAJM)
	{
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM);
		if (nJEDNGHNLKB?.PEHCALJNMGF == null)
		{
			return 0u;
		}
		return nJEDNGHNLKB.PEHCALJNMGF.CBLHHMLLKCE;
	}

	private static void GCKFKDLKPDF(JHCFGJPMEPJ JLECDBHCKEP, List<uint> CJNGNFKPNBF, Dictionary<uint, uint> PGBOJOIBNEE)
	{
		if (JLECDBHCKEP?.OMLJOLDNBOE == null)
		{
			return;
		}
		for (int i = 0; i < JLECDBHCKEP.OMLJOLDNBOE.Count; i++)
		{
			uint num = JLECDBHCKEP.OMLJOLDNBOE[i];
			uint num2 = ((i < JLECDBHCKEP.DNKINNAGKKE.Count) ? JLECDBHCKEP.DNKINNAGKKE[i] : 0u);
			if (num != 0 && num2 != 0)
			{
				if (!PGBOJOIBNEE.ContainsKey(num))
				{
					CJNGNFKPNBF.Add(num);
				}
				if (PGBOJOIBNEE.TryGetValue(num, out var value))
				{
					PGBOJOIBNEE.set_Item(num, value + num2);
				}
				else
				{
					PGBOJOIBNEE.set_Item(num, num2);
				}
			}
		}
	}

	[CompilerGenerated]
	private void AKOIIFHMBAM(GameObject BPHHALPPCME)
	{
		PJCPJAHBOAC(-1);
	}

	protected override void FALCDMCOLAO()
	{
		HAHNJGOEIAN = true;
		if (IHBIDHMDHJO != null)
		{
			IHBIDHMDHJO.NAGKJHMEFBB -= NAGKJHMEFBB;
		}
		EFAIGMCHBIF?.OFCHJEBIIKP();
		EFAIGMCHBIF = null;
		PKIDGNDCHDM?.OFCHJEBIIKP();
		PKIDGNDCHDM = null;
		OHJHKICPBJK();
		LIBGJONFFPN();
		INFDCCBFCNM();
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void MAJACLPAIFC()
	{
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2028021));
	}

	private void KCMANICCLMJ(uint BCKJAFJBHIA)
	{
		OHJHKICPBJK();
		MOOGCFCPKAN(BCKJAFJBHIA, out var BICHLBNJLDL, out var EDHNICGGLIA, out var OHPOBJEJKKA);
		if (LJKCPCANBMM != null)
		{
			for (int i = 0; i < BICHLBNJLDL.Count; i++)
			{
				uint num = BICHLBNJLDL.get_Item(i);
				CBCGPNPIKAL cBCGPNPIKAL = new CBCGPNPIKAL(LJKCPCANBMM.GHHMGPGKEBD());
				cBCGPNPIKAL.FBLAPOADHKD(new NJEDNGHNLKB
				{
					LPPNHNIELOA = num,
					PLOJGEPEHHL = (int)EDHNICGGLIA.get_Item(num)
				});
				LPAGBDHPLJP.Add(cBCGPNPIKAL);
			}
		}
		uint num2 = MHJIIPMGNOD.EFLHGEEMCOH();
		GNPDMNBEOFB.KJKHOEOBEPE(OHPOBJEJKKA != 0);
		if (MBIFLIHKJOB != null)
		{
			MBIFLIHKJOB.sprite = APCFNMEIDEM.NKNPPPJIJLH(num2);
		}
		if (!(JHCIEFBJLGH == null) && OHPOBJEJKKA != 0)
		{
			int num3 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num2, 0L);
			if (num3 < OHPOBJEJKKA)
			{
				JHCIEFBJLGH.text = $"<color=#FF6637>{num3}</color>/{OHPOBJEJKKA}";
			}
			else
			{
				JHCIEFBJLGH.text = $"{num3}/{OHPOBJEJKKA}";
			}
		}
	}

	private void CJOMNLOPOEJ(uint BCKJAFJBHIA)
	{
		KCMANICCLMJ(BCKJAFJBHIA);
		HIKBLMGNBEH(BCKJAFJBHIA);
		IIBLNPCBHIH(BCKJAFJBHIA);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		IHBIDHMDHJO = EBPOFLJGDIC.GMBACJEEACH<ScrollRectWrap>("mScrollRectWrap_GrpList");
		JONNFALONAJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LevelList");
		LJKCPCANBMM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_CostList");
		MBIFLIHKJOB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Currency");
		JHCIEFBJLGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurrencyNum");
		MCKMLCMGICI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevelUp");
		FMFIOOOADGL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttribute");
		NAFNJJIPCHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ImgArrowLeft");
		AMPCBDPPEJL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ImgArrowRight");
		ANPJFHDAHJG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ImgArrowLeft");
		CAAKCLPPDEN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ImgArrowRight");
		GNPDMNBEOFB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpLevelUpConsume");
		FELONKMAJPF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLack");
	}

	private void PJCPJAHBOAC(int MKEMAJFGGCH)
	{
		if (!CCAKKDHNAOI && IACCBHBNPOA.Count != 0 && !(IHBIDHMDHJO == null))
		{
			int num = Mathf.Clamp(MJCAJHJGEEN + MKEMAJFGGCH, 0, IACCBHBNPOA.Count - 1);
			if (num != MJCAJHJGEEN)
			{
				IHBIDHMDHJO.BAKMEAMJNJG(num, IBNEEGGFFAD: true, 0.5f);
			}
		}
	}

	private void NICJBFCBKAD()
	{
		if (IACCBHBNPOA.Count == 0 || IHBIDHMDHJO == null)
		{
			PPPPEEDGOND();
			JIKLIEJMLCP(KGLHBNLBMMA: true);
			return;
		}
		Canvas.ForceUpdateCanvases();
		OCBLFEKPGIM();
		if (IHBIDHMDHJO.viewport.rect.width <= 1f && !KHMKALGNHPD)
		{
			KHMKALGNHPD = true;
			EFAIGMCHBIF?.OFCHJEBIIKP();
			EFAIGMCHBIF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0f, (object BPHHALPPCME) =>
			{
				NICJBFCBKAD();
			});
		}
		else
		{
			int num = PNPCBPADPHK();
			IHBIDHMDHJO.BAKMEAMJNJG(num, IBNEEGGFFAD: false);
			IACCBHBNPOA.get_Item(num).IJGHNMOIMIA(HFEMJJCELEG: true);
			MJCAJHJGEEN = num;
			CJOMNLOPOEJ(IACCBHBNPOA.get_Item(num).JJDBINEHHEK);
			PPPPEEDGOND();
			JIKLIEJMLCP(KGLHBNLBMMA: true);
		}
	}

	private void INFDCCBFCNM()
	{
		foreach (JABKMOBAKDN item in IACCBHBNPOA)
		{
			item?.MHEEICBDOEE();
		}
		IACCBHBNPOA.Clear();
		DNLNLMKHHNM?.MHEEICBDOEE();
		CGKPIAFMKHO?.MHEEICBDOEE();
		DNLNLMKHHNM = null;
		CGKPIAFMKHO = null;
	}

	[CompilerGenerated]
	private void IGILKFGJMAH(GameObject BPHHALPPCME)
	{
		NKMOFDDBMBJ();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void NKMOFDDBMBJ()
	{
		if (CCAKKDHNAOI)
		{
			return;
		}
		uint num = PFABFAFCGAI();
		if (num == 0)
		{
			return;
		}
		if (!LIBPKEOHEOP(num))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2028021));
			return;
		}
		CCAKKDHNAOI = true;
		if (MCKMLCMGICI != null)
		{
			MCKMLCMGICI.interactable = false;
		}
		Singleton<MHJIIPMGNOD>.Instance.NKLNOAPGDGF(GLMHFKJLMDP, EICKOKPLAJM, num, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO != -1000001)
			{
				CCAKKDHNAOI = false;
				if (MCKMLCMGICI != null)
				{
					MCKMLCMGICI.interactable = true;
				}
			}
			else if (!HAHNJGOEIAN)
			{
				for (int i = 0; i < LJPPMKNENJE.Count; i++)
				{
					LJPPMKNENJE.get_Item(i)?.LOMGOKAOOAP();
				}
				PKIDGNDCHDM?.OFCHJEBIIKP();
				PKIDGNDCHDM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.2f, (object BPHHALPPCME) =>
				{
					if (!HAHNJGOEIAN)
					{
						OBBAHOMKLNP();
						AODAODMGHCN?.Invoke();
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(2028022));
					}
				});
			}
		});
	}

	private void PPPPEEDGOND()
	{
		NAFNJJIPCHJ.KJKHOEOBEPE(MJCAJHJGEEN > 0);
		AMPCBDPPEJL.KJKHOEOBEPE(MJCAJHJGEEN >= 0 && MJCAJHJGEEN < IACCBHBNPOA.Count - 1);
	}

	private void OCBLFEKPGIM()
	{
		if (!(IHBIDHMDHJO == null) && DNLNLMKHHNM != null && CGKPIAFMKHO != null)
		{
			float num = ((IACCBHBNPOA.Count > 0) ? IACCBHBNPOA.get_Item(0).OIHEOPDMIIO() : DNLNLMKHHNM.OIHEOPDMIIO()) / 2f;
			float num2 = 0f;
			HorizontalLayoutGroup component = IHBIDHMDHJO.content.GetComponent<HorizontalLayoutGroup>();
			if (component != null)
			{
				num2 = component.spacing;
			}
			float fGCMPAFPBJP = IHBIDHMDHJO.viewport.rect.width / 2f - num - num2;
			DNLNLMKHHNM.PNKHBCMAHLG(fGCMPAFPBJP);
			CGKPIAFMKHO.PNKHBCMAHLG(fGCMPAFPBJP);
			LayoutRebuilder.ForceRebuildLayoutImmediate(IHBIDHMDHJO.content);
		}
	}

	private void MIIJGCLCGNE()
	{
		uint num = MHJIIPMGNOD.EFLHGEEMCOH();
		if (num != 0 && !(GNPDMNBEOFB == null))
		{
			ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
			{
				NGIAFEBEBLH = GNPDMNBEOFB.transform,
				ICEEOKIEEPA = new NJEDNGHNLKB
				{
					LPPNHNIELOA = num
				}
			});
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MOOGCFCPKAN(uint BCKJAFJBHIA, out List<uint> BICHLBNJLDL, out Dictionary<uint, uint> EDHNICGGLIA, out uint OHPOBJEJKKA)
	{
		BICHLBNJLDL = new List<uint>();
		EDHNICGGLIA = new Dictionary<uint, uint>();
		OHPOBJEJKKA = 0u;
		uint num = HBFABOLNBGM(EICKOKPLAJM);
		for (int i = 0; i < EEFOAJHNBGM.Count; i++)
		{
			LEEEKGHLBBM lEEEKGHLBBM = EEFOAJHNBGM.get_Item(i);
			if (lEEEKGHLBBM.JJDBINEHHEK > num && lEEEKGHLBBM.JJDBINEHHEK <= BCKJAFJBHIA)
			{
				GCKFKDLKPDF(lEEEKGHLBBM.CAGJEAGFFID, BICHLBNJLDL, EDHNICGGLIA);
				if (lEEEKGHLBBM.ADHCFGNDGDI?.DNKINNAGKKE != null && lEEEKGHLBBM.ADHCFGNDGDI.DNKINNAGKKE.Count > 0)
				{
					OHPOBJEJKKA += lEEEKGHLBBM.ADHCFGNDGDI.DNKINNAGKKE[0];
				}
			}
		}
	}

	[CompilerGenerated]
	private void KACJNCMCEOC(object BPHHALPPCME)
	{
		NICJBFCBKAD();
	}

	private uint HEGFHAEKGFA()
	{
		for (int i = 0; i < EEFOAJHNBGM.Count; i++)
		{
			if (EEFOAJHNBGM.get_Item(i) != null)
			{
				return EEFOAJHNBGM.get_Item(i).HOMLMGFBEIC;
			}
		}
		return 0u;
	}

	private void BFMHLKECEPM()
	{
		INFDCCBFCNM();
		if (JONNFALONAJ == null)
		{
			return;
		}
		uint num = HBFABOLNBGM(EICKOKPLAJM);
		uint num2 = HEGFHAEKGFA();
		uint num3 = num + 1;
		if (num2 != 0 && num3 <= num2)
		{
			DNLNLMKHHNM = new JABKMOBAKDN(JONNFALONAJ.GHHMGPGKEBD());
			DNLNLMKHHNM.BNMIMODLHDJ();
			for (uint num4 = num3; num4 <= num2; num4++)
			{
				JABKMOBAKDN jABKMOBAKDN = new JABKMOBAKDN(JONNFALONAJ.GHHMGPGKEBD());
				jABKMOBAKDN.PKBKGFGNFBL(num4);
				IACCBHBNPOA.Add(jABKMOBAKDN);
			}
			CGKPIAFMKHO = new JABKMOBAKDN(JONNFALONAJ.GHHMGPGKEBD());
			CGKPIAFMKHO.BNMIMODLHDJ();
			OCBLFEKPGIM();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (GDAFPBPJKPG != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			};
		}
		if (MKKIEBOAPAL != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = (GameObject BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			};
		}
		if (MCKMLCMGICI != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(MCKMLCMGICI).onClick = (GameObject BPHHALPPCME) =>
			{
				NKMOFDDBMBJ();
			};
		}
		if (FELONKMAJPF != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(FELONKMAJPF).onClick = (GameObject BPHHALPPCME) =>
			{
				MAJACLPAIFC();
			};
		}
		if (NAFNJJIPCHJ != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(NAFNJJIPCHJ).onClick = (GameObject BPHHALPPCME) =>
			{
				PJCPJAHBOAC(-1);
			};
		}
		if (AMPCBDPPEJL != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(AMPCBDPPEJL).onClick = (GameObject BPHHALPPCME) =>
			{
				PJCPJAHBOAC(1);
			};
		}
		if (GNPDMNBEOFB != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GNPDMNBEOFB).onClick = (GameObject BPHHALPPCME) =>
			{
				MIIJGCLCGNE();
			};
		}
		if (GLMHFKJLMDP == 0)
		{
			GLMHFKJLMDP = MHJIIPMGNOD.EOCCLCPLHGG(EICKOKPLAJM);
		}
		if (IHBIDHMDHJO != null)
		{
			IHBIDHMDHJO.LPGHBBNLIFA();
		}
		JIKLIEJMLCP(KGLHBNLBMMA: false);
		PFPJIFAMBCB();
		BFMHLKECEPM();
		int index = PNPCBPADPHK();
		if (IACCBHBNPOA.Count > 0)
		{
			CJOMNLOPOEJ(IACCBHBNPOA.get_Item(index).JJDBINEHHEK);
		}
		NICJBFCBKAD();
		if (IHBIDHMDHJO != null)
		{
			IHBIDHMDHJO.NAGKJHMEFBB += NAGKJHMEFBB;
		}
	}
}
