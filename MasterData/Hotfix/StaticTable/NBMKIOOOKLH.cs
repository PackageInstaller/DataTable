using System.Collections.Generic;
using Google.Protobuf.Collections;

internal static class NBMKIOOOKLH
{
	public static List<string> IJKDHGLCMOM(string CPFMCLAGOKB, char MGCLHLKDPGF = ',')
	{
		List<string> list = new List<string>();
		string[] array = CPFMCLAGOKB.Split(MGCLHLKDPGF);
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				list.Add(array[i]);
			}
		}
		return list;
	}

	public static List<MPCAEBJJGFD> DMFDNJBHKMN(string JBLKLPGMHHM)
	{
		string[] array = CICBDNJLIBA.OOFFACBKCIG(JBLKLPGMHHM);
		List<MPCAEBJJGFD> list = new List<MPCAEBJJGFD>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			int[] array2 = CICBDNJLIBA.KPHHGDBFBEB(array[i], ':');
			if (array2.Length == 2)
			{
				MPCAEBJJGFD mPCAEBJJGFD = new MPCAEBJJGFD();
				mPCAEBJJGFD.INBEPFFJIJG = array2[1];
				mPCAEBJJGFD.IMJMMNPMIEH = array2[0];
				list.Add(mPCAEBJJGFD);
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC("奖励配置错误 ");
			}
		}
		return list;
	}

	public static List<MPCAEBJJGFD> MACAPDGEJFK(MapField<uint, uint> KHNCFBJADBL)
	{
		List<MPCAEBJJGFD> list = new List<MPCAEBJJGFD>(KHNCFBJADBL.Count);
		foreach (KeyValuePair<uint, uint> item in KHNCFBJADBL)
		{
			MPCAEBJJGFD mPCAEBJJGFD = new MPCAEBJJGFD();
			mPCAEBJJGFD.INBEPFFJIJG = (int)item.Value;
			mPCAEBJJGFD.IMJMMNPMIEH = (int)item.Key;
			list.Add(mPCAEBJJGFD);
		}
		return list;
	}
}
