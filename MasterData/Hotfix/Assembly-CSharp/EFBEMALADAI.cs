using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public static class EFBEMALADAI
{
	public static Dictionary<int, string> GBLGHJAGGFC = new Dictionary<int, string>
	{
		{ 1, "Icon_GuildWar_Survey_Rated_5" },
		{ 2, "Icon_GuildWar_Survey_Rated_4" },
		{ 3, "Icon_GuildWar_Survey_Rated_3" },
		{ 4, "Icon_GuildWar_Survey_Rated_2" },
		{ 5, "Icon_GuildWar_Survey_Rated_1" }
	};

	public static bool JMLFEPMBPLP(uint PLMOBAMLHEP, uint JFJHKDPAFMC, out uint FAKLPCHKDAF)
	{
		FAKLPCHKDAF = 0u;
		IONNCKCMKIG iONNCKCMKIG = LDABIJGHFGK(PLMOBAMLHEP, JFJHKDPAFMC);
		if (iONNCKCMKIG != null)
		{
			FAKLPCHKDAF = iONNCKCMKIG.IMHGDOMAEPL;
			return iONNCKCMKIG.PLDNADKNAIA != 0;
		}
		LoggerHelper.Error("[GuildWar]没有找到任何匹配的战斗结果配置，请检查配表");
		return false;
	}

	public static void CBCEAFMOFMK(ODOGLAAOEFG OHOBGIGFMNL, out float AOJEICPDFBM, List<uint> MJBKKBAEGPN)
	{
		AOJEICPDFBM = 0f;
		MJBKKBAEGPN.Clear();
		if (OHOBGIGFMNL?.MFPAHBIJNHJ != null && OHOBGIGFMNL.MFPAHBIJNHJ.Count != 0)
		{
			AOJEICPDFBM = (float)OHOBGIGFMNL.MFPAHBIJNHJ[0] / 100f;
			for (int i = 1; i < OHOBGIGFMNL.MFPAHBIJNHJ.Count; i++)
			{
				MJBKKBAEGPN.Add((uint)OHOBGIGFMNL.MFPAHBIJNHJ[i]);
			}
		}
	}

	public static float GOJBPLKEGLJ()
	{
		return (float)LKPKEOCIFAI.KBFJJEPNPOD.BGDCMEEKEGJ;
	}

	public static float AEIBPAFDNDG()
	{
		return (float)LKPKEOCIFAI.KBFJJEPNPOD.MOBEPOELCOA;
	}

	public static uint LLKNKMMEJBI(List<uint> KEBJHGFJJOG)
	{
		uint num = 0u;
		for (int i = 0; i < KEBJHGFJJOG.Count; i++)
		{
			MIJGPIOECCC mIJGPIOECCC = Singleton<EJNANJKMKOA>.Instance.MKFFJFGCEEI(KEBJHGFJJOG.get_Item(i));
			if (mIJGPIOECCC != null)
			{
				num += mIJGPIOECCC.JNOOCBHKNPD * LKPKEOCIFAI.KBFJJEPNPOD.KDICDHJJPDM / 100;
			}
		}
		return num;
	}

	public static bool JJHHJGMNHOG(uint PCBGAALPLEI)
	{
		KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(PCBGAALPLEI);
		if (dataById != null && dataById.PAPJDGEPNMB == 9)
		{
			return true;
		}
		return false;
	}

	public static uint OFLJPHIOOKB(uint ENGEANJMDID, NJJIFINPNME PLBJLNMMDCI)
	{
		Dictionary<DJPFBGFCPHG.EILEBCMJJEJ, List<DJPFBGFCPHG.BFDOCKHJAJG>> dictionary = new Dictionary<DJPFBGFCPHG.EILEBCMJJEJ, List<DJPFBGFCPHG.BFDOCKHJAJG>>();
		GBGABBAFHEK dataById = LKPKEOCIFAI.JHLCGPCAAIH.GetDataById(PLBJLNMMDCI.PPJLBADPBMB);
		for (int i = 0; i < dataById.OGHALHHDJCG.Count; i++)
		{
			ANADPOOBMNK dataById2 = LKPKEOCIFAI.GLALCDMKPFL.GetDataById(dataById.OGHALHHDJCG[i]);
			if (dataById2 != null)
			{
				MJMIEDOKJHC.BDMDDAMHBJC(dataById2.OEHBJHOIKDN, dataById2.AAIHONDHEGA, dictionary);
			}
		}
		float num = 0f;
		float num2 = 0f;
		if (dictionary.TryGetValue(DJPFBGFCPHG.EILEBCMJJEJ.CombatEfficiency, out var value))
		{
			for (int j = 0; j < value.Count; j++)
			{
				DJPFBGFCPHG.BFDOCKHJAJG bFDOCKHJAJG = value.get_Item(j);
				num += bFDOCKHJAJG.KOHENAGFNJB;
				num2 += bFDOCKHJAJG.DPGBJOENADJ * (float)ENGEANJMDID;
			}
		}
		return (uint)Mathf.RoundToInt(num + num2);
	}

	public static uint ONBPOAPJANC(uint JMGEAPDOHEO, uint FJPHINJAGBC)
	{
		int index = BOLNNLCMBFO(FJPHINJAGBC);
		OAHPCCIACKP dataByIndex = LKPKEOCIFAI.IDKGOMPHBHP.GetDataByIndex(index);
		return JMGEAPDOHEO * dataByIndex.FFMIJDJFCOA / 10000;
	}

	public static uint LBBALEDOCDB()
	{
		return 1u;
	}

	public static float CFAPFCNCOIF()
	{
		return (float)LKPKEOCIFAI.KBFJJEPNPOD.KCEICLLGOGI;
	}

	public static uint AKLIOGMOBCK(uint MDBGKGEPCJF)
	{
		FGDIEPPKMKH dataById = LKPKEOCIFAI.LJNACMNONEN.GetDataById(MDBGKGEPCJF);
		if (dataById != null && dataById.BJHIGAPDGBP != null)
		{
			return dataById.BJHIGAPDGBP[0];
		}
		return 0u;
	}

	public static uint AFEMGMFNCLF(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < LKPKEOCIFAI.IDKGOMPHBHP.Count - 1)
		{
			OAHPCCIACKP dataByIndex = LKPKEOCIFAI.IDKGOMPHBHP.GetDataByIndex(JFDBEBMJNEE + 1);
			if (dataByIndex != null)
			{
				return dataByIndex.FJPHINJAGBC / 100;
			}
		}
		return 100u;
	}

	public static IONNCKCMKIG LDABIJGHFGK(uint PLMOBAMLHEP, uint JFJHKDPAFMC)
	{
		long count = LKPKEOCIFAI.NALKFNFJDMA.Count;
		for (int i = 0; i < count; i++)
		{
			IONNCKCMKIG dataByIndex = LKPKEOCIFAI.NALKFNFJDMA.GetDataByIndex(i);
			if (dataByIndex.BMOKIEHACKI((float)PLMOBAMLHEP / (float)JFJHKDPAFMC))
			{
				return dataByIndex;
			}
		}
		return null;
	}

	public static uint BAIACJDFPGD(int MPKKBEHBJBD)
	{
		switch (MPKKBEHBJBD)
		{
		case 0:
			return 0u;
		case 1:
			return LKPKEOCIFAI.KBFJJEPNPOD.IDLOBLLEKMK;
		case 2:
			return LKPKEOCIFAI.KBFJJEPNPOD.JNDLIIPJKBC;
		case 3:
			return LKPKEOCIFAI.KBFJJEPNPOD.BBAJHIEAAEC;
		case 4:
			return LKPKEOCIFAI.KBFJJEPNPOD.EIADKDGNAOC;
		case 5:
			return LKPKEOCIFAI.KBFJJEPNPOD.IOIGEHNLPNG;
		default:
			LoggerHelper.Error($"[GuildWar]没有定义人数为{MPKKBEHBJBD}的补给值");
			return 0u;
		}
	}

	public static int IKIJIJMJLMG(uint JNIDIJFAOFC, uint CEPNJDNFMEA)
	{
		FEJHIIBMOMM dataById = LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(JNIDIJFAOFC, ignoreEmpty: true);
		FEJHIIBMOMM dataById2 = LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(CEPNJDNFMEA, ignoreEmpty: true);
		if (dataById == null)
		{
			return 1;
		}
		if (dataById2 == null)
		{
			return -1;
		}
		int num = -dataById.MFMILBNKCPM.CompareTo(dataById2.MFMILBNKCPM);
		if (num != 0)
		{
			return num;
		}
		return JNIDIJFAOFC.CompareTo(CEPNJDNFMEA);
	}

	public static uint IPHJDOLIMPL(uint NNMDCBMDMAA, uint PCBGAALPLEI)
	{
		if (LKPKEOCIFAI.BKEBIMINHNF.GetDataById(PCBGAALPLEI).PAPJDGEPNMB == 2)
		{
			return NNMDCBMDMAA switch
			{
				2u => LKPKEOCIFAI.KBFJJEPNPOD.GEBOBILMKBG / 100, 
				3u => LKPKEOCIFAI.KBFJJEPNPOD.HJKMNMGHKDK / 100, 
				_ => 0u, 
			};
		}
		return NNMDCBMDMAA switch
		{
			2u => LKPKEOCIFAI.KBFJJEPNPOD.IMEKEGBDAAB / 100, 
			3u => LKPKEOCIFAI.KBFJJEPNPOD.EMCDFHCDGKH / 100, 
			_ => 0u, 
		};
	}

	public static OAHPCCIACKP PCJPNIIKGPP(uint EJKBGECPELE)
	{
		long count = LKPKEOCIFAI.IDKGOMPHBHP.Count;
		OAHPCCIACKP result = null;
		for (int i = 0; i < count; i++)
		{
			OAHPCCIACKP dataByIndex = LKPKEOCIFAI.IDKGOMPHBHP.GetDataByIndex(i);
			if (dataByIndex.FJPHINJAGBC > EJKBGECPELE)
			{
				break;
			}
			result = dataByIndex;
		}
		return result;
	}

	public static int PAJNGDFDPCL(MIJGPIOECCC LEBGHLNENGK, INPHGBFBBLC IOHGPCEDBGC)
	{
		if (IOHGPCEDBGC.EOOIAAJDIFK != 1)
		{
			return -1;
		}
		uint num = IOHGPCEDBGC.JNOOCBHKNPD * 100 / LEBGHLNENGK.JNOOCBHKNPD;
		if (num > LKPKEOCIFAI.KBFJJEPNPOD.GPAANLLJFOG)
		{
			return 2;
		}
		if (num < LKPKEOCIFAI.KBFJJEPNPOD.PAPCKDEIOKG)
		{
			return 0;
		}
		return 1;
	}

	public static uint OKHOGAFGCKL(uint IHCHOJFOAAJ, uint JJDBINEHHEK = 1u)
	{
		JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return 0u;
		}
		JOMGLNKKGBO dataById2 = LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(dataById.AALAACBPIGA);
		if (dataById2 == null)
		{
			return 0u;
		}
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			BGEEAGJOFJG dataById3 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(dataById2.BJHIGAPDGBP[i]);
			if (dataById3.GMKDHNNCNDB == JJDBINEHHEK)
			{
				return dataById3.BKDJLAHFHCI;
			}
		}
		LoggerHelper.Error($"支援小队({IHCHOJFOAAJ})对应的技能组{dataById2.NFNADNDJAHI}不包含等级为{JJDBINEHHEK}的数据");
		return 0u;
	}

	public static float OFJMLEEPPBI()
	{
		return 1f;
	}

	public static int BOLNNLCMBFO(uint EJKBGECPELE)
	{
		long count = LKPKEOCIFAI.IDKGOMPHBHP.Count;
		int result = 0;
		for (int i = 0; i < count && LKPKEOCIFAI.IDKGOMPHBHP.GetDataByIndex(i).FJPHINJAGBC <= EJKBGECPELE; i++)
		{
			result = i;
		}
		return result;
	}

	public static int PPLMNKKBOBJ(uint PCBGAALPLEI, uint EIGGGKAIBMI)
	{
		return LKPKEOCIFAI.BKEBIMINHNF.GetDataById(PCBGAALPLEI).CMNOIIABILJ(EIGGGKAIBMI);
	}

	public static uint KOODHJPEOHI()
	{
		return 1u;
	}

	public static uint IPMFNFCKLAE(uint IHCHOJFOAAJ)
	{
		if (LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true) != null)
		{
			return IHCHOJFOAAJ;
		}
		HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			return dataById.PLGPDIPMBIF;
		}
		LoggerHelper.Error($"[GuildWar]给定的id({IHCHOJFOAAJ})为无效id，找不到配表数据");
		return IHCHOJFOAAJ;
	}
}
