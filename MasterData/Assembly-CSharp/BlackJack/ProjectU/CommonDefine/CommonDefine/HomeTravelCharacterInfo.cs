using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class HomeTravelCharacterInfo
{
	public Dictionary<int, int> ReceivedGiftStatisticalInfo = new Dictionary<int, int>();

	public List<int> ReceivedLevelRewards = new List<int>();

	public int CharacterId { get; set; }

	public int Level { get; set; }

	public int Exp { get; set; }

	public int DailyMission { get; set; }

	public int DailyReceivedGiftCount { get; set; }

	public static HomeTravelCharacterInfo CreateDefault(int p1)
	{
		return new HomeTravelCharacterInfo
		{
			CharacterId = p1,
			Level = 1
		};
	}

	public int GetTravelTime()
	{
		return ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterLevelInfo(Level)?.TravelTime ?? 0;
	}

	public int GetNextLevelNeedExp()
	{
		return ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterLevelInfo(Level)?.NextLevelNeedExp ?? 0;
	}
}
