using System.Collections.Generic;
using LogEngine;

internal class HELOPJKANIJ : NFHDGADJMHE
{
	public override KPBFDANOODK EOKMEBKMKNC(uint BKKFAHBKMGN)
	{
		PMEECNPJFAJ dataById = LKPKEOCIFAI.FPOPOIMKGMN.GetDataById(BKKFAHBKMGN);
		string[] array = dataById.AMAJBINKHEM.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		HashSet<uint> hashSet = new HashSet<uint>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (!uint.TryParse(array2[i], out var result))
			{
				LoggerHelper.Error($"[Tutorial] TimingParam解析错误! timingId:{dataById.IHCHOJFOAAJ}");
				return null;
			}
			hashSet.Add(result);
		}
		return new AMLLKMAMJBP(dataById.IHCHOJFOAAJ, hashSet, dataById.GBJLGEMMPIN);
	}
}
