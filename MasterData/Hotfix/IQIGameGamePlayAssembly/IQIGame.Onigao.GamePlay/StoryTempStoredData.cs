using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class StoryTempStoredData
{
	public int storyCid;

	public int entityId;

	public int triggerRegionCid;

	public void Update(StoryPOD pod)
	{
		storyCid = pod.storyCid;
		entityId = pod.npcId;
		triggerRegionCid = pod.triggerRegionCid;
	}
}
