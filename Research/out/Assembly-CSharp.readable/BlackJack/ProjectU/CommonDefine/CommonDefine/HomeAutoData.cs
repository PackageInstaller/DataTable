using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class HomeAutoData
{
	public List<HomeAutoTravelData> TravelDatas = new List<HomeAutoTravelData>();

	public bool IsAuto { get; set; }

	public DateTime StartTime { get; set; }

	public int FoodId { get; set; }
}
