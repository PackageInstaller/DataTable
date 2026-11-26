using Azur.Gameplay.Table;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public struct CulAssistCharData
{
	public int id;

	public int value;

	public int level;

	public bool isBondTrain;

	public void MergeFrom(GrowUpTrainAssistCharData serverData)
	{
		if (serverData != null)
		{
			id = (int)serverData.assistCharId;
			value = (int)serverData.bond;
			level = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetLevel(id, value);
			isBondTrain = serverData.isBondTrain;
		}
	}
}
