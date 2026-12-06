using CommonFrameWork;
using LogEngine;
using UnityEngine;

public static class BJMENJHCOMK
{
	public static string LAOGMANHGIN(EIJDILBKAGF HDMAOGAIIBI)
	{
		return HOMJKCMHFCE.OEFJKLGKDEC(399377, Singleton<EJNANJKMKOA>.Instance.EKFGJGLCIBJ(HDMAOGAIIBI).ToString("0.#"));
	}

	public static Sprite KOAMODECJFF()
	{
		return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWarMainPanel_Popup_Survey");
	}

	public static Sprite PDKNPGHNKDB()
	{
		return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWarBattleSettlement_4");
	}

	public static Sprite KICCBINFFAG(this FEJHIIBMOMM OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL == null)
		{
			return null;
		}
		return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Icon/Item/" + OHOBGIGFMNL.HJANMMINPGN);
	}

	public static Sprite MBFAPNEOJJN()
	{
		return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWarBattleSettlement_2");
	}

	public static Sprite GIOCNLPHDAA(int LLHOLOLDGHL)
	{
		switch (LLHOLOLDGHL)
		{
		case 1:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWar_Survey_Rated_5");
		case 2:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWar_Survey_Rated_4");
		case 3:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWar_Survey_Rated_3");
		case 4:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWar_Survey_Rated_2");
		case 5:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWar_Survey_Rated_1");
		default:
			LoggerHelper.Error($"[GuildWar]无效的探索等级({LLHOLOLDGHL})，无法获取对应的等级图片");
			return null;
		}
	}

	public static Sprite EFDKKADCAMA()
	{
		return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWarBattleSettlement_1");
	}

	public static Sprite KLFCJAACMKK(int LLHOLOLDGHL)
	{
		switch (LLHOLOLDGHL)
		{
		case 1:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Outside/Icon_GuildWarOutsideMap_Rated_1");
		case 2:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Outside/Icon_GuildWarOutsideMap_Rated_2");
		case 3:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Outside/Icon_GuildWarOutsideMap_Rated_3");
		case 4:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Outside/Icon_GuildWarOutsideMap_Rated_4");
		case 5:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Outside/Icon_GuildWarOutsideMap_Rated_5");
		default:
			LoggerHelper.Error($"[GuildWar]无效的探索等级({LLHOLOLDGHL})，无法获取对应的等级图片");
			return null;
		}
	}

	public static Sprite GFFCBDBIKDK()
	{
		return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWarBattleSettlement_3");
	}

	public static int OLPDPBEIMJF(float DFEOLOMNKLF)
	{
		int num = (int)(DFEOLOMNKLF * 100f);
		if (num <= LKPKEOCIFAI.KBFJJEPNPOD.BAGHCEAGHFJ)
		{
			return 2;
		}
		if (num <= LKPKEOCIFAI.KBFJJEPNPOD.AEAFJOCEFHL)
		{
			return 1;
		}
		return 0;
	}

	public static Sprite NLMHPCCAKII(uint JJDBINEHHEK)
	{
		string fLEBLLBDCIA = "";
		switch (JJDBINEHHEK)
		{
		case 1u:
			fLEBLLBDCIA = "UIRes/Atlas/Guild/Main/Icon_GuildWarMain_Lv1";
			break;
		case 2u:
			fLEBLLBDCIA = "UIRes/Atlas/Guild/Main/Icon_GuildWarMain_Lv2";
			break;
		case 3u:
			fLEBLLBDCIA = "UIRes/Atlas/Guild/Main/Icon_GuildWarMain_Lv3";
			break;
		case 4u:
			fLEBLLBDCIA = "UIRes/Atlas/Guild/Main/Icon_GuildWarMain_Lv4";
			break;
		}
		return APCFNMEIDEM.OOIALDOLBOF(fLEBLLBDCIA);
	}

	public static Sprite AJHAFLFGOGI(IBEJMOGJOAJ NNMDCBMDMAA)
	{
		return NNMDCBMDMAA switch
		{
			IBEJMOGJOAJ.Normal => APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/GeneralUI/Icon_EffectNum"), 
			IBEJMOGJOAJ.Elite => APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWarMain_Enemy"), 
			IBEJMOGJOAJ.Boss => APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWarMain_Boss"), 
			_ => null, 
		};
	}

	public static Sprite GGMPKPAIDLH(PNDKIMMLKGH OCKGJEECIDH)
	{
		string text = "";
		switch (OCKGJEECIDH)
		{
		case PNDKIMMLKGH.Collect:
			text = "UIRes/Atlas/Guild/Main/Icon_GuildWarMainPanel_Popup_Collect";
			break;
		case PNDKIMMLKGH.Exploration:
			text = "UIRes/Atlas/Guild/Main/Icon_GuildWarMainPanel_Popup_Exploration";
			break;
		case PNDKIMMLKGH.Mapping:
			text = "UIRes/Atlas/Guild/Main/Icon_GuildWarMainPanel_Popup_Survey";
			break;
		case PNDKIMMLKGH.Supply:
			text = "UIRes/Atlas/Guild/Main/Icon_GuildWarBattleSettlement_3";
			break;
		case PNDKIMMLKGH.Teleport:
			text = "UIRes/Atlas/Guild/Main/Icon_GuildWarDot_Occupy";
			break;
		case PNDKIMMLKGH.RangeTransport:
			text = "UIRes/Atlas/Guild/Main/Icon_GuildWarMainPanel_Popup_Launch";
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			return APCFNMEIDEM.OOIALDOLBOF(text);
		}
		return null;
	}

	public static Sprite LDFDFFIOPIG(EIJDILBKAGF HDMAOGAIIBI)
	{
		string fLEBLLBDCIA = "";
		switch (HDMAOGAIIBI)
		{
		case EIJDILBKAGF.InvestigationTypeCollect:
			fLEBLLBDCIA = "UIRes/Atlas/Guild/Main/Icon_GuildWarMainPanel_Popup_Collect";
			break;
		case EIJDILBKAGF.InvestigationTypeExploration:
			fLEBLLBDCIA = "UIRes/Atlas/Guild/Main/Icon_GuildWarMainPanel_Popup_Exploration";
			break;
		case EIJDILBKAGF.InvestigationTypeMapping:
			fLEBLLBDCIA = "UIRes/Atlas/Guild/Main/Icon_GuildWarMainPanel_Popup_Survey";
			break;
		case EIJDILBKAGF.InvestigationTypeCombat:
			fLEBLLBDCIA = "UIRes/Atlas/Guild/Main/Icon_GuildWarMainPanel_Popup_Combat";
			break;
		}
		return APCFNMEIDEM.OOIALDOLBOF(fLEBLLBDCIA);
	}

	public static Sprite JDHIAGFOBOC(uint MFMILBNKCPM)
	{
		switch (MFMILBNKCPM)
		{
		case 2u:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Img_GuildWarItemBg_2");
		case 3u:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Img_GuildWarItemBg_3");
		case 4u:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Img_GuildWarItemBg_4");
		case 5u:
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Img_GuildWarItemBg_5");
		default:
			LoggerHelper.Error($"[GuildWar]没有定义藏品品质为{MFMILBNKCPM}的背景图资源");
			return null;
		}
	}

	public static string CMBKIFDPJOJ(uint AIJFCOCOIDE)
	{
		if (AIJFCOCOIDE < 10000)
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(399427, AIJFCOCOIDE / 100);
		}
		return HOMJKCMHFCE.OEFJKLGKDEC(399428);
	}

	public static Color FHGPPGELNPK()
	{
		return new Color(227f / 255f, 0.2745098f, 0.05098039f, 1f);
	}

	public static Sprite EGKEHPLHNNH(uint JJDBINEHHEK)
	{
		string fLEBLLBDCIA = "";
		switch (JJDBINEHHEK)
		{
		case 1u:
			fLEBLLBDCIA = "UIRes/Sprites/Guild/Main/Img_GuildWarMainPanel_Lv1";
			break;
		case 2u:
			fLEBLLBDCIA = "UIRes/Sprites/Guild/Main/Img_GuildWarMainPanel_Lv2";
			break;
		case 3u:
			fLEBLLBDCIA = "UIRes/Sprites/Guild/Main/Img_GuildWarMainPanel_Lv3";
			break;
		}
		return APCFNMEIDEM.OOIALDOLBOF(fLEBLLBDCIA);
	}

	public static Color GKHBOOBLLHB()
	{
		return new Color(240f / 255f, 175f / 255f, 0.07843138f, 1f);
	}

	public static string DCGFPJEIIEN(EIJDILBKAGF HDMAOGAIIBI)
	{
		return HDMAOGAIIBI switch
		{
			EIJDILBKAGF.InvestigationTypeCombat => HOMJKCMHFCE.OEFJKLGKDEC(399390, Singleton<EJNANJKMKOA>.Instance.ACMJBOOGFEC(HDMAOGAIIBI)), 
			EIJDILBKAGF.InvestigationTypeCollect => HOMJKCMHFCE.OEFJKLGKDEC(399391, Singleton<EJNANJKMKOA>.Instance.ACMJBOOGFEC(HDMAOGAIIBI)), 
			EIJDILBKAGF.InvestigationTypeExploration => HOMJKCMHFCE.OEFJKLGKDEC(399392, Singleton<EJNANJKMKOA>.Instance.ACMJBOOGFEC(HDMAOGAIIBI)), 
			EIJDILBKAGF.InvestigationTypeMapping => HOMJKCMHFCE.OEFJKLGKDEC(399393, Singleton<EJNANJKMKOA>.Instance.ACMJBOOGFEC(HDMAOGAIIBI)), 
			_ => null, 
		};
	}
}
