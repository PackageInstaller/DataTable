using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CJCNOJOHFLJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<OGLMIDJKPFM> BPAAKNDDFPP;

	private Vector2 BNAOENLMEBC = new Vector2(-135f, 135f);

	private int HBAKIOKHOFK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text GAPBBEOBNKF;

	private Text DCLHIBHKHKB;

	private Text PNDCIAEAIHM;

	private Button GDAFPBPJKPG;

	private GFButton NAOJFEMEPIJ;

	private Button MDOKDHOMPNJ;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController HCJADDNCAFI;

	private Image FOBCCEGPHCE;

	private void EDFHCMEEOFN()
	{
		var (num, num2) = Singleton<KCCEOAPFOEH>.Instance.EBJJGKIFCPO();
		if (Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL >= Singleton<KCCEOAPFOEH>.Instance.MBMKNNBPBHF)
		{
			ALECGJNLLNK.text = $"{num}/{num2}";
		}
		else
		{
			ALECGJNLLNK.text = $"{num}/{num2}";
		}
		GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + $"{Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL:D2}";
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void FPHGBJDCGAP(int FKIIPJDABHC)
	{
		if (FKIIPJDABHC == -1000001)
		{
			INEGDKFJAKL();
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		EDFHCMEEOFN();
		ENDAHHHFKBC();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BKLNOBHICGJ();
		LKPKEOCIFAI.MPKPFICCHGL.ForcePreLoadAll();
		List<OGLMIDJKPFM> list = LKPKEOCIFAI.MPKPFICCHGL.GetList();
		BPAAKNDDFPP = new List<OGLMIDJKPFM>(list);
		BPAAKNDDFPP.Sort((OGLMIDJKPFM a, OGLMIDJKPFM b) => (int)(a.JJDBINEHHEK - b.JJDBINEHHEK));
		BPAAKNDDFPP.Remove(BPAAKNDDFPP.get_Item(0));
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		OGLMIDJKPFM dMLAAAJAFLL = BPAAKNDDFPP.get_Item(JFDBEBMJNEE);
		(BPNAMLNEDMJ.DMLAAAJAFLL as KGAAHLFJKPE).PKBKGFGNFBL(dMLAAAJAFLL, KGDNPFDJANE);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		for (int i = 0; i < BPAAKNDDFPP.Count; i++)
		{
			if (Singleton<KCCEOAPFOEH>.Instance.MNFKPNIJELL(BPAAKNDDFPP.get_Item(i).CBLHHMLLKCE) == KCCEOAPFOEH.JAHPGAOJJPF.NotAchieved)
			{
				HBAKIOKHOFK = i;
				break;
			}
		}
		INEGDKFJAKL();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	public CJCNOJOHFLJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		KGAAHLFJKPE iMBDBDFDNLH = new KGAAHLFJKPE(BPNAMLNEDMJ.HEBBAPGFALO);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void HNGIDAKDBMF(GameObject PJIBLJBPEAO)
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

	private void BKLNOBHICGJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject PJIBLJBPEAO) =>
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
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FPACMHCIAJP;
		HCJADDNCAFI.PLPAJEHLGFB = IBKHNIKNMJB;
		HCJADDNCAFI.FNDPOPNPFMI = KFPHNKPNIPP;
	}

	private void ENDAHHHFKBC()
	{
		OGLMIDJKPFM oGLMIDJKPFM = null;
		foreach (OGLMIDJKPFM item in BPAAKNDDFPP)
		{
			if (item.CBLHHMLLKCE > Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL && JPKBLHJDOAI.MEKONCAOKFG(item.IGDDLLCCMPD) != "")
			{
				oGLMIDJKPFM = item;
				break;
			}
			if (JPKBLHJDOAI.MEKONCAOKFG(item.IGDDLLCCMPD) != "")
			{
				oGLMIDJKPFM = item;
			}
		}
		FOBCCEGPHCE.sprite = APCFNMEIDEM.FNKEFLJIMAK(oGLMIDJKPFM.BJCLDOAMCNB);
		DCLHIBHKHKB.text = oGLMIDJKPFM.IGDDLLCCMPD.EFBNCCHMFCE;
		PNDCIAEAIHM.text = HOMJKCMHFCE.OEFJKLGKDEC(800411, oGLMIDJKPFM.CBLHHMLLKCE);
		NAOJFEMEPIJ.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HCJADDNCAFI = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTargetList");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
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

	private void INEGDKFJAKL()
	{
		HCJADDNCAFI.NDHGHLJMJKB = BPAAKNDDFPP.Count;
		HCJADDNCAFI.OOBMAFNFHCM();
		HCJADDNCAFI.CHMBEHKCGJE(HBAKIOKHOFK);
	}

	private void KGDNPFDJANE(uint CBPPKGOOKKL)
	{
		Singleton<KCCEOAPFOEH>.Instance.CLIEPLLNGEP(new List<uint> { CBPPKGOOKKL }, (int FKIIPJDABHC) =>
		{
			if (FKIIPJDABHC == -1000001)
			{
				INEGDKFJAKL();
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
	}
}
