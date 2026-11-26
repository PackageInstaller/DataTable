using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.UI.worldExplore.ServerData;

public class ServerExplorationSync
{
	public readonly List<ExplorationMapInfoData> MapInfo = new List<ExplorationMapInfoData>();

	public readonly List<ExplorationMissionInfoData> MissionInfo = new List<ExplorationMissionInfoData>();

	public bool Login;

	public bool IsEmpty
	{
		get
		{
			if (MapInfo.Count == 0)
			{
				return MissionInfo.Count == 0;
			}
			return false;
		}
	}

	public void Populate(SCExplorationSync data)
	{
		MapInfo.Clear();
		MissionInfo.Clear();
		Login = false;
		if (data == null)
		{
			return;
		}
		Login = data.login;
		if (data.mapInfoes != null)
		{
			foreach (ExplorationMapInfo mapInfo in data.mapInfoes)
			{
				MapInfo.Add(new ExplorationMapInfoData(mapInfo));
			}
		}
		if (data.missionInfoes == null)
		{
			return;
		}
		foreach (ExplorationMissionInfo missionInfo in data.missionInfoes)
		{
			MissionInfo.Add(new ExplorationMissionInfoData(missionInfo));
		}
	}
}
