using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MHPOOIDJLNK
{
	private enum HEKEFKDMICK
	{
		Overview,
		Part,
		Plugin
	}

	private class AHFOKOPKOJJ
	{
		private readonly Text CBJFCPEKEPN;

		private readonly Text FMJJMJLKOPC;

		public void PKBKGFGNFBL(string LOFOELMBDBM, string IMBDBDFDNLH)
		{
			if (CBJFCPEKEPN != null)
			{
				CBJFCPEKEPN.text = LOFOELMBDBM;
			}
			if (FMJJMJLKOPC != null)
			{
				FMJJMJLKOPC.text = IMBDBDFDNLH;
			}
		}

		public AHFOKOPKOJJ(Transform IIHMKDNGOAA)
		{
			if (!(IIHMKDNGOAA == null))
			{
				CBJFCPEKEPN = IIHMKDNGOAA.Find("Root/Text_Name")?.GetComponent<Text>();
				FMJJMJLKOPC = IIHMKDNGOAA.Find("Root/Text_Num")?.GetComponent<Text>();
			}
		}
	}

	[CompilerGenerated]
	private sealed class PENKIAHJPIB
	{
		public int clickSlotIndex;

		public MHPOOIDJLNK _003C_003E4__this;

		internal void KGFOAFBBFIN()
		{
			_003C_003E4__this.CFKELKMCIAJ(clickSlotIndex, PCINBPMCAAH: true);
		}

		public PENKIAHJPIB()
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

	[CompilerGenerated]
	private sealed class DMGFMJEFOEC
	{
		public bool clickUnlocked;

		public uint clickNeedStar;

		public int clickSlotIndex;

		public MHPOOIDJLNK _003C_003E4__this;

		public DMGFMJEFOEC()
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

		internal void JLHOGDDHPKB()
		{
			if (!clickUnlocked)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2028037, clickNeedStar));
			}
			else
			{
				_003C_003E4__this.CFKELKMCIAJ(clickSlotIndex, PCINBPMCAAH: false);
			}
		}
	}

	private const int JNLJKBCJLEA = 4;

	public Action<uint> FLLFACFFEFA;

	private uint GLMHFKJLMDP;

	private uint EICKOKPLAJM;

	private HEKEFKDMICK KALELNHKEBM;

	private readonly List<EODPEJKFGGI> BCCFBGMAEJO = new List<EODPEJKFGGI>();

	private readonly List<LNENNOMAAOK> DPNLMALLGMB = new List<LNENNOMAAOK>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform OOMFNDCEKIO;

	private Button JCOBJJJFBOK;

	private Button EPDEACPCPND;

	private Button BILDHMJEJHC;

	private ScrollListChild EBACMEIOEBG;

	private ScrollListChild AIKLELPEENA;

	private RectTransform OBOEPKHJEBJ;

	private ScrollListChild FMFIOOOADGL;

	private ScrollListChild KLIFBFEJFBN;

	private RectTransform KKGFAPDMHDC;

	private Animator KNLOEPNJDIK;

	private Text KKCAKFGEILN;

	private Image JOHIBGPDAMP;

	private GFButton DDEOABANBJP;

	private Text DOAJLEEHMAH;

	private Image DEAACEKKILK;

	private RectTransform KCGIKAENBEF;

	private void BBFBENIKEGN(HEKEFKDMICK IEILGMKCPBD)
	{
		KALELNHKEBM = IEILGMKCPBD;
		if (JCOBJJJFBOK != null)
		{
			JCOBJJJFBOK.interactable = IEILGMKCPBD != HEKEFKDMICK.Overview;
		}
		if (EPDEACPCPND != null)
		{
			EPDEACPCPND.interactable = IEILGMKCPBD != HEKEFKDMICK.Part;
		}
		if (BILDHMJEJHC != null)
		{
			BILDHMJEJHC.interactable = IEILGMKCPBD != HEKEFKDMICK.Plugin;
		}
		KPADGFJIDEO();
	}

	private void CFKELKMCIAJ(int MFKPKHGPOCK, bool PCINBPMCAAH)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponPluginPanel, new GHKDIHOMDOO.PDJGACEFIHJ
		{
			EICKOKPLAJM = EICKOKPLAJM,
			MFKPKHGPOCK = MFKPKHGPOCK,
			PCINBPMCAAH = PCINBPMCAAH
		});
	}

	private void LDOBFOJAKNP()
	{
		if (BCCFBGMAEJO.Count <= 0 && !(EBACMEIOEBG == null))
		{
			EBACMEIOEBG.KJKHOEOBEPE(JLDANEKNAAH: true);
			for (int i = 0; i < 4; i++)
			{
				EODPEJKFGGI eODPEJKFGGI = new EODPEJKFGGI(EBACMEIOEBG.GHHMGPGKEBD());
				eODPEJKFGGI.AGHHMENBCAK(IDJOLHPECMD: true);
				BCCFBGMAEJO.Add(eODPEJKFGGI);
			}
		}
	}

	public void MGOPHNFALDN(uint AJKCLLCOBJB)
	{
		if (AJKCLLCOBJB != 0 && AJKCLLCOBJB != GLMHFKJLMDP)
		{
			FLLFACFFEFA?.Invoke(AJKCLLCOBJB);
		}
	}

	public MHPOOIDJLNK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JEIGOIJOOID();
		if (DDEOABANBJP != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(DDEOABANBJP).onClick = COPPBLPHCKG;
		}
	}

	[CompilerGenerated]
	private void IPBFCKEDLIL(GameObject BPHHALPPCME)
	{
		BBFBENIKEGN(HEKEFKDMICK.Plugin);
	}

	private void OBOPBKDKHHB()
	{
		NPFNIPMDBEL();
		if (GLMHFKJLMDP != 0)
		{
			if (JOHIBGPDAMP != null)
			{
				JOHIBGPDAMP.NOKAKOLECDM(APCFNMEIDEM.CDALNEDOMKA(GLMHFKJLMDP));
			}
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
			if (KKCAKFGEILN != null)
			{
				KKCAKFGEILN.text = ((dataById != null && dataById.MOLMKCBPIAH != null) ? dataById.MOLMKCBPIAH.EFBNCCHMFCE : string.Empty);
			}
			if (DEAACEKKILK != null && dataById != null)
			{
				DEAACEKKILK.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
			}
		}
	}

	private void JPHDJNMPDND(int CCFNJIAIHMB)
	{
		if (!(AIKLELPEENA == null) && DPNLMALLGMB.Count != CCFNJIAIHMB)
		{
			LIGNFDKOHHH();
			AIKLELPEENA.KJKHOEOBEPE(JLDANEKNAAH: true);
			for (int i = 0; i < CCFNJIAIHMB; i++)
			{
				LNENNOMAAOK lNENNOMAAOK = new LNENNOMAAOK(AIKLELPEENA.GHHMGPGKEBD());
				lNENNOMAAOK.AGHHMENBCAK(IDJOLHPECMD: true);
				DPNLMALLGMB.Add(lNENNOMAAOK);
			}
		}
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < BCCFBGMAEJO.Count; i++)
		{
			BCCFBGMAEJO.get_Item(i)?.MHEEICBDOEE();
		}
		BCCFBGMAEJO.Clear();
		LIGNFDKOHHH();
	}

	private void AHBEFEFIEKB(Dictionary<int, int> EEKIPHJHNOP, List<uint> HMCKGIABEOB)
	{
		GDHAKPPDOJN gDHAKPPDOJN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP);
		if (gDHAKPPDOJN?.PPBLDKLONID == null)
		{
			return;
		}
		for (int i = 0; i < gDHAKPPDOJN.PPBLDKLONID.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = gDHAKPPDOJN.PPBLDKLONID[i];
			if (nJEDNGHNLKB == null || nJEDNGHNLKB.LPPNHNIELOA == 0)
			{
				continue;
			}
			IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(nJEDNGHNLKB.LPPNHNIELOA, ignoreEmpty: true);
			if (dataById != null)
			{
				if (dataById.ABPPMKJLBDD != 0)
				{
					IFJGEHOFBAO(EEKIPHJHNOP, LKPKEOCIFAI.DFHEMHCEMCP.GetDataById(dataById.ABPPMKJLBDD, ignoreEmpty: true)?.NOMENHIKNNL);
				}
				if (dataById.FKHJJNNIENF != 0)
				{
					HMCKGIABEOB.Add(dataById.FKHJJNNIENF);
				}
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void NPFNIPMDBEL()
	{
		if (!(KCGIKAENBEF == null))
		{
			KCGIKAENBEF.KJKHOEOBEPE(JGJAENBAPKF());
		}
	}

	private bool JAJNOJEGJEP()
	{
		int num = (Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM) ? MHJIIPMGNOD.NLFJOMJLAKP() : MHJIIPMGNOD.ICBGDMFOPCH());
		for (int i = 0; i < num; i++)
		{
			if (MHJIIPMGNOD.LMPKJCMNIEN(EICKOKPLAJM, i, out var _))
			{
				return true;
			}
		}
		return false;
	}

	private void KPADGFJIDEO()
	{
		AKMKEGAHMBL(FMFIOOOADGL);
		AKMKEGAHMBL(KLIFBFEJFBN);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<uint> list = new List<uint>();
		bool num = KALELNHKEBM == HEKEFKDMICK.Overview || KALELNHKEBM == HEKEFKDMICK.Part;
		bool flag = KALELNHKEBM == HEKEFKDMICK.Overview || KALELNHKEBM == HEKEFKDMICK.Plugin;
		if (num)
		{
			AHBEFEFIEKB(dictionary, list);
		}
		if (flag)
		{
			BKOMIOLNDDD(dictionary, list);
		}
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (MHJIIPMGNOD.BLIHCIBNHFD(LKPKEOCIFAI.JOADBBHMNJO.GetDataById(item.Key, ignoreEmpty: true), item.Value))
			{
				list2.Add(item.Key);
			}
		}
		list2.Sort();
		List<AIDEPNELMKP> list3 = new List<AIDEPNELMKP>();
		for (int i = 0; i < list.Count; i++)
		{
			AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(list.get_Item(i), ignoreEmpty: true);
			if (dataById != null)
			{
				list3.Add(dataById);
			}
		}
		bool flag2 = list2.Count > 0;
		bool flag3 = list3.Count > 0;
		bool flag4 = flag2 | flag3;
		OOMFNDCEKIO.KJKHOEOBEPE(flag4);
		OBOEPKHJEBJ.KJKHOEOBEPE(!flag4);
		if (!flag4)
		{
			int iPHIGCPAMGO = 2028042;
			if (KALELNHKEBM == HEKEFKDMICK.Part)
			{
				iPHIGCPAMGO = 2028052;
			}
			else if (KALELNHKEBM == HEKEFKDMICK.Plugin)
			{
				iPHIGCPAMGO = (JAJNOJEGJEP() ? 2028053 : 2026029);
			}
			if (DOAJLEEHMAH != null)
			{
				DOAJLEEHMAH.text = HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO);
			}
			return;
		}
		FMFIOOOADGL.KJKHOEOBEPE(flag2);
		KLIFBFEJFBN.KJKHOEOBEPE(flag3);
		if (flag2 && FMFIOOOADGL != null)
		{
			for (int j = 0; j < list2.Count; j++)
			{
				int num2 = list2.get_Item(j);
				HEOKCNMKBJH dataById2 = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(num2, ignoreEmpty: true);
				new AHFOKOPKOJJ(FMFIOOOADGL.GHHMGPGKEBD()).PKBKGFGNFBL(dataById2.LNCOPPOEFLL.EFBNCCHMFCE, MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)num2, dictionary.get_Item(num2)));
			}
		}
		if (flag3 && KLIFBFEJFBN != null)
		{
			for (int k = 0; k < list3.Count; k++)
			{
				new CBCLKFGOEII.NOEANKOHNJB(KLIFBFEJFBN.GHHMGPGKEBD()).MEGBENKDIPG(list3.get_Item(k).LFGKLDPELDJ.EFBNCCHMFCE);
			}
		}
	}

	[CompilerGenerated]
	private void ILEAJEIHPGP(GameObject BPHHALPPCME)
	{
		BBFBENIKEGN(HEKEFKDMICK.Overview);
	}

	private void BDILNFHOFJD()
	{
		LDOBFOJAKNP();
		RepeatedField<NJEDNGHNLKB> repeatedField = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP)?.PPBLDKLONID;
		for (int i = 0; i < BCCFBGMAEJO.Count; i++)
		{
			PENKIAHJPIB CS_0024_003C_003E8__locals4 = new PENKIAHJPIB();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			int num = BCCFBGMAEJO.Count - 1 - i;
			NJEDNGHNLKB oIAPNLFMIFI = ((repeatedField != null && num < repeatedField.Count) ? repeatedField[num] : null);
			CS_0024_003C_003E8__locals4.clickSlotIndex = num;
			BCCFBGMAEJO.get_Item(i).PKBKGFGNFBL(oIAPNLFMIFI, num, GLMHFKJLMDP, EICKOKPLAJM, () =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.CFKELKMCIAJ(CS_0024_003C_003E8__locals4.clickSlotIndex, PCINBPMCAAH: true);
			});
			BCCFBGMAEJO.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	private void OGKHBFHDDLM()
	{
		bool flag = Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM);
		NJEDNGHNLKB jFAPFGPBLIB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM);
		int num = (flag ? MHJIIPMGNOD.NLFJOMJLAKP() : MHJIIPMGNOD.ICBGDMFOPCH());
		KKGFAPDMHDC.KJKHOEOBEPE(num < 3);
		JPHDJNMPDND(num);
		for (int i = 0; i < DPNLMALLGMB.Count; i++)
		{
			DMGFMJEFOEC CS_0024_003C_003E8__locals8 = new DMGFMJEFOEC();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			int num2 = DPNLMALLGMB.Count - 1 - i;
			uint kOKKEMABOMA = MHJIIPMGNOD.BOCFAOLPCHD(jFAPFGPBLIB, num2);
			CS_0024_003C_003E8__locals8.clickSlotIndex = num2;
			bool flag2 = MHJIIPMGNOD.LMPKJCMNIEN(EICKOKPLAJM, num2, out var KFNNAIHCEID);
			CS_0024_003C_003E8__locals8.clickNeedStar = KFNNAIHCEID;
			CS_0024_003C_003E8__locals8.clickUnlocked = flag2;
			DPNLMALLGMB.get_Item(i).PKBKGFGNFBL(kOKKEMABOMA, () =>
			{
				if (!CS_0024_003C_003E8__locals8.clickUnlocked)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2028037, CS_0024_003C_003E8__locals8.clickNeedStar));
				}
				else
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.CFKELKMCIAJ(CS_0024_003C_003E8__locals8.clickSlotIndex, PCINBPMCAAH: false);
				}
			}, num2, EICKOKPLAJM, flag2);
			DPNLMALLGMB.get_Item(i).ILNKJDLPCLL(!flag2);
			DPNLMALLGMB.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	private void JEIGOIJOOID()
	{
		if (JCOBJJJFBOK != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(JCOBJJJFBOK).onClick = (GameObject BPHHALPPCME) =>
			{
				BBFBENIKEGN(HEKEFKDMICK.Overview);
			};
		}
		if (EPDEACPCPND != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(EPDEACPCPND).onClick = (GameObject BPHHALPPCME) =>
			{
				BBFBENIKEGN(HEKEFKDMICK.Part);
			};
		}
		if (BILDHMJEJHC != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(BILDHMJEJHC).onClick = (GameObject BPHHALPPCME) =>
			{
				BBFBENIKEGN(HEKEFKDMICK.Plugin);
			};
		}
	}

	private void LIGNFDKOHHH()
	{
		for (int i = 0; i < DPNLMALLGMB.Count; i++)
		{
			DPNLMALLGMB.get_Item(i)?.MHEEICBDOEE();
			if (DPNLMALLGMB.get_Item(i)?.IIOABMACGMK != null)
			{
				UnityEngine.Object.Destroy(DPNLMALLGMB.get_Item(i).IIOABMACGMK.gameObject);
			}
		}
		DPNLMALLGMB.Clear();
	}

	public void BAIOJFFPONF()
	{
		if (!(KNLOEPNJDIK == null))
		{
			KNLOEPNJDIK.ResetTrigger("FadeOut");
			KNLOEPNJDIK.SetTrigger("FadeOut");
		}
	}

	private void COPPBLPHCKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponSkinChrChangeDialog, new NBDOLFOBKKP.KNOKMELACEA
		{
			GLMHFKJLMDP = GLMHFKJLMDP,
			GEJNCOCBAIO = true,
			FLLFACFFEFA = MGOPHNFALDN
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		JCOBJJJFBOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpOverview");
		EPDEACPCPND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpPart");
		BILDHMJEJHC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpPlugin");
		EBACMEIOEBG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPartList");
		AIKLELPEENA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPluginList");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		FMFIOOOADGL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttribute");
		KLIFBFEJFBN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpEffect");
		KKGFAPDMHDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPlaceHolder");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		KKCAKFGEILN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName");
		JOHIBGPDAMP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrHead");
		DDEOABANBJP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Change");
		DOAJLEEHMAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDes");
		DEAACEKKILK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityColor");
		KCGIKAENBEF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint_Chr");
	}

	private unsafe static void AKMKEGAHMBL(ScrollListChild JIHMCCFANPK)
	{
		//Discarded unreachable code: IL_0016, IL_001c, IL_001e, IL_0027, IL_0040, IL_0057
		//IL_0034: Invalid comparison between Unknown and I
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_0027*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >> 5 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ <= 6)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ > (int)checked((short)/*Error near IL_000d: Stack underflow*/))
		{
			/*Error: Could not find block for branch target IL_0040*/;
		}
		if ((int)/*Error near IL_0014: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0019: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_001a: Stack underflow*/ = /*Error near IL_001a: Stack underflow*/;
		if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_004d*/;
		}
		/*Error: Could not find block for branch target IL_001c*/;
	}

	private void BKOMIOLNDDD(Dictionary<int, int> EEKIPHJHNOP, List<uint> HMCKGIABEOB)
	{
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM);
		if (nJEDNGHNLKB == null)
		{
			return;
		}
		int num = MHJIIPMGNOD.GMLIHOJGGNB(nJEDNGHNLKB);
		for (int i = 0; i < num; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB2 = MHJIIPMGNOD.FLMOFCJKOJJ(nJEDNGHNLKB, i);
			if (nJEDNGHNLKB2 == null || nJEDNGHNLKB2.LPPNHNIELOA == 0)
			{
				continue;
			}
			CLCJGFIDCEL dataById = LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(nJEDNGHNLKB2.LPPNHNIELOA, ignoreEmpty: true);
			if (dataById != null && dataById.NCOHJEOJKMJ != 0)
			{
				IFJGEHOFBAO(EEKIPHJHNOP, LKPKEOCIFAI.FIDKHGMPMFN.GetDataById(dataById.NCOHJEOJKMJ, ignoreEmpty: true)?.NOMENHIKNNL);
			}
			GMEBKEBIJED.APAPPMJPGKH(nJEDNGHNLKB2, EEKIPHJHNOP);
			if (dataById?.JECGNLBOHDK == null)
			{
				continue;
			}
			for (int j = 0; j < dataById.JECGNLBOHDK.Count; j++)
			{
				uint num2 = dataById.JECGNLBOHDK[j];
				if (num2 != 0)
				{
					HMCKGIABEOB.Add(num2);
				}
			}
		}
	}

	private bool JGJAENBAPKF()
	{
		Dictionary<uint, GDHAKPPDOJN> dictionary = Singleton<MHJIIPMGNOD>.Instance?.MJBCLIGOCKL;
		if (dictionary == null)
		{
			return false;
		}
		foreach (KeyValuePair<uint, GDHAKPPDOJN> item in dictionary)
		{
			uint key = item.Key;
			if (key != 0 && key != GLMHFKJLMDP && MHJIIPMGNOD.LKJEFAANEIB(key))
			{
				return true;
			}
		}
		return false;
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP, uint EICKOKPLAJM)
	{
		this.GLMHFKJLMDP = GLMHFKJLMDP;
		this.EICKOKPLAJM = EICKOKPLAJM;
		OBOPBKDKHHB();
		BDILNFHOFJD();
		OGKHBFHDDLM();
		BBFBENIKEGN(HEKEFKDMICK.Overview);
	}

	private static void IFJGEHOFBAO(Dictionary<int, int> EEKIPHJHNOP, BNCGODHBJKK GNCIPBELLEF)
	{
		if (EEKIPHJHNOP == null || GNCIPBELLEF == null || GNCIPBELLEF.OMLJOLDNBOE == null)
		{
			return;
		}
		for (int i = 0; i < GNCIPBELLEF.OMLJOLDNBOE.Count; i++)
		{
			int key = GNCIPBELLEF.OMLJOLDNBOE[i];
			int num = GNCIPBELLEF.DNKINNAGKKE[i];
			if (EEKIPHJHNOP.ContainsKey(key))
			{
				EEKIPHJHNOP.get_Item(key) += num;
			}
			else
			{
				EEKIPHJHNOP.set_Item(key, num);
			}
		}
	}

	[CompilerGenerated]
	private void LHLMCNDCCPD(GameObject BPHHALPPCME)
	{
		BBFBENIKEGN(HEKEFKDMICK.Part);
	}
}
