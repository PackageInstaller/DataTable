using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LLCGPBPNCEI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private ECIHIHDJPOF LBAGFFMFJLC;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KPPJMBJHOID;

	private Button LNBCPIMEHFM;

	private Image JEOAJFLGGGO;

	private Text EAGIIKNGMLD;

	private RectTransform OFOMDMFGEON;

	private RectTransform HPKIDEPBNLF;

	private Text INIFOJAOGLG;

	private RectTransform IHOKPNGHDBN;

	private Image BPHENNJBNKF;

	private Image DIGOBELDLCM;

	private Text IMDOONPHMIK;

	private Button EFLKPKGDCPF;

	private Button IDNIAOHACBN;

	private AniTime GGCHAJAKBGG;

	public LLCGPBPNCEI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	public void PJDBHIFDAPJ(GameObject IIHMKDNGOAA)
	{
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		LNBCPIMEHFM.GetComponent<Button>().onClick.RemoveListener(JINJAEPMCGN);
		EFLKPKGDCPF.GetComponent<Button>().onClick.RemoveListener(BHLNNEOKCEM);
		IDNIAOHACBN.GetComponent<Button>().onClick.RemoveListener(BHLNNEOKCEM);
		LBAGFFMFJLC = null;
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
		base.HEIOIBOCHLK();
		if (!LBAGFFMFJLC.MAOHHLJACDI.AIPDJMCNPCP())
		{
			ABJOGHMAAGF = GGCHAJAKBGG.m_FadeOutTime;
			HKDHPAFFEMK = "FadeOut";
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(868);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public void FAPICEEJJGF()
	{
		LNBCPIMEHFM.onClick.AddListener(JINJAEPMCGN);
		EFLKPKGDCPF.onClick.AddListener(BHLNNEOKCEM);
		IDNIAOHACBN.onClick.AddListener(BHLNNEOKCEM);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, LNBCPIMEHFM);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KPPJMBJHOID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		LNBCPIMEHFM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JEOAJFLGGGO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EnergyBar");
		EAGIIKNGMLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SuccessPercent");
		OFOMDMFGEON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Lock");
		HPKIDEPBNLF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_UnLock");
		INIFOJAOGLG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockText");
		IHOKPNGHDBN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Warn");
		BPHENNJBNKF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Red");
		DIGOBELDLCM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Blue");
		IMDOONPHMIK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EnergyNum");
		EFLKPKGDCPF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		IDNIAOHACBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Try");
		GGCHAJAKBGG = EBPOFLJGDIC.GMBACJEEACH<AniTime>("mAniTime_Root");
	}

	private void JINJAEPMCGN()
	{
		ABJOGHMAAGF = GGCHAJAKBGG.m_FadeOutTime;
		HKDHPAFFEMK = "FadeOut";
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(868);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		object cEGOMBCLFEM = MMCIMBBDCPD.CEGOMBCLFEM;
		IPNFKGMIGKJ(cEGOMBCLFEM);
		FAPICEEJJGF();
	}

	private void FPNPPHIPMGF(GameObject PJIBLJBPEAO, bool JLDANEKNAAH)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I8, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void IPNFKGMIGKJ(object DMLAAAJAFLL)
	{
		LBAGFFMFJLC = DMLAAAJAFLL as ECIHIHDJPOF;
		GJPCONOGLHH gJPCONOGLHH = LBAGFFMFJLC.ONHHFFHOHNO().get_Item(0);
		uint num = gJPCONOGLHH.OEDJAIAEONJ.BJHIGAPDGBP;
		KPPJMBJHOID.text = LBAGFFMFJLC.MAOHHLJACDI.EECLMFDFDOC.NMDDKOLKCLD.LOFOELMBDBM.EFBNCCHMFCE;
		switch (num)
		{
		case 1102u:
			FPNPPHIPMGF(BPHENNJBNKF.gameObject, JLDANEKNAAH: true);
			FPNPPHIPMGF(DIGOBELDLCM.gameObject, JLDANEKNAAH: false);
			break;
		case 1103u:
			FPNPPHIPMGF(BPHENNJBNKF.gameObject, JLDANEKNAAH: false);
			FPNPPHIPMGF(DIGOBELDLCM.gameObject, JLDANEKNAAH: true);
			break;
		}
		bool flag = gJPCONOGLHH.GGGBDIJMKJM();
		JEOAJFLGGGO.fillAmount = gJPCONOGLHH.PIDIFPDLIJC();
		if (flag)
		{
			FPNPPHIPMGF(EFLKPKGDCPF.gameObject, JLDANEKNAAH: true);
			FPNPPHIPMGF(IDNIAOHACBN.gameObject, JLDANEKNAAH: false);
			FPNPPHIPMGF(OFOMDMFGEON.gameObject, JLDANEKNAAH: false);
			FPNPPHIPMGF(INIFOJAOGLG.transform.parent.gameObject, JLDANEKNAAH: false);
			FPNPPHIPMGF(HPKIDEPBNLF.gameObject, JLDANEKNAAH: true);
			FPNPPHIPMGF(IHOKPNGHDBN.gameObject, JLDANEKNAAH: false);
			IMDOONPHMIK.text = gJPCONOGLHH.OPECJMCDENM + "/" + gJPCONOGLHH.PCLAANFNHBN;
			EAGIIKNGMLD.text = "100%";
			return;
		}
		if (LKPKEOCIFAI.FNDKCHDODEH.NFMHPNIFNCL == 0)
		{
			FPNPPHIPMGF(EFLKPKGDCPF.gameObject, JLDANEKNAAH: false);
			FPNPPHIPMGF(IDNIAOHACBN.gameObject, JLDANEKNAAH: true);
			IDNIAOHACBN.interactable = false;
			FPNPPHIPMGF(OFOMDMFGEON.gameObject, JLDANEKNAAH: true);
			FPNPPHIPMGF(INIFOJAOGLG.transform.parent.gameObject, JLDANEKNAAH: true);
			FPNPPHIPMGF(HPKIDEPBNLF.gameObject, JLDANEKNAAH: false);
			FPNPPHIPMGF(IHOKPNGHDBN.gameObject, JLDANEKNAAH: false);
			IMDOONPHMIK.text = "<color=#ce4848>" + gJPCONOGLHH.OPECJMCDENM + "</color>/" + gJPCONOGLHH.PCLAANFNHBN;
			INIFOJAOGLG.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903451), gJPCONOGLHH.PCLAANFNHBN);
			return;
		}
		uint num2 = LKPKEOCIFAI.FNDKCHDODEH.BNMPKOAPFKG;
		if (gJPCONOGLHH.OPECJMCDENM < num2)
		{
			FPNPPHIPMGF(EFLKPKGDCPF.gameObject, JLDANEKNAAH: false);
			FPNPPHIPMGF(IDNIAOHACBN.gameObject, JLDANEKNAAH: true);
			IDNIAOHACBN.interactable = false;
			FPNPPHIPMGF(OFOMDMFGEON.gameObject, JLDANEKNAAH: true);
			FPNPPHIPMGF(INIFOJAOGLG.transform.parent.gameObject, JLDANEKNAAH: true);
			FPNPPHIPMGF(HPKIDEPBNLF.gameObject, JLDANEKNAAH: false);
			FPNPPHIPMGF(IHOKPNGHDBN.gameObject, JLDANEKNAAH: false);
			IMDOONPHMIK.text = "<color=#ce4848>" + gJPCONOGLHH.OPECJMCDENM + "</color>/" + gJPCONOGLHH.PCLAANFNHBN;
			INIFOJAOGLG.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903451), num2);
		}
		else
		{
			FPNPPHIPMGF(EFLKPKGDCPF.gameObject, JLDANEKNAAH: false);
			FPNPPHIPMGF(IDNIAOHACBN.gameObject, JLDANEKNAAH: true);
			IDNIAOHACBN.interactable = true;
			FPNPPHIPMGF(OFOMDMFGEON.gameObject, JLDANEKNAAH: false);
			FPNPPHIPMGF(INIFOJAOGLG.transform.parent.gameObject, JLDANEKNAAH: false);
			FPNPPHIPMGF(HPKIDEPBNLF.gameObject, JLDANEKNAAH: true);
			FPNPPHIPMGF(IHOKPNGHDBN.gameObject, JLDANEKNAAH: true);
			IMDOONPHMIK.text = "<color=#f26c1c>" + gJPCONOGLHH.OPECJMCDENM + "</color>/" + gJPCONOGLHH.PCLAANFNHBN;
			EAGIIKNGMLD.text = Mathf.FloorToInt(gJPCONOGLHH.PIDIFPDLIJC() * 100f) + "%";
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void BHLNNEOKCEM()
	{
		ABJOGHMAAGF = 1.26f;
		HKDHPAFFEMK = "Open_FadeOut";
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(868);
		LBAGFFMFJLC.JKLGFIHFHBD();
	}
}
