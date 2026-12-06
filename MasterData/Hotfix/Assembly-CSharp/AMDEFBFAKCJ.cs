using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AMDEFBFAKCJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class MCCINIILHMP
	{
		public long AJOLKBDEEKI;

		public NIOHONHKAHH FJDIBDNMBFG;

		public MCCINIILHMP(long GLMHFKJLMDP, NIOHONHKAHH PCHDAEBJACK)
		{
			AJOLKBDEEKI = GLMHFKJLMDP;
			FJDIBDNMBFG = PCHDAEBJACK;
		}
	}

	public enum NIOHONHKAHH
	{
		Weapon = 140046,
		Talent
	}

	[CompilerGenerated]
	private sealed class JKCMMLJOIAG
	{
		public NKEGEHHIOEJ chrRecommendLeftTabItem;

		public AMDEFBFAKCJ _003C_003E4__this;

		public JKCMMLJOIAG()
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

		internal void HBMEMBMGJCL(int index)
		{
			_003C_003E4__this.HNCAGCBCKOL(index, chrRecommendLeftTabItem);
		}
	}

	private List<NKEGEHHIOEJ> JKLDNGDCEBM = new List<NKEGEHHIOEJ>();

	private NKEGEHHIOEJ IONGCBCCKFK;

	private List<GPMIAIANCAB> ALBPKOMIEDC = new List<GPMIAIANCAB>();

	private Dictionary<NIOHONHKAHH, Dictionary<string, List<GIIMHGCGMOP>>> NKFINEICENL = new Dictionary<NIOHONHKAHH, Dictionary<string, List<GIIMHGCGMOP>>>();

	private Dictionary<int, AGOFPLGPKPD> CEFGIGKCJEG = new Dictionary<int, AGOFPLGPKPD>();

	private AGOFPLGPKPD KNIDJCMGNEP;

	private int AKIAOKHAPHL;

	private List<GIIMHGCGMOP> JCECOBIPMEC = new List<GIIMHGCGMOP>();

	private EOICOPLMKAL BHADJBBLBDL;

	private NIOHONHKAHH FJDIBDNMBFG = NIOHONHKAHH.Weapon;

	private List<uint> FINLIAGAAJG = new List<uint> { 140046u, 140047u };

	private Dictionary<NIOHONHKAHH, bool> EOGJOLEIGPA = new Dictionary<NIOHONHKAHH, bool>
	{
		{
			NIOHONHKAHH.Weapon,
			false
		},
		{
			NIOHONHKAHH.Talent,
			true
		}
	};

	private List<GIIMHGCGMOP> CEDCKIBBHAF = new List<GIIMHGCGMOP>();

	private List<GIIMHGCGMOP> DLNIMHGHAGP = new List<GIIMHGCGMOP>();

	private List<PBABGDFGAPJ> LGCDHMFPEPI = new List<PBABGDFGAPJ>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild PMNCIEIPNME;

	private ScrollListChild EMDFAECEFCL;

	private GFPSNavigableGrid BMCCHHCLEOD;

	private GFPSNavigableGrid MAKNFHIJOAB;

	private int HLEBANMJEEO()
	{
		uint gLMHFKJLMDP = BHADJBBLBDL.OMPKIALFHKL;
		uint num = Singleton<IPOOJMGOLIE>.Instance.IFMHAAACHCJ(gLMHFKJLMDP);
		if (num == 0)
		{
			LoggerHelper.Error("GetTalentRecommendTipId curRecommendTipId == 0.");
			return 1;
		}
		GIIMHGCGMOP dataById = LKPKEOCIFAI.NHMLDFICNGG.GetDataById(num);
		if (dataById == null)
		{
			LoggerHelper.Error("GetTalentRecommendTipId curGunDevelopTips == null.");
			return 1;
		}
		return (int)dataById.MJJCEAOLLII;
	}

	private void BIOACNIEHNH(int OFIODIIEEBC)
	{
		switch ((NIOHONHKAHH)OFIODIIEEBC)
		{
		case NIOHONHKAHH.Weapon:
			EHOMEMLIDPI(CEDCKIBBHAF, OFIODIIEEBC);
			break;
		case NIOHONHKAHH.Talent:
			MFOLFHECKHB(JCECOBIPMEC, OFIODIIEEBC);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private void LKKCLBFCOEN()
	{
		foreach (GPMIAIANCAB item in ALBPKOMIEDC)
		{
			item.GNFBPKBGMAC();
		}
	}

	public AMDEFBFAKCJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		PMNCIEIPNME = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TopTab");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		BMCCHHCLEOD = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mGFPSNavigableGrid_GrpLeftTabList");
		MAKNFHIJOAB = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mGFPSNavigableGrid_Trans_TopTab");
	}

	private void MFOLFHECKHB(List<GIIMHGCGMOP> PNOBANHAGGF, int OFIODIIEEBC)
	{
		BJEJNFPDHLA(PNOBANHAGGF, OFIODIIEEBC);
		if (ALBPKOMIEDC != null && ALBPKOMIEDC.Count != 0)
		{
			uint fBDKOJGOHLN = BHADJBBLBDL.OMPKIALFHKL;
			for (int i = 0; i < ALBPKOMIEDC.Count; i++)
			{
				ALBPKOMIEDC.get_Item(i).ALDKOFPDFMP(fBDKOJGOHLN, PNOBANHAGGF.get_Item(i), LGCDHMFPEPI);
				ALBPKOMIEDC.get_Item(i).BIOACNIEHNH(OFIODIIEEBC);
				ALBPKOMIEDC.get_Item(i).CEEMAEFHEEG(LKKCLBFCOEN);
			}
		}
	}

	protected void NHGANGHNBGP()
	{
		EBPOFLJGDIC.BBHACHIMJDN(BMCCHHCLEOD.transform, () =>
		{
			foreach (NKEGEHHIOEJ item in JKLDNGDCEBM)
			{
				if (item.LNHBGBEAHIP())
				{
					item.CMPLKKELDNI();
					break;
				}
			}
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		foreach (NKEGEHHIOEJ item in JKLDNGDCEBM)
		{
			item.CBNHIAGIGNK();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	private void HNCAGCBCKOL(int OFIODIIEEBC, NKEGEHHIOEJ NDONICCKHHO)
	{
		IONGCBCCKFK?.NKKEJDKGIKJ(AEGBDPPNNHC: false);
		IONGCBCCKFK = NDONICCKHHO;
		IONGCBCCKFK?.NKKEJDKGIKJ(AEGBDPPNNHC: true);
		AKIAOKHAPHL = OFIODIIEEBC;
		LIKPPOALCLC(AKIAOKHAPHL);
		if (EOGJOLEIGPA.ContainsKey((NIOHONHKAHH)OFIODIIEEBC) && EOGJOLEIGPA.get_Item((NIOHONHKAHH)OFIODIIEEBC))
		{
			HBJMHOHCLGO(HLEBANMJEEO());
		}
		BIOACNIEHNH(AKIAOKHAPHL);
	}

	private void LIKPPOALCLC(int OFIODIIEEBC)
	{
		PMNCIEIPNME.KJKHOEOBEPE(JLDANEKNAAH: false);
		Transform transform = PMNCIEIPNME.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (EOGJOLEIGPA.ContainsKey((NIOHONHKAHH)OFIODIIEEBC) && !EOGJOLEIGPA.get_Item((NIOHONHKAHH)OFIODIIEEBC))
		{
			return;
		}
		Dictionary<string, List<GIIMHGCGMOP>> dictionary = DCGLHHHKAOL(OFIODIIEEBC);
		int num = 0;
		foreach (KeyValuePair<string, List<GIIMHGCGMOP>> item in dictionary)
		{
			string key = item.Key;
			GIIMHGCGMOP gIIMHGCGMOP = item.Value.get_Item(0);
			Transform transform2 = ((PMNCIEIPNME.transform.childCount <= num) ? PMNCIEIPNME.GHHMGPGKEBD() : PMNCIEIPNME.transform.GetChild(num));
			FADFLBJMJCN dMLAAAJAFLL = new FADFLBJMJCN
			{
				JGHOMMNALCB = (int)gIIMHGCGMOP.MJJCEAOLLII,
				BPNKIHNBAED = HBJMHOHCLGO,
				MOLMKCBPIAH = key
			};
			AGOFPLGPKPD aGOFPLGPKPD = new AGOFPLGPKPD(transform2, dMLAAAJAFLL);
			bool kGLHBNLBMMA = false;
			bool kGLHBNLBMMA2 = false;
			bool kGLHBNLBMMA3 = false;
			aGOFPLGPKPD.CPLMKGKHOAA(kGLHBNLBMMA);
			aGOFPLGPKPD.OHCIPMJEGKO(kGLHBNLBMMA2);
			aGOFPLGPKPD.LNNKGPBOHMF(kGLHBNLBMMA3);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (!PMNCIEIPNME.isActiveAndEnabled)
			{
				PMNCIEIPNME.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			CEFGIGKCJEG.set_Item((int)gIIMHGCGMOP.MJJCEAOLLII, aGOFPLGPKPD);
			num++;
		}
		MAKNFHIJOAB.enabled = num > 1;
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

	private void EHOMEMLIDPI(List<GIIMHGCGMOP> PNOBANHAGGF, int OFIODIIEEBC)
	{
		BJEJNFPDHLA(PNOBANHAGGF, OFIODIIEEBC);
		if (ALBPKOMIEDC != null && ALBPKOMIEDC.Count != 0)
		{
			for (int i = 0; i < ALBPKOMIEDC.Count; i++)
			{
				ALBPKOMIEDC.get_Item(i).LDOJHHACOOK(PNOBANHAGGF.get_Item(i));
				ALBPKOMIEDC.get_Item(i).BIOACNIEHNH(OFIODIIEEBC);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MCCINIILHMP mCCINIILHMP = (MCCINIILHMP)MMCIMBBDCPD.CEGOMBCLFEM;
		if (mCCINIILHMP != null)
		{
			long aJOLKBDEEKI = mCCINIILHMP.AJOLKBDEEKI;
			BHADJBBLBDL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(aJOLKBDEEKI);
			FJDIBDNMBFG = mCCINIILHMP.FJDIBDNMBFG;
		}
		AMEFNFPMJOO();
		FHHGOIFLEBE();
		DLOFEACKEEJ();
		NHGANGHNBGP();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void BJEJNFPDHLA(List<GIIMHGCGMOP> PNOBANHAGGF, int OFIODIIEEBC)
	{
		if (PNOBANHAGGF != null && PNOBANHAGGF.Count != 0)
		{
			for (int i = 0; i < EMDFAECEFCL.transform.childCount; i++)
			{
				EMDFAECEFCL.transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			ALBPKOMIEDC.Clear();
			for (int j = 0; j < PNOBANHAGGF.Count; j++)
			{
				Transform iIHMKDNGOAA = ((EMDFAECEFCL.transform.childCount <= j) ? EMDFAECEFCL.GHHMGPGKEBD() : EMDFAECEFCL.transform.GetChild(j));
				GPMIAIANCAB gPMIAIANCAB = new GPMIAIANCAB(iIHMKDNGOAA);
				ALBPKOMIEDC.Add(gPMIAIANCAB);
				gPMIAIANCAB.AGHHMENBCAK(IDJOLHPECMD: true);
			}
		}
	}

	private void HBJMHOHCLGO(int IDKMOCMKADC)
	{
		KNIDJCMGNEP?.FDCCAGAIPBJ(GFDABLKFBKG: false);
		if (CEFGIGKCJEG.ContainsKey(IDKMOCMKADC))
		{
			KNIDJCMGNEP = CEFGIGKCJEG.get_Item(IDKMOCMKADC);
		}
		KNIDJCMGNEP?.FDCCAGAIPBJ(GFDABLKFBKG: true);
		if (KNIDJCMGNEP == null)
		{
			return;
		}
		if (!NKFINEICENL.ContainsKey((NIOHONHKAHH)AKIAOKHAPHL))
		{
			LoggerHelper.Error("UIChrRecommendDialog _topTab2GunDevelopTips does not contain _curTabIndex");
			return;
		}
		Dictionary<string, List<GIIMHGCGMOP>> dictionary = NKFINEICENL.get_Item((NIOHONHKAHH)AKIAOKHAPHL);
		if (dictionary == null || !dictionary.ContainsKey(KNIDJCMGNEP.OEDJAIAEONJ.MOLMKCBPIAH))
		{
			LoggerHelper.Error("UIChrRecommendDialog _topTab2GunDevelopTips does not contain _curTopTab.itemData.Name");
			return;
		}
		JCECOBIPMEC = dictionary.get_Item(KNIDJCMGNEP.OEDJAIAEONJ.MOLMKCBPIAH);
		BIOACNIEHNH(AKIAOKHAPHL);
	}

	private Dictionary<string, List<GIIMHGCGMOP>> DCGLHHHKAOL(int OFIODIIEEBC)
	{
		if (NKFINEICENL.ContainsKey((NIOHONHKAHH)OFIODIIEEBC))
		{
			return NKFINEICENL.get_Item((NIOHONHKAHH)OFIODIIEEBC);
		}
		NKFINEICENL.set_Item((NIOHONHKAHH)OFIODIIEEBC, new Dictionary<string, List<GIIMHGCGMOP>>());
		List<GIIMHGCGMOP> list = new List<GIIMHGCGMOP>();
		foreach (GIIMHGCGMOP item in OFIODIIEEBC switch
		{
			140046 => CEDCKIBBHAF, 
			140047 => DLNIMHGHAGP, 
			_ => throw new ArgumentOutOfRangeException(), 
		})
		{
			if (!(JPKBLHJDOAI.MEKONCAOKFG(item.DGDKCLBPODD) == ""))
			{
				if (!NKFINEICENL.get_Item((NIOHONHKAHH)OFIODIIEEBC).ContainsKey(JPKBLHJDOAI.MEKONCAOKFG(item.DGDKCLBPODD)))
				{
					NKFINEICENL.get_Item((NIOHONHKAHH)OFIODIIEEBC).set_Item(JPKBLHJDOAI.MEKONCAOKFG(item.DGDKCLBPODD), new List<GIIMHGCGMOP>());
				}
				NKFINEICENL.get_Item((NIOHONHKAHH)OFIODIIEEBC).get_Item(JPKBLHJDOAI.MEKONCAOKFG(item.DGDKCLBPODD)).Add(item);
			}
		}
		return NKFINEICENL.get_Item((NIOHONHKAHH)OFIODIIEEBC);
	}

	[CompilerGenerated]
	private void HFAKLFKHMCJ(GameObject PJIBLJBPEAO)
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

	[CompilerGenerated]
	private void MCIBDKKMOJL()
	{
		foreach (NKEGEHHIOEJ item in JKLDNGDCEBM)
		{
			if (item.LNHBGBEAHIP())
			{
				item.CMPLKKELDNI();
				break;
			}
		}
	}

	private void AMEFNFPMJOO()
	{
		CEDCKIBBHAF = new List<GIIMHGCGMOP>();
		DLNIMHGHAGP = new List<GIIMHGCGMOP>();
		uint num = BHADJBBLBDL.OMPKIALFHKL;
		LGCDHMFPEPI = Singleton<IPOOJMGOLIE>.Instance.ECKJJADAGKG(num);
		LGCDHMFPEPI.AddRange(Singleton<IPOOJMGOLIE>.Instance.HCPMLIJNLKP(num));
		LGCDHMFPEPI.AddRange(Singleton<IPOOJMGOLIE>.Instance.POFAKEJPDJN(num));
		EHIGBFKMAAH dataById = LKPKEOCIFAI.PKBCBDHAMFB.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			GIIMHGCGMOP dataById2 = LKPKEOCIFAI.NHMLDFICNGG.GetDataById(item);
			if (dataById2.NFBJHKFMHCE == 1)
			{
				CEDCKIBBHAF.Add(dataById2);
			}
			else if (dataById2.NFBJHKFMHCE == 2)
			{
				DLNIMHGHAGP.Add(dataById2);
			}
		}
	}

	private void DLOFEACKEEJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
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
	}

	private void FHHGOIFLEBE()
	{
		Transform transform = FAALMOIFKAC.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int j = 0; j < FINLIAGAAJG.Count; j++)
		{
			JKCMMLJOIAG CS_0024_003C_003E8__locals10 = new JKCMMLJOIAG();
			CS_0024_003C_003E8__locals10._003C_003E4__this = this;
			int num = (int)FINLIAGAAJG.get_Item(j);
			Transform transform2 = null;
			transform2 = ((transform.childCount <= j) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(j));
			CS_0024_003C_003E8__locals10.chrRecommendLeftTabItem = new NKEGEHHIOEJ(transform2);
			JKLDNGDCEBM.Add(CS_0024_003C_003E8__locals10.chrRecommendLeftTabItem);
			CS_0024_003C_003E8__locals10.chrRecommendLeftTabItem.BAHDPAGAJBN(num, (int index) =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.HNCAGCBCKOL(index, CS_0024_003C_003E8__locals10.chrRecommendLeftTabItem);
			});
			CS_0024_003C_003E8__locals10.chrRecommendLeftTabItem.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
			bool flag = FJDIBDNMBFG - 140046 == (NIOHONHKAHH)j;
			CS_0024_003C_003E8__locals10.chrRecommendLeftTabItem.NKKEJDKGIKJ(flag);
			CS_0024_003C_003E8__locals10.chrRecommendLeftTabItem.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(num));
			if (flag)
			{
				IONGCBCCKFK = CS_0024_003C_003E8__locals10.chrRecommendLeftTabItem;
			}
		}
		AKIAOKHAPHL = (int)FINLIAGAAJG.get_Item((int)(FJDIBDNMBFG - 140046));
		HNCAGCBCKOL(AKIAOKHAPHL, IONGCBCCKFK);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (KeyValuePair<int, AGOFPLGPKPD> item in CEFGIGKCJEG)
		{
			item.Value.FDCCAGAIPBJ(GFDABLKFBKG: false);
		}
		ALBPKOMIEDC.Clear();
		NKFINEICENL.Clear();
		CEFGIGKCJEG.Clear();
		KNIDJCMGNEP = null;
		AKIAOKHAPHL = 0;
		JCECOBIPMEC.Clear();
	}

	[CompilerGenerated]
	private void MEHPCMNADLG(GameObject PJIBLJBPEAO)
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
}
