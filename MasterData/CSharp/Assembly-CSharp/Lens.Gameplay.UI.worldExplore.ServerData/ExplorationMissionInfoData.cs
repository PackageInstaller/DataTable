using Protocal.Cs;

namespace Lens.Gameplay.UI.worldExplore.ServerData;

public sealed class ExplorationMissionInfoData
{
	public int explorationId;

	public int num;

	public bool complete;

	public ExplorationMissionInfoData()
	{
	}

	public ExplorationMissionInfoData(ExplorationMissionInfo data)
	{
		Populate(data);
	}

	public void Populate(ExplorationMissionInfo data)
	{
		explorationId = 0;
		num = 0;
		complete = false;
		if (data != null)
		{
			explorationId = (int)data.explorationId;
			num = (int)data.num;
			complete = data.complete;
		}
	}
}
