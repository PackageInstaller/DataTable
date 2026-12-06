using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UGUIBezierLine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LLLAEFENGBB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class AFGMJNOPPJC
	{
		public bool LIDADPMIDBC;

		public bool PDPEEFFBCGK;

		public uint EAHACGOEBIA;

		public AFGMJNOPPJC()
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
	private sealed class KDLJIMMNFLA
	{
		public KANCDGPDJMG item;

		internal void ONKGLDBJBIA()
		{
			UnityEngine.Object.Destroy(item.IGPGPFPFPKL().gameObject);
		}

		public KDLJIMMNFLA()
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
	private sealed class JMEHMFHMOMJ
	{
		public LLLAEFENGBB _003C_003E4__this;

		public Action onComplete;

		public JMEHMFHMOMJ()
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

		internal void NPJJLAONOGN()
		{
			_003C_003E4__this.IAGNFAHLDHD.alpha = 0f;
			onComplete?.Invoke();
		}
	}

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private AFGMJNOPPJC JKDLNFGCMHA;

	private Dictionary<uint, KANCDGPDJMG> GDOOEGPEKME = new Dictionary<uint, KANCDGPDJMG>();

	private List<RaycastResult> MJMMPFPONPF = new List<RaycastResult>();

	private Dictionary<uint, BCBCGBMKDHJ> PNMIPEGMOFO = new Dictionary<uint, BCBCGBMKDHJ>();

	private Dictionary<uint, GCDFNCDKMCI> PEEDGIANECG = new Dictionary<uint, GCDFNCDKMCI>();

	private FADHPHOJAKK DCBAMKJJEEC;

	private MGMDMBEHHNG AHBNEIDEDBO;

	private PGFEENBHCCP DBMCKGMMEIE;

	private Action MBBAHKBCNBC;

	public uint FHCNCMJKFCG;

	private RectTransform KOLCNMDKKPB;

	private bool BGFPAPAHCNF;

	private List<BMKBDDHOLMM> PJKOIFKBDEO = new List<BMKBDDHOLMM>();

	private BMKBDDHOLMM DKMBCKOMMGA;

	private int NGCNOBCMGHH;

	private OPEBGKFNJBD DCOGIEHBMPI;

	private KKKCPLEFKLP JCLNEFIPNPD;

	private BHKHLBBAHFM HKLCIGNCLPO;

	private DMOINMEOJHC OKPADBNHDLM;

	private Transform MBDNMDCALAN;

	private GNMONKGLIFA OMBEMCGNMFM;

	private NNNCBNGBPAI GPINFCBNIFA;

	private NAOHPILCKKM JJGNIEJLNOC;

	private GAEKIDLCFKF FOLGBELGIGO;

	private float GPONJPDEOPI = 1f;

	private Vector3 JEKAELJGJFH;

	private float AGFODEIINCN;

	private bool KBMGBICLOJA;

	private float MOCLEMCBONI;

	private Transform GHHENBDHBIA;

	private float DOHMNDJIMNF;

	private float PIJMBAAINBJ;

	private bool GJNECFDGJEG;

	private GMHBLMIOKPD IJEPHPHOJED;

	private global::JLPFEHHABBK<KANCDGPDJMG> HBIEOGMBMGE = new global::JLPFEHHABBK<KANCDGPDJMG>();

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton CDOFAFGOJMG;

	private GFButton CHKLFFPMOCP;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private ScrollListChild LAHJBBGMINK;

	private ScrollListChild GCHFHELHJDB;

	private ScrollRect AIHMAFDJJCA;

	private RectTransform HFGHFMJGDEH;

	private RectTransform OHKAIAMIHAE;

	private BezierLineMesh KNBKEMMPHDI;

	private BezierLineMesh FJAJDPHIJKD;

	private BezierLineMesh FKJJFACCGLD;

	private BezierLineMesh DLPJHLHHJDO;

	private BezierLineMesh OGOAPLJFPGC;

	private BezierLineMesh LHDILCNGEHJ;

	private BezierLineMesh DNBNJACDFPB;

	private BezierLineMesh AHCCILIPBGD;

	private Text KGGBIKHOGIK;

	private RectTransform JABKLLAOPLI;

	private RectTransform FNPDKAMDLIJ;

	private RectTransform EDOGGLLBNCF;

	private RectTransform JIIHPLDMGNN;

	private RectTransform HJGFMODJAII;

	private RectTransform IFIODKLPHCH;

	private RectTransform HIJENOKCMKD;

	private Button LAGKGPFEFOO;

	private ScrollListChild CIOFOGEGPPJ;

	private ScrollListChild JHCPONLFFIA;

	private Button DJECNPAMOFH;

	private Text EIFPHMJMOBE;

	private Animator GMECEHMMHLL;

	private ScrollListChild ENCFGEFABEC;

	private ScrollListChild HABEOJMLMHK;

	private ScrollListChild CLFOLBEOKDJ;

	private CanvasGroup EFOKJOPNNBJ;

	private RectTransform GLPNIMLLMMO;

	private Text ALFJOJIBGBO;

	private Animator JCFLMDJFIKD;

	private RectTransform EFNCEHPFLGM;

	private Text NIMHNFGLKHM;

	private Animator NJJDCHPNPCA;

	private Text GDDDOBKPMLH;

	private ScrollListChild GAAJIOEKHJH;

	private RectTransform PONDPFHGNMP;

	private UIGuildWarLineConfig FKFJMLNACIC;

	private Animator EDOCHHAEHOD;

	private Animator BLABJBEGELK;

	private CanvasGroup BKFIGAOEMAI;

	private CanvasGroup AIDHPPNDHJN;

	private GFButton AKHGBNNPLNN;

	private RectTransform DMNGLJJDCKA;

	private Animator IHPHGBKLCGK;

	private CanvasGroup OOHDEABNOGG;

	private Text LKAEEOIGJPP;

	private RectTransform KAPNGJHEDHF;

	private GFButton PJFAAMDLFDF;

	private RectTransform MPKHMNGHAMF;

	private RectTransform ILBPGFCMMND;

	private RectTransform JLOPHEHHINB;

	private ScrollListChild JJCCAKAJHHF;

	private Animator JMFHCEHNLGE;

	private RectTransform HJIGCPGLIAH;

	private ScrollListChild CEMHKDBLFFC;

	private ScrollListChild ODJMJKKGNFM;

	private ScrollListChild GJLCFBBKKJN;

	private RectTransform JFBAEHHPBOH;

	private ScrollListChild LMAHEKEDLCE;

	private ScrollListChild AOPLLMKPNIL;

	private RectTransform JGMNJKLKNPP;

	private RectTransform INCEHKIJBEK;

	private ScrollListChild OIEMGFCMDEB;

	private Animation AIPAMCICMPG;

	private Text JJDPKNLBKCD;

	private RectTransform ILIDDGLIGAC;

	private CanvasGroup IAGNFAHLDHD;

	public PGFEENBHCCP KMPPBFCOMIF => DBMCKGMMEIE;

	public bool AEJBGOHKEGK => KBMGBICLOJA;

	public bool NJKGHPNJJAP => GJNECFDGJEG;

	private event Action AIHEOPJGHDO;

	private void OMJBKHMJGJF(BMKBDDHOLMM NIIFINMDLAB)
	{
		NMHAJKJNHDB();
		PJKOIFKBDEO.Remove(NIIFINMDLAB);
		NIIFINMDLAB.MHEEICBDOEE();
		NIIFINMDLAB.IIOABMACGMK.SetAsLastSibling();
		LAHJBBGMINK.HPHCNHJIOMP(NIIFINMDLAB.IIOABMACGMK);
		JLIDJNEIEDH();
	}

	public void AJNOOMNCAGE()
	{
		JMFHCEHNLGE.SetTrigger(JFDGPGHLCKL);
	}

	public void LPBAHIEMLIH(uint CHMPLFFAEPM)
	{
		MIJGPIOECCC mIJGPIOECCC = Singleton<EJNANJKMKOA>.Instance.MKFFJFGCEEI(CHMPLFFAEPM);
		if (mIJGPIOECCC != null)
		{
			BCBCGBMKDHJ bCBCGBMKDHJ = null;
			if (PNMIPEGMOFO.TryGetValue(mIJGPIOECCC.EEKPIJAHOFK, out var value))
			{
				bCBCGBMKDHJ = value;
			}
			else
			{
				bCBCGBMKDHJ = ECEBHKGDOIP();
				PNMIPEGMOFO.set_Item(mIJGPIOECCC.EEKPIJAHOFK, bCBCGBMKDHJ);
				BMKBDDHOLMM bMKBDDHOLMM = FLPPKHDPDHP(mIJGPIOECCC);
				bMKBDDHOLMM.CMMNJGFPGFI(HAPIOODKPPP);
				bCBCGBMKDHJ.NNGKLLKDPIP(bMKBDDHOLMM);
			}
			bCBCGBMKDHJ.IPIPCMINMCD(mIJGPIOECCC);
			bCBCGBMKDHJ.OCJHPGDFPFE(JGOFOKFGDKI: false);
			KANCDGPDJMG kANCDGPDJMG = IBHEAHNHIII(mIJGPIOECCC.AEDEGIPMMPG.OMLLHNECHED);
			if (kANCDGPDJMG != null)
			{
				bCBCGBMKDHJ.IKFEKJOELCN(kANCDGPDJMG.LNCCMOBJHJA());
			}
			bCBCGBMKDHJ.CMMNJGFPGFI(NHJIGMDBPAJ);
		}
	}

	public void MBMILKGEHLD(uint MAPBNAFHLBB)
	{
		KANCDGPDJMG kANCDGPDJMG = IBHEAHNHIII(MAPBNAFHLBB);
		if (kANCDGPDJMG != null)
		{
			LANCJIDBDEG(kANCDGPDJMG.IGPGPFPFPKL());
		}
	}

	public Vector3 AKCIBFHMNGD()
	{
		Vector3 localPosition = HFGHFMJGDEH.localPosition;
		return new Vector3(0f - localPosition.x, 0f - localPosition.y, localPosition.z);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CDOFAFGOJMG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Move");
		CHKLFFPMOCP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_FinishRound");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		LAHJBBGMINK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAvatarList");
		GCHFHELHJDB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_InfoRight");
		AIHMAFDJJCA = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpMapInfo");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		OHKAIAMIHAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLine");
		KNBKEMMPHDI = EBPOFLJGDIC.GMBACJEEACH<BezierLineMesh>("mBezierLineMesh_Trans_Base");
		FJAJDPHIJKD = EBPOFLJGDIC.GMBACJEEACH<BezierLineMesh>("mBezierLineMesh_Trans_LineEnemy");
		FKJJFACCGLD = EBPOFLJGDIC.GMBACJEEACH<BezierLineMesh>("mBezierLineMesh_Trans_LinePlayer");
		DLPJHLHHJDO = EBPOFLJGDIC.GMBACJEEACH<BezierLineMesh>("mBezierLineMesh_Trans_DotEnemy");
		OGOAPLJFPGC = EBPOFLJGDIC.GMBACJEEACH<BezierLineMesh>("mBezierLineMesh_Trans_DotPlayer");
		LHDILCNGEHJ = EBPOFLJGDIC.GMBACJEEACH<BezierLineMesh>("mBezierLineMesh_Trans_DotRevert");
		DNBNJACDFPB = EBPOFLJGDIC.GMBACJEEACH<BezierLineMesh>("mBezierLineMesh_Trans_Siege");
		AHCCILIPBGD = EBPOFLJGDIC.GMBACJEEACH<BezierLineMesh>("mBezierLineMesh_Trans_Hunt");
		KGGBIKHOGIK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActionPoint");
		JABKLLAOPLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BlockMask");
		FNPDKAMDLIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PointSimpleInfo");
		EDOGGLLBNCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBg");
		JIIHPLDMGNN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMapInfo");
		HJGFMODJAII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FinishRoundButton");
		IFIODKLPHCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MoveButton");
		HIJENOKCMKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EmptyBack");
		LAGKGPFEFOO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_EmptyBack");
		CIOFOGEGPPJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_TopRight");
		JHCPONLFFIA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_CombatVs");
		DJECNPAMOFH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Background");
		EIFPHMJMOBE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MoveActionPoint");
		GMECEHMMHLL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_AvatarList");
		ENCFGEFABEC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_TipHint");
		HABEOJMLMHK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_InvestigationDetail");
		CLFOLBEOKDJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_ReceivedCollectionInfo");
		EFOKJOPNNBJ = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_AvatarList");
		GLPNIMLLMMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PointAddRoot");
		ALFJOJIBGBO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PointAdd");
		JCFLMDJFIKD = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_PointAdd");
		EFNCEHPFLGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PointReduceRoot");
		NIMHNFGLKHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PointReduce");
		NJJDCHPNPCA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_PointReduce");
		GDDDOBKPMLH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurrentRound");
		GAAJIOEKHJH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Suppression");
		PONDPFHGNMP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SettlementTips");
		FKFJMLNACIC = EBPOFLJGDIC.GMBACJEEACH<UIGuildWarLineConfig>("mConfig_Line");
		EDOCHHAEHOD = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_LeftTopButton");
		BLABJBEGELK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Top");
		BKFIGAOEMAI = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_LeftTopButton");
		AIDHPPNDHJN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Top");
		AKHGBNNPLNN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TakeBack");
		DMNGLJJDCKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Withdraw");
		IHPHGBKLCGK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_ActionRoot");
		OOHDEABNOGG = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_ActionRoot");
		LKAEEOIGJPP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerGroupNum");
		KAPNGJHEDHF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Teleport");
		PJFAAMDLFDF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Speed");
		MPKHMNGHAMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpeedNormal");
		ILBPGFCMMND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpeedFast1");
		JLOPHEHHINB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpeedFast2");
		JJCCAKAJHHF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_SurveyPointTips");
		JMFHCEHNLGE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_MapGroups");
		HJIGCPGLIAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_LeftTopUIRoot");
		CEMHKDBLFFC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Spine");
		ODJMJKKGNFM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Hud");
		GJLCFBBKKJN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Selection");
		JFBAEHHPBOH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MapViewport");
		LMAHEKEDLCE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_NodeSelected");
		AOPLLMKPNIL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_RangeEffect");
		JGMNJKLKNPP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MapNodeRoot");
		INCEHKIJBEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MapNodeInteractionRoot");
		OIEMGFCMDEB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_NodeRange");
		AIPAMCICMPG = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAni_GroupMaxCountChangeTip");
		JJDPKNLBKCD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GroupMaxCountChangeValue");
		ILIDDGLIGAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActionPointFinishEffect");
		IAGNFAHLDHD = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_GroupMaxCountChange");
	}

	private void KBEEDIGMMID(GameObject PJIBLJBPEAO)
	{
		if (MBBAHKBCNBC != null)
		{
			MBBAHKBCNBC();
			MBBAHKBCNBC = null;
		}
	}

	private void JEDAGHPFMED(GameObject ILBHDFODPJI)
	{
		JPFKCAHNJAJ();
	}

	private void OLAGLANPLCH(GameObject ILBHDFODPJI)
	{
		Singleton<EJNANJKMKOA>.Instance.BFPMGOJPAHG((bool DMABCFMOFHP) =>
		{
			if (DMABCFMOFHP)
			{
				PIDNEJELMIE();
			}
		});
	}

	private void CBJEOLOAAKJ()
	{
		float x = HFGHFMJGDEH.localScale.x;
		if (EventSystem.current != null)
		{
			PointerEventData eventData = new PointerEventData(EventSystem.current)
			{
				position = Input.mousePosition
			};
			EventSystem.current.RaycastAll(eventData, MJMMPFPONPF);
			if (MJMMPFPONPF.Count > 0 && (MJMMPFPONPF.get_Item(0).gameObject == JIIHPLDMGNN.gameObject || MJMMPFPONPF.get_Item(0).gameObject.transform.IsChildOf(JIIHPLDMGNN)))
			{
				float num = 0.05f;
				if (Input.GetAxis("Mouse ScrollWheel") < 0f)
				{
					float value = x - num;
					value = Mathf.Clamp(value, EFBEMALADAI.GOJBPLKEGLJ(), EFBEMALADAI.CFAPFCNCOIF());
					BHLOIOLHBEM(value, Input.mousePosition);
				}
				else if (Input.GetAxis("Mouse ScrollWheel") > 0f)
				{
					float value2 = x + num;
					value2 = Mathf.Clamp(value2, EFBEMALADAI.GOJBPLKEGLJ(), EFBEMALADAI.CFAPFCNCOIF());
					BHLOIOLHBEM(value2, Input.mousePosition);
				}
			}
		}
		AIHMAFDJJCA.enabled = Input.touchCount <= 1;
		if (Input.touchCount >= 2)
		{
			Touch touch = Input.GetTouch(0);
			Touch touch2 = Input.GetTouch(1);
			Vector2 vector = touch.position - touch.deltaPosition;
			Vector2 vector2 = touch2.position - touch2.deltaPosition;
			float magnitude = (vector - vector2).magnitude;
			float magnitude2 = (touch.position - touch2.position).magnitude;
			float num2 = magnitude - magnitude2;
			if (Mathf.Abs(num2) > 0.1f)
			{
				float value3 = x - num2 * 0.005f;
				Vector2 hBNPAMGDNCB = (touch.position + touch2.position) / 2f;
				value3 = Mathf.Clamp(value3, EFBEMALADAI.GOJBPLKEGLJ(), EFBEMALADAI.CFAPFCNCOIF());
				BHLOIOLHBEM(value3, hBNPAMGDNCB);
			}
		}
	}

	private void LHMMDMJLFEM(GameObject ILBHDFODPJI)
	{
		DJJMMNJIJLF();
	}

	public float BABFAAKKGIE()
	{
		return HFGHFMJGDEH.localScale.x;
	}

	public void KCGKHFJEFCM()
	{
		IHPHGBKLCGK.KJKHOEOBEPE(JLDANEKNAAH: true);
		IHPHGBKLCGK.SetTrigger(EKPALGJNNIE);
		IHPHGBKLCGK.ResetTrigger(JFDGPGHLCKL);
		OOHDEABNOGG.blocksRaycasts = true;
	}

	public void FJGAAAPAHMJ(ButtonEventTriggerListener.KLCLKGNOJHB JJKNCOLEFOO)
	{
		ButtonEventTriggerListener.GMBACJEEACH(CDOFAFGOJMG).onClick = JJKNCOLEFOO;
	}

	public void HHENKMBDAJB(Transform IEELGIJIDAL)
	{
		if (!(GHHENBDHBIA == IEELGIJIDAL))
		{
			GHHENBDHBIA = IEELGIJIDAL;
			AGFODEIINCN = 0f;
		}
	}

	private GCDFNCDKMCI GLHLLBJMEJA()
	{
		GCDFNCDKMCI gCDFNCDKMCI = new GCDFNCDKMCI();
		gCDFNCDKMCI.COEFCDLBMPD = new KGIBAKKPCJC(CEMHKDBLFFC.JBJILGPFMHJ());
		gCDFNCDKMCI.NEHLDLJHECF = new EFANAJANOIC(ODJMJKKGNFM.JBJILGPFMHJ());
		gCDFNCDKMCI.CNKAFJDLEDC = new OJJLAKFLIDI(GJLCFBBKKJN.JBJILGPFMHJ());
		gCDFNCDKMCI.LPGHBBNLIFA();
		return gCDFNCDKMCI;
	}

	public void NIKEHAHKJJF(Transform PHNHENOECNH)
	{
		ADLAJLJCGCF(PHNHENOECNH);
	}

	private void OHPBFMAPILM(GCDFNCDKMCI LHNLBNABPBD)
	{
		CEMHKDBLFFC.HPHCNHJIOMP(LHNLBNABPBD.COEFCDLBMPD.IIOABMACGMK);
		ODJMJKKGNFM.HPHCNHJIOMP(LHNLBNABPBD.NEHLDLJHECF.IIOABMACGMK);
		GJLCFBBKKJN.HPHCNHJIOMP(LHNLBNABPBD.CNKAFJDLEDC.IIOABMACGMK);
	}

	public void BJFMANJLLFO()
	{
		uint num = Singleton<EJNANJKMKOA>.Instance.CHDPHAJMCPC();
		uint num2 = Singleton<EJNANJKMKOA>.Instance.EGLEIBABADP();
		string text = HOMJKCMHFCE.OEFJKLGKDEC(399472, num, num2);
		KGGBIKHOGIK.text = text;
		EIFPHMJMOBE.text = text;
		ILIDDGLIGAC.KJKHOEOBEPE(num == 0);
	}

	public void OODCMEIJEHB(float NLEPJEHDPIN)
	{
		DOHMNDJIMNF = NLEPJEHDPIN;
		GJNECFDGJEG = true;
		PIJMBAAINBJ = 0f;
	}

	public void GDDDMJBDNDP(KDPBDNCKNGC.HLIGNNNFBNL OGJOFFJOEAO)
	{
		JJGNIEJLNOC.AGHHMENBCAK(IDJOLHPECMD: true);
		JJGNIEJLNOC.GDDDMJBDNDP(OGJOFFJOEAO);
	}

	protected override void JGJOPCJFIDH()
	{
		if (!Singleton<EJNANJKMKOA>.Instance.LMJOHLCNKHD() && !NCIIEPGNGMK())
		{
			if (MBBAHKBCNBC != null)
			{
				MBBAHKBCNBC();
			}
			else if (IJEPHPHOJED.KOEDKFFPOIJ<FNFMOKLGPPC>())
			{
				PMFPKGHKKNI(null);
			}
			else
			{
				GMDBJDJHCEC();
			}
		}
	}

	public void CKMOGDIFCBC(MIJGPIOECCC FOKCCMBPPMC)
	{
		foreach (KeyValuePair<uint, GCDFNCDKMCI> item in PEEDGIANECG)
		{
			item.Value.OMEDNKPJJPL(FOKCCMBPPMC);
		}
	}

	public void PIDNEJELMIE()
	{
		IJEPHPHOJED.OBOONDNMPED<PHKCNBPHLFO>();
	}

	protected override void OIEOBHAPMEJ()
	{
		base.OIEOBHAPMEJ();
	}

	public LLLAEFENGBB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	public void ICNMKMECJGP(uint DONIJOKCEHD, bool GBNDFPALCPA = false)
	{
		MIJGPIOECCC mIJGPIOECCC = Singleton<EJNANJKMKOA>.Instance.MKFFJFGCEEI(DONIJOKCEHD);
		if (GBNDFPALCPA)
		{
			MEOKELBDCLP(mIJGPIOECCC.AEDEGIPMMPG.OMLLHNECHED);
		}
		if (mIJGPIOECCC.OGKNKBKNBDH)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(399443));
		}
		else
		{
			ENDMCMEANHI(mIJGPIOECCC);
		}
	}

	public void IKKLFAJJNMB()
	{
		HJIGCPGLIAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		IHPHGBKLCGK.ResetTrigger(EKPALGJNNIE);
		IHPHGBKLCGK.SetTrigger(JFDGPGHLCKL);
		OOHDEABNOGG.blocksRaycasts = false;
		GMECEHMMHLL.ResetTrigger(EKPALGJNNIE);
		GMECEHMMHLL.SetTrigger(JFDGPGHLCKL);
		EFOKJOPNNBJ.blocksRaycasts = false;
		AJPIHKNNNAH();
		BLNDJHCGJKD();
		NMHAJKJNHDB();
	}

	public void JBCIDGDHNMO(int LNMBPJHDCHD)
	{
		FLFMIIOBBNP();
		if (LNMBPJHDCHD > 0)
		{
			GLPNIMLLMMO.KJKHOEOBEPE(JLDANEKNAAH: true);
			ALFJOJIBGBO.text = LNMBPJHDCHD.ToString();
		}
		else if (LNMBPJHDCHD < 0)
		{
			EFNCEHPFLGM.KJKHOEOBEPE(JLDANEKNAAH: true);
			NIMHNFGLKHM.text = LNMBPJHDCHD.ToString();
		}
	}

	public void JFCJOJBLNGK(uint INBEPFFJIJG, bool CDEEPBAMJLD = false)
	{
		DCOGIEHBMPI.LDGGCLIKJKL(INBEPFFJIJG, CDEEPBAMJLD);
	}

	public void FHLGHAJPPBH(bool BBBHHFHPGEK)
	{
		HJGFMODJAII.KJKHOEOBEPE(!BBBHHFHPGEK);
		IFIODKLPHCH.KJKHOEOBEPE(BBBHHFHPGEK);
	}

	public void OJLCLMPJPMH()
	{
		HJIGCPGLIAH.KJKHOEOBEPE(JLDANEKNAAH: true);
		IHPHGBKLCGK.SetTrigger(EKPALGJNNIE);
		IHPHGBKLCGK.ResetTrigger(JFDGPGHLCKL);
		OOHDEABNOGG.blocksRaycasts = true;
		GMECEHMMHLL.SetTrigger(EKPALGJNNIE);
		GMECEHMMHLL.ResetTrigger(JFDGPGHLCKL);
		EFOKJOPNNBJ.blocksRaycasts = true;
		JLIDJNEIEDH();
	}

	private void OFICOALINCL(float PHLIBECGKMO)
	{
		if (KBMGBICLOJA)
		{
			AGFODEIINCN += PHLIBECGKMO;
			Vector3 vector = NLFFAMACKFA(Vector3.Scale(JEKAELJGJFH, HFGHFMJGDEH.localScale));
			if (AGFODEIINCN >= MOCLEMCBONI)
			{
				HFGHFMJGDEH.localPosition = vector;
				KBMGBICLOJA = false;
			}
			else
			{
				float t = Mathf.SmoothStep(0f, 1f, AGFODEIINCN / MOCLEMCBONI);
				HFGHFMJGDEH.localPosition = Vector3.Lerp(HFGHFMJGDEH.localPosition, vector, t);
			}
		}
	}

	private void AKCAJIIBBNA()
	{
		int num = Singleton<EJNANJKMKOA>.Instance.MJKJDENEOIL();
		int num2 = Singleton<EJNANJKMKOA>.Instance.BHGGNDLOJDH();
		DKMBCKOMMGA.AGHHMENBCAK(num < num2);
		LKAEEOIGJPP.text = HOMJKCMHFCE.OEFJKLGKDEC(399472, num, num2);
		NGCNOBCMGHH = num2;
	}

	public void MAFNLOAODGH()
	{
		BLABJBEGELK.KJKHOEOBEPE(JLDANEKNAAH: false);
		EDOCHHAEHOD.KJKHOEOBEPE(JLDANEKNAAH: false);
		IHPHGBKLCGK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public bool NCIIEPGNGMK()
	{
		return IJEPHPHOJED.KOEDKFFPOIJ<NGGJOJGMINI>();
	}

	public void LFPGKCAHEHK()
	{
		foreach (KeyValuePair<uint, GCDFNCDKMCI> item in PEEDGIANECG)
		{
			item.Value.KPBFHOBMLPA();
			item.Value.JGEMELOJJOJ();
		}
	}

	public void FLFMIIOBBNP()
	{
		GLPNIMLLMMO.KJKHOEOBEPE(JLDANEKNAAH: false);
		EFNCEHPFLGM.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void DAFOENPIIIB()
	{
		DebugCenter.Instance.MLOELOEPCIB(1f);
	}

	private void JJDBDFPEPIM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD is NHBONKELLDN oMHKNCEOJCI)
		{
			HELKFDBANBP(oMHKNCEOJCI);
		}
	}

	private void BHLOIOLHBEM(float NFAKDAMLPFE, Vector2 HBNPAMGDNCB)
	{
		NFAKDAMLPFE = Mathf.Clamp(NFAKDAMLPFE, EFBEMALADAI.GOJBPLKEGLJ(), EFBEMALADAI.CFAPFCNCOIF());
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(JIIHPLDMGNN, HBNPAMGDNCB, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint))
		{
			Vector3 bBFNGFLLDGM = HFGHFMJGDEH.InverseTransformPoint(JIIHPLDMGNN.TransformPoint(localPoint));
			CAENDNCPFEK(NFAKDAMLPFE, bBFNGFLLDGM);
		}
	}

	private void GDMKBIIFGBM(GMKIIEDDCNG AJFGAPHKLFN)
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, KANCDGPDJMG> item in GDOOEGPEKME)
		{
			KANCDGPDJMG value = item.Value;
			NJJIFINPNME nJJIFINPNME = AJFGAPHKLFN.BCNIAJHIGMK(item.Key);
			if (value.DCAKPEBFNCN != nJJIFINPNME.DCAKPEBFNCN)
			{
				list.Add(item.Key);
			}
			else
			{
				value.PKBKGFGNFBL(nJJIFINPNME);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			NCALEDEPOJF(list.get_Item(i));
		}
	}

	private KANCDGPDJMG KGKIFBJAMGE(NJJIFINPNME DKIDGAMONLB)
	{
		KANCDGPDJMG kANCDGPDJMG = AHBNEIDEDBO.CPHAJOBJLKL(DKIDGAMONLB, HFGHFMJGDEH);
		kANCDGPDJMG.HBJDEBALEBP(AIGFCOBHAFH);
		return kANCDGPDJMG;
	}

	public void LLOCBGCMJHC(Action NBMEINEPCOJ = null)
	{
		JMEHMFHMOMJ CS_0024_003C_003E8__locals5 = new JMEHMFHMOMJ();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onComplete = NBMEINEPCOJ;
		int num = Singleton<EJNANJKMKOA>.Instance.BHGGNDLOJDH() - NGCNOBCMGHH;
		if (num <= 0)
		{
			AKCAJIIBBNA();
			CS_0024_003C_003E8__locals5.onComplete?.Invoke();
			return;
		}
		IAGNFAHLDHD.alpha = 1f;
		AIPAMCICMPG.Rewind();
		AIPAMCICMPG.Play();
		JJDPKNLBKCD.text = HOMJKCMHFCE.OEFJKLGKDEC(399550, num);
		AnimationWatcher.KDDFGHGBFJK(AIPAMCICMPG, () =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.IAGNFAHLDHD.alpha = 0f;
			CS_0024_003C_003E8__locals5.onComplete?.Invoke();
		});
		AKCAJIIBBNA();
	}

	private void BAPLPIKFMKH()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA).onClick = FFIHABJCMFF;
		ButtonEventTriggerListener.GMBACJEEACH(CHKLFFPMOCP).onClick = GHKNIPINBIC;
		ButtonEventTriggerListener.GMBACJEEACH(LAGKGPFEFOO).onClick = KBEEDIGMMID;
		ButtonEventTriggerListener.GMBACJEEACH(DJECNPAMOFH).onClick = IMDKOIEIEFB;
		ButtonEventTriggerListener.GMBACJEEACH(AKHGBNNPLNN).onClick = OLAGLANPLCH;
		ButtonEventTriggerListener.GMBACJEEACH(PJFAAMDLFDF).onClick = FNCOOFAEHFL;
		MLMKNPCIAIB(HEODNAMEOGK.OnGuildWarExploreTask, JJDBDFPEPIM);
		MLMKNPCIAIB(HEODNAMEOGK.OnGuildWarReceiverServerOperation, LONOFFBFNKD);
		MLMKNPCIAIB(HEODNAMEOGK.OnPhaseChanged, MPOFBLKNFJH);
	}

	private void GJNFJPIEIGN(GameObject ILBHDFODPJI)
	{
		DCJPHJMHBLD();
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		OAOHIFPNEOM();
		DAFOENPIIIB();
		NMHAJKJNHDB();
		IJEPHPHOJED.GCOIBHGFMOC();
		FOLGBELGIGO?.MHEEICBDOEE();
		FOLGBELGIGO = null;
		if (OMBEMCGNMFM != null)
		{
			OMBEMCGNMFM.MHEEICBDOEE();
			OMBEMCGNMFM = null;
		}
		if (AHBNEIDEDBO != null)
		{
			AHBNEIDEDBO.MHEEICBDOEE();
			AHBNEIDEDBO = null;
		}
		if (DBMCKGMMEIE != null)
		{
			DBMCKGMMEIE.GCOIBHGFMOC();
			DBMCKGMMEIE = null;
		}
		if (DCOGIEHBMPI != null)
		{
			DCOGIEHBMPI.MHEEICBDOEE();
			CIOFOGEGPPJ.HPHCNHJIOMP(DCOGIEHBMPI.IIOABMACGMK);
		}
		if (JCLNEFIPNPD != null)
		{
			JCLNEFIPNPD.MHEEICBDOEE();
			HABEOJMLMHK.HPHCNHJIOMP(JCLNEFIPNPD.IIOABMACGMK);
		}
		if (HKLCIGNCLPO != null)
		{
			HKLCIGNCLPO.MHEEICBDOEE();
			CLFOLBEOKDJ.HPHCNHJIOMP(HKLCIGNCLPO.IIOABMACGMK);
		}
		if (OKPADBNHDLM != null)
		{
			OKPADBNHDLM.MHEEICBDOEE();
			JJCCAKAJHHF.HPHCNHJIOMP(OKPADBNHDLM.IIOABMACGMK);
		}
		if (GPINFCBNIFA != null)
		{
			GPINFCBNIFA.MHEEICBDOEE();
			GAAJIOEKHJH.HPHCNHJIOMP(GPINFCBNIFA.IIOABMACGMK);
		}
		JJGNIEJLNOC.MHEEICBDOEE();
		if (MBDNMDCALAN != null)
		{
			JHCPONLFFIA.HPHCNHJIOMP(MBDNMDCALAN);
		}
		foreach (KeyValuePair<uint, BCBCGBMKDHJ> item in PNMIPEGMOFO)
		{
			item.Value.MHEEICBDOEE();
			EGJFGFDGBJB(item.Value);
		}
		PNMIPEGMOFO.Clear();
		foreach (KeyValuePair<uint, GCDFNCDKMCI> item2 in PEEDGIANECG)
		{
			item2.Value.MHEEICBDOEE();
			OHPBFMAPILM(item2.Value);
		}
		PEEDGIANECG.Clear();
		Singleton<DJPFBGFCPHG>.Instance.BMDNMBGINNA = false;
		base.FALCDMCOLAO();
	}

	public void LHADEMDLILI()
	{
		OODCMEIJEHB(EFBEMALADAI.GOJBPLKEGLJ());
	}

	public void HDKNIIKNKLA(uint LCOENBNFJBE)
	{
		JKDLNFGCMHA.EAHACGOEBIA = LCOENBNFJBE;
	}

	public void JHILCBDHIOP(uint ENCPFIOCOPG, uint MFMILBNKCPM, Action NBMEINEPCOJ)
	{
		BCBCGBMKDHJ bCBCGBMKDHJ = MGGFPGCCHNP(ENCPFIOCOPG);
		if (bCBCGBMKDHJ != null)
		{
			DBMCKGMMEIE.JHILCBDHIOP(bCBCGBMKDHJ, MFMILBNKCPM, NBMEINEPCOJ);
		}
	}

	public void EHBIPBODEAD(Action JJKNCOLEFOO)
	{
		AIHEOPJGHDO -= JJKNCOLEFOO;
	}

	private void ADLAJLJCGCF(Vector3 OPADFCOKLIM)
	{
		ADLAJLJCGCF(OPADFCOKLIM, Vector2.zero);
	}

	public void GDPPCLOPLCN()
	{
		BLABJBEGELK.ResetTrigger(EKPALGJNNIE);
		BLABJBEGELK.SetTrigger(JFDGPGHLCKL);
		AIDHPPNDHJN.blocksRaycasts = false;
		EDOCHHAEHOD.ResetTrigger(EKPALGJNNIE);
		EDOCHHAEHOD.SetTrigger(JFDGPGHLCKL);
		BKFIGAOEMAI.blocksRaycasts = false;
		KIEPPOHIBNP();
		GMECEHMMHLL.ResetTrigger(EKPALGJNNIE);
		GMECEHMMHLL.SetTrigger(JFDGPGHLCKL);
		EFOKJOPNNBJ.blocksRaycasts = false;
		AJPIHKNNNAH();
		BLNDJHCGJKD();
		NMHAJKJNHDB();
	}

	public void JBKHGNOHEOA(OIHIEBNKGOL MEMLFIGDLIO)
	{
		DCBAMKJJEEC.MGBABOEPEIH(MEMLFIGDLIO);
	}

	public void DOLDLFIEAKI()
	{
		GHHENBDHBIA = null;
		AGFODEIINCN = 0f;
	}

	public GameObject GKNPIOFNMJF(uint ENCPFIOCOPG)
	{
		BCBCGBMKDHJ bCBCGBMKDHJ = MGGFPGCCHNP(ENCPFIOCOPG);
		if (bCBCGBMKDHJ != null)
		{
			return DBMCKGMMEIE.MOHABAKIBLG(bCBCGBMKDHJ);
		}
		return null;
	}

	public void JPFKCAHNJAJ()
	{
		if (HKLCIGNCLPO != null && HKLCIGNCLPO.CPFDFBDLDFF())
		{
			BLNDJHCGJKD();
			return;
		}
		if (MBBAHKBCNBC != null)
		{
			MBBAHKBCNBC();
			MBBAHKBCNBC = null;
		}
		if (HKLCIGNCLPO == null)
		{
			CLFOLBEOKDJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			HKLCIGNCLPO = new BHKHLBBAHFM(CLFOLBEOKDJ.JBJILGPFMHJ());
			HKLCIGNCLPO.KMCCKDIBGFK(EANLGNOHIBE as RectTransform);
		}
		HKLCIGNCLPO.AGHHMENBCAK(IDJOLHPECMD: true);
		HKLCIGNCLPO.FOGKIOPFIAA();
		NJMAAPCCJKP();
		MBBAHKBCNBC = BLNDJHCGJKD;
	}

	public void GEINOOKJCNJ(uint PIIFNEGIGBD)
	{
		if (PNMIPEGMOFO.TryGetValue(PIIFNEGIGBD, out var value))
		{
			PNMIPEGMOFO.Remove(PIIFNEGIGBD);
			if (value.IBAIAMKFJNL != null)
			{
				OMJBKHMJGJF(value.IBAIAMKFJNL);
			}
			value.MHEEICBDOEE();
			EGJFGFDGBJB(value);
			AKCAJIIBBNA();
		}
	}

	public void BCNKPFCLFGN(bool LHAKAMMMCHM)
	{
		CHKLFFPMOCP.interactable = LHAKAMMMCHM;
	}

	public void NCALEDEPOJF(uint MAPBNAFHLBB)
	{
		KDLJIMMNFLA CS_0024_003C_003E8__locals3 = new KDLJIMMNFLA();
		if (GDOOEGPEKME.TryGetValue(MAPBNAFHLBB, out CS_0024_003C_003E8__locals3.item))
		{
			CS_0024_003C_003E8__locals3.item.PJMADMIJDJL(() =>
			{
				UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals3.item.IGPGPFPFPKL().gameObject);
			});
			GDOOEGPEKME.Remove(MAPBNAFHLBB);
		}
		NJJIFINPNME nJJIFINPNME = Singleton<EJNANJKMKOA>.Instance.FKPBLJHONKL(MAPBNAFHLBB);
		KANCDGPDJMG kANCDGPDJMG = KGKIFBJAMGE(nJJIFINPNME);
		kANCDGPDJMG.PKBKGFGNFBL(nJJIFINPNME);
		GDOOEGPEKME.Add(MAPBNAFHLBB, kANCDGPDJMG);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		FOLGBELGIGO = new GAEKIDLCFKF(FNPDKAMDLIJ);
		GPINFCBNIFA = new NNNCBNGBPAI(GAAJIOEKHJH.JBJILGPFMHJ());
		GAAJIOEKHJH.KJKHOEOBEPE(JLDANEKNAAH: true);
		JJGNIEJLNOC = new NAOHPILCKKM(PONDPFHGNMP);
		if (MMCIMBBDCPD.CEGOMBCLFEM is AFGMJNOPPJC jKDLNFGCMHA)
		{
			JKDLNFGCMHA = jKDLNFGCMHA;
		}
		else
		{
			JKDLNFGCMHA = new AFGMJNOPPJC
			{
				EAHACGOEBIA = Singleton<EJNANJKMKOA>.Instance.KDDCPAELHKA()
			};
			HJGPCDGAALJ(JKDLNFGCMHA);
		}
		if (JKDLNFGCMHA.EAHACGOEBIA == 0)
		{
			JKDLNFGCMHA.EAHACGOEBIA = Singleton<EJNANJKMKOA>.Instance.KDDCPAELHKA();
		}
		IJEPHPHOJED = new GMHBLMIOKPD();
		IJEPHPHOJED.LPGHBBNLIFA(this);
		GMDBJDJHCEC();
		DCBAMKJJEEC = new FADHPHOJAKK();
		DCBAMKJJEEC.LPGHBBNLIFA(FKFJMLNACIC);
		DCBAMKJJEEC.HBADCEFODGB(JLHAODNNICJ.Base, KNBKEMMPHDI);
		DCBAMKJJEEC.HBADCEFODGB(JLHAODNNICJ.LineEnemy, FJAJDPHIJKD);
		DCBAMKJJEEC.HBADCEFODGB(JLHAODNNICJ.LinePlayer, FKJJFACCGLD);
		DCBAMKJJEEC.HBADCEFODGB(JLHAODNNICJ.DotEnemy, DLPJHLHHJDO);
		DCBAMKJJEEC.HBADCEFODGB(JLHAODNNICJ.DotPlayer, OGOAPLJFPGC);
		DCBAMKJJEEC.HBADCEFODGB(JLHAODNNICJ.DotRevert, LHDILCNGEHJ);
		DCBAMKJJEEC.HBADCEFODGB(JLHAODNNICJ.Siege, DNBNJACDFPB);
		DCBAMKJJEEC.HBADCEFODGB(JLHAODNNICJ.Hunt, AHCCILIPBGD);
		AHBNEIDEDBO = new MGMDMBEHHNG(JGMNJKLKNPP);
		DBMCKGMMEIE = new PGFEENBHCCP();
		DBMCKGMMEIE.LPGHBBNLIFA(INCEHKIJBEK, OIEMGFCMDEB);
		NCHDOCLDBIP();
		NPHOIGNLLLL();
		GDPPCLOPLCN();
		MAFNLOAODGH();
		ABFDBJEKBEH(Singleton<EJNANJKMKOA>.Instance.GHKDLFOIFMM());
		AKCAJIIBBNA();
		IAGNFAHLDHD.alpha = 0f;
		FHLGHAJPPBH(BBBHHFHPGEK: false);
		AKGIKDFLMIN();
		Vector3 vector = IBHEAHNHIII(JKDLNFGCMHA.EAHACGOEBIA).LNCCMOBJHJA();
		LANCJIDBDEG(vector);
		CAENDNCPFEK(EFBEMALADAI.AEIBPAFDNDG(), vector);
		IJEPHPHOJED.CDDHONHLOCA<NGGJOJGMINI>();
		if (JKDLNFGCMHA.LIDADPMIDBC)
		{
			HELKFDBANBP(new HEBGHBLABPI
			{
				PDPEEFFBCGK = JKDLNFGCMHA.PDPEEFFBCGK
			});
			NKHKMOMMLLE oMHKNCEOJCI = new NKHKMOMMLLE
			{
				CBMGNBJGGFB = Singleton<EJNANJKMKOA>.Instance.NDHCKLMGDFE,
				NIMJCBCPFPD = Singleton<EJNANJKMKOA>.Instance.KPMECCMIGIL
			};
			HELKFDBANBP(oMHKNCEOJCI);
			JKDLNFGCMHA.LIDADPMIDBC = false;
		}
		else
		{
			BNBIBMPHCKD();
		}
		List<NHBONKELLDN> list = Singleton<EJNANJKMKOA>.Instance.GAMCFBJIDCK();
		for (int i = 0; i < list.Count; i++)
		{
			HELKFDBANBP(list.get_Item(i));
		}
		Singleton<DJPFBGFCPHG>.Instance.BMDNMBGINNA = true;
	}

	public void DCJPHJMHBLD()
	{
		if (JCLNEFIPNPD != null && JCLNEFIPNPD.CPFDFBDLDFF())
		{
			AJPIHKNNNAH();
			return;
		}
		if (MBBAHKBCNBC != null)
		{
			MBBAHKBCNBC();
			MBBAHKBCNBC = null;
		}
		if (JCLNEFIPNPD == null)
		{
			HABEOJMLMHK.KJKHOEOBEPE(JLDANEKNAAH: true);
			JCLNEFIPNPD = new KKKCPLEFKLP(HABEOJMLMHK.JBJILGPFMHJ());
			JCLNEFIPNPD.KMCCKDIBGFK(EANLGNOHIBE as RectTransform);
		}
		JCLNEFIPNPD.AGHHMENBCAK(IDJOLHPECMD: true);
		JCLNEFIPNPD.FNMHPFAANNK();
		NJMAAPCCJKP();
		MBBAHKBCNBC = AJPIHKNNNAH;
	}

	public void KDHNHOOKOKL()
	{
		JMFHCEHNLGE.SetTrigger(EKPALGJNNIE);
	}

	private void CGNGIOAKIMA(GCDFNCDKMCI OIAPNLFMIFI)
	{
		INPHGBFBBLC iNPHGBFBBLC = Singleton<EJNANJKMKOA>.Instance.FKNMCKGCBDP(OIAPNLFMIFI.GOEHIEOEGDM);
		AIGFCOBHAFH(IBHEAHNHIII(iNPHGBFBBLC.AEDEGIPMMPG.OMLLHNECHED));
	}

	public BCBCGBMKDHJ MGGFPGCCHNP(uint PIIFNEGIGBD)
	{
		if (PNMIPEGMOFO.TryGetValue(PIIFNEGIGBD, out var value))
		{
			return value;
		}
		return null;
	}

	private void JLIDJNEIEDH()
	{
		for (int i = 0; i < PJKOIFKBDEO.Count; i++)
		{
			KeyCode cLPIBAHMDDP = (KeyCode)(49 + i);
			PJKOIFKBDEO.get_Item(i).PJEPIINLPBJ(i + 1);
			CPABNECANMF(cLPIBAHMDDP, PJKOIFKBDEO.get_Item(i).JMMBMPEOOIA(), JAHJKNABLFO: true);
		}
	}

	private void LONOFFBFNKD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IJEPHPHOJED.CDDHONHLOCA<NGGJOJGMINI>();
	}

	public void ONAGDBAFIAL()
	{
		foreach (KeyValuePair<uint, BCBCGBMKDHJ> item in PNMIPEGMOFO)
		{
			MIBOEHGFMNO(item.Value);
		}
	}

	public void ICALGJAODIE(Action<KANCDGPDJMG> JJKNCOLEFOO)
	{
		HBIEOGMBMGE.JEKAPBCHDAD(JJKNCOLEFOO);
	}

	public void HNKKJMDJKNG()
	{
		if (MBDNMDCALAN != null)
		{
			MBDNMDCALAN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void OAOHIFPNEOM()
	{
		HBIEOGMBMGE.GCOIBHGFMOC();
		AIHEOPJGHDO = null;
	}

	public void BLNDJHCGJKD()
	{
		HKLCIGNCLPO?.AGHHMENBCAK(IDJOLHPECMD: false);
		IPJDELIEOCO();
	}

	public void PJJIMOKCHDC()
	{
		GPINFCBNIFA.IHHACOKBHHE(Singleton<EJNANJKMKOA>.Instance.ILMMMDOBPKP);
	}

	public void MIBOEHGFMNO(BCBCGBMKDHJ LDILMFCJKFP)
	{
		DBMCKGMMEIE.MIBOEHGFMNO(LDILMFCJKFP);
	}

	private void IMDKOIEIEFB(GameObject ILBHDFODPJI)
	{
		ALBEMEBGCDE();
		AIHEOPJGHDO?.Invoke();
	}

	private void NCHDOCLDBIP()
	{
		uint num = Singleton<EJNANJKMKOA>.Instance.IHKLAGGLACB;
		BBFHIFFIFEI dataById = LKPKEOCIFAI.INLNNLNKCOJ.GetDataById(num);
		if (dataById != null)
		{
			if (dataById.FIMBCDBNGEB.Count >= 2)
			{
				uint num2 = dataById.FIMBCDBNGEB[0];
				uint num3 = dataById.FIMBCDBNGEB[1];
				float x = Mathf.Max(LKPKEOCIFAI.KBFJJEPNPOD.OOLODIOKKKN * num2, JIIHPLDMGNN.sizeDelta.x);
				float y = Mathf.Max(LKPKEOCIFAI.KBFJJEPNPOD.OOLODIOKKKN * num3, JIIHPLDMGNN.sizeDelta.y);
				HFGHFMJGDEH.anchorMin = new Vector2(0f, 1f);
				HFGHFMJGDEH.anchorMax = new Vector2(0f, 1f);
				HFGHFMJGDEH.sizeDelta = new Vector2(x, y);
			}
			else
			{
				LoggerHelper.Error($"[GuildWar]地图配置数据map_size字段错误，MapTemplateId：{num}");
			}
		}
		else
		{
			LoggerHelper.Error($"[GuildWar]没有找到地图配置数据，MapTemplateId：{num}");
		}
		List<NJJIFINPNME> list = Singleton<EJNANJKMKOA>.Instance.ODBOLPHDKGD();
		for (int i = 0; i < list.Count; i++)
		{
			NJJIFINPNME nJJIFINPNME = list.get_Item(i);
			KANCDGPDJMG kANCDGPDJMG = KGKIFBJAMGE(nJJIFINPNME);
			if (kANCDGPDJMG != null)
			{
				GDOOEGPEKME.set_Item(nJJIFINPNME.OMLLHNECHED, kANCDGPDJMG);
			}
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		for (int j = 0; j < list.Count; j++)
		{
			NJJIFINPNME nJJIFINPNME2 = list.get_Item(j);
			List<NJJIFINPNME> list2 = nJJIFINPNME2.PHEDMMFMNBP();
			for (int k = 0; k < list2.Count; k++)
			{
				uint num4 = list2.get_Item(k).OMLLHNECHED;
				if (!hashSet.Contains(num4))
				{
					ADNGOCHMMCL(JLHAODNNICJ.Base).PKBKGFGNFBL(this, nJJIFINPNME2.OMLLHNECHED, num4, EOLEMADNBFN: false);
				}
			}
			hashSet.Add(nJJIFINPNME2.OMLLHNECHED);
		}
	}

	public void NJMAAPCCJKP()
	{
		HIJENOKCMKD.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private Vector3 NLFFAMACKFA(Vector3 GJJFBIJAIKD)
	{
		RectTransform hFGHFMJGDEH = HFGHFMJGDEH;
		RectTransform rectTransform = AIHMAFDJJCA.viewport ?? JIIHPLDMGNN;
		Vector2 vector = new Vector2(hFGHFMJGDEH.rect.width * hFGHFMJGDEH.localScale.x, hFGHFMJGDEH.rect.height * hFGHFMJGDEH.localScale.y);
		Vector2 size = rectTransform.rect.size;
		Vector2 vector2 = Vector2.Min(Vector2.zero, size - vector) * 0.5f;
		Vector2 vector3 = Vector2.Max(Vector2.zero, vector - size) * 0.5f;
		Vector3 result = GJJFBIJAIKD;
		result.x = Mathf.Clamp(GJJFBIJAIKD.x, vector2.x, vector3.x);
		result.y = Mathf.Clamp(GJJFBIJAIKD.y, vector2.y, vector3.y);
		return result;
	}

	public void MCPJGDJMDHM(uint AOOILNFMBNF)
	{
		if (PEEDGIANECG.TryGetValue(AOOILNFMBNF, out var value))
		{
			PEEDGIANECG.Remove(AOOILNFMBNF);
			value.MHEEICBDOEE();
			OHPBFMAPILM(value);
		}
	}

	public void GMDBJDJHCEC()
	{
		IJEPHPHOJED.OBOONDNMPED<FNFMOKLGPPC>();
	}

	public OIHIEBNKGOL ADNGOCHMMCL(JLHAODNNICJ GGADMAHAOFC)
	{
		return DCBAMKJJEEC.GMBACJEEACH(GGADMAHAOFC);
	}

	private void AKGIKDFLMIN()
	{
		switch (Singleton<EJNANJKMKOA>.Instance.HCECBOKCIDP())
		{
		case 1:
			DebugCenter.Instance.MLOELOEPCIB((float)LKPKEOCIFAI.KBFJJEPNPOD.NOMACOBMNKF);
			MPKHMNGHAMF.KJKHOEOBEPE(JLDANEKNAAH: false);
			ILBPGFCMMND.KJKHOEOBEPE(JLDANEKNAAH: true);
			JLOPHEHHINB.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case 2:
			DebugCenter.Instance.MLOELOEPCIB((float)LKPKEOCIFAI.KBFJJEPNPOD.OMGOHONEPPF);
			MPKHMNGHAMF.KJKHOEOBEPE(JLDANEKNAAH: false);
			ILBPGFCMMND.KJKHOEOBEPE(JLDANEKNAAH: false);
			JLOPHEHHINB.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		default:
			DebugCenter.Instance.MLOELOEPCIB(1f);
			MPKHMNGHAMF.KJKHOEOBEPE(JLDANEKNAAH: true);
			ILBPGFCMMND.KJKHOEOBEPE(JLDANEKNAAH: false);
			JLOPHEHHINB.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		}
	}

	public void NBFJCGPCKDD()
	{
		foreach (KeyValuePair<uint, GCDFNCDKMCI> item in PEEDGIANECG)
		{
			item.Value.IIIIPJNMAKA();
		}
	}

	private void DILOODLPCGD(INPHGBFBBLC MHOMGIADNBB)
	{
		GCDFNCDKMCI gCDFNCDKMCI = null;
		if (PEEDGIANECG.TryGetValue(MHOMGIADNBB.EEKPIJAHOFK, out var value))
		{
			gCDFNCDKMCI = value;
		}
		else
		{
			gCDFNCDKMCI = GLHLLBJMEJA();
			PEEDGIANECG.set_Item(MHOMGIADNBB.EEKPIJAHOFK, gCDFNCDKMCI);
			gCDFNCDKMCI.CMMNJGFPGFI(CGNGIOAKIMA);
		}
		gCDFNCDKMCI.FJCBEKEDNED(MHOMGIADNBB);
		KANCDGPDJMG kANCDGPDJMG = IBHEAHNHIII(MHOMGIADNBB.AEDEGIPMMPG.OMLLHNECHED);
		if (kANCDGPDJMG != null)
		{
			gCDFNCDKMCI.IKFEKJOELCN(kANCDGPDJMG.LNCCMOBJHJA());
		}
	}

	public void NFIBJMAELCK(CCJAEMGKDCL.HPOKIPBCJME OGJOFFJOEAO)
	{
		JJGNIEJLNOC.AGHHMENBCAK(IDJOLHPECMD: true);
		JJGNIEJLNOC.NFIBJMAELCK(OGJOFFJOEAO);
	}

	public void BNBIBMPHCKD()
	{
		BLABJBEGELK.KJKHOEOBEPE(JLDANEKNAAH: true);
		BLABJBEGELK.SetTrigger(EKPALGJNNIE);
		BLABJBEGELK.ResetTrigger(JFDGPGHLCKL);
		AIDHPPNDHJN.blocksRaycasts = true;
		EDOCHHAEHOD.KJKHOEOBEPE(JLDANEKNAAH: true);
		EDOCHHAEHOD.SetTrigger(EKPALGJNNIE);
		EDOCHHAEHOD.ResetTrigger(JFDGPGHLCKL);
		BKFIGAOEMAI.blocksRaycasts = true;
		KCGKHFJEFCM();
		GMECEHMMHLL.SetTrigger(EKPALGJNNIE);
		GMECEHMMHLL.ResetTrigger(JFDGPGHLCKL);
		EFOKJOPNNBJ.blocksRaycasts = true;
		JLIDJNEIEDH();
	}

	public void HAEEMGGJGNI(uint CHMPLFFAEPM)
	{
		IJEPHPHOJED.OBOONDNMPED<ANLNLINBCNO, uint>(CHMPLFFAEPM);
	}

	private void NPHOIGNLLLL()
	{
		DKMBCKOMMGA = new BMKBDDHOLMM(LAHJBBGMINK.JBJILGPFMHJ());
		DKMBCKOMMGA.PBLICEMOLNP();
		DKMBCKOMMGA.CMMNJGFPGFI(JDJAIMGJGMM);
		DCOGIEHBMPI = new OPEBGKFNJBD(CIOFOGEGPPJ.JBJILGPFMHJ());
		DCOGIEHBMPI.OJJAKDOPEPB(GJNFJPIEIGN);
		DCOGIEHBMPI.CPGGKMDJNFL(LHMMDMJLFEM);
		DCOGIEHBMPI.MJBBNBBGMEE(JEDAGHPFMED);
		DCOGIEHBMPI.NNIIFNMMCPA(Singleton<EJNANJKMKOA>.Instance.HLLHOKIEBIL());
	}

	private void CAENDNCPFEK(float NFAKDAMLPFE, Vector3 BBFNGFLLDGM)
	{
		float x = HFGHFMJGDEH.localScale.x;
		Vector3 localPosition = HFGHFMJGDEH.localPosition;
		HFGHFMJGDEH.localScale = new Vector3(NFAKDAMLPFE, NFAKDAMLPFE, 1f);
		Vector3 vector = BBFNGFLLDGM * (x - NFAKDAMLPFE);
		Vector3 gJJFBIJAIKD = localPosition + vector;
		HFGHFMJGDEH.localPosition = NLFFAMACKFA(gJJFBIJAIKD);
	}

	public ScrollListChild DADFCFCLDFB()
	{
		return GCHFHELHJDB;
	}

	public void HKJFKIMDFAN(uint ENCPFIOCOPG, uint MFMILBNKCPM, Action NBMEINEPCOJ)
	{
		BCBCGBMKDHJ bCBCGBMKDHJ = MGGFPGCCHNP(ENCPFIOCOPG);
		if (bCBCGBMKDHJ != null)
		{
			DBMCKGMMEIE.HKJFKIMDFAN(bCBCGBMKDHJ, MFMILBNKCPM, NBMEINEPCOJ);
		}
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void NHJIGMDBPAJ(BCBCGBMKDHJ OIAPNLFMIFI)
	{
		MIJGPIOECCC mIJGPIOECCC = Singleton<EJNANJKMKOA>.Instance.MKFFJFGCEEI(OIAPNLFMIFI.LAAEEFGDILH);
		AIGFCOBHAFH(IBHEAHNHIII(mIJGPIOECCC.AEDEGIPMMPG.OMLLHNECHED));
	}

	public void NBCFAMHFJIK()
	{
		DBMCKGMMEIE.NBCFAMHFJIK();
	}

	private void ADLAJLJCGCF(Transform FIGAFLKPCJA, Vector2 MKEMAJFGGCH)
	{
		if (!(GHHENBDHBIA != null))
		{
			Vector3 oPADFCOKLIM = HFGHFMJGDEH.InverseTransformPoint(FIGAFLKPCJA.position);
			ADLAJLJCGCF(oPADFCOKLIM, MKEMAJFGGCH);
		}
	}

	private void GIJKHKOKNJF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = null;
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA).onClick = null;
		ButtonEventTriggerListener.GMBACJEEACH(CHKLFFPMOCP).onClick = null;
		ButtonEventTriggerListener.GMBACJEEACH(CDOFAFGOJMG).onClick = null;
		ButtonEventTriggerListener.GMBACJEEACH(LAGKGPFEFOO).onClick = null;
		ButtonEventTriggerListener.GMBACJEEACH(DJECNPAMOFH).onClick = null;
		ButtonEventTriggerListener.GMBACJEEACH(AKHGBNNPLNN).onClick = null;
		ButtonEventTriggerListener.GMBACJEEACH(PJFAAMDLFDF).onClick = null;
	}

	private void ADLAJLJCGCF(Vector3 OPADFCOKLIM, Vector2 MKEMAJFGGCH)
	{
		if (!(GHHENBDHBIA != null))
		{
			AIHMAFDJJCA.StopMovement();
			Vector3 localPosition = HFGHFMJGDEH.localPosition;
			JEKAELJGJFH = -OPADFCOKLIM;
			JEKAELJGJFH.x += MKEMAJFGGCH.x;
			JEKAELJGJFH.y += MKEMAJFGGCH.y;
			float sqrMagnitude = (JEKAELJGJFH - localPosition).sqrMagnitude;
			if (sqrMagnitude <= 160000f)
			{
				MOCLEMCBONI = (1f - sqrMagnitude / 160000f) * GPONJPDEOPI;
			}
			else
			{
				MOCLEMCBONI = GPONJPDEOPI;
			}
			AGFODEIINCN = 0f;
			KBMGBICLOJA = true;
		}
	}

	public void BDOCBDBCAGF(Action<KANCDGPDJMG> JJKNCOLEFOO)
	{
		HBIEOGMBMGE.PHJCPMLFECH(JJKNCOLEFOO);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		float deltaTime = Time.deltaTime;
		CBJEOLOAAKJ();
		if (GJNECFDGJEG)
		{
			KPEJIOKEBEC(deltaTime);
		}
		if (GHHENBDHBIA != null)
		{
			FFJFEBNDMOP(deltaTime);
		}
		else
		{
			OFICOALINCL(deltaTime);
		}
		IJEPHPHOJED.Update(deltaTime);
	}

	public void JKMGEALPOCI()
	{
		OKPADBNHDLM?.AGHHMENBCAK(IDJOLHPECMD: false);
		IPJDELIEOCO();
	}

	private void KPEJIOKEBEC(float PHLIBECGKMO)
	{
		if (GJNECFDGJEG)
		{
			PIJMBAAINBJ += PHLIBECGKMO;
			Vector3 localPosition = HFGHFMJGDEH.localPosition;
			Vector3 bBFNGFLLDGM = new Vector3(0f - localPosition.x, 0f - localPosition.y, localPosition.z);
			if (PIJMBAAINBJ >= GPONJPDEOPI)
			{
				CAENDNCPFEK(DOHMNDJIMNF, bBFNGFLLDGM);
				GJNECFDGJEG = false;
			}
			else
			{
				float t = Mathf.SmoothStep(0f, 1f, PIJMBAAINBJ / GPONJPDEOPI);
				float nFAKDAMLPFE = Mathf.Lerp(HFGHFMJGDEH.localScale.x, DOHMNDJIMNF, t);
				CAENDNCPFEK(nFAKDAMLPFE, bBFNGFLLDGM);
			}
		}
	}

	private BMKBDDHOLMM FLPPKHDPDHP(MIJGPIOECCC JOJJKCOPHBP)
	{
		BMKBDDHOLMM bMKBDDHOLMM = new BMKBDDHOLMM(LAHJBBGMINK.JBJILGPFMHJ());
		bMKBDDHOLMM.AGHHMENBCAK(IDJOLHPECMD: true);
		DKMBCKOMMGA.IIOABMACGMK.SetAsLastSibling();
		AKCAJIIBBNA();
		PJKOIFKBDEO.Add(bMKBDDHOLMM);
		bMKBDDHOLMM.PJEPIINLPBJ(PJKOIFKBDEO.Count);
		CPABNECANMF((KeyCode)(49 + PJKOIFKBDEO.Count - 1), bMKBDDHOLMM.JMMBMPEOOIA(), JAHJKNABLFO: true);
		return bMKBDDHOLMM;
	}

	public KANCDGPDJMG IBHEAHNHIII(uint MAPBNAFHLBB)
	{
		if (GDOOEGPEKME.TryGetValue(MAPBNAFHLBB, out var value))
		{
			return value;
		}
		return null;
	}

	private void EGJFGFDGBJB(BCBCGBMKDHJ LHNLBNABPBD)
	{
		CEMHKDBLFFC.HPHCNHJIOMP(LHNLBNABPBD.COEFCDLBMPD.IIOABMACGMK);
		ODJMJKKGNFM.HPHCNHJIOMP(LHNLBNABPBD.NEHLDLJHECF.IIOABMACGMK);
		GJLCFBBKKJN.HPHCNHJIOMP(LHNLBNABPBD.CNKAFJDLEDC.IIOABMACGMK);
	}

	public void OENCANLENMN(NJJIFINPNME PDMLMHIKFIE)
	{
		IJEPHPHOJED.OBOONDNMPED<NEGKOJICEIF, NJJIFINPNME>(PDMLMHIKFIE);
	}

	private void JDJAIMGJGMM(BMKBDDHOLMM OIAIHPHBIIB)
	{
		GMDBJDJHCEC();
		bool flag = false;
		Vector3 vector = AKCIBFHMNGD();
		uint num = 0u;
		float num2 = 0f;
		foreach (KeyValuePair<uint, KANCDGPDJMG> item in GDOOEGPEKME)
		{
			KANCDGPDJMG value = item.Value;
			if ((value.MDBGKGEPCJF == 30 || value.MDBGKGEPCJF == 31 || value.MDBGKGEPCJF == 32) && value.HPJOBPOEPMB.DBDHBLGKOII == null && value.HPJOBPOEPMB.MDCLOOEMMDH == null && value.HPJOBPOEPMB.JCMDCMCCMAA == POCDCOEICMC.PlayerSide)
			{
				if (value is GBILFLGEBFI gBILFLGEBFI)
				{
					gBILFLGEBFI.OHDALNNABIF();
				}
				else if (value is HCCDGKFNGKD hCCDGKFNGKD)
				{
					hCCDGKFNGKD.OHDALNNABIF();
				}
				flag = true;
				float num3 = Vector3.SqrMagnitude(value.LNCCMOBJHJA() - vector);
				if (num == 0 || num3 < num2)
				{
					num = value.MAPBNAFHLBB;
					num2 = num3;
				}
			}
		}
		if (flag)
		{
			MEOKELBDCLP(num);
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(399406));
		}
	}

	public void BCPHLBJMDGK(bool HBNHOEKHIOH)
	{
		if (HBNHOEKHIOH)
		{
			ALBEMEBGCDE();
		}
		BGFPAPAHCNF = HBNHOEKHIOH;
	}

	public void DJJMMNJIJLF()
	{
		if (OKPADBNHDLM != null && OKPADBNHDLM.CPFDFBDLDFF())
		{
			JKMGEALPOCI();
			return;
		}
		if (MBBAHKBCNBC != null)
		{
			MBBAHKBCNBC();
			MBBAHKBCNBC = null;
		}
		if (OKPADBNHDLM == null)
		{
			JJCCAKAJHHF.KJKHOEOBEPE(JLDANEKNAAH: true);
			OKPADBNHDLM = new DMOINMEOJHC(JJCCAKAJHHF.JBJILGPFMHJ());
			OKPADBNHDLM.LPGHBBNLIFA(Singleton<EJNANJKMKOA>.Instance.IFAGJBMDIEC);
			OKPADBNHDLM.KMCCKDIBGFK(EANLGNOHIBE as RectTransform);
		}
		OKPADBNHDLM.AGHHMENBCAK(IDJOLHPECMD: true);
		OKPADBNHDLM.BGDEGEFKNLC(EFBEMALADAI.PPLMNKKBOBJ(Singleton<EJNANJKMKOA>.Instance.IFAGJBMDIEC, Singleton<EJNANJKMKOA>.Instance.GGNALMEANDN()));
		NJMAAPCCJKP();
		MBBAHKBCNBC = JKMGEALPOCI;
	}

	public void DILOODLPCGD(uint AOOILNFMBNF)
	{
		INPHGBFBBLC mHOMGIADNBB = Singleton<EJNANJKMKOA>.Instance.FKNMCKGCBDP(AOOILNFMBNF);
		DILOODLPCGD(mHOMGIADNBB);
	}

	public Transform ABFKCFLIHIC()
	{
		return DMNGLJJDCKA;
	}

	private void NMHAJKJNHDB()
	{
		for (int i = 0; i < PJKOIFKBDEO.Count; i++)
		{
			KeyCode cLPIBAHMDDP = (KeyCode)(49 + i);
			HBOFFMCBFLO(cLPIBAHMDDP);
		}
	}

	private void HAPIOODKPPP(BMKBDDHOLMM OIAPNLFMIFI)
	{
		ICNMKMECJGP(OIAPNLFMIFI.NLCNMFGLMJJ, GBNDFPALCPA: true);
	}

	public GCDFNCDKMCI DIAGAOKBDGE(uint AOOILNFMBNF)
	{
		if (PEEDGIANECG.TryGetValue(AOOILNFMBNF, out var value))
		{
			return value;
		}
		return null;
	}

	public void MEOKELBDCLP(uint MAPBNAFHLBB)
	{
		if (!(GHHENBDHBIA != null))
		{
			KANCDGPDJMG kANCDGPDJMG = IBHEAHNHIII(MAPBNAFHLBB);
			if (kANCDGPDJMG != null)
			{
				ADLAJLJCGCF(kANCDGPDJMG.IGPGPFPFPKL());
			}
		}
	}

	[CompilerGenerated]
	private void JOLOHFPMPCM(bool DMABCFMOFHP)
	{
		if (DMABCFMOFHP)
		{
			PIDNEJELMIE();
		}
	}

	public void FAOPJNDBDKB(Vector3 OPADFCOKLIM)
	{
		if (MBDNMDCALAN == null)
		{
			MBDNMDCALAN = JHCPONLFFIA.JBJILGPFMHJ();
		}
		MBDNMDCALAN.KJKHOEOBEPE(JLDANEKNAAH: true);
		MBDNMDCALAN.localPosition = OPADFCOKLIM;
	}

	public void HJCEAIFILPC(uint CBMGNBJGGFB)
	{
		Debug.Log($"[GuildWar]CurrentRound: {CBMGNBJGGFB}");
		uint num = Singleton<EJNANJKMKOA>.Instance.NMJBFOPACDB();
		string text = HOMJKCMHFCE.OEFJKLGKDEC(399363, CBMGNBJGGFB, num);
		GDDDOBKPMLH.text = text;
	}

	public void BDBNIAAMMHC(int LNMBPJHDCHD)
	{
		if (LNMBPJHDCHD > 0)
		{
			GLPNIMLLMMO.KJKHOEOBEPE(JLDANEKNAAH: true);
			ALFJOJIBGBO.text = LNMBPJHDCHD.ToString();
			AnimatorWatcher.KDDFGHGBFJK(JCFLMDJFIKD, () =>
			{
				GLPNIMLLMMO.KJKHOEOBEPE(JLDANEKNAAH: false);
			});
		}
	}

	private void FFJFEBNDMOP(float PHLIBECGKMO)
	{
		if (!(GHHENBDHBIA == null))
		{
			if (AGFODEIINCN < MOCLEMCBONI)
			{
				AGFODEIINCN += PHLIBECGKMO;
			}
			Vector3 vector = EDOGGLLBNCF.InverseTransformPoint(GHHENBDHBIA.position);
			Vector3 localPosition = HFGHFMJGDEH.localPosition;
			Vector3 gJJFBIJAIKD = localPosition - vector;
			Vector3 b = NLFFAMACKFA(gJJFBIJAIKD);
			float value = Mathf.SmoothStep(0f, 1f, AGFODEIINCN / GPONJPDEOPI);
			value = Mathf.Clamp01(value);
			HFGHFMJGDEH.localPosition = Vector3.Lerp(localPosition, b, value);
		}
	}

	public void ELEMJDFHNJH(string FGEANDDHBBM, uint MGGAMAAKFEI)
	{
		JJGNIEJLNOC.AGHHMENBCAK(IDJOLHPECMD: true);
		JJGNIEJLNOC.KJEKJJDGNIK(FGEANDDHBBM, MGGAMAAKFEI);
	}

	private void JNLBMGDHLBG(GMKIIEDDCNG AJFGAPHKLFN)
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, BCBCGBMKDHJ> item in PNMIPEGMOFO)
		{
			MIJGPIOECCC mIJGPIOECCC = AJFGAPHKLFN.MKFFJFGCEEI(item.Key);
			if (mIJGPIOECCC == null || !mIJGPIOECCC.IGIGMFBACPM)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			GEINOOKJCNJ(list.get_Item(i));
		}
		foreach (MIJGPIOECCC item2 in Singleton<EJNANJKMKOA>.Instance.IFEDFCMOFHF(PIFHAPLJKHM: true))
		{
			LPBAHIEMLIH(item2.EEKPIJAHOFK);
		}
		AKCAJIIBBNA();
	}

	public BCBCGBMKDHJ KHMHDPBALNF(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= PJKOIFKBDEO.Count)
		{
			return null;
		}
		return MGGFPGCCHNP(PJKOIFKBDEO.get_Item(JFDBEBMJNEE).NLCNMFGLMJJ);
	}

	public void NIKEHAHKJJF(Vector3 AIKBEILBMJH)
	{
		ADLAJLJCGCF(AIKBEILBMJH);
	}

	public void AKGHLPBLAIO(INPHGBFBBLC DOJBJCHKODM)
	{
		IJEPHPHOJED.CDDHONHLOCA<KNFBHDCGBDB, INPHGBFBBLC>(DOJBJCHKODM);
	}

	[CompilerGenerated]
	private void BMLONHHALOP()
	{
		GLPNIMLLMMO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void ALPIKGFBEFN(uint ENCPFIOCOPG)
	{
		BCBCGBMKDHJ bCBCGBMKDHJ = MGGFPGCCHNP(ENCPFIOCOPG);
		if (bCBCGBMKDHJ != null)
		{
			DBMCKGMMEIE.EIHCNKILOPO(bCBCGBMKDHJ);
		}
	}

	public void FKMLKKMLBEG(Action JJKNCOLEFOO)
	{
		AIHEOPJGHDO += JJKNCOLEFOO;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarPauseDialog);
	}

	public GNMONKGLIFA CAHMMIIADEC()
	{
		if (OMBEMCGNMFM == null)
		{
			OMBEMCGNMFM = new GNMONKGLIFA(KAPNGJHEDHF);
		}
		return OMBEMCGNMFM;
	}

	private BCBCGBMKDHJ ECEBHKGDOIP()
	{
		BCBCGBMKDHJ bCBCGBMKDHJ = new BCBCGBMKDHJ();
		bCBCGBMKDHJ.COEFCDLBMPD = new KGIBAKKPCJC(CEMHKDBLFFC.JBJILGPFMHJ());
		bCBCGBMKDHJ.NEHLDLJHECF = new EFANAJANOIC(ODJMJKKGNFM.JBJILGPFMHJ());
		bCBCGBMKDHJ.CNKAFJDLEDC = new OJJLAKFLIDI(GJLCFBBKKJN.JBJILGPFMHJ());
		bCBCGBMKDHJ.LPGHBBNLIFA();
		return bCBCGBMKDHJ;
	}

	private void FNCOOFAEHFL(GameObject ILBHDFODPJI)
	{
		int num = Singleton<EJNANJKMKOA>.Instance.HCECBOKCIDP();
		num++;
		if (num > 2)
		{
			num = 0;
		}
		Singleton<EJNANJKMKOA>.Instance.HLCLEDHKLLB(num);
		AKGIKDFLMIN();
	}

	public void ILANEEDBIGJ(DAKLLGEBHFK.GKKDBGALHPE OGJOFFJOEAO)
	{
		JJGNIEJLNOC.AGHHMENBCAK(IDJOLHPECMD: true);
		JJGNIEJLNOC.ILANEEDBIGJ(OGJOFFJOEAO);
	}

	public void LANCJIDBDEG(Transform PHNHENOECNH)
	{
		LANCJIDBDEG(HFGHFMJGDEH.InverseTransformPoint(PHNHENOECNH.position));
	}

	public void KIEPPOHIBNP()
	{
		IHPHGBKLCGK.ResetTrigger(EKPALGJNNIE);
		IHPHGBKLCGK.SetTrigger(JFDGPGHLCKL);
		OOHDEABNOGG.blocksRaycasts = false;
	}

	public void CJIJJHBHGIJ(uint MAPBNAFHLBB)
	{
		KANCDGPDJMG kANCDGPDJMG = IBHEAHNHIII(MAPBNAFHLBB);
		if (kANCDGPDJMG != null)
		{
			AIGFCOBHAFH(kANCDGPDJMG);
		}
	}

	public void FHMJNIHAJLC(uint ENCPFIOCOPG, Action NBMEINEPCOJ)
	{
		BCBCGBMKDHJ bCBCGBMKDHJ = MGGFPGCCHNP(ENCPFIOCOPG);
		if (bCBCGBMKDHJ != null)
		{
			DBMCKGMMEIE.OLJFCBBLBIP(bCBCGBMKDHJ, NBMEINEPCOJ);
		}
	}

	private void MPOFBLKNFJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GGCJNLGIJMO gGCJNLGIJMO = Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK();
		if (gGCJNLGIJMO != null && gGCJNLGIJMO.BJIPADJCAAE == 2)
		{
			return;
		}
		MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(399476), (object NAPOICNDPCB) =>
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
		});
	}

	private void ADLAJLJCGCF(Transform FIGAFLKPCJA)
	{
		if (!(GHHENBDHBIA != null))
		{
			Vector3 oPADFCOKLIM = HFGHFMJGDEH.InverseTransformPoint(FIGAFLKPCJA.position);
			ADLAJLJCGCF(oPADFCOKLIM);
		}
	}

	public void LINBAHCLCLD(bool POAAELKFHKN)
	{
		JABKLLAOPLI.KJKHOEOBEPE(POAAELKFHKN);
		if (POAAELKFHKN)
		{
			NMHAJKJNHDB();
		}
		else
		{
			JLIDJNEIEDH();
		}
	}

	public void CBCPFKFCCGJ(int INBEPFFJIJG, bool CDEEPBAMJLD = false)
	{
		DCOGIEHBMPI.LCAJPHIDEHO(INBEPFFJIJG, CDEEPBAMJLD);
	}

	private void IEJMDLNGNAA(KANCDGPDJMG OIAPNLFMIFI)
	{
		if (FHCNCMJKFCG != OIAPNLFMIFI.MAPBNAFHLBB)
		{
			ALBEMEBGCDE();
			FHCNCMJKFCG = OIAPNLFMIFI.MAPBNAFHLBB;
			OIAPNLFMIFI.OCJHPGDFPFE(BBIDFCCAKMM: true);
			EBJPFMHKLIH(OIAPNLFMIFI.MAPBNAFHLBB);
			if (KOLCNMDKKPB == null)
			{
				KOLCNMDKKPB = LMAHEKEDLCE.JBJILGPFMHJ() as RectTransform;
			}
			KOLCNMDKKPB.KJKHOEOBEPE(JLDANEKNAAH: true);
			RectTransform rectTransform = OIAPNLFMIFI.IGPGPFPFPKL() as RectTransform;
			KOLCNMDKKPB.localScale = rectTransform.localScale;
			KOLCNMDKKPB.anchoredPosition = rectTransform.anchoredPosition;
			KOLCNMDKKPB.sizeDelta = rectTransform.sizeDelta;
			if (!BGFPAPAHCNF)
			{
				DBMCKGMMEIE.FPEBFMPDEGP(OIAPNLFMIFI);
			}
		}
	}

	public void HELKFDBANBP(NHBONKELLDN OMHKNCEOJCI)
	{
		if (!NCIIEPGNGMK())
		{
			IJEPHPHOJED.CDDHONHLOCA<NGGJOJGMINI>();
		}
		if (IJEPHPHOJED.CFDOAINLGKB<NGGJOJGMINI>(out var DCNCKLOKFJM))
		{
			DCNCKLOKFJM.HELKFDBANBP(OMHKNCEOJCI);
		}
	}

	public void ENDMCMEANHI(MIJGPIOECCC IONAIAOHHCM)
	{
		IJEPHPHOJED.OBOONDNMPED<FDDLPDDKAMB, MIJGPIOECCC>(IONAIAOHHCM);
	}

	public void MEOKELBDCLP(uint MAPBNAFHLBB, Vector2 MKEMAJFGGCH)
	{
		if (!(GHHENBDHBIA != null))
		{
			KANCDGPDJMG kANCDGPDJMG = IBHEAHNHIII(MAPBNAFHLBB);
			if (kANCDGPDJMG != null)
			{
				ADLAJLJCGCF(kANCDGPDJMG.IGPGPFPFPKL(), MKEMAJFGGCH);
			}
		}
	}

	public void AIJCKPBJOCH()
	{
		IJEPHPHOJED.LABAFKHCGAB<KNFBHDCGBDB>();
	}

	public void LANCJIDBDEG(Vector3 AIKBEILBMJH)
	{
		AIHMAFDJJCA.StopMovement();
		Vector3 localPosition = NLFFAMACKFA(-AIKBEILBMJH);
		HFGHFMJGDEH.localPosition = localPosition;
	}

	public void CNMHNBDNGDJ()
	{
		OODCMEIJEHB(EFBEMALADAI.CFAPFCNCOIF());
	}

	public void IPJDELIEOCO()
	{
		MBBAHKBCNBC = null;
		HIJENOKCMKD.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public bool CFDOAINLGKB<T>(out T DCNCKLOKFJM) where T : KNHNGACMKLL
	{
		return IJEPHPHOJED.CFDOAINLGKB<T>(out DCNCKLOKFJM);
	}

	public Transform EACIICJPDBC()
	{
		return ENCFGEFABEC.JBJILGPFMHJ();
	}

	public void ABFDBJEKBEH(PMMFAIINCKA DMLAAAJAFLL)
	{
		GDMKBIIFGBM(DMLAAAJAFLL.PEBAKJLPLMN);
		JNLBMGDHLBG(DMLAAAJAFLL.PEBAKJLPLMN);
		DCOHIKHDPLF(DMLAAAJAFLL.PEBAKJLPLMN);
		BJFMANJLLFO();
		HJCEAIFILPC(Singleton<EJNANJKMKOA>.Instance.NDHCKLMGDFE);
		GPINFCBNIFA.IHHACOKBHHE(Singleton<EJNANJKMKOA>.Instance.ILMMMDOBPKP);
		DCOGIEHBMPI.LDGGCLIKJKL(Singleton<EJNANJKMKOA>.Instance.GGNALMEANDN());
		DCOGIEHBMPI.LCAJPHIDEHO(Singleton<EJNANJKMKOA>.Instance.BFMJGHDGEJI());
		BCNKPFCLFGN(Singleton<EJNANJKMKOA>.Instance.KPMECCMIGIL);
	}

	private void GHKNIPINBIC(GameObject PJIBLJBPEAO)
	{
		if (Singleton<EJNANJKMKOA>.Instance.CHDPHAJMCPC() != 0)
		{
			MessageBox.DAMHDGAOLMP(HOMJKCMHFCE.OEFJKLGKDEC(399383), HOMJKCMHFCE.OEFJKLGKDEC(399381), null, (object o) =>
			{
				Singleton<EJNANJKMKOA>.Instance.FHDNALDCNCB();
			}, (object o) =>
			{
			}, KOOODOBOGBA.OFPKOLFGBEM.Default);
		}
		else
		{
			Singleton<EJNANJKMKOA>.Instance.FHDNALDCNCB();
		}
	}

	public void AJPIHKNNNAH()
	{
		JCLNEFIPNPD?.AGHHMENBCAK(IDJOLHPECMD: false);
		IPJDELIEOCO();
	}

	public void EBJPFMHKLIH(uint MAPBNAFHLBB)
	{
		if (!BGFPAPAHCNF)
		{
			FOLGBELGIGO.AGHHMENBCAK(IDJOLHPECMD: true);
			FOLGBELGIGO.KIPMHONDGFA(MAPBNAFHLBB);
		}
	}

	public void GBCHPHCJGMO(BCBCGBMKDHJ LDILMFCJKFP)
	{
		DBMCKGMMEIE.GBCHPHCJGMO(LDILMFCJKFP);
	}

	[CompilerGenerated]
	private void IKCGALGBIHI(object NAPOICNDPCB)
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

	public RectTransform KMJMDECOBOA()
	{
		return JFBAEHHPBOH;
	}

	private void DCOHIKHDPLF(GMKIIEDDCNG AJFGAPHKLFN)
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, GCDFNCDKMCI> item in PEEDGIANECG)
		{
			INPHGBFBBLC iNPHGBFBBLC = AJFGAPHKLFN.BCAMEMFLENF(item.Key);
			if (iNPHGBFBBLC == null || !iNPHGBFBBLC.IGIGMFBACPM)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			MCPJGDJMDHM(list.get_Item(i));
		}
		foreach (INPHGBFBBLC item2 in AJFGAPHKLFN.NEEBBDDAGLN())
		{
			if (item2.IGIGMFBACPM)
			{
				DILOODLPCGD(item2);
			}
		}
	}

	public void ALBEMEBGCDE()
	{
		if (FHCNCMJKFCG != 0)
		{
			KANCDGPDJMG kANCDGPDJMG = IBHEAHNHIII(FHCNCMJKFCG);
			kANCDGPDJMG.OCJHPGDFPFE(BBIDFCCAKMM: false);
			FHCNCMJKFCG = 0u;
			FOLGBELGIGO.AGHHMENBCAK(IDJOLHPECMD: false);
			KOLCNMDKKPB.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (!BGFPAPAHCNF)
			{
				DBMCKGMMEIE.CBAFEACHABK(kANCDGPDJMG);
			}
		}
	}

	public void FCGEFLHFKGN(uint ENCPFIOCOPG, uint MFMILBNKCPM, Action NBMEINEPCOJ)
	{
		BCBCGBMKDHJ bCBCGBMKDHJ = MGGFPGCCHNP(ENCPFIOCOPG);
		if (bCBCGBMKDHJ != null)
		{
			DBMCKGMMEIE.FCGEFLHFKGN(bCBCGBMKDHJ, MFMILBNKCPM, NBMEINEPCOJ);
		}
	}

	private void AIGFCOBHAFH(KANCDGPDJMG OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			Debug.Log($"点击了地图点位：{OIAPNLFMIFI.MAPBNAFHLBB}");
			IEJMDLNGNAA(OIAPNLFMIFI);
			HBIEOGMBMGE?.HEKHPDNAFMB(OIAPNLFMIFI);
		}
	}

	public void LNMOJFAMHPK(uint CHMPLFFAEPM)
	{
		IJEPHPHOJED.OBOONDNMPED<IOAMAEKGEEE, uint>(CHMPLFFAEPM);
	}
}
