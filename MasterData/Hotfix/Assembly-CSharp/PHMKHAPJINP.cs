using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PHMKHAPJINP
{
	public struct LDPEKGOJAMK
	{
		public NICLIHGNFJL DJNJCIINLKG;

		public uint BJHIGAPDGBP;
	}

	public enum NICLIHGNFJL
	{
		None,
		Unknown,
		Duty,
		Feature
	}

	[CompilerGenerated]
	private sealed class DPBJIGFIBHC
	{
		public bool isLock;

		public PHMKHAPJINP _003C_003E4__this;

		public DPBJIGFIBHC()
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

		internal void OELHJHAIJGJ(int o)
		{
			PDOCNHDPILG.DBMKKEFBMDF(isLock ? HOMJKCMHFCE.OEFJKLGKDEC(220007) : HOMJKCMHFCE.OEFJKLGKDEC(220008));
			_003C_003E4__this.BBJKOOPNBBA.SetIsOnWithoutNotify(isLock);
		}
	}

	private BBGLLGPHFPE AGGPLNFPFEL;

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF DBJPPIFEDLD;

	private List<FKLGDKPLALF> MODBLPNBFGM = new List<FKLGDKPLALF>();

	private FKLGDKPLALF IAOGLLPHLGP;

	private Dictionary<MFIBNDNAIKP, uint> LFIILIEABIJ = new Dictionary<MFIBNDNAIKP, uint>();

	private static readonly int GMAAODLDPNI = Animator.StringToHash("Lock");

	private HBOKDKMIKMM FFKJNGGHFFH;

	private HIDInputBindMainPage AGCLDJAPNDC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Image IGDLLOEKMBM;

	private Text CJKNNPPFIDM;

	private Text KPGNOCABJMK;

	private Text DCLHIBHKHKB;

	private GFToggle BBJKOOPNBBA;

	private Animator PJHCOCGIKHG;

	private Image MFKJAPBBBAB;

	private ScrollListChild KGCKCNCNMOL;

	private ScrollListChild HCNMJAPLEFM;

	private ScrollListChild FMMPHNALAFP;

	private ScrollListChild AEIEENAJAOH;

	private RectTransform CJFGBEHPGAK;

	private RectTransform HPIFABNADFD;

	private RectTransform JODMKEBBKFA;

	private void LFNNOGAENPN(GameObject PJIBLJBPEAO)
	{
		JODMKEBBKFA.KJKHOEOBEPE(JLDANEKNAAH: false);
		FFKJNGGHFFH?.DLJNLGFJHMH(GFDABLKFBKG: false);
		FFKJNGGHFFH = null;
		AEIEENAJAOH.KJKHOEOBEPE(JLDANEKNAAH: false);
		IJHDOHIDJAF();
	}

	private void PFOEHPGCBIO(bool OLNJLCGMCGL)
	{
		DPBJIGFIBHC CS_0024_003C_003E8__locals6 = new DPBJIGFIBHC();
		CS_0024_003C_003E8__locals6.isLock = OLNJLCGMCGL;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		PJHCOCGIKHG.SetBool("Lock", CS_0024_003C_003E8__locals6.isLock);
		Singleton<LIKELBFEHGG>.Instance.BCLCLBGGLNM(IAOGLLPHLGP.EJNJEKKMDMC, (int o) =>
		{
			PDOCNHDPILG.DBMKKEFBMDF(CS_0024_003C_003E8__locals6.isLock ? HOMJKCMHFCE.OEFJKLGKDEC(220007) : HOMJKCMHFCE.OEFJKLGKDEC(220008));
			CS_0024_003C_003E8__locals6._003C_003E4__this.BBJKOOPNBBA.SetIsOnWithoutNotify(CS_0024_003C_003E8__locals6.isLock);
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void MCFINPGBBFA(List<LDPEKGOJAMK> AEHOBKJIEPP)
	{
		for (int i = 0; i < AEHOBKJIEPP.Count; i++)
		{
			LDPEKGOJAMK lDPEKGOJAMK = AEHOBKJIEPP.get_Item(i);
			if (lDPEKGOJAMK.DJNJCIINLKG == NICLIHGNFJL.Unknown)
			{
				HCNMJAPLEFM.JBJILGPFMHJ().GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Des")
					.text = HOMJKCMHFCE.OEFJKLGKDEC(398043);
				continue;
			}
			if (lDPEKGOJAMK.DJNJCIINLKG == NICLIHGNFJL.Duty)
			{
				HCNMJAPLEFM.JBJILGPFMHJ().GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Des")
					.text = string.Format(arg0: LKPKEOCIFAI.POFLOCECNIK.GetDataById(lDPEKGOJAMK.BJHIGAPDGBP).LOFOELMBDBM.EFBNCCHMFCE, format: HOMJKCMHFCE.OEFJKLGKDEC(398042));
				continue;
			}
			NKIPIDONODB dataById = LKPKEOCIFAI.JHPPBKAKDBO.GetDataById(lDPEKGOJAMK.BJHIGAPDGBP);
			if (dataById != null)
			{
				HBOKDKMIKMM hBOKDKMIKMM = new HBOKDKMIKMM(KGCKCNCNMOL.JBJILGPFMHJ());
				hBOKDKMIKMM.FLALNIJDPHE(dataById.NLNIODAMACF, dataById.HPIHCGIDDIL, EHJIHMHJAMK);
				hBOKDKMIKMM.BFGECHNEGPH(NMBFAHLNFFF: false);
			}
		}
	}

	private void FJCKNDEFDKB(FKLGDKPLALF DMLAAAJAFLL)
	{
		IAOGLLPHLGP = DMLAAAJAFLL;
		NJEACMNLNFB dataById = LKPKEOCIFAI.POFLOCECNIK.GetDataById(DMLAAAJAFLL.NLCEOGLCJCH);
		IGDLLOEKMBM.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById.HJANMMINPGN);
		KPGNOCABJMK.text = HOMJKCMHFCE.OEFJKLGKDEC(398035);
		CJKNNPPFIDM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(398055), dataById.LOFOELMBDBM.EFBNCCHMFCE);
		int num = (int)DMLAAAJAFLL.IPOLIIDKOEJ.First();
		NKIPIDONODB dataById2 = LKPKEOCIFAI.JHPPBKAKDBO.GetDataById(num);
		if (dataById2 != null)
		{
			GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.BJPNHDBKMPC(dataById2.BLLCDKMMMCF));
		}
		DCLHIBHKHKB.text = DMLAAAJAFLL.MOLMKCBPIAH;
		HPIFABNADFD.KJKHOEOBEPE(JLDANEKNAAH: false);
		BBJKOOPNBBA.SetIsOnWithoutNotify(DMLAAAJAFLL.CJDBGAAANPA);
		PJHCOCGIKHG.SetBool(GMAAODLDPNI, DMLAAAJAFLL.CJDBGAAANPA);
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)DMLAAAJAFLL.IILPPJKCLIO);
		EventTriggerListener.GMBACJEEACH(JODMKEBBKFA.gameObject).onClick = LFNNOGAENPN;
		OELKHCLLPOM(DMLAAAJAFLL);
		KAPNJKHBDNH(DMLAAAJAFLL);
	}

	private void KAPNJKHBDNH(FKLGDKPLALF BDHOBJKENEE)
	{
		FMMPHNALAFP.PNIJEOPHBEE();
		LFIILIEABIJ.Clear();
		foreach (KeyValuePair<uint, uint> item in BDHOBJKENEE.MFBLBECMLFK)
		{
			MFIBNDNAIKP nLCEOGLCJCH = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(item.Key).NLCEOGLCJCH;
			LFIILIEABIJ.TryGetValue(nLCEOGLCJCH, out var value);
			value += item.Value;
			LFIILIEABIJ.set_Item(nLCEOGLCJCH, value);
		}
		foreach (KeyValuePair<MFIBNDNAIKP, uint> item2 in LFIILIEABIJ)
		{
			ONMLNDAMDLL.PFIIFNHHGAE(item2.Key, item2.Value.ToString(), FMMPHNALAFP, Color.white);
		}
	}

	private void MHLBNNHMPOG(int PFOFDJHFBLE)
	{
		KDHFDJANAPP.CDNHHGCEBPD += PFOFDJHFBLE;
		if (KDHFDJANAPP.CDNHHGCEBPD < 0)
		{
			KDHFDJANAPP.CDNHHGCEBPD = MODBLPNBFGM.Count - 1;
		}
		else if (KDHFDJANAPP.CDNHHGCEBPD > MODBLPNBFGM.Count - 1)
		{
			KDHFDJANAPP.CDNHHGCEBPD = 0;
		}
		FJCKNDEFDKB(MODBLPNBFGM.get_Item(KDHFDJANAPP.CDNHHGCEBPD));
	}

	private void GJKOENGLFGP()
	{
		FMMPHNALAFP.PNIJEOPHBEE();
		LFIILIEABIJ.Clear();
		foreach (MFIBNDNAIKP value in Enum.GetValues(typeof(MFIBNDNAIKP)))
		{
			ONMLNDAMDLL.PFIIFNHHGAE(value, "?", FMMPHNALAFP, Color.white);
		}
	}

	private void EHJIHMHJAMK(HBOKDKMIKMM LFGDGLGCHOD)
	{
		LFNNOGAENPN(null);
		if (FFKJNGGHFFH != LFGDGLGCHOD)
		{
			JODMKEBBKFA.KJKHOEOBEPE(JLDANEKNAAH: true);
			FFKJNGGHFFH = LFGDGLGCHOD;
			LFGDGLGCHOD.DLJNLGFJHMH(GFDABLKFBKG: true);
			AEIEENAJAOH.KJKHOEOBEPE(JLDANEKNAAH: true);
			OPKMOPAKMGJ(LFGDGLGCHOD.NIGNAOPNOIE, LFGDGLGCHOD.CBLHHMLLKCE);
		}
	}

	public void LOBPLAJMABN(HIDInputBindMainPage MAHPHEKDJFC)
	{
		if (DBJPPIFEDLD != null)
		{
			AGCLDJAPNDC = MAHPHEKDJFC;
			AGCLDJAPNDC?.IBNJIPPNIJI(DBJPPIFEDLD.HFAKLOGEFPC);
			AGCLDJAPNDC?.LOBPLAJMABN();
			NHGANGHNBGP(AGCLDJAPNDC?.GetComponent<LuaBindingNew>());
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KPGNOCABJMK = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_None");
		KGCKCNCNMOL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_FeaturesEntry");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		IGDLLOEKMBM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TypeIcon");
		CJKNNPPFIDM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Fit");
		HCNMJAPLEFM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_UnGet");
		FMMPHNALAFP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_MasterPoint");
		AEIEENAJAOH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_FeatureDetail");
		BBJKOOPNBBA = EBPOFLJGDIC.GMBACJEEACH<GFToggle>("mToggle_Root");
		CJFGBEHPGAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow");
		HPIFABNADFD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Count");
		JODMKEBBKFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_CloseDetail");
		PJHCOCGIKHG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Lock");
	}

	public unsafe void PKBKGFGNFBL(FKLGDKPLALF EANMONEKEFL, List<object> LJAHILCBMNL)
	{
		FJCKNDEFDKB(EANMONEKEFL);
		if (LJAHILCBMNL != null && LJAHILCBMNL.Count > 1)
		{
			if (AGGPLNFPFEL != null)
			{
				return;
			}
			MODBLPNBFGM.Clear();
			for (int i = 0; i < LJAHILCBMNL.Count; i++)
			{
				if (LJAHILCBMNL.get_Item(i) is FKLGDKPLALF item)
				{
					MODBLPNBFGM.Add(item);
				}
			}
			if (MODBLPNBFGM.Count <= 1)
			{
				return;
			}
			CJFGBEHPGAK.gameObject.SetActive(value: true);
			Transform child = CJFGBEHPGAK.GetChild(0);
			AGGPLNFPFEL = new BBGLLGPHFPE(child);
			AGGPLNFPFEL.FEJIFPHPEGM(() =>
			{
				MHLBNNHMPOG(-1);
				AGGPLNFPFEL.MNEMIAPDEKD();
			});
			AGGPLNFPFEL.COLOPNEGPOD(() =>
			{
				MHLBNNHMPOG(1);
				AGGPLNFPFEL.MNEMIAPDEKD();
			});
			AGGPLNFPFEL.EINGKOKPMLD(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xAB*/;
			});
			AGGPLNFPFEL.OCLLDACDFED(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xAB*/;
			});
			AGGPLNFPFEL.MNEMIAPDEKD();
		}
		else
		{
			if (CJFGBEHPGAK != null)
			{
				CJFGBEHPGAK.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			BBJKOOPNBBA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	[CompilerGenerated]
	private unsafe bool BFIMIBPHMAC()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xAB*/;
	}

	public void IJHDOHIDJAF()
	{
		if ((bool)AGCLDJAPNDC && DBJPPIFEDLD != null)
		{
			DBJPPIFEDLD.EIDPDFOLFJB();
			AGCLDJAPNDC.IJHDOHIDJAF();
			AGCLDJAPNDC = null;
		}
	}

	[CompilerGenerated]
	private void PKKHMAJIOEG()
	{
		MHLBNNHMPOG(1);
		AGGPLNFPFEL.MNEMIAPDEKD();
	}

	private void OPKMOPAKMGJ(uint DONIJOKCEHD, uint JJDBINEHHEK)
	{
		AEIEENAJAOH.PNIJEOPHBEE();
		LuaBindingNew component = AEIEENAJAOH.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
		Transform transform = component.GMBACJEEACH<Transform>("mTrans_GrpAttribute");
		transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		Transform parent = transform.parent;
		parent.IDHJKFFKNME(JLDANEKNAAH: false);
		KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(DONIJOKCEHD);
		int num = 0;
		foreach (KeyValuePair<uint, NKIPIDONODB> item in kNILHBPDLDO.DIMJNKMKLIN)
		{
			LuaBindingNew component2 = ((parent.childCount <= num) ? UnityEngine.Object.Instantiate(transform, parent) : parent.GetChild(num)).GetComponent<LuaBindingNew>();
			component2.KJKHOEOBEPE(JLDANEKNAAH: true);
			bool jLDANEKNAAH = item.Key == JJDBINEHHEK;
			component2.GMBACJEEACH<Transform>("mTrans_ImgNow").KJKHOEOBEPE(jLDANEKNAAH);
			component2.GMBACJEEACH<Transform>("mTrans_GrpNow").KJKHOEOBEPE(jLDANEKNAAH);
			component2.GMBACJEEACH<UIRichText>("mText_Describe").text = item.Value.BFMLOLHOLPC.EFBNCCHMFCE;
			string text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(55L).NHIJNFCHPLL.EFBNCCHMFCE;
			component2.GMBACJEEACH<Text>("mText_Level").text = text + item.Key;
			num++;
		}
		transform.GetComponentInParent<ScrollRect>().JICNEMENKGI((int)(JJDBINEHHEK - 1));
		LOBPLAJMABN(component.GMBACJEEACH<HIDInputBindMainPage>("mHIDInputBindMainPage_PatternAttributeDetailItem"));
	}

	private void DBKDDPBMGKD(bool DDCKNAFLCBK, Dictionary<int, int> MJBFADMJFMI)
	{
		foreach (KeyValuePair<int, int> item in MJBFADMJFMI)
		{
			int key = item.Key;
			int value = item.Value;
			string oGFICFLOGKJ = ((value == -1) ? "?" : value.ToString());
			ONMLNDAMDLL.PFIIFNHHGAE((MFIBNDNAIKP)key, oGFICFLOGKJ, FMMPHNALAFP, Color.white);
		}
	}

	[CompilerGenerated]
	private unsafe bool NBHJJFJFBIB()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xAB*/;
	}

	public void OABLGCGDBJL(OIJFLKHENML OEDJAIAEONJ)
	{
		CJFGBEHPGAK.KJKHOEOBEPE(JLDANEKNAAH: false);
		EHNIBHBBONK dataById = LKPKEOCIFAI.LDMGCJOJDPA.GetDataById(OEDJAIAEONJ.IHCHOJFOAAJ);
		NJEACMNLNFB dataById2 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(dataById.NLCEOGLCJCH);
		IGDLLOEKMBM.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById2.HJANMMINPGN);
		KPGNOCABJMK.text = HOMJKCMHFCE.OEFJKLGKDEC(398035);
		HPIFABNADFD.KJKHOEOBEPE(JLDANEKNAAH: false);
		CJKNNPPFIDM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(398055), dataById2.LOFOELMBDBM.EFBNCCHMFCE);
		APCFNMEIDEM.KCDPEBICDPI((int)dataById.IHCHOJFOAAJ, GCLAMIDCKEG);
		DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		BBJKOOPNBBA.KJKHOEOBEPE(JLDANEKNAAH: false);
		EventTriggerListener.GMBACJEEACH(JODMKEBBKFA.gameObject).onClick = LFNNOGAENPN;
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)dataById.IILPPJKCLIO);
		GJKOENGLFGP();
		EJHIEFMFDKC(dataById);
	}

	public static void IPJGMKIJENJ(EHNIBHBBONK EANMONEKEFL, Action<bool, Dictionary<int, int>> AAAIAPPEHCG, Action<List<LDPEKGOJAMK>> OOOHMLKGNOC)
	{
		List<LDPEKGOJAMK> list = new List<LDPEKGOJAMK>();
		bool HBBEOHDKJFH = true;
		Dictionary<int, int> KAPHMPKCMCM = new Dictionary<int, int>();
		if (MJJMLJOHDCC(EANMONEKEFL.GLDCNCJDOPL, ref HBBEOHDKJFH, ref KAPHMPKCMCM, out var FMCNADIPFII))
		{
			list.Add(FMCNADIPFII);
		}
		if (MJJMLJOHDCC(EANMONEKEFL.HJNPLNDLLAD, ref HBBEOHDKJFH, ref KAPHMPKCMCM, out var FMCNADIPFII2))
		{
			list.Add(FMCNADIPFII2);
		}
		if (MJJMLJOHDCC(EANMONEKEFL.GDEAAFPCFAC, ref HBBEOHDKJFH, ref KAPHMPKCMCM, out var FMCNADIPFII3))
		{
			list.Add(FMCNADIPFII3);
		}
		if (!HBBEOHDKJFH)
		{
			KAPHMPKCMCM.Clear();
			int length = Enum.GetValues(typeof(LCGLFKILNPO)).Length;
			for (int i = 1; i < length; i++)
			{
				int key = i;
				int value = -1;
				KAPHMPKCMCM.Add(key, value);
			}
		}
		AAAIAPPEHCG?.Invoke(HBBEOHDKJFH, KAPHMPKCMCM);
		OOOHMLKGNOC?.Invoke(list);
	}

	private void EJHIEFMFDKC(EHNIBHBBONK EANMONEKEFL)
	{
		HCNMJAPLEFM.PNIJEOPHBEE();
		FMMPHNALAFP.PNIJEOPHBEE();
		LFIILIEABIJ.Clear();
		IPJGMKIJENJ(EANMONEKEFL, DBKDDPBMGKD, MCFINPGBBFA);
	}

	private void OELKHCLLPOM(FKLGDKPLALF BDHOBJKENEE)
	{
		KGCKCNCNMOL.PNIJEOPHBEE();
		foreach (KeyValuePair<uint, uint> item in BDHOBJKENEE.MFBLBECMLFK)
		{
			HBOKDKMIKMM hBOKDKMIKMM = new HBOKDKMIKMM(KGCKCNCNMOL.JBJILGPFMHJ());
			hBOKDKMIKMM.FLALNIJDPHE(item.Key, item.Value, EHJIHMHJAMK);
			hBOKDKMIKMM.DLJNLGFJHMH(GFDABLKFBKG: false);
			hBOKDKMIKMM.BFGECHNEGPH(NMBFAHLNFFF: false);
		}
		LFNNOGAENPN(null);
		KGCKCNCNMOL.GetComponent<GridLayoutGroup>().enabled = true;
	}

	[CompilerGenerated]
	private void BILNDKEKBPH()
	{
		MHLBNNHMPOG(-1);
		AGGPLNFPFEL.MNEMIAPDEKD();
	}

	[CompilerGenerated]
	private void AFDEJKHJHHB(HIDInputActionBinding BPHHALPPCME)
	{
		LFNNOGAENPN(null);
	}

	public static bool MJJMLJOHDCC(uint KCNFEPHPKNN, ref bool HBBEOHDKJFH, ref Dictionary<int, int> KAPHMPKCMCM, out LDPEKGOJAMK FMCNADIPFII)
	{
		FMCNADIPFII = default;
		if (KCNFEPHPKNN == 0)
		{
			FMCNADIPFII.DJNJCIINLKG = NICLIHGNFJL.None;
			return false;
		}
		uint num = LKPKEOCIFAI.MAOKEBDJMPF.GetDataById(KCNFEPHPKNN).MMIACFKGCAG;
		switch (num)
		{
		case 0u:
			FMCNADIPFII.DJNJCIINLKG = NICLIHGNFJL.None;
			return false;
		case 1u:
		case 2u:
		case 3u:
		case 4u:
			FMCNADIPFII.DJNJCIINLKG = NICLIHGNFJL.Duty;
			break;
		case 9u:
			FMCNADIPFII.DJNJCIINLKG = NICLIHGNFJL.Unknown;
			break;
		default:
		{
			FMCNADIPFII.DJNJCIINLKG = NICLIHGNFJL.Feature;
			NKIPIDONODB dataById = LKPKEOCIFAI.JHPPBKAKDBO.GetDataById(num);
			if (dataById != null)
			{
				int key = (int)dataById.PAPJDGEPNMB;
				int num2 = (int)dataById.PNENHJNNDGN;
				if (KAPHMPKCMCM.TryGetValue(key, out var value))
				{
					KAPHMPKCMCM.set_Item(key, value + num2);
				}
				else
				{
					KAPHMPKCMCM.set_Item(key, num2);
				}
			}
			break;
		}
		}
		HBBEOHDKJFH = HBBEOHDKJFH && FMCNADIPFII.DJNJCIINLKG == NICLIHGNFJL.Feature;
		FMCNADIPFII.BJHIGAPDGBP = num;
		return true;
	}

	public void NHGANGHNBGP(LuaBindingNew DFGIIKKMIEJ)
	{
		DFGIIKKMIEJ?.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, (HIDInputActionBinding BPHHALPPCME) =>
		{
			LFNNOGAENPN(null);
		}, PPMBNIEFEDN.Common_Cancel);
	}

	public void MHEEICBDOEE()
	{
	}

	public PHMKHAPJINP(Transform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF BKMIBLCAJDA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BBJKOOPNBBA.onValueChanged.AddListener(PFOEHPGCBIO);
		DBJPPIFEDLD = BKMIBLCAJDA;
	}
}
