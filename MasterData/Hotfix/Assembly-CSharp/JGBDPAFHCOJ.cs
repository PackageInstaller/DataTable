using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JGBDPAFHCOJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public int PLNDEKDFFBJ = -1;

	public int NAOGMDGDHKD;

	public PACDLCIAFCK IDJCAJEGJEG;

	private Action AEDGDFPEGLM;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DABFGMJMKBB;

	private Image MPGMPIKJAEI;

	private Image IGDLLOEKMBM;

	private Image HJJFKAAPBBD;

	private Image MFKJAPBBBAB;

	private RectTransform NGNOFNHIBGP;

	private Button MIGJLFBMGAN;

	private Button EKLHLCICAGO;

	private SuperGridScrollerController GFDFONMPMOG;

	public JGBDPAFHCOJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		AEDGDFPEGLM = BLBAOLKJKLI.CEGOMBCLFEM as Action;
	}

	[CompilerGenerated]
	private void NPADGGKMEEB(int FBALCCPOKGO)
	{
		HPPOANECGOK.AGHJDBKCGEO = true;
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(251050));
		OBBAHOMKLNP();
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

	private void EJOKADHKEKG(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		(MHKAFCPGLBK.DMLAAAJAFLL as FPKKEDCCECP).PKBKGFGNFBL(AJHOHMNKFJH);
	}

	private void PFGNIPBMFKJ(GameObject PJIBLJBPEAO)
	{
		if (PLNDEKDFFBJ < 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(254014));
			return;
		}
		if (Singleton<IDIKFEAIMIJ>.Instance.LKGPEGOBKKA())
		{
			LOGIJHGKODM();
			return;
		}
		JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(251052), "", () =>
		{
			int jFDBEBMJNEE = Singleton<IDIKFEAIMIJ>.Instance.DJELGKODPBN.get_Item(PLNDEKDFFBJ);
			Singleton<IDIKFEAIMIJ>.Instance.DLJDKJCEPFP(jFDBEBMJNEE, (int FBALCCPOKGO) =>
			{
				HPPOANECGOK.AGHJDBKCGEO = true;
				OBBAHOMKLNP();
			});
		}, null, EIEFPGOLEPL: true, "", 251051, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			_ = /*Error near IL_0002: Stack underflow*/>> 3;
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DABFGMJMKBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Fx");
		MPGMPIKJAEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PartsIcon");
		IGDLLOEKMBM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TypeIcon");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		NGNOFNHIBGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpIcon");
		MIGJLFBMGAN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Redo");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		GFDFONMPMOG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpPartsSkillDescribeList");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void HNJKIOIJFOH()
	{
		Singleton<IDIKFEAIMIJ>.Instance.DLJDKJCEPFP(-1, (int FBALCCPOKGO) =>
		{
			HPPOANECGOK.AGHJDBKCGEO = true;
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(251050));
			OBBAHOMKLNP();
		});
	}

	protected override void FALCDMCOLAO()
	{
		AEDGDFPEGLM?.Invoke();
		base.FALCDMCOLAO();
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

	private void CKPJFNPFJFP(LoopGridViewItem BPNAMLNEDMJ)
	{
		FPKKEDCCECP iMBDBDFDNLH = new FPKKEDCCECP(BPNAMLNEDMJ.transform, this);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void LOGIJHGKODM()
	{
		int jFDBEBMJNEE = Singleton<IDIKFEAIMIJ>.Instance.DJELGKODPBN.get_Item(PLNDEKDFFBJ);
		Singleton<IDIKFEAIMIJ>.Instance.DLJDKJCEPFP(jFDBEBMJNEE, (int FBALCCPOKGO) =>
		{
			HPPOANECGOK.AGHJDBKCGEO = true;
			OBBAHOMKLNP();
		});
	}

	private void CCFDEGPLGKD(GameObject PJIBLJBPEAO)
	{
		if (Singleton<IDIKFEAIMIJ>.Instance.LKGPEGOBKKA())
		{
			HNJKIOIJFOH();
			return;
		}
		JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(251048), "", () =>
		{
			Singleton<IDIKFEAIMIJ>.Instance.DLJDKJCEPFP(-1, (int FBALCCPOKGO) =>
			{
				HPPOANECGOK.AGHJDBKCGEO = true;
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(251050));
				OBBAHOMKLNP();
			});
		}, null, EIEFPGOLEPL: true, "", 251049, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			_ = /*Error near IL_0002: Stack underflow*/>> 3;
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(MIGJLFBMGAN).onClick = CCFDEGPLGKD;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = PFGNIPBMFKJ;
		uint bLHKPBBKOLL = Singleton<IDIKFEAIMIJ>.Instance.BLHKPBBKOLL;
		IDJCAJEGJEG = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(bLHKPBBKOLL);
		foreach (PPBLPOHELCD item in IDJCAJEGJEG.FILHAICHNNC)
		{
			NAOGMDGDHKD += item.BJCIDJFDBED / 10;
		}
		string fMEGPAFPPMG = IDJCAJEGJEG.HJANMMINPGN;
		MPGMPIKJAEI.sprite = APCFNMEIDEM.LEBANBDENFK(fMEGPAFPPMG);
		HJJFKAAPBBD.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)IDJCAJEGJEG.LLHOLOLDGHL, HJJFKAAPBBD.color.a);
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)IDJCAJEGJEG.LLHOLOLDGHL, MFKJAPBBBAB.color.a);
		IGDLLOEKMBM.EJIOKCJNFOL(JMIBAFKJDJF: false);
		IGDLLOEKMBM.sprite = Singleton<JIHMNDGPNMF>.Instance.NAMDLNMPNAN(IDJCAJEGJEG.NJHNENBKMKG.HJANMMINPGN);
		NGNOFNHIBGP.EJIOKCJNFOL(IDJCAJEGJEG.AJNDDJCCPAL);
		DABFGMJMKBB.EJIOKCJNFOL(IDJCAJEGJEG.DBJAPJGPCKD != 0);
		GFDFONMPMOG.FNDPOPNPFMI = CKPJFNPFJFP;
		GFDFONMPMOG.PLPAJEHLGFB = EJOKADHKEKG;
		GFDFONMPMOG.NDHGHLJMJKB = Singleton<IDIKFEAIMIJ>.Instance.PJPJILKCMFH.Count;
		GFDFONMPMOG.FFBODONHIOJ();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void ACBHGCHHPAP(int FBALCCPOKGO)
	{
		HPPOANECGOK.AGHJDBKCGEO = true;
		OBBAHOMKLNP();
	}

	public void BHMGLFGDPGC(int JFDBEBMJNEE)
	{
		PLNDEKDFFBJ = JFDBEBMJNEE;
		GFDFONMPMOG.OOBMAFNFHCM();
	}
}
