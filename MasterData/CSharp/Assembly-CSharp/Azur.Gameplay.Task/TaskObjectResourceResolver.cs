using Azur.Gameplay.Table;

namespace Azur.Gameplay.Task;

public static class TaskObjectResourceResolver
{
	public static int GetSpawnerId(TaskBaseOverrideData data)
	{
		if (data == null)
		{
			return 0;
		}
		int num;
		if (data is TaskNpcOverrideData)
		{
			num = data.npcId;
		}
		else
		{
			if (!(data is TaskEnemiesOverrideData taskEnemiesOverrideData))
			{
				return data.spawnerId;
			}
			num = taskEnemiesOverrideData.worldMapId;
		}
		if (num <= 0 || data.sceneId <= 0)
		{
			return data.spawnerId;
		}
		TDWorldmap data2 = TDWorldmapTable.GetData(num, data.sceneId);
		if (data2.rowOffset == 0 || data2.id != num)
		{
			return data.spawnerId;
		}
		int spawnerId = data2.spawnerId;
		if (spawnerId <= 0)
		{
			return data.spawnerId;
		}
		TDWorldSpawner data3 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId, showErrorTips: false);
		if (data3.rowOffset == 0 || data3.id != spawnerId)
		{
			return data.spawnerId;
		}
		return spawnerId;
	}
}
