using System.Collections.Generic;
using LogEngine;

public static class AJBFPGDBNPC
{
	public static MPCAEBJJGFD IFIMJMDINGI(IList<PGCEMCDNEJI> OKEKLJNAKMO)
	{
		if (OKEKLJNAKMO == null)
		{
			return null;
		}
		MPCAEBJJGFD mPCAEBJJGFD = null;
		foreach (PGCEMCDNEJI item in OKEKLJNAKMO)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.HFECNFHCGGM);
			if (dataById == null || dataById.PAPJDGEPNMB != 21 || item.EMFJIGCCBJK == null || item.EMFJIGCCBJK.Count <= 0)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item2 in item.EMFJIGCCBJK)
			{
				if (mPCAEBJJGFD == null)
				{
					mPCAEBJJGFD = new MPCAEBJJGFD();
					mPCAEBJJGFD.IMJMMNPMIEH = (int)item2.Key;
				}
				if (mPCAEBJJGFD.IMJMMNPMIEH != item2.Key)
				{
					LoggerHelper.Error($"配件转化的道具不统一({mPCAEBJJGFD.IMJMMNPMIEH}!={item2.Key})，将无法合并，请确定配置");
				}
				else
				{
					mPCAEBJJGFD.INBEPFFJIJG += (int)item2.Value;
				}
			}
		}
		return mPCAEBJJGFD;
	}
}
