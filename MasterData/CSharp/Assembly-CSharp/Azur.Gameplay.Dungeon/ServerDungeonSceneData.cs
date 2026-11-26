using System.Collections.Generic;
using Protocal.Cs;

namespace Azur.Gameplay.Dungeon;

public struct ServerDungeonSceneData
{
	public int sceneId;

	public CampaignSceneStatusType sceneStatue;

	public List<int> winValues;

	public int curStep;

	public void Refresh(CampaignSceneData data)
	{
		sceneId = (int)data.sceneId;
		sceneStatue = data.sceneStatus;
		winValues = new List<int>();
		curStep = (int)data.curStep;
	}
}
