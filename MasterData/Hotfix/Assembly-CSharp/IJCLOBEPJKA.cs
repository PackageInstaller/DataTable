using System.Collections.Generic;
using LogEngine;

public class IJCLOBEPJKA
{
	private Dictionary<uint, long> BEKOKMLBGAG = new Dictionary<uint, long>();

	public long MEOALDLGJKP(uint KOKKEMABOMA)
	{
		long result = 0L;
		if (BEKOKMLBGAG.TryGetValue(KOKKEMABOMA, out var value))
		{
			result = value;
		}
		else
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
			if (dataById != null)
			{
				result = dataById.MIBCGNGAJNJ;
			}
		}
		return result;
	}

	public void KHKFPFFPBNB()
	{
		BEKOKMLBGAG.Clear();
		LKPKEOCIFAI.GJLHJFLIMKG.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.GJLHJFLIMKG.Count; i++)
		{
			PPFOGGEBJNC dataByIndex = LKPKEOCIFAI.GJLHJFLIMKG.GetDataByIndex(i);
			if (dataByIndex.EILDILDGFJI != null)
			{
				long lMPKNNDBFFF = dataByIndex.GINCOJIAGKC;
				for (int j = 0; j < dataByIndex.EILDILDGFJI.Count; j++)
				{
					IDHGOGMJCNE(dataByIndex.EILDILDGFJI[j], lMPKNNDBFFF);
				}
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		BEKOKMLBGAG.Clear();
	}

	private void IDHGOGMJCNE(uint KOKKEMABOMA, long LMPKNNDBFFF)
	{
		if (LMPKNNDBFFF > 0)
		{
			if (BEKOKMLBGAG.ContainsKey(KOKKEMABOMA))
			{
				LoggerHelper.Error($"有重复配置的道具过期时间，道具id: {KOKKEMABOMA}");
			}
			BEKOKMLBGAG.set_Item(KOKKEMABOMA, LMPKNNDBFFF);
		}
	}
}
