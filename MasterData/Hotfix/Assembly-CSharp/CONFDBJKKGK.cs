using CommonFrameWork;
using DarKov.UI;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CONFDBJKKGK : PMGFNCDEIDC
{
	public class DDECFLHEPNI : BDFKKLCPFGI
	{
		public BPEAMOHJAAJ BLBAOLKJKLI;

		public int EMJFPDEDCPB
		{
			get
			{
				/*Error: Invalid branch target*/;
			}
		}

		public void LKOLLIOIEBI()
		{
		}

		public DDECFLHEPNI()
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

	private GAKJGHLNCND KDLAEMAEOCK;

	private IJEFCINHLEE LNKABCHCBPE;

	private ADBHJMOGEGP EMCIFFHJPIJ;

	private ILCLBADNAMK NIIFMHMGJLD;

	private NJPLKONKLOB CNKGLMMENEP;

	private CanvasGroup IBINCMNKLCD;

	private IEFEMBDAAII DOGCIIBNGGM;

	private bool CCAAJKBBDGL;

	private bool PLPJFMAAHOC;

	private bool GPBJMBBAPNK;

	private bool FFOBIABHCBB;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform CJPKFJGAELK;

	private ScrollListChild KECAIMCLGGJ;

	private ScrollListChild PPNMNPPEAMJ;

	private ScrollListChild GKGCNNHMJDO;

	private ScrollListChild DBJEJJMIFJD;

	private GFButton EOMILAPEEGC;

	private LuaBindingNew OBIBOAMGGLE;

	private ScrollListChild KNMFJAKCJPD;

	private RectTransform IIMJIBPBDCE;

	public override int EMJFPDEDCPB
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override string AJGKFGJFPIE => "ES/Main/ESMainMobilePanel.prefab";

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		base.LKOLLIOIEBI(PHLIBECGKMO);
		if (PLPJFMAAHOC)
		{
			HIACDINNJAI();
		}
	}

	protected override void FJDKBFGJDJG()
	{
	}

	private void ANLFJMPGPNG()
	{
		PLPJFMAAHOC = false;
		if (CCAAJKBBDGL || MFAEDABLJDB == null)
		{
			return;
		}
		if (IBINCMNKLCD == null)
		{
			IBINCMNKLCD = MFAEDABLJDB.GetComponent<CanvasGroup>();
			if (IBINCMNKLCD == null)
			{
				IBINCMNKLCD = MFAEDABLJDB.AddComponent<CanvasGroup>();
			}
		}
		GPBJMBBAPNK = IBINCMNKLCD.blocksRaycasts;
		FFOBIABHCBB = IBINCMNKLCD.interactable;
		IBINCMNKLCD.blocksRaycasts = false;
		IBINCMNKLCD.interactable = false;
		CCAAJKBBDGL = true;
		DOGCIIBNGGM = DMAIBPDOCDD.LCCKJLDEKND;
		DOGCIIBNGGM?.DJJNDACEMIM(this);
	}

	private void HIACDINNJAI()
	{
		if (CCAAJKBBDGL && NHINJBKIHMN)
		{
			PLPJFMAAHOC = Input.touchCount > 0 || Input.GetMouseButton(0) || Input.GetMouseButtonUp(0);
			if (!PLPJFMAAHOC)
			{
				EMIAHOKANAE();
			}
		}
	}

	public CONFDBJKKGK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEB*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MFAEDABLJDB.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CJPKFJGAELK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("nTrans_CameraMoveArea");
		KECAIMCLGGJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_HUDRoot");
		PPNMNPPEAMJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_HpRoot");
		GKGCNNHMJDO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Aim");
		DBJEJJMIFJD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Endurance");
		EOMILAPEEGC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Pause");
		OBIBOAMGGLE = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_LeftTime");
		KNMFJAKCJPD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_RadialMenu");
		IIMJIBPBDCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBind_Main");
	}

	protected override void OHFINPJHGHO(bool LAPECPONGPF)
	{
		DMAIBPDOCDD.FGBACJJCFIB?.NDBMAPFIBKI(this, DHGFHPBEKHN.CBDILAGHPPG.Mobile);
		HPJINMPKBEM(NMBFAHLNFFF: true);
		HIACDINNJAI();
		DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.GNFKCACBMDO?.IDFDBHGFFID?.PNKLKFHEFHJ(EKBIBJCHAGN: true);
		DarKovCursor.DPFEIGDGFFM(this);
		if (LAPECPONGPF)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1010002u, MFAEDABLJDB);
		}
		base.OHFINPJHGHO(LAPECPONGPF);
	}

	private void EMIAHOKANAE()
	{
		if (CCAAJKBBDGL && IBINCMNKLCD != null)
		{
			IBINCMNKLCD.blocksRaycasts = GPBJMBBAPNK;
			IBINCMNKLCD.interactable = FFOBIABHCBB;
		}
		DOGCIIBNGGM?.CBMFHHABKAD(this);
		DOGCIIBNGGM = null;
		CCAAJKBBDGL = false;
		PLPJFMAAHOC = false;
	}

	protected override void HNPFKHLMMMD(BDFKKLCPFGI DMLAAAJAFLL)
	{
		base.HNPFKHLMMMD(DMLAAAJAFLL);
	}

	protected override void IMMBAAMFMKB()
	{
		DMAIBPDOCDD.FGBACJJCFIB?.NDBMAPFIBKI(this, DHGFHPBEKHN.CBDILAGHPPG.Mobile);
		HPJINMPKBEM(NMBFAHLNFFF: true);
		HIACDINNJAI();
		DarKovCursor.DPFEIGDGFFM(this);
		DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.GNFKCACBMDO?.IDFDBHGFFID?.PNKLKFHEFHJ(EKBIBJCHAGN: true);
	}

	protected override void KHKKOIACPJF(BDFKKLCPFGI DMLAAAJAFLL)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Invalid metadata token*/;
	}

	protected override void CBNHIAGIGNK()
	{
		ANLFJMPGPNG();
		base.CBNHIAGIGNK();
		HPJINMPKBEM(NMBFAHLNFFF: false);
		DarKovCursor.OCFCFLOIGBC(this, HKELMGOHKCH.UI);
	}

	protected override void FAGHHFMMNLH()
	{
		KDLAEMAEOCK = KDKIIMDDIBM(new GAKJGHLNCND());
		EMCIFFHJPIJ = KDKIIMDDIBM(new ADBHJMOGEGP());
		LNKABCHCBPE = KDKIIMDDIBM(new IJEFCINHLEE());
		NIIFMHMGJLD = KDKIIMDDIBM(new ILCLBADNAMK());
		KDKIIMDDIBM(new LMIELPJLGGP());
		KDKIIMDDIBM(new DMKONIPIPMN());
		KDKIIMDDIBM(new PKHILNAEEMJ());
		KDKIIMDDIBM(new AMKGKOGLAGF());
		KDKIIMDDIBM(new PLCNLJJGELD());
		KDKIIMDDIBM(new LPIMNIHLKPG());
		KDKIIMDDIBM(new EJNOPGPBFJC());
		KDKIIMDDIBM(new FFGPLJKHBLJ());
		FCLMGOHCEDB cNIFHDFGHKD = KDKIIMDDIBM(new FCLMGOHCEDB());
		KDKIIMDDIBM(new COIINPGLABB());
		KDKIIMDDIBM(new HMFAIAJPPIE());
		KDKIIMDDIBM(new ONIILOIALJO());
		KDKIIMDDIBM(new KMALCICILLB(cNIFHDFGHKD));
		KDKIIMDDIBM(new LMOBBPCMEOE());
		KDKIIMDDIBM(new PODNCOHICCE());
		KDKIIMDDIBM(new IBDBEJKAEEO());
		KDKIIMDDIBM(new KFDEELLIOMK());
		KDKIIMDDIBM(new KBAEBOOMBBO());
		KDKIIMDDIBM(new IAADKCPDIHP());
		KDKIIMDDIBM(new KEMDKIAGHFP());
		KDKIIMDDIBM(new BJPINNBIICC());
		KDKIIMDDIBM(new KGEEJOBMJNG());
		KDKIIMDDIBM(new OIOGEEJIPAF());
		KDKIIMDDIBM(new EEIJECNJOEO());
		KDKIIMDDIBM(new FEDEJJOCDEA());
		KDKIIMDDIBM(new JKKEFLKDGHJ());
	}

	protected override void OONPKLNIDAK()
	{
		EMIAHOKANAE();
		DarKovCursor.DPFEIGDGFFM(this);
	}
}
