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

	public PlantInfo(int _1, int _1, int _1, DateTime _1, DateTime _1)
	{
		BuildingId = _1;
		Index = _1;
		SeedId = _1;
		StartTime = _1.Ticks;
		RipenTime = _1.Ticks;
	}

	public bool IsRipe(DateTime _1)
	{
		return GetRipenTime() <= _1;
	}

	public DateTime GetRipenTime()
	{
		return new DateTime(RipenTime);
	}

	public List<PlantSeedEventInfo> GenerateSeedEventInfos(Random _1)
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
				int num2 = _1.Next(configDataHomeSeedEventInfo.StartTimeRangeLeft, configDataHomeSeedEventInfo.StartTimeRangeRight);
				DateTime startTime = new DateTime(StartTime).AddSeconds((double)(num * num2) / 100.0);
				int num3 = _1.Next(configDataHomeSeedEventInfo.EndTimeRangeLeft, configDataHomeSeedEventInfo.EndTimeRangeRight);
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
