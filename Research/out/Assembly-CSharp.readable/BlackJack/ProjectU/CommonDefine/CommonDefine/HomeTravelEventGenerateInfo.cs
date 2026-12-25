using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class HomeTravelEventGenerateInfo
{
	public List<int> AlreadyChooseEvents = new List<int>();

	public List<int> AssignNextPoolEvents = new List<int>();

	public int CityId { get; set; }

	public int PlayEventForDailyEvent { get; set; }

	public HomeTravelEventPoolType LastEventPoolType { get; set; }

	public bool IsEventPoolChange(HomeTravelEventPoolType p1)
	{
		return LastEventPoolType != p1;
	}
}
