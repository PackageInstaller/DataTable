using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HBOKDKMIKMM
{
	private static readonly int IGCFMDGKKEH = Animator.StringToHash("isSelect");

	public uint NIGNAOPNOIE;

	public uint CBLHHMLLKCE;

	public int DOECKGKCLHN;

	private Action<HBOKDKMIKMM> DCOAMOPHAIN;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private Dictionary<HIDInputActionBinding, GFPSHintContainer> CPDAPODBEOE = new Dictionary<HIDInputActionBinding, GFPSHintContainer>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private ScrollListChild PNKPEMJINNA;

	private RectTransform NPNAHJFCGMJ;

	private Text JIPMHEBILAI;

	private Text NPJLCCAPBEP;

	private Text ILPJIAGEDAA;

	private RectTransform OKDDFIBONLK;

	private RectTransform OCEALFGBKCK;

	private RectTransform ECMDPHJNBHE;

	private RectTransform EGALHHIIMBF;

	private Animator KNLOEPNJDIK;

	public void DBIAJPAJEBI(string CBJNHMPKKCN, Action<HBOKDKMIKMM> NJDAGJHMCED = null)
	{
		IIOABMACGMK.SetAsLastSibling();
		GAPBBEOBNKF.text = "?";
		DCLHIBHKHKB.text = CBJNHMPKKCN;
		DCOAMOPHAIN = NJDAGJHMCED;
		PNKPEMJINNA.PNIJEOPHBEE();
		PNKPEMJINNA.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void LKEBJHHIOLG()
	{
		DCOAMOPHAIN?.Invoke(this);
	}

	public void FLALNIJDPHE(uint DONIJOKCEHD, uint JJDBINEHHEK, Action<HBOKDKMIKMM> NJDAGJHMCED = null)
	{
		KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(DONIJOKCEHD);
		IIOABMACGMK.SetAsLastSibling();
		DOECKGKCLHN = (int)((JJDBINEHHEK > kNILHBPDLDO.DIMJNKMKLIN.Count) ? (JJDBINEHHEK - kNILHBPDLDO.DIMJNKMKLIN.Count) : 0);
		JJDBINEHHEK = ((JJDBINEHHEK > kNILHBPDLDO.DIMJNKMKLIN.Count) ? ((uint)kNILHBPDLDO.DIMJNKMKLIN.Count) : JJDBINEHHEK);
		CBLHHMLLKCE = JJDBINEHHEK;
		kNILHBPDLDO.DIMJNKMKLIN.TryGetValue(JJDBINEHHEK, out var value);
		if (value != null)
		{
			DCLHIBHKHKB.text = value.LOFOELMBDBM.EFBNCCHMFCE;
			string text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(55L).NHIJNFCHPLL.EFBNCCHMFCE;
			GAPBBEOBNKF.text = text + JJDBINEHHEK;
			PNKPEMJINNA.KJKHOEOBEPE(JLDANEKNAAH: true);
			PNKPEMJINNA.PNIJEOPHBEE();
			NIGNAOPNOIE = DONIJOKCEHD;
			DCOAMOPHAIN = NJDAGJHMCED;
			ONMLNDAMDLL.PIAFCJPHELB(DONIJOKCEHD, JJDBINEHHEK, PNKPEMJINNA);
			if (JIPMHEBILAI != null)
			{
				NPNAHJFCGMJ.KJKHOEOBEPE(DOECKGKCLHN > 0);
				JIPMHEBILAI.text = DOECKGKCLHN.ToString();
				ILPJIAGEDAA.KJKHOEOBEPE(JLDANEKNAAH: false);
				NPJLCCAPBEP.KJKHOEOBEPE(JLDANEKNAAH: false);
				ECMDPHJNBHE.KJKHOEOBEPE(JLDANEKNAAH: false);
				EGALHHIIMBF.KJKHOEOBEPE(JLDANEKNAAH: false);
				OKDDFIBONLK.KJKHOEOBEPE(JLDANEKNAAH: false);
				OCEALFGBKCK.KJKHOEOBEPE(JLDANEKNAAH: false);
				KNLOEPNJDIK.SetInteger(GGKJCGLJEKO, 0);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		PNKPEMJINNA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpProfessionalList");
		NPNAHJFCGMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sign");
		JIPMHEBILAI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sign");
		NPJLCCAPBEP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AfterName");
		ILPJIAGEDAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AfterLv");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
		OCEALFGBKCK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUp");
		ECMDPHJNBHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDown");
		EGALHHIIMBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLost");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public void BFGECHNEGPH(bool NMBFAHLNFFF)
	{
		HIDInputBindPage component = IIOABMACGMK.GetComponent<HIDInputBindPage>();
		if (!component)
		{
			return;
		}
		foreach (HIDInputActionBinding item in component.inputBinding)
		{
			if (NMBFAHLNFFF)
			{
				if (CPDAPODBEOE.TryGetValue(item, out var value))
				{
					item.hintContainer = value;
				}
			}
			else
			{
				CPDAPODBEOE.set_Item(item, item.hintContainer);
				item.hintContainer = null;
			}
		}
	}

	public void KFOHAHEDAOP(uint DONIJOKCEHD, uint AHNPJPCHCPF, uint JJDBINEHHEK, Action<HBOKDKMIKMM> NJDAGJHMCED = null)
	{
		KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(DONIJOKCEHD);
		IIOABMACGMK.SetAsLastSibling();
		DOECKGKCLHN = (int)((JJDBINEHHEK > kNILHBPDLDO.DIMJNKMKLIN.Count) ? (JJDBINEHHEK - kNILHBPDLDO.DIMJNKMKLIN.Count) : 0);
		AHNPJPCHCPF = ((AHNPJPCHCPF > kNILHBPDLDO.DIMJNKMKLIN.Count) ? ((uint)kNILHBPDLDO.DIMJNKMKLIN.Count) : AHNPJPCHCPF);
		NPNAHJFCGMJ.KJKHOEOBEPE(JJDBINEHHEK > kNILHBPDLDO.DIMJNKMKLIN.Count);
		JIPMHEBILAI.text = (JJDBINEHHEK - kNILHBPDLDO.DIMJNKMKLIN.Count).ToString();
		JJDBINEHHEK = ((JJDBINEHHEK > kNILHBPDLDO.DIMJNKMKLIN.Count) ? ((uint)kNILHBPDLDO.DIMJNKMKLIN.Count) : JJDBINEHHEK);
		kNILHBPDLDO.DIMJNKMKLIN.TryGetValue(JJDBINEHHEK, out var value);
		if (value == null)
		{
			kNILHBPDLDO.DIMJNKMKLIN.TryGetValue(1u, out var value2);
			value = value2;
		}
		DCLHIBHKHKB.text = value.LOFOELMBDBM.EFBNCCHMFCE;
		NPJLCCAPBEP.text = value.LOFOELMBDBM.EFBNCCHMFCE;
		string text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(55L).NHIJNFCHPLL.EFBNCCHMFCE;
		GAPBBEOBNKF.text = text + AHNPJPCHCPF;
		ILPJIAGEDAA.text = text + JJDBINEHHEK;
		ECMDPHJNBHE.KJKHOEOBEPE(AHNPJPCHCPF > JJDBINEHHEK && JJDBINEHHEK != 0);
		EGALHHIIMBF.KJKHOEOBEPE(JJDBINEHHEK == 0);
		OKDDFIBONLK.KJKHOEOBEPE(AHNPJPCHCPF == 0);
		OCEALFGBKCK.KJKHOEOBEPE(AHNPJPCHCPF < JJDBINEHHEK && AHNPJPCHCPF != 0);
		ColorUtility.TryParseHtmlString("#607073", out var color);
		ColorUtility.TryParseHtmlString("#C8F5F8", out var color2);
		ColorUtility.TryParseHtmlString("#65DDFF", out var color3);
		ColorUtility.TryParseHtmlString("#FF654C", out var color4);
		ILPJIAGEDAA.color = color2;
		NPJLCCAPBEP.color = color2;
		GAPBBEOBNKF.color = color2;
		DCLHIBHKHKB.color = color2;
		if (AHNPJPCHCPF == 0)
		{
			GAPBBEOBNKF.color = color;
			DCLHIBHKHKB.color = color;
			ILPJIAGEDAA.color = color3;
		}
		else if (JJDBINEHHEK == 0)
		{
			ILPJIAGEDAA.color = color;
			NPJLCCAPBEP.color = color;
		}
		else if (JJDBINEHHEK > AHNPJPCHCPF)
		{
			ILPJIAGEDAA.color = color3;
		}
		else if (JJDBINEHHEK < AHNPJPCHCPF)
		{
			ILPJIAGEDAA.color = color4;
		}
		PNKPEMJINNA.KJKHOEOBEPE(JLDANEKNAAH: true);
		PNKPEMJINNA.PNIJEOPHBEE();
		NIGNAOPNOIE = DONIJOKCEHD;
		CBLHHMLLKCE = JJDBINEHHEK;
		DCOAMOPHAIN = NJDAGJHMCED;
		ONMLNDAMDLL.PIAFCJPHELB(DONIJOKCEHD, JJDBINEHHEK, PNKPEMJINNA);
		int value3 = ((JJDBINEHHEK != AHNPJPCHCPF) ? 1 : 0);
		KNLOEPNJDIK.Rebind();
		KNLOEPNJDIK.SetInteger(GGKJCGLJEKO, value3);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void GPLHLIGDEKI(bool NMBFAHLNFFF)
	{
		FFMKONOGMHJ.enabled = NMBFAHLNFFF;
	}

	public void MHEEICBDOEE()
	{
	}

	private void HBACGGGLJHI()
	{
		FFMKONOGMHJ.ABKMCKCGHPF(LKEBJHHIOLG);
	}

	public void DLJNLGFJHMH(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public HBOKDKMIKMM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (FFMKONOGMHJ != null)
		{
			HBACGGGLJHI();
		}
	}
}
