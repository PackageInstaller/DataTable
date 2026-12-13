using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStageSlotSetting : MonoBehaviour
{
	public void CreateTestChar(int _1, int _1)
	{
		WorldMapTask.Instance().MapStageController.ChangeIndexActor(_1, _1);
	}
}
