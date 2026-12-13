using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class HomeTravelHistoryInfo
{
	public List<int> CharacterIds = new List<int>();

	public List<HomeTravelEventTextHistoryInfo> EventTextInfos = new List<HomeTravelEventTextHistoryInfo>();

	public List<ItemInfo> CityReward = new List<ItemInfo>();

	public List<ItemInfo> CitySpecialReward = new List<ItemInfo>();

	public List<int> FoodIds = new List<int>();

	public int CityId { get; set; }

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	public int CityExp { get; set; }

	public int CharacterExp { get; set; }

	public int CustomId { get; set; }
}
