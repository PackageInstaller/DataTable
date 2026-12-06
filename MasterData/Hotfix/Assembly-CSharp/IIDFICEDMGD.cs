using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IIDFICEDMGD : OHHIHILEOGG
{
	public bool IMKADLHHKHI;

	private GameObject IIHMKDNGOAA;

	private Button GIDHFKHPEPG;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Text DBGNAILJMBM;

	private Image FDICMEEPPGO;

	private Transform FOHJLDBPIAB;

	private Text JNAMPPMNLFB;

	private Transform ODDAPEMABAE;

	private Transform ABFJBFIIGFE;

	private CPCBPKGPFOG NLFDBCOBCIL;

	private OBNDPEFMLBD ONKJNAPBILD;

	private int JFDBEBMJNEE;

	private Action<int, OBNDPEFMLBD> DALNIJFAHFB;

	private bool DAOGJLFGNKC;

	private OJKLJBHFLLF GNBGNKJJAKF;

	public HNOIJIAPLAD PLIAKPIMEOB;

	private DIHPDNLGMIN.DILNBEGICNH DCNCKLOKFJM;

	public void IGHBHNGFACP()
	{
		GIDHFKHPEPG.interactable = true;
	}

	public bool IGEOKNILOCF()
	{
		if (ONKJNAPBILD.BNALPFJKOHN == 0 || Singleton<KILGDGPEMBF>.Instance.DOKFFMBMHLF(ONKJNAPBILD.BNALPFJKOHN))
		{
			return Singleton<AccountNetCmdHandler>.Instance.GetLevel() >= ONKJNAPBILD.DOOMPPCCIDO;
		}
		return false;
	}

	public void JFMPBAPKJHD(RectTransform IIHMKDNGOAA)
	{
		IMKADLHHKHI = true;
		OCJJGAOBAFC = IIHMKDNGOAA;
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		DBGNAILJMBM = componentInChildren.GMBACJEEACH<Text>("mText_LV");
		ALECGJNLLNK = componentInChildren.GMBACJEEACH<Text>("mText_Num");
		GIDHFKHPEPG = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
		ODDAPEMABAE = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		ABFJBFIIGFE = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpLocked");
		FDICMEEPPGO = componentInChildren.GMBACJEEACH<Image>("mImage_Bg");
		FOHJLDBPIAB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_MaxPoint");
		JNAMPPMNLFB = componentInChildren.GMBACJEEACH<Text>("mText_MaxPoint");
		CPCHHGOFGPK.JPPFKIJODAG(GIDHFKHPEPG.gameObject, PHKMMPGAKNC);
	}

	public override void GCOIBHGFMOC()
	{
		NLFDBCOBCIL = null;
		ONKJNAPBILD = null;
		DALNIJFAHFB = null;
		GNBGNKJJAKF = null;
		PLIAKPIMEOB = null;
	}

	private void BOCNBCKMHOI(Component AAKDAINNPBB, bool KGLHBNLBMMA)
	{
		if (!(AAKDAINNPBB == null))
		{
			AAKDAINNPBB.gameObject.BOCNBCKMHOI(KGLHBNLBMMA);
		}
	}

	public void PKBKGFGNFBL(CPCBPKGPFOG NLFDBCOBCIL, OBNDPEFMLBD ONKJNAPBILD, int JFDBEBMJNEE, Action<int, OBNDPEFMLBD> DALNIJFAHFB, bool DAOGJLFGNKC)
	{
		this.NLFDBCOBCIL = NLFDBCOBCIL;
		this.ONKJNAPBILD = ONKJNAPBILD;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		this.DALNIJFAHFB = DALNIJFAHFB;
		this.DAOGJLFGNKC = DAOGJLFGNKC;
		GNBGNKJJAKF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(this.ONKJNAPBILD.BJHIGAPDGBP);
		PLIAKPIMEOB = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(this.ONKJNAPBILD.IHCHOJFOAAJ);
		if (IGEOKNILOCF())
		{
			if (Singleton<KILGDGPEMBF>.Instance.DOKFFMBMHLF(PLIAKPIMEOB.IHCHOJFOAAJ))
			{
				DCNCKLOKFJM = DIHPDNLGMIN.DILNBEGICNH.Cleared;
			}
			else
			{
				DCNCKLOKFJM = DIHPDNLGMIN.DILNBEGICNH.NotCleared;
			}
		}
		else
		{
			DCNCKLOKFJM = DIHPDNLGMIN.DILNBEGICNH.Unlock;
		}
	}

	public DIHPDNLGMIN.DILNBEGICNH JJJALFFELEN()
	{
		return DCNCKLOKFJM;
	}

	public OBNDPEFMLBD FJMJPJOFKKC()
	{
		return ONKJNAPBILD;
	}

	public HNOIJIAPLAD AFEFBLCNOHI()
	{
		return PLIAKPIMEOB;
	}

	public void MLOGMAKDOEA()
	{
		GIDHFKHPEPG.interactable = false;
	}

	public new void OOBMAFNFHCM()
	{
		DCLHIBHKHKB.text = PLIAKPIMEOB.LOFOELMBDBM.EFBNCCHMFCE;
		ALECGJNLLNK.text = ONKJNAPBILD.LOFOELMBDBM;
		bool flag = IGEOKNILOCF();
		bool dAOGJLFGNKC = DAOGJLFGNKC;
		bool flag2 = flag & dAOGJLFGNKC;
		if (flag2)
		{
			DBGNAILJMBM.text = ((PLIAKPIMEOB.PLNDMPOOKLH == 0) ? "" : HOMJKCMHFCE.OEFJKLGKDEC(803, PLIAKPIMEOB.PLNDMPOOKLH));
		}
		else if (dAOGJLFGNKC)
		{
			bool flag3 = Singleton<KILGDGPEMBF>.Instance.LLOMPMPKCEL(ONKJNAPBILD);
			bool flag4 = Singleton<KILGDGPEMBF>.Instance.CKGDAKEKHOD(ONKJNAPBILD);
			if (!flag3 && !flag4)
			{
				DBGNAILJMBM.text = HOMJKCMHFCE.OEFJKLGKDEC(600003, ONKJNAPBILD.DOOMPPCCIDO);
			}
			else if (!flag3)
			{
				DBGNAILJMBM.text = HOMJKCMHFCE.OEFJKLGKDEC(600001);
			}
			else if (!flag4)
			{
				DBGNAILJMBM.text = HOMJKCMHFCE.OEFJKLGKDEC(600002, ONKJNAPBILD.DOOMPPCCIDO);
			}
		}
		else
		{
			DBGNAILJMBM.text = Singleton<KILGDGPEMBF>.Instance.HHPAGENNGMD(NLFDBCOBCIL.IHCHOJFOAAJ);
		}
		FDICMEEPPGO.sprite = APCFNMEIDEM.DJPIJMGCPPB(NLFDBCOBCIL.OFCGONAHHGK);
		uint num = Singleton<KCNFHMGJJHM>.Instance.PCJHHKOCGDF(PLIAKPIMEOB.IHCHOJFOAAJ);
		bool flag5 = flag && num != 0;
		if (flag5)
		{
			JNAMPPMNLFB.text = num.ToString();
		}
		BOCNBCKMHOI(FOHJLDBPIAB, flag5);
		BOCNBCKMHOI(ODDAPEMABAE, flag2);
		BOCNBCKMHOI(ABFJBFIIGFE, !flag2);
	}

	public int CMHGEDJMCAC()
	{
		return JFDBEBMJNEE;
	}

	public OJKLJBHFLLF NCBMBLLADBO()
	{
		return GNBGNKJJAKF;
	}

	public IIDFICEDMGD(RectTransform IIHMKDNGOAA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)(-108) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public void PHKMMPGAKNC()
	{
		DALNIJFAHFB?.Invoke(JFDBEBMJNEE, ONKJNAPBILD);
	}
}
