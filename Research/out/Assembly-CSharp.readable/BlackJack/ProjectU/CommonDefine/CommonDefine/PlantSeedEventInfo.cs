using System;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class PlantSeedEventInfo
{
	public int Index { get; set; }

	public int SeedId { get; set; }

	public int EventId { get; set; }

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	public bool IsComplete { get; set; }
}
