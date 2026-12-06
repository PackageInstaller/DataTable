using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class COHLCIMIGOK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint KOKKEMABOMA;

	private int PLNDEKDFFBJ;

	private LJJFLDCEHKI DMLAAAJAFLL;

	private AJKNCHEJGEA HOPIHNJOMLO;

	private List<GIMEHLNLOIK> JPAPPHOENNE = new List<GIMEHLNLOIK>();

	private GIMEHLNLOIK AGOEBKJNICF;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private RectTransform DLEMIHAKPLF;

	private RectTransform CJPOOFMFHDF;

	private Image FMFGKBMGMJG;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Animator CFOGKJCFJDE;

	private Image GCLAMIDCKEG;

	private Image PCBJKFFPKEM;

	private Image ENFKEMHJNPA;

	private ScrollListChild HFGHFMJGDEH;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Text LHFHJOGILJH;

	private GFButton NILJJOGEGOD;

	private Text PCLDBOLBMOD;

	private Text OABCELFMDBP;

	private SuperGridScrollerController MEOHLEOCCMG;

	public void IAMGIPKBFON()
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		MDPHBEDHNFI.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
		if (JPAPPHOENNE.Count == 0)
		{
			List<uint> list = Singleton<DMDCDBLCFBL>.Instance.LCLJHFAPKAE(DMLAAAJAFLL.IHCHOJFOAAJ);
			for (int i = 0; i < list.Count; i++)
			{
				GIMEHLNLOIK dataById = LKPKEOCIFAI.AMNBKLEBACB.GetDataById(list.get_Item(i));
				if (i == 0)
				{
					AGOEBKJNICF = dataById;
				}
				JPAPPHOENNE.Add(dataById);
			}
		}
		MEOHLEOCCMG.NDHGHLJMJKB = JPAPPHOENNE.Count;
		MEOHLEOCCMG.OOBMAFNFHCM();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		DLEMIHAKPLF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Story");
		CJPOOFMFHDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hard");
		FMFGKBMGMJG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_StoryBg");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CFOGKJCFJDE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Item");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		PCBJKFFPKEM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HardBg");
		ENFKEMHJNPA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HardIcon");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Content");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		LHFHJOGILJH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UnLockNum");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
		PCLDBOLBMOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Code");
		OABCELFMDBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HardNum");
		MEOHLEOCCMG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_DetailsList");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void BFGDLCJNHGK()
	{
		if (PLNDEKDFFBJ == 1)
		{
			CJPOOFMFHDF.gameObject.SetActive(value: false);
			GLPNHCDPHDJ();
			DLEMIHAKPLF.gameObject.SetActive(value: true);
		}
		else
		{
			DLEMIHAKPLF.gameObject.SetActive(value: false);
			IKJJNNGCEGD();
			CJPOOFMFHDF.gameObject.SetActive(value: true);
		}
		uint num = Singleton<DMDCDBLCFBL>.Instance.NJHBDOOBKEF(DMLAAAJAFLL.IHCHOJFOAAJ);
		int num2 = Singleton<DMDCDBLCFBL>.Instance.OGINNACONFG(DMLAAAJAFLL.IHCHOJFOAAJ);
		LHFHJOGILJH.text = $"{num}/{num2}";
		DHIAAJDBJLA();
		if (num >= num2)
		{
			HOPIHNJOMLO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object MDLJCPCEJCM) =>
			{
				CFOGKJCFJDE.SetBool("Bool", value: true);
			});
		}
		else
		{
			CFOGKJCFJDE.SetBool("Bool", value: false);
		}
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

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		GIMEHLNLOIK dMLAAAJAFLL = JPAPPHOENNE.get_Item(JFDBEBMJNEE);
		(FJBGLHBOJJI.DMLAAAJAFLL as PBPBPGGFLNG).PKBKGFGNFBL(dMLAAAJAFLL, PLNDEKDFFBJ, JFDBEBMJNEE);
	}

	public void DHIAAJDBJLA()
	{
		if (HOPIHNJOMLO != null)
		{
			HOPIHNJOMLO.OFCHJEBIIKP();
			HOPIHNJOMLO = null;
		}
	}

	public void IKJJNNGCEGD()
	{
		OABCELFMDBP.text = DMLAAAJAFLL.CLPIBAHMDDP;
		PCBJKFFPKEM.sprite = APCFNMEIDEM.AFIPGJBMFPD(DMLAAAJAFLL.MGLKBCNLCGB);
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DMLAAAJAFLL.CICBJAGANKJ);
		if (dataById != null)
		{
			ENFKEMHJNPA.sprite = APCFNMEIDEM.JDOODAFMHIC(dataById.IHCHOJFOAAJ);
		}
	}

	[CompilerGenerated]
	private void MNLDBPNKOLI(GameObject MDLJCPCEJCM)
	{
		if (KOKKEMABOMA != 0)
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA), 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
		}
	}

	public COHLCIMIGOK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			object[] array = BLBAOLKJKLI.CEGOMBCLFEM as object[];
			if (array.Length != 0)
			{
				PLNDEKDFFBJ = (int)array[0];
			}
			if (array.Length > 1)
			{
				DMLAAAJAFLL = array[1] as LJJFLDCEHKI;
			}
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		IAMGIPKBFON();
		BFGDLCJNHGK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		PBPBPGGFLNG iMBDBDFDNLH = new PBPBPGGFLNG(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public void GLPNHCDPHDJ()
	{
		PCLDBOLBMOD.text = DMLAAAJAFLL.CLPIBAHMDDP;
		FMFGKBMGMJG.sprite = APCFNMEIDEM.AFIPGJBMFPD(DMLAAAJAFLL.MGLKBCNLCGB);
		if (AGOEBKJNICF == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in AGOEBKJNICF.GOHLAPNFOGC)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.Key);
			if (oIJFLKHENML != null)
			{
				DCLHIBHKHKB.text = oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE;
				GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(oIJFLKHENML.IHCHOJFOAAJ);
				ALECGJNLLNK.text = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(oIJFLKHENML.IHCHOJFOAAJ, MDNIILLFDAD: false, 0L).ToString();
				KOKKEMABOMA = oIJFLKHENML.IHCHOJFOAAJ;
				break;
			}
		}
	}

	[CompilerGenerated]
	private void HKHJOEKAFFM(object MDLJCPCEJCM)
	{
		CFOGKJCFJDE.SetBool("Bool", value: true);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterRecordPanelV2);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN.gameObject).onClick = (GameObject x) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(NILJJOGEGOD.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (KOKKEMABOMA != 0)
			{
				NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA), 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
			}
		};
		MEOHLEOCCMG.FNDPOPNPFMI = IMEGMNLEKDE;
		MEOHLEOCCMG.PLPAJEHLGFB = IBKHNIKNMJB;
		IAMGIPKBFON();
		BFGDLCJNHGK();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		IAMGIPKBFON();
		BFGDLCJNHGK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DHIAAJDBJLA();
	}
}
