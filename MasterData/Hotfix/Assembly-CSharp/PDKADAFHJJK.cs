using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PDKADAFHJJK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private MJFALJNKAIK OPMHKOOAIGF__BackingField;

	private GJPOLCONKMH NDPFMPFDKCP;

	private DPACNOPILJP IFNBDJMIDKO;

	private LABPOJEMHBL FGLECOICPEO;

	private int HOHLCFJLBCE;

	private List<PLMAFHJHILL> FFGPHOCFKGD = new List<PLMAFHJHILL>();

	private int JOMILCNBNGF;

	private int KAPPDIBFMGN;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton GDAFPBPJKPG;

	private Animator IIELBLPBLKC;

	private Text LLFHKOKHGCM;

	private Text FJNDPJNIHMP;

	private Text AHGIKIPGPAP;

	private LuaBindingNew NNKNHNPFAFH;

	private LuaBindingNew ODFFCMOLLKK;

	private LuaBindingNew LMMKOPBPDCP;

	private LuaBindingNew EMHPDCEOONO;

	private ScrollListChild NLJKNFJBGGI;

	public MJFALJNKAIK LBAGFFMFJLC
	{
		[CompilerGenerated]
		get
		{
			return OPMHKOOAIGF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OPMHKOOAIGF__BackingField = value;
		}
	}

	private void FAPICEEJJGF()
	{
		AGAKLCLLJEN.IBMAIAPBOFM(GDAFPBPJKPG, GPHNFJHIPEF);
		CPABNECANMF(KeyCode.Escape, GDAFPBPJKPG);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		LLFHKOKHGCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mTxt_Title");
		FJNDPJNIHMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mTxt_Des");
		AHGIKIPGPAP = EBPOFLJGDIC.GMBACJEEACH<Text>("mTxt_LeftTitle");
		NNKNHNPFAFH = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_Repair");
		ODFFCMOLLKK = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_Hp");
		LMMKOPBPDCP = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_Will");
		EMHPDCEOONO = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_UseProgress");
		NLJKNFJBGGI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTran_GunRoot");
	}

	private void KEPCFEKAHOD()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1000024u, OCOKMHABPLF);
	}

	private void OCOKMHABPLF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = LBAGFFMFJLC.DGNMGPICNLF();
		if (num != KAPPDIBFMGN)
		{
			FGLECOICPEO.CKBFGMIMCPB(KAPPDIBFMGN - 1, ECACABAAFDJ: false);
			KAPPDIBFMGN = num;
			FGLECOICPEO.HEGFMAMEIKN(KAPPDIBFMGN);
			FGLECOICPEO.FKHAFFOJGJO(JOMILCNBNGF);
		}
	}

	private void GPHNFJHIPEF()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(889, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true);
	}

	private void IPNFKGMIGKJ()
	{
		int iPHIGCPAMGO = 0;
		int iPHIGCPAMGO2 = 0;
		int iPHIGCPAMGO3 = 0;
		bool eCACABAAFDJ = false;
		if (HOHLCFJLBCE == 0)
		{
			iPHIGCPAMGO = 903569;
			iPHIGCPAMGO2 = 903580;
			iPHIGCPAMGO3 = 903581;
		}
		else if (HOHLCFJLBCE == 1)
		{
			iPHIGCPAMGO = 903570;
			iPHIGCPAMGO2 = 903579;
			iPHIGCPAMGO3 = 903581;
			eCACABAAFDJ = true;
		}
		AGAKLCLLJEN.MEGBENKDIPG(LLFHKOKHGCM, HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO));
		AGAKLCLLJEN.MEGBENKDIPG(FJNDPJNIHMP, HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO2));
		AGAKLCLLJEN.MEGBENKDIPG(AHGIKIPGPAP, HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO3));
		AGAKLCLLJEN.FPNPPHIPMGF(NNKNHNPFAFH, eCACABAAFDJ);
		switch (LBAGFFMFJLC.IIKKIPNLGCF())
		{
		case 0:
			NDPFMPFDKCP.LKOFIPCLDFP($"{Mathf.CeilToInt(LBAGFFMFJLC.FNGPMBLKDLK() * 100f)}%");
			break;
		case 1:
			NDPFMPFDKCP.LKOFIPCLDFP(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903586), Mathf.CeilToInt(LBAGFFMFJLC.FNGPMBLKDLK())));
			break;
		}
		switch (LBAGFFMFJLC.EPAKGNHNFHH())
		{
		case 0:
			IFNBDJMIDKO.LKOFIPCLDFP($"{Mathf.CeilToInt(LBAGFFMFJLC.FIGBPKLJPGL() * 100f)}%");
			break;
		case 1:
			IFNBDJMIDKO.LKOFIPCLDFP(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903586), Mathf.CeilToInt(LBAGFFMFJLC.FIGBPKLJPGL())));
			break;
		}
		KAPPDIBFMGN = LBAGFFMFJLC.DGNMGPICNLF();
		FGLECOICPEO.HEGFMAMEIKN(KAPPDIBFMGN);
		FGLECOICPEO.FKHAFFOJGJO(JOMILCNBNGF);
		for (int i = 0; i < JOMILCNBNGF; i++)
		{
			bool eCACABAAFDJ2 = i < KAPPDIBFMGN;
			FGLECOICPEO.CKBFGMIMCPB(i, eCACABAAFDJ2);
		}
	}

	public void PGPEMDNPABO(uint GLMHFKJLMDP, int HOHLCFJLBCE, Action EMOKKBAOCPE)
	{
		LBAGFFMFJLC.OLDAEMHPPJM(GLMHFKJLMDP, HOHLCFJLBCE, EMOKKBAOCPE);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	public PDKADAFHJJK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NDPFMPFDKCP.MHEEICBDOEE();
		IFNBDJMIDKO.MHEEICBDOEE();
		FGLECOICPEO.MHEEICBDOEE();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000024u, OCOKMHABPLF);
		AGAKLCLLJEN.IHDPIKDLLLP(GDAFPBPJKPG, GPHNFJHIPEF);
		HBOFFMCBFLO(KeyCode.Escape);
		foreach (PLMAFHJHILL item in FFGPHOCFKGD)
		{
			item.MHEEICBDOEE();
		}
		NLJKNFJBGGI.PNIJEOPHBEE();
		LBAGFFMFJLC = null;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PJDBHIFDAPJ();
		FAPICEEJJGF();
		KEPCFEKAHOD();
		IPNFKGMIGKJ();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		int iMBDBDFDNLH = 0;
		int iMBDBDFDNLH2 = 0;
		if (HOHLCFJLBCE == 0)
		{
			iMBDBDFDNLH = 1;
			iMBDBDFDNLH2 = 1;
		}
		else if (HOHLCFJLBCE == 1)
		{
			iMBDBDFDNLH = 0;
			iMBDBDFDNLH2 = 0;
		}
		AGAKLCLLJEN.AJCJJBBPHFH(IIELBLPBLKC, "Switch", iMBDBDFDNLH);
		for (int i = 0; i < JOMILCNBNGF; i++)
		{
			FGLECOICPEO.NNNBBAEHFMN(i, "Switch", iMBDBDFDNLH2);
		}
		for (int j = 0; j < FFGPHOCFKGD.Count; j++)
		{
			FFGPHOCFKGD.get_Item(j).HEIOIBOCHLK();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void PJDBHIFDAPJ()
	{
		NDPFMPFDKCP = new GJPOLCONKMH(ODFFCMOLLKK.transform);
		IFNBDJMIDKO = new DPACNOPILJP(LMMKOPBPDCP.transform);
		FGLECOICPEO = new LABPOJEMHBL(EMHPDCEOONO.transform);
		LBAGFFMFJLC = (MJFALJNKAIK)MMCIMBBDCPD.CEGOMBCLFEM;
		HOHLCFJLBCE = LBAGFFMFJLC.EPKFFINAHGH();
		JOMILCNBNGF = LBAGFFMFJLC.MHACBAIEMDD();
		FGLECOICPEO.MECGGNAINEM(JOMILCNBNGF);
		List<JFDMGCFOLLO> list = JKPFGPHNHNE.EILECIKLFKA();
		for (int i = 0; i < list.Count; i++)
		{
			PLMAFHJHILL pLMAFHJHILL = new PLMAFHJHILL(NLJKNFJBGGI.JBJILGPFMHJ());
			FFGPHOCFKGD.Add(pLMAFHJHILL);
			pLMAFHJHILL.PKBKGFGNFBL(list.get_Item(i), HOHLCFJLBCE, this);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
