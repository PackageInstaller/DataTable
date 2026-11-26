using UnityEngine.AI;

namespace Lens.Gameplay.Modules.Dungeon.Tools.Utility;

public class NavMeshUtility
{
	public static int GetSettingsIDByName(string name)
	{
		for (int i = 0; i < NavMesh.GetSettingsCount(); i++)
		{
			NavMeshBuildSettings settingsByIndex = NavMesh.GetSettingsByIndex(i);
			if (settingsByIndex.agentTypeID != -1 && NavMesh.GetSettingsNameFromID(settingsByIndex.agentTypeID) == name)
			{
				return settingsByIndex.agentTypeID;
			}
		}
		return -1;
	}
}
