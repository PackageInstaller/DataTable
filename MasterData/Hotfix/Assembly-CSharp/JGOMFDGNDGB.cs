using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JGOMFDGNDGB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<CMMLIPOHEPF> NCFBMDNBJDH = new List<CMMLIPOHEPF>();

	private uint AJOLKBDEEKI;

	private Action LNBLOFLJEJC;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GCLONJHBHCB;

	private Text NDFELDJKECK;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private Animator EOBHELMIIEL;

	private RectTransform OMNDCGOBCGN;

	private void OONPCFFJLGJ()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		if (LNBLOFLJEJC != null)
		{
			LNBLOFLJEJC();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (DAJCDMAMFBD != null)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
			DAJCDMAMFBD = null;
		}
		GDAFPBPJKPG.onClick.RemoveListener(OONPCFFJLGJ);
		LNBLOFLJEJC = null;
		foreach (CMMLIPOHEPF item in NCFBMDNBJDH)
		{
			item.MHEEICBDOEE(HBBIHLOGEDB: true);
		}
	}

	[CompilerGenerated]
	private void OCCBOOBBCGD(object DMLAAAJAFLL)
	{
		GDAFPBPJKPG.interactable = true;
	}

	[CompilerGenerated]
	private void FCHHKKICFOG(HIDInputActionBinding BPHHALPPCME)
	{
		OONPCFFJLGJ();
	}

	public JGOMFDGNDGB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is object[] array)
		{
			AJOLKBDEEKI = (uint)array[0];
			LNBLOFLJEJC = (Action)array[1];
			GDAFPBPJKPG.onClick.AddListener(OONPCFFJLGJ);
			OMNDCGOBCGN.KJKHOEOBEPE(JLDANEKNAAH: false);
			EBPOFLJGDIC.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, (HIDInputActionBinding BPHHALPPCME) =>
			{
				OONPCFFJLGJ();
			}, PPMBNIEFEDN.Common_Submit);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GCLONJHBHCB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumBefore");
		NDFELDJKECK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumAfter");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		OMNDCGOBCGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAdditionEffect");
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		float pBJNMIALFIJ = (float)HNPDKPBBNJF.JKJOPJLNFIP(EOBHELMIIEL, "FadeIn");
		GDAFPBPJKPG.interactable = false;
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object DMLAAAJAFLL) =>
		{
			GDAFPBPJKPG.interactable = true;
		});
		LDMHEHEFKNL();
	}

	private void LDMHEHEFKNL()
	{
		OMNDCGOBCGN.KJKHOEOBEPE(JLDANEKNAAH: true);
		foreach (CMMLIPOHEPF item in NCFBMDNBJDH)
		{
			item.FCHGPGONDMM(IDJOLHPECMD: false);
		}
		DGKGGJCCNMH dGKGGJCCNMH = Singleton<IPOOJMGOLIE>.Instance.BNDPIFDNJPC(AJOLKBDEEKI);
		DGKGGJCCNMH dGKGGJCCNMH2 = Singleton<IPOOJMGOLIE>.Instance.KGNNIJPIBCB(AJOLKBDEEKI);
		if (dGKGGJCCNMH2 == null)
		{
			HNPDKPBBNJF.HCACLDKOOCC("curBonusGroupData is null");
			return;
		}
		uint iHCHOJFOAAJ = 0u;
		if (dGKGGJCCNMH == null)
		{
			GCLONJHBHCB.text = "-";
			NDFELDJKECK.text = dGKGGJCCNMH2.IHCHOJFOAAJ.ToString();
		}
		else
		{
			iHCHOJFOAAJ = dGKGGJCCNMH.NJAPFKJDJBP;
			GCLONJHBHCB.text = dGKGGJCCNMH.IHCHOJFOAAJ.ToString();
			NDFELDJKECK.text = dGKGGJCCNMH2.IHCHOJFOAAJ.ToString();
		}
		uint iHCHOJFOAAJ2 = dGKGGJCCNMH2.NJAPFKJDJBP;
		int num = HNPDKPBBNJF.PKJPHFKJKFG(DevelopProperty.None);
		int num2 = HNPDKPBBNJF.PKJPHFKJKFG(DevelopProperty.AllEnd);
		int num3 = 0;
		for (int i = num + 1; i <= num2 - 1; i++)
		{
			DevelopProperty developProperty = (DevelopProperty)i;
			if (developProperty != DevelopProperty.None)
			{
				int num4 = DHCBOKOAOOE.DBCGCFFKLEO(iHCHOJFOAAJ, developProperty);
				int num5 = DHCBOKOAOOE.DBCGCFFKLEO(iHCHOJFOAAJ2, developProperty);
				if (num5 - num4 > 0)
				{
					CMMLIPOHEPF cMMLIPOHEPF = new CMMLIPOHEPF(FAALMOIFKAC.GHHMGPGKEBD());
					cMMLIPOHEPF.HMDCFFBDPMH(developProperty, num4, num5, num3);
					cMMLIPOHEPF.FCHGPGONDMM(IDJOLHPECMD: true);
					num3++;
					NCFBMDNBJDH.Add(cMMLIPOHEPF);
				}
			}
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		AJOLKBDEEKI = 0u;
		NCFBMDNBJDH = null;
	}
}
