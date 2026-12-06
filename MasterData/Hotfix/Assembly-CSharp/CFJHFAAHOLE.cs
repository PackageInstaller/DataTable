using System;
using System.Collections.Generic;
using System.Linq;
using AVG3DSystem;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CFJHFAAHOLE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class CLIIIALLEJC
	{
		public uint PGOIBKFGLIA;

		public NOIEPNFADMM COCHMNAMING;

		public Action<NOIEPNFADMM, uint> FNACMNIMDPC;

		public CLIIIALLEJC()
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

	private CLIIIALLEJC PMPAIBDPJIO;

	private List<NPPJKBBDDNG> LLJCONBPKLB = new List<NPPJKBBDDNG>();

	private List<NPPJKBBDDNG> NEDBCBGGHHL = new List<NPPJKBBDDNG>();

	private List<AMNCOLGCLID> HDANAPBJIMC = new List<AMNCOLGCLID>();

	private BNKGJMBHHJP AOLEDKHPKLD;

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private string FCGKFDPAGAP = "Assets/_UI/UIRes/Sprites/Lobby/Icon_LobbyBtn_Minigame.png";

	private string FDJMBFIFPFE = "Assets/_UI/UIRes/Sprites/Lobby/Icon_LobbyBtn_Select.png";

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private ScrollListChild FAALMOIFKAC;

	private Button GDAFPBPJKPG;

	private Button LJGMIJIELDI;

	private Animator KNLOEPNJDIK;

	private GFButton JBFMOOFOICK;

	private RectTransform FDDGDHBPLOO;

	private Text JBNDMDKEBBE;

	private void KCKMOHCANIL(Transform DLIGBMMHIGP, Transform JKPIDIJHDNN, bool JLDANEKNAAH)
	{
		RectTransform component = JKPIDIJHDNN.GetComponent<RectTransform>();
		AMNCOLGCLID aMNCOLGCLID = new AMNCOLGCLID(DLIGBMMHIGP);
		HDANAPBJIMC.Add(aMNCOLGCLID);
		RectTransform component2 = aMNCOLGCLID.IIOABMACGMK.GetComponent<RectTransform>();
		Vector3 localPosition = DLIGBMMHIGP.GetChild(0).localPosition;
		Vector3 lLMIPOFIFOC = DLIGBMMHIGP.InverseTransformPoint(JKPIDIJHDNN.position);
		lLMIPOFIFOC.x -= component.sizeDelta.x;
		aMNCOLGCLID.PDHGAEEHAEC(localPosition, lLMIPOFIFOC);
		Color dEMILDDLMBN = (JLDANEKNAAH ? BJELBPNBMGF.JPDCCPKBBJJ("ff7200") : BJELBPNBMGF.JPDCCPKBBJJ("ffffff"));
		dEMILDDLMBN.a = (JLDANEKNAAH ? 1f : 0.2f);
		aMNCOLGCLID.JEDOLDGHLKB(dEMILDDLMBN);
		if ((double)Mathf.Abs(localPosition.y - lLMIPOFIFOC.y) < 0.1)
		{
			component2.sizeDelta = new Vector2(component2.sizeDelta.x, 3f);
		}
	}

	private void ELJPMJFFLGJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (AMNCOLGCLID item in HDANAPBJIMC)
		{
			item.MHEEICBDOEE();
		}
		HDANAPBJIMC.Clear();
		uint pGOIBKFGLIA = PMPAIBDPJIO.PGOIBKFGLIA;
		HEPPGHDNINF hEPPGHDNINF = Singleton<BMJJNJKOHMM>.Instance.KMAKJNJGHJJ(pGOIBKFGLIA);
		int num = 0;
		foreach (NPPJKBBDDNG item2 in LLJCONBPKLB)
		{
			num++;
			if (hEPPGHDNINF.ELOKLGCOAEB.TryGetValue(item2.PLIAKPIMEOB.GICFPAGICGE, out var value))
			{
				item2.KKHFMENKIPH(value, HIHEFJJNAHF: false, num, PNOLHDFFIBL);
			}
		}
		num = 0;
		foreach (NPPJKBBDDNG item3 in NEDBCBGGHHL)
		{
			num++;
			if (hEPPGHDNINF.ELOKLGCOAEB.TryGetValue(item3.PLIAKPIMEOB.GICFPAGICGE, out var value2))
			{
				item3.KKHFMENKIPH(value2, HIHEFJJNAHF: true, num);
			}
		}
		LNLABFDCFOK();
	}

	public CFJHFAAHOLE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void LNLABFDCFOK()
	{
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(MLLNNPOCEDM.AJCPPGBMDJO());
		NPPJKBBDDNG nPPJKBBDDNG = null;
		for (int i = 0; i < LLJCONBPKLB.Count; i++)
		{
			NPPJKBBDDNG nPPJKBBDDNG2 = LLJCONBPKLB.get_Item(i);
			if (nPPJKBBDDNG != null)
			{
				foreach (KeyValuePair<uint, Transform> item in nPPJKBBDDNG.DCKCFFLOLNJ)
				{
					KeyValuePair<uint, Transform> keyValuePair = nPPJKBBDDNG2.OCKIPDCAHKF.First();
					bool flag = Singleton<BMJJNJKOHMM>.Instance.NKFINFALILP(item.Key);
					bool flag2 = Singleton<BMJJNJKOHMM>.Instance.FIJFECHLGDD(keyValuePair.Key);
					KCKMOHCANIL(item.Value, keyValuePair.Value, flag & flag2);
				}
			}
			if (NEDBCBGGHHL.Count <= i)
			{
				continue;
			}
			NPPJKBBDDNG nPPJKBBDDNG3 = NEDBCBGGHHL.get_Item(i);
			foreach (KeyValuePair<uint, Transform> item2 in nPPJKBBDDNG3.OCKIPDCAHKF)
			{
				KeyValuePair<uint, Transform> keyValuePair2 = nPPJKBBDDNG2.DCKCFFLOLNJ.First();
				KeyValuePair<uint, Transform> keyValuePair3 = item2;
				bool flag3 = Singleton<BMJJNJKOHMM>.Instance.FIJFECHLGDD(keyValuePair2.Key);
				bool flag4 = Singleton<BMJJNJKOHMM>.Instance.NKFINFALILP(keyValuePair3.Key);
				KCKMOHCANIL(keyValuePair2.Value, keyValuePair3.Value, flag3 & flag4);
			}
			nPPJKBBDDNG = nPPJKBBDDNG3;
		}
	}

	private void LOFBAAKDEGH()
	{
		PMPAIBDPJIO.FNACMNIMDPC?.Invoke(PMPAIBDPJIO.COCHMNAMING, AOLEDKHPKLD.GICFPAGICGE);
	}

	private void HBACGGGLJHI()
	{
		LJGMIJIELDI.ABKMCKCGHPF(LOFBAAKDEGH);
		JBFMOOFOICK.ABKMCKCGHPF(NLDOADIGHNG);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		PMPAIBDPJIO = (CLIIIALLEJC)MMCIMBBDCPD.CEGOMBCLFEM;
		CABFAEFNFJI();
		HBACGGGLJHI();
		try
		{
			KFJCIKOPLPF();
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
		Singleton<MessageSystemEx>.Instance.AddListener(41606u, ELJPMJFFLGJ);
		CPABNECANMF(KeyCode.Escape, JBFMOOFOICK);
	}

	private void NLDOADIGHNG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		AOLEDKHPKLD?.NKKEJDKGIKJ(GFDABLKFBKG: true);
		LLJCONBPKLB.Clear();
		NEDBCBGGHHL.Clear();
		foreach (AMNCOLGCLID item in HDANAPBJIMC)
		{
			item.MHEEICBDOEE();
		}
		HDANAPBJIMC.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(41606u, ELJPMJFFLGJ);
		HBOFFMCBFLO(KeyCode.Escape);
	}

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		if (AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.PKDGPAJBEAC)
		{
			Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		LNLABFDCFOK();
	}

	private void PNOLHDFFIBL(BNKGJMBHHJP MNAEFDEKGGD)
	{
		AOLEDKHPKLD?.NKKEJDKGIKJ(GFDABLKFBKG: false);
		AOLEDKHPKLD = MNAEFDEKGGD;
		bool flag = Singleton<BMJJNJKOHMM>.Instance.FIJFECHLGDD(MNAEFDEKGGD.GICFPAGICGE);
		bool flag2 = Singleton<BMJJNJKOHMM>.Instance.DNEBAMBOAPE(MNAEFDEKGGD.GICFPAGICGE);
		LJGMIJIELDI.KJKHOEOBEPE(flag);
		FDDGDHBPLOO.KJKHOEOBEPE(!flag);
		LuaBindingNew component = LJGMIJIELDI.GetComponent<LuaBindingNew>();
		if (component != null)
		{
			component.GMBACJEEACH<Text>("mText_Name").IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(flag2 ? 800125 : 800123));
			component.GMBACJEEACH<Image>("mImg_Icon_Btn").NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(flag2 ? FCGKFDPAGAP : FDJMBFIFPFE));
		}
		MNAEFDEKGGD.NKKEJDKGIKJ(GFDABLKFBKG: true);
	}

	private void KFJCIKOPLPF()
	{
		if (PMPAIBDPJIO?.COCHMNAMING == null)
		{
			return;
		}
		uint pGOIBKFGLIA = PMPAIBDPJIO.PGOIBKFGLIA;
		HEPPGHDNINF hEPPGHDNINF = Singleton<BMJJNJKOHMM>.Instance.KMAKJNJGHJJ(pGOIBKFGLIA);
		if (hEPPGHDNINF == null)
		{
			return;
		}
		MDPHBEDHNFI.text = PMPAIBDPJIO.COCHMNAMING.JIKLFKMPINJ.EFBNCCHMFCE;
		FAALMOIFKAC.PNIJEOPHBEE();
		FAALMOIFKAC.GetComponentInParent<ScrollRect>().verticalNormalizedPosition = 1f;
		int num = 0;
		foreach (KeyValuePair<uint, HEPPGHDNINF.ICIAMANHJCM> item in hEPPGHDNINF.ELOKLGCOAEB)
		{
			NPPJKBBDDNG nPPJKBBDDNG = new NPPJKBBDDNG(FAALMOIFKAC.JBJILGPFMHJ());
			LLJCONBPKLB.Add(nPPJKBBDDNG);
			num++;
			nPPJKBBDDNG.KKHFMENKIPH(item.Value, HIHEFJJNAHF: false, num, PNOLHDFFIBL);
			NPPJKBBDDNG nPPJKBBDDNG2 = new NPPJKBBDDNG(FAALMOIFKAC.JBJILGPFMHJ());
			nPPJKBBDDNG2.KKHFMENKIPH(item.Value, HIHEFJJNAHF: true, num);
			NEDBCBGGHHL.Add(nPPJKBBDDNG2);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		LJGMIJIELDI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGo");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		JBFMOOFOICK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close_1");
		FDDGDHBPLOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDisable");
		JBNDMDKEBBE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDisabled");
	}
}
