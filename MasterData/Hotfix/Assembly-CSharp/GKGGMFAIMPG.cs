using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GKGGMFAIMPG
{
	[CompilerGenerated]
	private sealed class BDCFBPMEJHI
	{
		public PACDLCIAFCK gunWeaponModData;

		public GKGGMFAIMPG _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__1;

		public BDCFBPMEJHI()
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

		internal void DLMKIHCAEKO(int ret)
		{
			if (ret == -1000001)
			{
				_003C_003E4__this.CNDONGEBEAC(gunWeaponModData);
				Singleton<MessageSystemEx>.Instance.SendMessage(1941u, null, gunWeaponModData.IHCHOJFOAAJ);
			}
		}

		internal void ONMFLFDFHGK(bool isOn)
		{
			if (isOn == gunWeaponModData.OCPCPAPOHFG)
			{
				return;
			}
			Singleton<IDIKFEAIMIJ>.Instance.PIEHBJDEJFE(gunWeaponModData.IHCHOJFOAAJ, (int ret) =>
			{
				if (ret == -1000001)
				{
					_003C_003E4__this.CNDONGEBEAC(gunWeaponModData);
					Singleton<MessageSystemEx>.Instance.SendMessage(1941u, null, gunWeaponModData.IHCHOJFOAAJ);
				}
			});
		}
	}

	private OIJFLKHENML POJNKPKGNMP;

	private GJIKMILPNOH PCLEKGPEFBP;

	private Button KOLNGKJGCIO;

	private Button EDEMHCHEHOI;

	private Button EECPHHEGAHJ;

	private BBGLLGPHFPE MOOGHLKDOGG;

	private HKKFAGAKEHK NINDPKDGCHC;

	private List<object> HMNALDKGMIL = new List<object>();

	private int PEBCGPLDOAG;

	private List<PACDLCIAFCK> NANDMPBHKGO = new List<PACDLCIAFCK>();

	private KPCJJPMADCP.DMICNPHALHP NLPKLPMACHE;

	public Transform IIOABMACGMK;

	public LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text POLLHGLNHMB;

	private Text MHMAIOOJJDF;

	private Text ALECGJNLLNK;

	private Text GAPBBEOBNKF;

	private Text DAHMOOJFHIJ;

	private Text PGNJGOFEKHH;

	private Component IFEMHMHCCEJ;

	private Component CACFOENHGOB;

	private Text BNNDBLPMKPB;

	private Text GELHFCNDIFB;

	private Text KPGNOCABJMK;

	private Text LEFLHILHEOH;

	private TextFit AKHHNPEEKOE;

	private TextFit GFAKOPPJIFK;

	private ScrollListChild PCIDMFNEHIK;

	private Image GCLAMIDCKEG;

	private Image MFKJAPBBBAB;

	private RectTransform CPIFLJMHDAA;

	private RectTransform KPBLFCDLPFF;

	private RectTransform HJACHMMDFAL;

	private RectTransform EMJIHJFHFKI;

	private RectTransform MIIBGMNJONP;

	private RectTransform KNKHDLDDBGH;

	private Image NKJJAEKHBPJ;

	private Image IGDLLOEKMBM;

	private Image OKPEIDJDKMK;

	private RectTransform DLABECIBKKA;

	private Text CJKNNPPFIDM;

	private RectTransform FKNLEMMBBID;

	private RectTransform CNHOBBEPBNK;

	private ScrollListChild DGODEMFGHPB;

	private RectTransform NJGOHDGAGIK;

	private Text BJCLPGBEALG;

	private CanvasGroup GIMCHGMMHND;

	private CanvasGroup GABGHEHEFMJ;

	private RectTransform NGNOFNHIBGP;

	private Component GHEGHHCBCHH;

	private GFToggle BBJKOOPNBBA;

	private RectTransform ONAHKCACMHK;

	private RectTransform BCEBKKHGGBI;

	private RectTransform JNHDLDMGPAD;

	private RectTransform CJFGBEHPGAK;

	private RectTransform AEJKHIPKDNJ;

	private LuaBindingNew FHBDCOCNJMN;

	private HIDInputBindMainPage KFDALHDINPP;

	private RectTransform EPGPLKDAOML;

	public void HKHOMKEHELB(PACDLCIAFCK JJMOIGJDDKD)
	{
		BDCFBPMEJHI CS_0024_003C_003E8__locals7 = new BDCFBPMEJHI();
		CS_0024_003C_003E8__locals7.gunWeaponModData = JJMOIGJDDKD;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		BBJKOOPNBBA.LIBEDOBEFKF();
		BBJKOOPNBBA.onValueChanged.AddListener((bool isOn) =>
		{
			if (isOn != CS_0024_003C_003E8__locals7.gunWeaponModData.OCPCPAPOHFG)
			{
				Singleton<IDIKFEAIMIJ>.Instance.PIEHBJDEJFE(CS_0024_003C_003E8__locals7.gunWeaponModData.IHCHOJFOAAJ, (int ret) =>
				{
					if (ret == -1000001)
					{
						CS_0024_003C_003E8__locals7._003C_003E4__this.CNDONGEBEAC(CS_0024_003C_003E8__locals7.gunWeaponModData);
						Singleton<MessageSystemEx>.Instance.SendMessage(1941u, null, CS_0024_003C_003E8__locals7.gunWeaponModData.IHCHOJFOAAJ);
					}
				});
			}
		});
	}

	public void ILMLBPKHBME(PACDLCIAFCK JJMOIGJDDKD)
	{
		PACDLCIAFCK.FGLCMLIOPLN(JJMOIGJDDKD, HJACHMMDFAL.transform, NJGOHDGAGIK.transform, 0u, CKGHPECNAFJ: false, 0, OLIIJIHNFLE: false);
	}

	public int LFMPMEOGLND(PACDLCIAFCK JJMOIGJDDKD)
	{
		Transform kNKHDLDDBGH = KNKHDLDDBGH;
		return PACDLCIAFCK.BIHDDJBJOEM(JJMOIGJDDKD, kNKHDLDDBGH);
	}

	public LuaBindingNew PKHJLCKKGKB()
	{
		return FHBDCOCNJMN;
	}

	[CompilerGenerated]
	private void FBCIMCMKFCK(GameObject MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 117;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	private void MHLBNNHMPOG(int NLICIHAFMDA)
	{
		NINDPKDGCHC.BHNKBAFPGOI(NANDMPBHKGO.get_Item(PEBCGPLDOAG).IHCHOJFOAAJ, JMIBAFKJDJF: false);
		PEBCGPLDOAG += NLICIHAFMDA;
		if (PEBCGPLDOAG < 0)
		{
			PEBCGPLDOAG = NANDMPBHKGO.Count - 1;
		}
		if (PEBCGPLDOAG > NANDMPBHKGO.Count - 1)
		{
			PEBCGPLDOAG = 0;
		}
		CFHIPHDPNFF(PEBCGPLDOAG);
	}

	public Transform NECOLIPNKOA()
	{
		return DGODEMFGHPB.transform;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		MHMAIOOJJDF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Quality");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DAHMOOJFHIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name1");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		IFEMHMHCCEJ = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Name2");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Num2");
		BNNDBLPMKPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Skill");
		GELHFCNDIFB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num3");
		KPGNOCABJMK = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_None");
		LEFLHILHEOH = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_GroupDescribe");
		AKHHNPEEKOE = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_ProficiencyDescribe");
		GFAKOPPJIFK = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_PartsDescribe");
		PCIDMFNEHIK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAccessList");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		CPIFLJMHDAA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Awarded");
		KPBLFCDLPFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgPolarityIcon");
		HJACHMMDFAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Item");
		EMJIHJFHFKI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartsSkill");
		MIIBGMNJONP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GroupSkill");
		KNKHDLDDBGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OtherPartsSkillDescribe1");
		NKJJAEKHBPJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SuitIcon");
		IGDLLOEKMBM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TypeIcon");
		OKPEIDJDKMK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PolarityIcon");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		CJKNNPPFIDM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Fit");
		FKNLEMMBBID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Top");
		CNHOBBEPBNK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextAccess");
		DGODEMFGHPB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_AccessList");
		NJGOHDGAGIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MainAttribute");
		BJCLPGBEALG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_State");
		GIMCHGMMHND = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_State");
		GABGHEHEFMJ = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Lv");
		NGNOFNHIBGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpIcon");
		GHEGHHCBCHH = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_Calibration");
		BBJKOOPNBBA = EBPOFLJGDIC.GMBACJEEACH<GFToggle>("mToggle_Root");
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
		BCEBKKHGGBI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Polarity");
		JNHDLDMGPAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PolarityAgain");
		CJFGBEHPGAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		FHBDCOCNJMN = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mLuaBindingNew_GrpAccessList");
		KFDALHDINPP = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindMainPage>("mHIDInputBindMainPage_GrpAccessList");
		EPGPLKDAOML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSAccessHint");
	}

	public Transform OGMPMCJIEJK()
	{
		return CNHOBBEPBNK.transform;
	}

	[CompilerGenerated]
	private void EPOBNFENEOD()
	{
		MHLBNNHMPOG(-1);
		MOOGHLKDOGG.MNEMIAPDEKD();
	}

	private void CFHIPHDPNFF(int FBLOLLOFEGM)
	{
		NINDPKDGCHC.BHNKBAFPGOI(NANDMPBHKGO.get_Item(PEBCGPLDOAG).IHCHOJFOAAJ, JMIBAFKJDJF: true);
		PKBKGFGNFBL(NANDMPBHKGO.get_Item(PEBCGPLDOAG).HLBEMDFFEFE, NANDMPBHKGO.get_Item(PEBCGPLDOAG).IHCHOJFOAAJ, CLGBCIEGNPN: false, PCLEKGPEFBP, new List<object>
		{
			KPCJJPMADCP.DMICNPHALHP.eRepository,
			PEBCGPLDOAG,
			NANDMPBHKGO,
			NINDPKDGCHC
		});
	}

	private void CCPDFFDGNEM()
	{
		if (KOLNGKJGCIO != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(KOLNGKJGCIO.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
			{
				PACDLCIAFCK.BGEHIMEFAKL(NANDMPBHKGO.get_Item(PEBCGPLDOAG), KOHOOBALENF.FAHGDFJGEMD.Info);
			};
		}
		if (MOOGHLKDOGG != null)
		{
			MOOGHLKDOGG.FEJIFPHPEGM(() =>
			{
				MHLBNNHMPOG(-1);
				MOOGHLKDOGG.MNEMIAPDEKD();
			});
			MOOGHLKDOGG.COLOPNEGPOD(() =>
			{
				MHLBNNHMPOG(1);
				MOOGHLKDOGG.MNEMIAPDEKD();
			});
			MOOGHLKDOGG.EINGKOKPMLD(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (3 == 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0008: Stack underflow*/;
				/*Error near IL_0009: Invalid branch target*/;
			});
			MOOGHLKDOGG.OCLLDACDFED(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (3 == 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0008: Stack underflow*/;
				/*Error near IL_0009: Invalid branch target*/;
			});
			MOOGHLKDOGG.MNEMIAPDEKD();
		}
		if (EDEMHCHEHOI != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(EDEMHCHEHOI.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 117;
				/*Error near IL_0004: Read out of bounds.*/;
			};
		}
		if (!(EECPHHEGAHJ != null))
		{
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(EECPHHEGAHJ.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 117;
			/*Error near IL_0004: Read out of bounds.*/;
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private bool NKFGAKHOCKM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0009: Invalid branch target*/;
	}

	public void MHEEICBDOEE()
	{
	}

	public bool BIBIEOKPCAI(PACDLCIAFCK JJMOIGJDDKD)
	{
		if (GELHFCNDIFB != null)
		{
			GELHFCNDIFB.gameObject.SetActive(value: false);
		}
		bool result = false;
		MNBCNOONEKO bANJPIKAJNF = JJMOIGJDDKD.CDLJAPOLIKM;
		if (JJMOIGJDDKD.FBDCIPCPDJB == null)
		{
			MIIBGMNJONP.gameObject.SetActive(value: false);
		}
		else
		{
			result = true;
			MIIBGMNJONP.gameObject.SetActive(value: true);
			PACDLCIAFCK.FAAAIHNJPFF(BNNDBLPMKPB, null, bANJPIKAJNF, JJMOIGJDDKD);
			string text = JJMOIGJDDKD.LNABHCKBNJK();
			LEFLHILHEOH.text = text;
			NKJJAEKHBPJ.sprite = APCFNMEIDEM.FBMOGCADFJD(JJMOIGJDDKD.CDLJAPOLIKM.HOLIGFLIEDK, LEMLBJJJKHP: false);
		}
		return result;
	}

	public void LLAMGHPDHHM(PACDLCIAFCK JJMOIGJDDKD)
	{
		bool flag = BIBIEOKPCAI(JJMOIGJDDKD);
		bool flag2 = LFMPMEOGLND(JJMOIGJDDKD) > 0;
		EMJIHJFHFKI.gameObject.SetActive(flag | flag2);
	}

	public GKGGMFAIMPG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(OIJFLKHENML JPCDKDEOKMG, ulong FOBIAGMCBAJ, bool CLGBCIEGNPN, GJIKMILPNOH OIPLKADMPBO, List<object> JAGKLINNDEK = null)
	{
		if (JAGKLINNDEK != null)
		{
			HMNALDKGMIL = JAGKLINNDEK;
			NLPKLPMACHE = (KPCJJPMADCP.DMICNPHALHP)HMNALDKGMIL.get_Item(0);
		}
		PCLEKGPEFBP = OIPLKADMPBO;
		bool flag = FOBIAGMCBAJ != 0;
		PACDLCIAFCK pACDLCIAFCK = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(FOBIAGMCBAJ);
		bool flag2 = flag && pACDLCIAFCK != null;
		POJNKPKGNMP = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(Convert.ToInt32(JPCDKDEOKMG.FJOHFBDLKDH[0]));
		BKJPKCHIDKA dataById = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(POJNKPKGNMP.IHCHOJFOAAJ);
		KOJGIONEDJJ dataById2 = LKPKEOCIFAI.KNBKFEHBNCA.GetDataById(dataById.OCKCHDNPAEP);
		JNMCHPJEOPN dataById3 = LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(dataById2.PAPJDGEPNMB);
		KBCKLPHADDL dataById4 = LKPKEOCIFAI.ENFADLEPONC.GetDataById(dataById.AOILIMPLLND);
		DCLHIBHKHKB.text = POJNKPKGNMP.LOFOELMBDBM.EFBNCCHMFCE;
		POLLHGLNHMB.text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
		MHMAIOOJJDF.text = "";
		IGDLLOEKMBM.sprite = Singleton<JIHMNDGPNMF>.Instance.NAMDLNMPNAN(dataById4.HJANMMINPGN);
		ALECGJNLLNK.text = dataById.PNHKMPCJJND.ToString();
		GCLAMIDCKEG.sprite = APCFNMEIDEM.LEBANBDENFK(POJNKPKGNMP.HJANMMINPGN);
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)dataById.LLHOLOLDGHL, MFKJAPBBBAB.color.a);
		CJKNNPPFIDM.text = dataById3.PDAKGFMLDIG.EFBNCCHMFCE;
		GFAKOPPJIFK.text = POJNKPKGNMP.HPIFBBHAPHL.EFBNCCHMFCE;
		CPIFLJMHDAA.gameObject.SetActive(flag2);
		EMJIHJFHFKI.gameObject.SetActive(flag2);
		KPGNOCABJMK.text = dataById4.JNKJGPLPKNN.EFBNCCHMFCE;
		GAPBBEOBNKF.gameObject.SetActive(flag2);
		GFAKOPPJIFK.gameObject.SetActive(!flag2);
		NGNOFNHIBGP.gameObject.SetActive(dataById.AJNDDJCCPAL);
		CJFGBEHPGAK.gameObject.SetActive(value: false);
		if (GHEGHHCBCHH != null)
		{
			GHEGHHCBCHH.gameObject.SetActive(value: false);
		}
		BBJKOOPNBBA.transform.parent.gameObject.SetActive(flag2);
		if (flag2)
		{
			if (pACDLCIAFCK.NFDCIHDLHFI)
			{
				DLABECIBKKA.gameObject.SetActive(value: true);
			}
			else
			{
				DLABECIBKKA.gameObject.SetActive(value: false);
			}
			HDNODLADGIK(pACDLCIAFCK);
			ILMLBPKHBME(pACDLCIAFCK);
			LLAMGHPDHHM(pACDLCIAFCK);
			HKHOMKEHELB(pACDLCIAFCK);
			CNDONGEBEAC(pACDLCIAFCK);
		}
		else
		{
			if (GHEGHHCBCHH != null)
			{
				GHEGHHCBCHH.gameObject.SetActive(value: false);
			}
			if (false)
			{
				HJACHMMDFAL.gameObject.SetActive(value: true);
				PACDLCIAFCK jJMOIGJDDKD = new PACDLCIAFCK(dataById.IHCHOJFOAAJ);
				ILMLBPKHBME(jJMOIGJDDKD);
			}
			else
			{
				HJACHMMDFAL.gameObject.SetActive(value: false);
				NJGOHDGAGIK.gameObject.SetActive(value: false);
			}
		}
		if (NLPKLPMACHE == KPCJJPMADCP.DMICNPHALHP.eRepository)
		{
			HMNALDKGMIL = JAGKLINNDEK;
			PEBCGPLDOAG = (int)HMNALDKGMIL.get_Item(1);
			NANDMPBHKGO = (List<PACDLCIAFCK>)HMNALDKGMIL.get_Item(2);
			NINDPKDGCHC = (HKKFAGAKEHK)HMNALDKGMIL.get_Item(3);
			AOKEPKMDKDE();
		}
		else
		{
			AEJKHIPKDNJ.gameObject.SetActive(value: false);
			CPIFLJMHDAA.gameObject.SetActive(value: false);
		}
	}

	[CompilerGenerated]
	private bool DOCJACMDJMA()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0009: Invalid branch target*/;
	}

	[CompilerGenerated]
	private void KBECEMOBJMI()
	{
		MHLBNNHMPOG(1);
		MOOGHLKDOGG.MNEMIAPDEKD();
	}

	private void AOKEPKMDKDE()
	{
		if (PEBCGPLDOAG >= NANDMPBHKGO.Count)
		{
			return;
		}
		CPIFLJMHDAA.gameObject.SetActive(value: false);
		ONAHKCACMHK.gameObject.SetActive(value: true);
		KOLNGKJGCIO = ONAHKCACMHK.GetComponent<UIContainer>().BAELAHFIHKD();
		CJFGBEHPGAK.gameObject.SetActive(NANDMPBHKGO.Count > 1);
		GameObject gameObject = CJFGBEHPGAK.GetComponent<UICommonContainer>().HFMJBAMEBMN();
		MOOGHLKDOGG = new BBGLLGPHFPE(gameObject.transform);
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.GundetailWeaponpartPolarity))
		{
			AEJKHIPKDNJ.gameObject.SetActive(value: false);
		}
		else if (!NANDMPBHKGO.get_Item(PEBCGPLDOAG).JBEFJPCGBIH.PNBHIDKOPIL)
		{
			AEJKHIPKDNJ.gameObject.SetActive(value: false);
		}
		else
		{
			AEJKHIPKDNJ.gameObject.SetActive(value: true);
			if (NANDMPBHKGO.get_Item(PEBCGPLDOAG).DBJAPJGPCKD == 0)
			{
				BCEBKKHGGBI.gameObject.SetActive(value: true);
				JNHDLDMGPAD.gameObject.SetActive(value: false);
				EDEMHCHEHOI = BCEBKKHGGBI.GetComponent<UIContainer>().BAELAHFIHKD();
			}
			else
			{
				BCEBKKHGGBI.gameObject.SetActive(value: false);
				JNHDLDMGPAD.gameObject.SetActive(value: true);
				EECPHHEGAHJ = JNHDLDMGPAD.GetComponent<UIContainer>().BAELAHFIHKD();
			}
		}
		CCPDFFDGNEM();
	}

	public HIDInputBindMainPage OHLBALJPMEP()
	{
		return KFDALHDINPP;
	}

	public void HDNODLADGIK(PACDLCIAFCK JNJEHADDCIE)
	{
		PACDLCIAFCK.JIICLDIDBJN(GAPBBEOBNKF, JNJEHADDCIE, null, PBLAKEMPMCJ: true, GABGHEHEFMJ, 0.4f);
		PACDLCIAFCK.CLCGBLAJAFC(BJCLPGBEALG, OKPEIDJDKMK, JNJEHADDCIE, GIMCHGMMHND, 0.4f);
	}

	public void CNDONGEBEAC(PACDLCIAFCK JJMOIGJDDKD)
	{
		bool flag = JJMOIGJDDKD.OCPCPAPOHFG;
		GFToggle bBJKOOPNBBA = BBJKOOPNBBA;
		if (bBJKOOPNBBA.isOn != flag)
		{
			bBJKOOPNBBA.SetIsOnWithoutNotify(flag);
			bBJKOOPNBBA.NNOOAIPJDMF(flag);
		}
	}

	[CompilerGenerated]
	private void AJANBCAAPFB(GameObject MDLJCPCEJCM)
	{
		PACDLCIAFCK.BGEHIMEFAKL(NANDMPBHKGO.get_Item(PEBCGPLDOAG), KOHOOBALENF.FAHGDFJGEMD.Info);
	}

	public RectTransform OBLHLGNDMDI()
	{
		return EPGPLKDAOML;
	}

	[CompilerGenerated]
	private void MDAGKKKIFAP(GameObject MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 117;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private void CAJMBPHDPOC(GameObject PJIBLJBPEAO)
	{
		PACDLCIAFCK.BGEHIMEFAKL(NANDMPBHKGO.get_Item(PEBCGPLDOAG), KOHOOBALENF.FAHGDFJGEMD.Enhance);
	}
}
