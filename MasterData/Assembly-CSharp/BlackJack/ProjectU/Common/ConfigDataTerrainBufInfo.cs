using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ConfigDataTerrainBufInfo
{
	public int ID;

	public int LifePeriodTurnCount;

	public List<GridType> ConfilcGridType;

	public List<int> EventHandlerList;
}
