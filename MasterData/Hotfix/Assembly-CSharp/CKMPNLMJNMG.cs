using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CKMPNLMJNMG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DMEKKOFAJEL
	{
		public Text DCLHIBHKHKB;

		public Text ALECGJNLLNK;

		public DMEKKOFAJEL(Transform OIAPNLFMIFI, PPBLPOHELCD EFKLPICPEEE)
		{
			LuaBindingNew component = OIAPNLFMIFI.GetComponent<LuaBindingNew>();
			DCLHIBHKHKB = component.JOKJKBCBJAG("mText_Name") as Text;
			ALECGJNLLNK = component.JOKJKBCBJAG("mText_Num") as Text;
			if (DCLHIBHKHKB != null)
			{
				DCLHIBHKHKB.text = EFKLPICPEEE.HOPJAANEKAM.JNBNDPLPCHO.EFBNCCHMFCE;
			}
			if (ALECGJNLLNK != null)
			{
				int pOBKJLPPEFL = EFKLPICPEEE.POBKJLPPEFL;
				DOJMNCEFIOO hOPJAANEKAM = EFKLPICPEEE.HOPJAANEKAM;
				string text = pOBKJLPPEFL.ToString();
				if (hOPJAANEKAM.PEHPKKFOKGN == 2)
				{
					text = MHCKECCEIAH.BJCPODKDEGO(pOBKJLPPEFL);
				}
				ALECGJNLLNK.text = "+" + text;
			}
		}
	}

	public class PBNOKHJGCBP
	{
		public Text AKHHNPEEKOE;

		public PBNOKHJGCBP(Transform OIAPNLFMIFI, PPBLPOHELCD EFKLPICPEEE)
		{
			LuaBindingNew component = OIAPNLFMIFI.GetComponent<LuaBindingNew>();
			AKHHNPEEKOE = component.JOKJKBCBJAG("mTextFit_ProficiencyDescribe") as Text;
			if (AKHHNPEEKOE != null)
			{
				AKHHNPEEKOE.text = HOMJKCMHFCE.OEFJKLGKDEC(252010, EFKLPICPEEE.HOPJAANEKAM.JNBNDPLPCHO.EFBNCCHMFCE);
			}
		}
	}

	private PACDLCIAFCK HGCCOLKLDEG;

	private IDisposable GCPHOMIJDPB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private Image MPGMPIKJAEI;

	private Image OKPEIDJDKMK;

	private Image HJJFKAAPBBD;

	private Image MFKJAPBBBAB;

	private RectTransform OPKKJDLCEAB;

	private RectTransform AEBAMEABOIO;

	private RectTransform HFIFOOHKIBM;

	private RectTransform MDFIJJNGHLI;

	private RectTransform DDCIJKBBDBN;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		GCPHOMIJDPB?.Dispose();
		GDAFPBPJKPG.ABKMCKCGHPF(null);
	}

	[CompilerGenerated]
	private void BGHFPDBPOOC(long EPKAPFGDHLC)
	{
		GDAFPBPJKPG.ABKMCKCGHPF(() =>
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PKBKGFGNFBL()
	{
		MPGMPIKJAEI.sprite = APCFNMEIDEM.LEBANBDENFK(HGCCOLKLDEG.HJANMMINPGN);
		OKPEIDJDKMK.sprite = APCFNMEIDEM.NBGFBKGKBJN("Icon_BulletHit_PolarityPlus_S");
		HJJFKAAPBBD.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)HGCCOLKLDEG.LLHOLOLDGHL, HJJFKAAPBBD.color.a);
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)HGCCOLKLDEG.LLHOLOLDGHL, MFKJAPBBBAB.color.a);
		HABMCHPHLKJ();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MDJHMHCIJPO();
	}

	public CKMPNLMJNMG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		HGCCOLKLDEG = (PACDLCIAFCK)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	private void HABMCHPHLKJ()
	{
		FGLCMLIOPLN();
		IGPBABIFLLP();
	}

	private void IGPBABIFLLP()
	{
		List<PPBLPOHELCD> nPFPOGHDAFD = HGCCOLKLDEG.NPFPOGHDAFD;
		int childCount = OPKKJDLCEAB.childCount;
		if (childCount > nPFPOGHDAFD.Count)
		{
			for (int num = childCount - 1; num >= nPFPOGHDAFD.Count; num--)
			{
				OPKKJDLCEAB.GetChild(num).KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		for (int i = 0; i < nPFPOGHDAFD.Count; i++)
		{
			Transform oIAPNLFMIFI = ((i >= OPKKJDLCEAB.childCount) ? UnityEngine.Object.Instantiate(AEBAMEABOIO, OPKKJDLCEAB, worldPositionStays: false) : OPKKJDLCEAB.GetChild(i));
			new PBNOKHJGCBP(oIAPNLFMIFI, nPFPOGHDAFD.get_Item(i));
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		MPGMPIKJAEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PartsIcon");
		OKPEIDJDKMK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PolarityIcon");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		OPKKJDLCEAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OtherPartsSkillDescribe");
		AEBAMEABOIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartsSkill1");
		HFIFOOHKIBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute");
		MDFIJJNGHLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute1");
		DDCIJKBBDBN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AdditionEffect");
	}

	private void FGLCMLIOPLN()
	{
		List<PPBLPOHELCD> nPFPOGHDAFD = HGCCOLKLDEG.NPFPOGHDAFD;
		int childCount = HFIFOOHKIBM.childCount;
		if (childCount > nPFPOGHDAFD.Count)
		{
			for (int num = childCount - 1; num >= nPFPOGHDAFD.Count; num--)
			{
				HFIFOOHKIBM.GetChild(num).KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		for (int i = 0; i < nPFPOGHDAFD.Count; i++)
		{
			Transform oIAPNLFMIFI = ((i >= HFIFOOHKIBM.childCount) ? UnityEngine.Object.Instantiate(MDFIJJNGHLI, HFIFOOHKIBM, worldPositionStays: false) : HFIFOOHKIBM.GetChild(i));
			new DMEKKOFAJEL(oIAPNLFMIFI, nPFPOGHDAFD.get_Item(i));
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

	[CompilerGenerated]
	private void APHCLOOFNKE()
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

	private void MDJHMHCIJPO()
	{
		GCPHOMIJDPB?.Dispose();
		GCPHOMIJDPB = Observable.Timer(TimeSpan.FromSeconds(0.33000001311302185)).Subscribe((long EPKAPFGDHLC) =>
		{
			GDAFPBPJKPG.ABKMCKCGHPF(() =>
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
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PKBKGFGNFBL();
	}
}
