using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;

public static class PLNOKHGIEKN
{
	public static ELLFFEMGBNJ PFDCDJBOGOA(OIJFLKHENML DMLAAAJAFLL)
	{
		if ((long)DMLAAAJAFLL.PAPJDGEPNMB != 8)
		{
			LoggerHelper.Error($"道具类型不是自选包，无法转换参数。id: {DMLAAAJAFLL.IHCHOJFOAAJ}, type: {DMLAAAJAFLL.PAPJDGEPNMB}");
			return default;
		}
		ELLFFEMGBNJ result = new ELLFFEMGBNJ
		{
			FJCKKPPFOEF = new List<MPCAEBJJGFD>()
		};
		string[] array = DMLAAAJAFLL.GEBMKHDCGCH.Split(';');
		if (array.Length <= 2)
		{
			LoggerHelper.Error($"道具参数配置错误。id:{DMLAAAJAFLL.IHCHOJFOAAJ}, args_str: {DMLAAAJAFLL.GEBMKHDCGCH}");
			return result;
		}
		if (int.TryParse(array[0], out var result2))
		{
			result.KKNJLNOCKJM = result2;
			string[] array2 = array[1].Split(',');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split(':');
				if (array3.Length != 2)
				{
					LoggerHelper.Error($"道具参数配置错误，无法获得可选道具的信息。id:{DMLAAAJAFLL.IHCHOJFOAAJ}, args_str: {DMLAAAJAFLL.GEBMKHDCGCH}");
					return result;
				}
				MPCAEBJJGFD mPCAEBJJGFD = new MPCAEBJJGFD();
				if (int.TryParse(array3[0], out var result3))
				{
					mPCAEBJJGFD.IMJMMNPMIEH = result3;
					if (int.TryParse(array3[1], out var result4))
					{
						mPCAEBJJGFD.INBEPFFJIJG = result4;
						if (mPCAEBJJGFD.INBEPFFJIJG <= 0)
						{
							LoggerHelper.Error($"道具参数配置错误，可选道具配置的数量为非负数，将放弃该道具的选择。自选包id:{DMLAAAJAFLL.IHCHOJFOAAJ}, args_str: {DMLAAAJAFLL.GEBMKHDCGCH}");
						}
						else
						{
							result.FJCKKPPFOEF.Add(mPCAEBJJGFD);
						}
						continue;
					}
					LoggerHelper.Error($"道具参数配置错误，无法获得可选道具的可选数量。自选包id:{DMLAAAJAFLL.IHCHOJFOAAJ}, args_str: {DMLAAAJAFLL.GEBMKHDCGCH}");
					return result;
				}
				LoggerHelper.Error($"道具参数配置错误，无法获得可选道具的id。自选包id:{DMLAAAJAFLL.IHCHOJFOAAJ}, args_str: {DMLAAAJAFLL.GEBMKHDCGCH}");
				return result;
			}
			return result;
		}
		LoggerHelper.Error($"道具参数配置错误，无法获得可选择的奖励数量。id:{DMLAAAJAFLL.IHCHOJFOAAJ}, args_str: {DMLAAAJAFLL.GEBMKHDCGCH}");
		return result;
	}

	public static bool NJHAMCIFKAG(uint KOKKEMABOMA)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			return false;
		}
		if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById.PAPJDGEPNMB, HFKGKBDACPP(dataById.IHCHOJFOAAJ)) > 0)
		{
			return true;
		}
		return Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(KOKKEMABOMA, MDNIILLFDAD: false, 0L) > 0;
	}

	private static uint CDAGMOEPFJN(uint KOKKEMABOMA)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			return 0u;
		}
		if (dataById.FJOHFBDLKDH == null || dataById.FJOHFBDLKDH.Count <= 0)
		{
			LoggerHelper.Error($"item表里物品({dataById.IHCHOJFOAAJ}:{dataById.LOFOELMBDBM.EFBNCCHMFCE})的args配置格式不正确，无法转化为对应类型{dataById.PAPJDGEPNMB}的id");
			return 0u;
		}
		return (uint)dataById.FJOHFBDLKDH[0];
	}

	public static uint HFKGKBDACPP(uint KOKKEMABOMA)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			return 0u;
		}
		return HFKGKBDACPP((LGKMAACCKOO)dataById.PAPJDGEPNMB, KOKKEMABOMA);
	}

	private static bool ACGCPGKKANM(uint CDIPFANGEPI)
	{
		switch ((LGKMAACCKOO)CDIPFANGEPI)
		{
		case LGKMAACCKOO.GunWeapon:
		case LGKMAACCKOO.WeaponPart:
		case LGKMAACCKOO.Talent:
		case LGKMAACCKOO.RemouldingPattern:
		case LGKMAACCKOO.SupportStandardpart:
		case LGKMAACCKOO.SupportFoundationpart:
			return false;
		default:
			return true;
		}
	}

	public static uint HFKGKBDACPP(LGKMAACCKOO CDIPFANGEPI, uint KOKKEMABOMA)
	{
		if (CDIPFANGEPI <= LGKMAACCKOO.Title)
		{
			if (CDIPFANGEPI <= LGKMAACCKOO.ClothesPart)
			{
				if (CDIPFANGEPI == LGKMAACCKOO.PlayerAvatar)
				{
					goto IL_004b;
				}
				if ((uint)(CDIPFANGEPI - 13) <= 1u)
				{
					goto IL_004d;
				}
			}
			else if (CDIPFANGEPI == LGKMAACCKOO.WeaponPart || (uint)(CDIPFANGEPI - 36) <= 1u)
			{
				goto IL_004b;
			}
			goto IL_0054;
		}
		if (CDIPFANGEPI <= LGKMAACCKOO.WeaponModSkin)
		{
			if ((uint)(CDIPFANGEPI - 39) > 2u)
			{
				if ((uint)(CDIPFANGEPI - 60) <= 1u)
				{
					goto IL_004d;
				}
				goto IL_0054;
			}
		}
		else if (CDIPFANGEPI != LGKMAACCKOO.LobbyCommanderClothes)
		{
			_ = 181;
		}
		goto IL_004b;
		IL_004d:
		return CDAGMOEPFJN(KOKKEMABOMA);
		IL_004b:
		return KOKKEMABOMA;
		IL_0054:
		return KOKKEMABOMA;
	}

	public static ELLFFEMGBNJ PFDCDJBOGOA(uint KOKKEMABOMA)
	{
		return PFDCDJBOGOA(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA));
	}

	public static uint AODEFIIINDE(LGKMAACCKOO CDIPFANGEPI)
	{
		return AODEFIIINDE((uint)CDIPFANGEPI);
	}

	public static uint AODEFIIINDE(uint CDIPFANGEPI)
	{
		if (ACGCPGKKANM(CDIPFANGEPI))
		{
			return 0u;
		}
		return LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(CDIPFANGEPI)?.GPOMDCDLLJJ ?? 0;
	}

	public static uint DHHGAJOIBII(uint KOKKEMABOMA)
	{
		return DHHGAJOIBII(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA));
	}

	public static uint DHHGAJOIBII(OIJFLKHENML BDCGBOKJNDA)
	{
		if (BDCGBOKJNDA == null)
		{
			return 0u;
		}
		DDEFKNEELJK dataById = LKPKEOCIFAI.LBNNIDEPGFK.GetDataById(BDCGBOKJNDA.IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById != null)
		{
			return dataById.GPOMDCDLLJJ;
		}
		GPJHOIEDJGH dataById2 = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(BDCGBOKJNDA.PAPJDGEPNMB, ignoreEmpty: true);
		if (dataById2 != null)
		{
			return dataById2.GPOMDCDLLJJ;
		}
		LoggerHelper.Error($"[Item]给定道具({BDCGBOKJNDA.IHCHOJFOAAJ}: {BDCGBOKJNDA.LOFOELMBDBM.EFBNCCHMFCE})没有找到任何相关的持有上限配置");
		return 0u;
	}
}
