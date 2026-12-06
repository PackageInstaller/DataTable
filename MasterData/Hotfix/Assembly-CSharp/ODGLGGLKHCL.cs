using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;

public static class ODGLGGLKHCL
{
	public static bool EFCAJJEFEHA(KeyValuePair<uint, string> OFHCACPHBND)
	{
		switch ((JDCNEMLMDKM)OFHCACPHBND.Key)
		{
		case JDCNEMLMDKM.CleanRoom:
		{
			uint fGGOFDJBDKM = uint.Parse(OFHCACPHBND.Value);
			if (Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(fGGOFDJBDKM))
			{
				return true;
			}
			break;
		}
		case JDCNEMLMDKM.BuildFurniture:
		{
			uint fCPGFIFHLFO = uint.Parse(OFHCACPHBND.Value);
			if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(fCPGFIFHLFO))
			{
				return true;
			}
			break;
		}
		case JDCNEMLMDKM.SetGun:
		{
			uint gLMHFKJLMDP = uint.Parse(OFHCACPHBND.Value);
			if (Singleton<FHBNACNALEO>.Instance.PNJBCBHBBEC(gLMHFKJLMDP))
			{
				return true;
			}
			break;
		}
		case JDCNEMLMDKM.WeeklyReward:
		{
			uint iKFDAONOKLM = uint.Parse(OFHCACPHBND.Value);
			if (Singleton<BNBBMLJDNKF>.Instance.GAPLGCECFMK(iKFDAONOKLM))
			{
				return true;
			}
			break;
		}
		case JDCNEMLMDKM.LobbyOutfit:
		{
			string[] array = OFHCACPHBND.Value.Split('|');
			uint dKIBFPLNBEC = 0u;
			if (array.Length != 0)
			{
				dKIBFPLNBEC = uint.Parse(array[0]);
			}
			if (Singleton<OILGONAIODM>.Instance.GKODIPMBEDL(dKIBFPLNBEC) != null)
			{
				return true;
			}
			break;
		}
		default:
			LoggerHelper.Error($"[LobbyTutorial][Complete] 未处理的保护类型 func={(JDCNEMLMDKM)OFHCACPHBND.Key}");
			break;
		}
		return false;
	}

	public static bool FICBIBNBPBF(uint DONIJOKCEHD)
	{
		IAAPFJDJJHG dataById = LKPKEOCIFAI.OGIHCOGFMIK.GetDataById(DONIJOKCEHD);
		if (dataById != null && dataById.DKOJADDAGII != null)
		{
			foreach (KeyValuePair<uint, string> item in dataById.DKOJADDAGII)
			{
				if (item.Key != 0 && EFCAJJEFEHA(item))
				{
					LoggerHelper.Info($"[LobbyTutorial][Complete] 保护目标已达成 func={(JDCNEMLMDKM)item.Key}, value={item.Value}");
					return true;
				}
			}
		}
		return false;
	}
}
