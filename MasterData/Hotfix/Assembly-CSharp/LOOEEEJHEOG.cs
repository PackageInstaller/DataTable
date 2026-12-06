using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using IWanna;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LOOEEEJHEOG : IMHDGKKLJKO
{
	public static LOOEEEJHEOG IMEHFOJFKKB;

	private float BKAHDCCPEHL;

	private List<AMMFHKCIDNM> AKOCMHDKHGN = new List<AMMFHKCIDNM>();

	private int GIGPDPPILMC;

	private IWannaJoyStick LABLEGMFPDM;

	public GLKMJEECINE BKJEHCFDLJE = GLKMJEECINE.Idle;

	private int KOFFGFLAAJG;

	private ButtonEventTriggerListener LFPMBPNHJOG;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform CEIIDCLGEDH;

	private GFButton FFMKONOGMHJ;

	private RectTransform MLENOFHAEAG;

	private Animator KNLOEPNJDIK;

	private GFButton EOMILAPEEGC;

	private GFButton EHPGEIJLHMG;

	private Text PEAOEPJMGND;

	private RectTransform FJDGFPKBMCD;

	private Text IOJBJAMMPDH;

	private RectTransform DKDEJLOACEG;

	private RectTransform KHFCMLFCNFB;

	private RectTransform JBPLDDEHHAN;

	private RectTransform CCKEHOIAGJB;

	private RectTransform FEGGLCBHDKJ;

	private Text AEAEMNGPIFA;

	private RectTransform AGNFDFJBMJO;

	private GFButton IDEFLNDDIKE;

	private GFButton BGDIFAOPHGI;

	private Button JMKKJGDHEIP;

	private Button IDFGNIDHAGA;

	private Button KHBEHKGJBAN;

	private Button AAPKHLPJKBN;

	private PCKeyComponent HAIFPIBFLKG;

	private PCKeyComponent GDMCCIDACNK;

	private Button HFGBBMGDNCM;

	private Animator LNCOJMBCAOE;

	public bool NOALEMPHFBP => KOFFGFLAAJG == Time.frameCount;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CHJDBBCJFFF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public LOOEEEJHEOG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
		IMEHFOJFKKB = this;
	}

	public void JKKKNNICPDH()
	{
		if (FJDGFPKBMCD.gameObject.activeSelf)
		{
			FJDGFPKBMCD.KJKHOEOBEPE(JLDANEKNAAH: false);
			LNCOJMBCAOE.SetTrigger("Tips");
		}
	}

	private void JPACMFJFKLL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(EOMILAPEEGC).onClick = JPHLHNPBPHG;
		MHCKECCEIAH.DCCGIKDBLPO(EHPGEIJLHMG).onClick = KGMKEBKAELB;
		MHCKECCEIAH.DCCGIKDBLPO(BGDIFAOPHGI).onDown = (GameObject BPNAMLNEDMJ) =>
		{
			BKJEHCFDLJE = GLKMJEECINE.KeyDown;
		};
		LFPMBPNHJOG = MHCKECCEIAH.DCCGIKDBLPO(BGDIFAOPHGI);
		LFPMBPNHJOG.onUp = (GameObject BPNAMLNEDMJ) =>
		{
			BKJEHCFDLJE = GLKMJEECINE.Idle;
		};
		MHCKECCEIAH.DCCGIKDBLPO(IDEFLNDDIKE).onDown = (GameObject BPNAMLNEDMJ) =>
		{
			KOFFGFLAAJG = Time.frameCount;
		};
		Singleton<MessageSystemEx>.Instance.AddListener(61002u, IMBHLBLGDMH);
		Singleton<MessageSystemEx>.Instance.AddListener(61003u, CHJDBBCJFFF);
	}

	protected override void FALCDMCOLAO()
	{
		IMEHFOJFKKB = null;
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(61002u, IMBHLBLGDMH);
	}

	private void DAJKHHPMNDP()
	{
		int num = (int)DLKKBCBFDIO.IMAICEODEPA;
		AKOCMHDKHGN.Add(new AMMFHKCIDNM(DKDEJLOACEG));
		for (int i = 0; i < 4; i++)
		{
			AKOCMHDKHGN.Add(new AMMFHKCIDNM(Object.Instantiate(DKDEJLOACEG, DKDEJLOACEG.transform.parent)));
		}
		for (int j = 0; j < 5; j++)
		{
			AKOCMHDKHGN.get_Item(j).AGHHMENBCAK(j < num);
			AKOCMHDKHGN.get_Item(j).HHJFKIFEALP(MKHDLMMIPJG: false);
		}
		GIGPDPPILMC = 0;
	}

	[CompilerGenerated]
	private void HAPMOOOKPIM(GameObject BPNAMLNEDMJ)
	{
		BKJEHCFDLJE = GLKMJEECINE.KeyDown;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		BKAHDCCPEHL += Time.deltaTime;
		if (BKAHDCCPEHL > 4f)
		{
			JKKKNNICPDH();
		}
		AEAEMNGPIFA.text = FNOAEGPOJKD.BOKBNACOEGG(AJBEGINAEJG.TotalTimeSinceStartup);
		if (AJBEGINAEJG.CollectCoin != GIGPDPPILMC)
		{
			int collectCoin = AJBEGINAEJG.CollectCoin;
			for (int i = 0; i < AKOCMHDKHGN.Count; i++)
			{
				AKOCMHDKHGN.get_Item(i).HHJFKIFEALP(i < collectCoin);
			}
			GIGPDPPILMC = AJBEGINAEJG.CollectCoin;
		}
		if (!LFPMBPNHJOG.CAFLFBKFPLM)
		{
			BKJEHCFDLJE = GLKMJEECINE.Idle;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DAJKHHPMNDP();
		JPACMFJFKLL();
		ECANOJKCDEJ();
		FJDGFPKBMCD.GGIKAPJFCNL<IWannaPauseMask>();
		FJDGFPKBMCD.KJKHOEOBEPE(JLDANEKNAAH: false);
		AEAEMNGPIFA.text = FNOAEGPOJKD.BOKBNACOEGG(0f);
		MNCDGGGKNPH();
	}

	[CompilerGenerated]
	private void NHEGBKLDCKH(GameObject BPNAMLNEDMJ)
	{
		KOFFGFLAAJG = Time.frameCount;
	}

	public void JIKKIIKDPCB()
	{
		BKAHDCCPEHL = 0f;
		FJDGFPKBMCD.KJKHOEOBEPE(JLDANEKNAAH: false);
		FJDGFPKBMCD.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void MNCDGGGKNPH()
	{
		IOJBJAMMPDH.text = JPKBLHJDOAI.MEKONCAOKFG(DLKKBCBFDIO.FJPEDDJOIPP);
	}

	private void IMBHLBLGDMH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		JIKKIIKDPCB();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void KGMKEBKAELB(GameObject BPHHALPPCME)
	{
		IWannaGameLauncher.Instance.OMHFLFCDAJI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CEIIDCLGEDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NameplateRoot");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		MLENOFHAEAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PC");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		EOMILAPEEGC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Pause");
		EHPGEIJLHMG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Rollback");
		PEAOEPJMGND = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Star");
		FJDGFPKBMCD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Target");
		IOJBJAMMPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target");
		DKDEJLOACEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStar");
		KHFCMLFCNFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Start1");
		JBPLDDEHHAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Start2");
		CCKEHOIAGJB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Start3");
		FEGGLCBHDKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Start");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		AGNFDFJBMJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnMoveArea");
		IDEFLNDDIKE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Shoot");
		BGDIFAOPHGI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Jump");
		JMKKJGDHEIP = EBPOFLJGDIC.GMBACJEEACH<Button>("mPCBtn_Left");
		IDFGNIDHAGA = EBPOFLJGDIC.GMBACJEEACH<Button>("mPCBtn_Right");
		KHBEHKGJBAN = EBPOFLJGDIC.GMBACJEEACH<Button>("mPCBtn_Jump");
		AAPKHLPJKBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mPCBtn_Shoot");
		HAIFPIBFLKG = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCBtn_Pause");
		GDMCCIDACNK = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCBtn_Rollback");
		HFGBBMGDNCM = EBPOFLJGDIC.GMBACJEEACH<Button>("mPCBtn_Shoot2");
		LNCOJMBCAOE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_Pause");
	}

	private void ECANOJKCDEJ()
	{
		HAIFPIBFLKG.LPGHBBNLIFA();
		GDMCCIDACNK.LPGHBBNLIFA();
		LIBLJCNFOAD(JMKKJGDHEIP.transform, "A", HOMJKCMHFCE.OEFJKLGKDEC(3220012));
		LIBLJCNFOAD(IDFGNIDHAGA.transform, "D", HOMJKCMHFCE.OEFJKLGKDEC(3220013));
		LIBLJCNFOAD(KHBEHKGJBAN.transform, "Space", HOMJKCMHFCE.OEFJKLGKDEC(3210015));
		LIBLJCNFOAD(AAPKHLPJKBN.transform, "J", HOMJKCMHFCE.OEFJKLGKDEC(3220014), "Icon_KeyPC_Mouse1");
		LIBLJCNFOAD(HFGBBMGDNCM.transform, "J", HOMJKCMHFCE.OEFJKLGKDEC(3220014));
		PDPIDNMOJHF(HAIFPIBFLKG.HFMJBAMEBMN.transform, "ESC", HOMJKCMHFCE.OEFJKLGKDEC(3220014));
		PDPIDNMOJHF(GDMCCIDACNK.HFMJBAMEBMN.transform, "R", HOMJKCMHFCE.OEFJKLGKDEC(3220014));
	}

	private void JPHLHNPBPHG(GameObject BPHHALPPCME)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	[CompilerGenerated]
	private void IDDHIOMOOHB(GameObject BPNAMLNEDMJ)
	{
		BKJEHCFDLJE = GLKMJEECINE.Idle;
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

	private void PDPIDNMOJHF(Transform OFMKLHPPIGG, string CEMJENOOJFB, string LOFOELMBDBM, string HJANMMINPGN = "")
	{
		OFMKLHPPIGG.GetComponentInChildren<Text>().text = CEMJENOOJFB;
	}

	private void LIBLJCNFOAD(Transform OFMKLHPPIGG, string CEMJENOOJFB, string LOFOELMBDBM, string HJANMMINPGN = "")
	{
		PAJHHBEOKAA pAJHHBEOKAA = new PAJHHBEOKAA(OFMKLHPPIGG);
		pAJHHBEOKAA.NHAONKJBFNO(CEMJENOOJFB);
		if (!MFOJJCADFLK.FNGCCMMKDEK(HJANMMINPGN))
		{
			pAJHHBEOKAA.HACMGHNIMIE(APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/KeyIcon/" + HJANMMINPGN + ".png"));
		}
	}
}
