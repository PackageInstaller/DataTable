using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class IAGMCJFLOIF
{
	public const uint HOEGKJFOHNL = 3u;

	public static string MGILIJKDDPP(uint OAENJCJJELG)
	{
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
		if (dataById == null)
		{
			return $"未找到匹配plan数据:{OAENJCJJELG}";
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < dataById.PJGLDKEOBNI || num >= dataById.DPNEGCDHJHI)
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(340002);
		}
		uint lHGLPOPJFJC = (uint)(dataById.DPNEGCDHJHI - num);
		return string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273001L).NHIJNFCHPLL), DKPKAKAEJLO.FGFEBGGJAKA(lHGLPOPJFJC));
	}

	public static Sprite DFCKHGADHHJ(BJCCDKFBOBG NALPIBNMBMH)
	{
		if (NALPIBNMBMH == null)
		{
			return null;
		}
		return APCFNMEIDEM.NKNPPPJIJLH(NALPIBNMBMH.CICBJAGANKJ);
	}

	public static List<BCNIJGGMIND> CJMOGIBGNNC(uint LCLOAMEJKMK)
	{
		EIFMIBHHINA dataById = LKPKEOCIFAI.MKJNJEOBGMJ.GetDataById(LCLOAMEJKMK);
		if (dataById == null)
		{
			return null;
		}
		List<BCNIJGGMIND> list = new List<BCNIJGGMIND>();
		BCNIJGGMIND item = new BCNIJGGMIND
		{
			GOLAOIABNFD = dataById.KCABPPELNAI.EFBNCCHMFCE,
			OMIBMHHMEMM = dataById.GLHJMKKHIOK.EFBNCCHMFCE,
			JGHOMMNALCB = 1u,
			GMEBEJJFBAI = dataById.IHCHOJFOAAJ
		};
		BCNIJGGMIND item2 = new BCNIJGGMIND
		{
			GOLAOIABNFD = dataById.LMFPGPOKLMM.EFBNCCHMFCE,
			OMIBMHHMEMM = dataById.GCNPNFLODGP.EFBNCCHMFCE,
			JGHOMMNALCB = 2u,
			GMEBEJJFBAI = dataById.IHCHOJFOAAJ
		};
		BCNIJGGMIND item3 = new BCNIJGGMIND
		{
			GOLAOIABNFD = dataById.FODBOFLICMK.EFBNCCHMFCE,
			OMIBMHHMEMM = dataById.NBLNJPJDOLA.EFBNCCHMFCE,
			JGHOMMNALCB = 3u,
			GMEBEJJFBAI = dataById.IHCHOJFOAAJ
		};
		list.Add(item);
		list.Add(item2);
		list.Add(item3);
		return list;
	}

	public static KIGAJFGFHCJ EOBLKPPNHKA(uint OIBMEFFNCNH)
	{
		LKPKEOCIFAI.JGGHNFNHCIJ.ForcePreLoadAll();
		foreach (KIGAJFGFHCJ item in LKPKEOCIFAI.JGGHNFNHCIJ.GetList())
		{
			if (item.ICNDEIKBNGG == OIBMEFFNCNH)
			{
				return item;
			}
		}
		return LKPKEOCIFAI.JGGHNFNHCIJ.GetDataByIndex(0);
	}

	public static Sprite DFCKHGADHHJ(uint GNJBJFIDANB)
	{
		return APCFNMEIDEM.NKNPPPJIJLH(LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(GNJBJFIDANB).CICBJAGANKJ);
	}

	public static uint PCHPKIBLJMJ(uint GNJBJFIDANB)
	{
		OPGJGDFDALF dataById = LKPKEOCIFAI.NNINKFDACHD.GetDataById(GNJBJFIDANB, ignoreEmpty: true);
		if (dataById == null)
		{
			LoggerHelper.ErrorFormat("没有读取到ChipPrice表数据，id:{0}", GNJBJFIDANB);
			return 0u;
		}
		return dataById.BNIACJPOGBM;
	}

	public static bool OOIOCOBJLGM(uint OAENJCJJELG)
	{
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
		if (dataById == null)
		{
			return false;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < dataById.PJGLDKEOBNI || num > dataById.DPNEGCDHJHI)
		{
			return true;
		}
		return false;
	}

	public static void CLDAOGGBMGO()
	{
		PGCDLFJOLEL.JLMFMPLFJFL("IsEnteredRougeMainPanel", 1);
	}

	public static bool IMPGHCAPJFD(uint OAENJCJJELG, uint PAPNJOHELJJ, out string EIDDALLNDMF)
	{
		EIDDALLNDMF = string.Empty;
		return true;
	}

	public static uint OBBBDHGMPFP(uint GNJBJFIDANB)
	{
		OPGJGDFDALF dataById = LKPKEOCIFAI.NNINKFDACHD.GetDataById(GNJBJFIDANB, ignoreEmpty: true);
		if (dataById == null)
		{
			LoggerHelper.ErrorFormat("没有读取到ChipPrice表数据，id:{0}", GNJBJFIDANB);
			return 0u;
		}
		return dataById.ODJFMEBCBCH;
	}

	public static List<LMAKDPECGDF> GKDNDMPNCFO(uint HIHONCBBHLN)
	{
		List<LMAKDPECGDF> list = new List<LMAKDPECGDF>();
		LNKFEICAGBN dataById = LKPKEOCIFAI.OKNGNKDDJCM.GetDataById(HIHONCBBHLN);
		if (dataById == null)
		{
			return list;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			LMAKDPECGDF dataById2 = LKPKEOCIFAI.EJPIJJLLGAF.GetDataById(item);
			if (dataById2 != null)
			{
				list.Add(dataById2);
			}
		}
		return list;
	}

	public static DJLINFAFMOE NMCPKCPDNNG(uint OAENJCJJELG)
	{
		FIIHKPPPKLA fIIHKPPPKLA = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
		if (fIIHKPPPKLA == null)
		{
			GJMOCMIDCCI dataById = LKPKEOCIFAI.PIEAMNLKCIF.GetDataById(3L);
			if (dataById == null)
			{
				return null;
			}
			fIIHKPPPKLA = Singleton<LCHCJLPEHJI>.Instance.IKCMPCMLOIO(dataById.DEFHJKLNAAJ);
			if (fIIHKPPPKLA == null)
			{
				return null;
			}
		}
		uint num = ((fIIHKPPPKLA.FJOHFBDLKDH.Count > 0) ? fIIHKPPPKLA.FJOHFBDLKDH[0] : 0u);
		return LKPKEOCIFAI.PHJNNGBEDPB.GetDataById(num);
	}

	public IAGMCJFLOIF()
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

	public static Sprite NAPNGFLLBJN(uint GNJBJFIDANB)
	{
		BJCCDKFBOBG dataById = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(GNJBJFIDANB);
		return APCFNMEIDEM.LGJEJJEGPKH(LKPKEOCIFAI.GJMONLLDCOE.GetDataById(dataById.PAPJDGEPNMB).DBCFOPGIJNN);
	}

	public static bool GDFMBHJDOPB(uint GLMHFKJLMDP, uint MFEDIPDEJIO, out uint HIHOPLBLHGM)
	{
		HIHOPLBLHGM = 0u;
		BKLANIIGKJA dataById = LKPKEOCIFAI.LNOLDFEMMFM.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			LoggerHelper.ErrorFormat("找不到对应RougePreset:{0} 的肉鸽预设人形配置", GLMHFKJLMDP);
			return false;
		}
		RepeatedField<uint> repeatedField = dataById.BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			BCOHIELDCBH dataById2 = LKPKEOCIFAI.FNPOJNAPLOK.GetDataById(repeatedField[i]);
			if (dataById2 != null && dataById2.MFEDIPDEJIO == MFEDIPDEJIO)
			{
				HIHOPLBLHGM = dataById2.BCIJLMDILFL;
				return true;
			}
		}
		return false;
	}

	public static bool GDFMBHJDOPB(uint GLMHFKJLMDP, out uint HIHOPLBLHGM)
	{
		HIHOPLBLHGM = 0u;
		BKLANIIGKJA dataById = LKPKEOCIFAI.LNOLDFEMMFM.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			LoggerHelper.ErrorFormat("找不到对应RougePreset:{0} 的肉鸽预设人形配置", GLMHFKJLMDP);
			return false;
		}
		uint num = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP)?.LLAAIHEOMDD ?? 0;
		uint num2 = 0u;
		HAGAKAADOFL hAGAKAADOFL = null;
		uint num3 = uint.MaxValue;
		HAGAKAADOFL hAGAKAADOFL2 = null;
		HAGAKAADOFL hAGAKAADOFL3 = null;
		RepeatedField<uint> repeatedField = dataById.BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			BCOHIELDCBH dataById2 = LKPKEOCIFAI.FNPOJNAPLOK.GetDataById(repeatedField[i]);
			if (dataById2 != null)
			{
				HAGAKAADOFL dataById3 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(dataById2.BCIJLMDILFL);
				if (dataById3.MFEDIPDEJIO != dataById2.MFEDIPDEJIO)
				{
					LoggerHelper.ErrorFormat("策划说会保证肉鸽预设表里的锥体等级会和人形预设表里的等级一致!!! 配置的预设Id:{0}", dataById2.BCIJLMDILFL);
				}
				if (num2 < dataById2.MFEDIPDEJIO)
				{
					num2 = dataById2.MFEDIPDEJIO;
					hAGAKAADOFL = dataById3;
				}
				if (dataById2.MFEDIPDEJIO > num && dataById2.MFEDIPDEJIO < num3)
				{
					num3 = dataById2.MFEDIPDEJIO;
					hAGAKAADOFL2 = dataById3;
				}
				if (num == dataById2.MFEDIPDEJIO)
				{
					hAGAKAADOFL3 = dataById3;
				}
			}
		}
		if (num > num2)
		{
			LoggerHelper.ErrorFormat("策划说能保证预置人形的配置不会出现预置人形的锥体突破等级小于玩家自身人形的锥体突破等级，如果出现此log，找策划，人形id:{0}，当前玩家人形突破等级:{1}", GLMHFKJLMDP, num);
			HIHOPLBLHGM = hAGAKAADOFL.IHCHOJFOAAJ;
			return true;
		}
		if (hAGAKAADOFL3 != null)
		{
			HIHOPLBLHGM = hAGAKAADOFL3.IHCHOJFOAAJ;
			return true;
		}
		HIHOPLBLHGM = hAGAKAADOFL2.IHCHOJFOAAJ;
		return true;
	}
}
