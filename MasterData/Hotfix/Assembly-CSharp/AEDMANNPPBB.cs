using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AEDMANNPPBB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class CDCALLDLHBI
	{
		public uint DJNFMGONDPM;

		public uint KDABBICNPDJ;

		public CDCALLDLHBI(uint ALGICAGLJKD, uint DNFIFPEJNHB)
		{
			DJNFMGONDPM = ALGICAGLJKD;
			KDABBICNPDJ = DNFIFPEJNHB;
		}
	}

	[CompilerGenerated]
	private sealed class JFKOEIAGOCF
	{
		public AEDMANNPPBB _003C_003E4__this;

		public DALANANJKPD activityConfigData;

		public JFKOEIAGOCF()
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

		internal void LOLAHEANDMD(object go)
		{
			_003C_003E4__this.EOCOBDBOKHM = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("ActivityTheme_B/Bg/" + activityConfigData.LCFMEAJMBMB + "/ActivityThemeBQuestBg.prefab");
			if (_003C_003E4__this.EOCOBDBOKHM != null)
			{
				_003C_003E4__this.NDFGHBGAIHC = _003C_003E4__this.EOCOBDBOKHM.GetComponent<Animator>();
				RectTransform component = _003C_003E4__this.EOCOBDBOKHM.GetComponent<RectTransform>();
				if (component != null)
				{
					component.SetParent(_003C_003E4__this.EDOGGLLBNCF);
					component.localPosition = Vector3.zero;
					component.localScale = Vector3.one;
					component.anchoredPosition = Vector2.zero;
					component.sizeDelta = Vector2.zero;
				}
			}
		}
	}

	private uint DJNFMGONDPM;

	private uint KDABBICNPDJ;

	private JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP ICLIGIFHMGJ = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.SimCafeWarmUp;

	private List<uint> PBLJIMANNPF = new List<uint>();

	private List<NAGFJJABMAM> DGLKKJELFOB = new List<NAGFJJABMAM>();

	private List<LANLKNFDMKP> HMJEBGCBKHD = new List<LANLKNFDMKP>();

	private KCGABDGICPG EJHHACEDMEB;

	private FIIHKPPPKLA KNPGPGKIGOM;

	private GameObject EOCOBDBOKHM;

	private Animator NDFGHBGAIHC;

	private bool FFKFONAMEED;

	private uint OJNKCAHPLJI;

	private float BILAIJGNGMJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDJHMONOKAJ;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild ANLEAFFGLFJ;

	private SuperGridScrollerController HDMCHKIPDGB;

	private Text MDPHBEDHNFI;

	private Text PNDCIAEAIHM;

	private SmoothMask MDGEMPAAABJ;

	private RectTransform EDOGGLLBNCF;

	private Image DHAIJNHGOKM;

	private Image NHNKJIEJCCC;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, AGAJLEOLIGO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6009u, KLLEGNMELOJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6007u, HGIGOMANIMA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(CFPODFFLANF.SimCafeTakeWarmUpReward, MBGMEPJPDIO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(CFPODFFLANF.SimCafeDailyWarmUpRefresh, MNBAJGBNPLK);
		if (EOCOBDBOKHM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(EOCOBDBOKHM);
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < PBLJIMANNPF.Count && OIAPNLFMIFI.DMLAAAJAFLL is FOPNPDBHECP fOPNPDBHECP)
		{
			uint num = PBLJIMANNPF.get_Item(JFDBEBMJNEE);
			fOPNPDBHECP.PKBKGFGNFBL(JFDBEBMJNEE, DJNFMGONDPM, num, OJNKCAHPLJI == num);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!(Time.time - BILAIJGNGMJ < 1f))
		{
			BILAIJGNGMJ = Time.time;
			KEBGBDJEGAA();
		}
	}

	private void HLJGLJDHNLF()
	{
		if (EJHHACEDMEB == null)
		{
			return;
		}
		PBLJIMANNPF.Clear();
		DBELMPEEFOP dBELMPEEFOP = Singleton<FDBHFFLALCK>.Instance.OOPABIJHGPA(KDABBICNPDJ);
		uint num = dBELMPEEFOP?.JIPCCPADALL ?? 1;
		MFNFLIEADHP dataById = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(EJHHACEDMEB.FNFIJGALEAC);
		uint num2 = 0u;
		foreach (KeyValuePair<uint, uint> item in dataById.IHKPHLFBMKJ)
		{
			if (item.Key == 3001)
			{
				num2 = item.Value;
				break;
			}
		}
		AMHPCAFPHAO dataById2 = LKPKEOCIFAI.BKOIMKMKLPN.GetDataById(num2);
		if (dataById2 == null)
		{
			return;
		}
		CLBCHDKINGM dataById3 = LKPKEOCIFAI.ANEDDIBGDNE.GetDataById(dataById2.OLJNLKIMMFB);
		KPJCFIKKLDC kPJCFIKKLDC = null;
		if (dataById3 != null)
		{
			foreach (uint item2 in dataById3.BJHIGAPDGBP)
			{
				KPJCFIKKLDC dataById4 = LKPKEOCIFAI.ENHPJKFBEAF.GetDataById(item2);
				if (dataById4.MPPMJOFBFII == num)
				{
					kPJCFIKKLDC = dataById4;
					break;
				}
			}
		}
		if (kPJCFIKKLDC != null)
		{
			foreach (uint item3 in kPJCFIKKLDC.NLNIODAMACF)
			{
				PBLJIMANNPF.Add(item3);
			}
			PBLJIMANNPF.Sort((uint ACCGGGPIHAM, uint FMDHHEJLPML) =>
			{
				int num7 = Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA((uint)ICLIGIFHMGJ, ACCGGGPIHAM);
				int num8 = Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA((uint)ICLIGIFHMGJ, FMDHHEJLPML);
				return (num7 switch
				{
					0 => 1, 
					1 => 0, 
					_ => 2, 
				}).CompareTo(num8 switch
				{
					0 => 1, 
					1 => 0, 
					_ => 2, 
				});
			});
		}
		HDMCHKIPDGB.NDHGHLJMJKB = PBLJIMANNPF.Count;
		HDMCHKIPDGB.OOBMAFNFHCM();
		uint num3 = dataById2.NNOIDBNBAEH;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.GEKOHCCEDMJ.GetDataById(num3)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			for (int num4 = 0; num4 < repeatedField.Count; num4++)
			{
				uint aANMPNGHHHJ = repeatedField[num4];
				if (num4 < DGLKKJELFOB.Count)
				{
					DGLKKJELFOB.get_Item(num4).PKBKGFGNFBL(num4, DJNFMGONDPM, KDABBICNPDJ, aANMPNGHHHJ);
					continue;
				}
				NAGFJJABMAM nAGFJJABMAM = new NAGFJJABMAM(ANLEAFFGLFJ.GHHMGPGKEBD());
				nAGFJJABMAM.PKBKGFGNFBL(num4, DJNFMGONDPM, KDABBICNPDJ, aANMPNGHHHJ);
				DGLKKJELFOB.Add(nAGFJJABMAM);
			}
			uint num5 = 0u;
			foreach (uint item4 in repeatedField)
			{
				MCIHNGKIJOG dataById5 = LKPKEOCIFAI.MFIHONGNCKB.GetDataById(item4);
				if (num5 < dataById5.PLBJLNMMDCI)
				{
					num5 = dataById5.PLBJLNMMDCI;
				}
			}
			uint num6 = dBELMPEEFOP?.OOPCDMFNNIE ?? 0;
			if (num5 != 0)
			{
				MDGEMPAAABJ.FillAmount = (float)num6 / (float)num5;
			}
			else
			{
				MDGEMPAAABJ.FillAmount = 0f;
			}
		}
		OJNKCAHPLJI = 0u;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void LCFLKAMFOBN()
	{
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(DJNFMGONDPM);
		if (dataById != null)
		{
			Color color = ((dataById.IAFOPLPHIDP == 1) ? "C9C8CE".AHNBGHIEPGF() : "1A2C33".AHNBGHIEPGF());
			Image component = NLHEFBAELJH.transform.Find("IconNor").GetComponent<Image>();
			Image component2 = MKFMPMFFOLA.transform.Find("IconNor").GetComponent<Image>();
			component.color = color;
			component2.color = color;
		}
	}

	private void KLLEGNMELOJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HLJGLJDHNLF();
	}

	private void MNBAJGBNPLK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint value = Singleton<FDBHFFLALCK>.Instance.OOPABIJHGPA(KDABBICNPDJ)?.JIPCCPADALL ?? 1;
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_UIActivityThemePreheatPanel", (int)value);
		HLJGLJDHNLF();
	}

	[CompilerGenerated]
	private int BNBIPIAOJPP(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		int num = Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA((uint)ICLIGIFHMGJ, ACCGGGPIHAM);
		int num2 = Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA((uint)ICLIGIFHMGJ, FMDHHEJLPML);
		return (num switch
		{
			0 => 1, 
			1 => 0, 
			_ => 2, 
		}).CompareTo(num2 switch
		{
			0 => 1, 
			1 => 0, 
			_ => 2, 
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		if (NDFGHBGAIHC != null)
		{
			NDFGHBGAIHC.SetTrigger("FadeOut");
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (NDFGHBGAIHC != null)
		{
			NDFGHBGAIHC.SetTrigger("FadeIn");
		}
	}

	protected override void FAGHHFMMNLH()
	{
		JFKOEIAGOCF CS_0024_003C_003E8__locals12 = new JFKOEIAGOCF();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, AGAJLEOLIGO);
		Singleton<MessageSystemEx>.Instance.AddListener(6009u, KLLEGNMELOJ);
		Singleton<MessageSystemEx>.Instance.AddListener(6007u, HGIGOMANIMA);
		Singleton<MessageSystemEx>.Instance.AddListener(CFPODFFLANF.SimCafeTakeWarmUpReward, MBGMEPJPDIO);
		Singleton<MessageSystemEx>.Instance.AddListener(CFPODFFLANF.SimCafeDailyWarmUpRefresh, MNBAJGBNPLK);
		CDCALLDLHBI cDCALLDLHBI = MMCIMBBDCPD.CEGOMBCLFEM as CDCALLDLHBI;
		DJNFMGONDPM = cDCALLDLHBI.DJNFMGONDPM;
		KDABBICNPDJ = cDCALLDLHBI.KDABBICNPDJ;
		uint value = Singleton<FDBHFFLALCK>.Instance.OOPABIJHGPA(KDABBICNPDJ)?.JIPCCPADALL ?? 1;
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_UIActivityThemePreheatPanel", (int)value);
		LCFLKAMFOBN();
		HMJEBGCBKHD = Singleton<MGAKAMGODCN>.Instance.BHPBJNFAEHL(DJNFMGONDPM);
		CS_0024_003C_003E8__locals12.activityConfigData = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(DJNFMGONDPM);
		if (CS_0024_003C_003E8__locals12.activityConfigData != null)
		{
			DHAIJNHGOKM.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/ActivityTheme_B/" + CS_0024_003C_003E8__locals12.activityConfigData.LCFMEAJMBMB + "/Quest/Img_ActivityThemeBQuest_Bar_B");
			NHNKJIEJCCC.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/ActivityTheme_B/" + CS_0024_003C_003E8__locals12.activityConfigData.LCFMEAJMBMB + "/Quest/Img_ActivityThemeBQuest_Bar_R");
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object go) =>
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.EOCOBDBOKHM = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("ActivityTheme_B/Bg/" + CS_0024_003C_003E8__locals12.activityConfigData.LCFMEAJMBMB + "/ActivityThemeBQuestBg.prefab");
				if (CS_0024_003C_003E8__locals12._003C_003E4__this.EOCOBDBOKHM != null)
				{
					CS_0024_003C_003E8__locals12._003C_003E4__this.NDFGHBGAIHC = CS_0024_003C_003E8__locals12._003C_003E4__this.EOCOBDBOKHM.GetComponent<Animator>();
					RectTransform component = CS_0024_003C_003E8__locals12._003C_003E4__this.EOCOBDBOKHM.GetComponent<RectTransform>();
					if (component != null)
					{
						component.SetParent(CS_0024_003C_003E8__locals12._003C_003E4__this.EDOGGLLBNCF);
						component.localPosition = Vector3.zero;
						component.localScale = Vector3.one;
						component.anchoredPosition = Vector2.zero;
						component.sizeDelta = Vector2.zero;
					}
				}
			});
		}
		EJHHACEDMEB = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		if (EJHHACEDMEB != null)
		{
			if (!LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(EJHHACEDMEB.FFLDLHLGKPA).HOADMGEFGNP.TryGetValue(3001u, out var value2))
			{
				value2 = EJHHACEDMEB.JCBIJCJMMHJ;
			}
			KNPGPGKIGOM = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(value2);
		}
		LANLKNFDMKP lANLKNFDMKP = Singleton<MGAKAMGODCN>.Instance.BMNAEGIDFAM(HMJEBGCBKHD, 19);
		if (lANLKNFDMKP != null)
		{
			MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP.NHIJNFCHPLL);
		}
		Singleton<MGAKAMGODCN>.Instance.EDBKGGKDFAC(MDPHBEDHNFI, HMJEBGCBKHD, 19);
		LANLKNFDMKP lANLKNFDMKP2 = Singleton<MGAKAMGODCN>.Instance.BMNAEGIDFAM(HMJEBGCBKHD, 20);
		if (lANLKNFDMKP2 != null)
		{
			PNDCIAEAIHM.text = JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP2.NHIJNFCHPLL);
		}
		Singleton<MGAKAMGODCN>.Instance.EDBKGGKDFAC(PNDCIAEAIHM, HMJEBGCBKHD, 20);
		KEBGBDJEGAA();
		SuperGridScrollerController hDMCHKIPDGB = HDMCHKIPDGB;
		hDMCHKIPDGB.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(hDMCHKIPDGB.FNDPOPNPFMI, new Action<LoopGridViewItem>(KFPHNKPNIPP));
		SuperGridScrollerController hDMCHKIPDGB2 = HDMCHKIPDGB;
		hDMCHKIPDGB2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(hDMCHKIPDGB2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
		HLJGLJDHNLF();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = PMFPKGHKKNI;
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new FOPNPDBHECP(OIAPNLFMIFI.HEBBAPGFALO);
	}

	private void KEBGBDJEGAA()
	{
		if (KNPGPGKIGOM == null)
		{
			return;
		}
		HMJEBGCBKHD = Singleton<MGAKAMGODCN>.Instance.BHPBJNFAEHL(DJNFMGONDPM);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= KNPGPGKIGOM.EFEEKGFGNAF() && num < KNPGPGKIGOM.COCEFBFAFOA())
		{
			uint lHGLPOPJFJC = (uint)(KNPGPGKIGOM.COCEFBFAFOA() - num);
			LANLKNFDMKP lANLKNFDMKP = Singleton<MGAKAMGODCN>.Instance.BMNAEGIDFAM(HMJEBGCBKHD, 21);
			if (lANLKNFDMKP != null)
			{
				MDJHMONOKAJ.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP.NHIJNFCHPLL), DKPKAKAEJLO.FGFEBGGJAKA(lHGLPOPJFJC));
			}
			Singleton<MGAKAMGODCN>.Instance.EDBKGGKDFAC(MDJHMONOKAJ, HMJEBGCBKHD, 21);
		}
		else
		{
			MDJHMONOKAJ.text = HOMJKCMHFCE.OEFJKLGKDEC(340002);
			if (!FFKFONAMEED)
			{
				FFKFONAMEED = true;
				Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
			}
		}
	}

	public AEDMANNPPBB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
	}

	private void HGIGOMANIMA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HLJGLJDHNLF();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		HLJGLJDHNLF();
		if (NDFGHBGAIHC != null)
		{
			NDFGHBGAIHC.SetTrigger("FadeIn");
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDJHMONOKAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LastTime");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ANLEAFFGLFJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemList");
		HDMCHKIPDGB = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTaskList");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		MDGEMPAAABJ = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ProgressBar");
		EDOGGLLBNCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBg");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
		NHNKJIEJCCC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgProgressBar");
	}

	private void MBGMEPJPDIO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HLJGLJDHNLF();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void AGAJLEOLIGO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OJNKCAHPLJI = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		HLJGLJDHNLF();
	}
}
