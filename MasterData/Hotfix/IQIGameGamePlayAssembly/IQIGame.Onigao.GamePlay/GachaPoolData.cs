using System.Collections.Generic;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class GachaPoolData
{
	public List<int> getAwards;

	public List<int> getRefreshAwards;

	public bool isRefresh;

	public static GachaPoolData Create(GachaPoolDataPOD gachaPoolDataPOD)
	{
		GachaPoolData gachaPoolData = new GachaPoolData();
		gachaPoolData.Sync(gachaPoolDataPOD);
		return gachaPoolData;
	}

	public void Sync(GachaPoolDataPOD gachaPoolDataPOD)
	{
		getAwards = gachaPoolDataPOD.getAwards;
		getRefreshAwards = gachaPoolDataPOD.getRefreshAwards;
		isRefresh = gachaPoolDataPOD.isRefresh;
	}

	public void UpdateReward(int awardsId)
	{
		if (isRefresh)
		{
			if (!getRefreshAwards.Contains(awardsId))
			{
				getRefreshAwards.Add(awardsId);
			}
		}
		else if (!getAwards.Contains(awardsId))
		{
			getAwards.Add(awardsId);
		}
	}
}
