using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStageSlotSetting : MonoBehaviour
{
	public void CreateTestChar(int p1, int p2)
	{
		WorldMapTask.Instance().MapStageController.ChangeIndexActor(p1, p2);
	}
}
