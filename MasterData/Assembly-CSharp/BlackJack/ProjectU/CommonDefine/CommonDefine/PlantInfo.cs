using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class PlantInfo
{
	public List<string> AssistMembers = new List<string>();

	public int BuildingId { get; set; }

	public int Index { get; set; }

	public int SeedId { get; set; }

	public long StartTime { get; set; }

	public long RipenTime { get; set; }

	public PlantInfo()
	{
	}

	public PlantInfo(int p1, int p2, int p3, DateTime p4, DateTime p5)
	{
		BuildingId = p1;
		Index = p2;
		SeedId = p3;
		StartTime = p4.Ticks;
		RipenTime = p5.Ticks;
	}

	public bool IsRipe(DateTime p1)
	{
		return GetRipenTime() <= p1;
	}

	public DateTime GetRipenTime()
	{
		return new DateTime(RipenTime);
	}

	public List<PlantSeedEventInfo> GenerateSeedEventInfos(Random p1)
	{
		List<PlantSeedEventInfo> list = new List<PlantSeedEventInfo>();
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(SeedId);
		if (configDataHomeSeedInfo == null)
		{
			return list;
		}
		int num = (int)((RipenTime - StartTime) / 10000000);
		foreach (int seedEvent in configDataHomeSeedInfo.SeedEvents)
		{
			ConfigDataHomeSeedEventInfo configDataHomeSeedEventInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedEventInfo(seedEvent);
			if (configDataHomeSeedEventInfo != null)
			{
				int num2 = p1.Next(configDataHomeSeedEventInfo.StartTimeRangeLeft, configDataHomeSeedEventInfo.StartTimeRangeRight);
				DateTime startTime = new DateTime(StartTime).AddSeconds((double)(num * num2) / 100.0);
				int num3 = p1.Next(configDataHomeSeedEventInfo.EndTimeRangeLeft, configDataHomeSeedEventInfo.EndTimeRangeRight);
				DateTime endTime = new DateTime(StartTime).AddSeconds((double)(num * num3) / 100.0);
				PlantSeedEventInfo plantSeedEventInfo = new PlantSeedEventInfo();
				plantSeedEventInfo.Index = Index;
				plantSeedEventInfo.SeedId = SeedId;
				plantSeedEventInfo.EventId = configDataHomeSeedEventInfo.ID;
				plantSeedEventInfo.StartTime = startTime;
				plantSeedEventInfo.EndTime = endTime;
				plantSeedEventInfo.IsComplete = false;
				list.Add(plantSeedEventInfo);
			}
		}
		return list;
	}
}
