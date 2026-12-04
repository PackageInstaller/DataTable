using System.Collections.Generic;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityData
{
	public int curRegionCid;

	public Vector3 playerPos;

	public Dictionary<int, MainCityRegionData> regions;

	internal static MainCityData Create(MainCityPOD mainCityPOD)
	{
		MainCityData mainCityData = new MainCityData();
		mainCityData.Init(mainCityPOD);
		return mainCityData;
	}

	private void Init(MainCityPOD pod)
	{
		curRegionCid = pod.curRegionCid;
		Vector3POD curPos = pod.curPos;
		playerPos = ((curPos == null) ? default(Vector3) : new Vector3(curPos.x, curPos.y, curPos.z));
		regions = new Dictionary<int, MainCityRegionData>();
		foreach (MainCityRegionPOD region in pod.regions)
		{
			MainCityRegionData mainCityRegionData = new MainCityRegionData();
			mainCityRegionData.cid = region.cid;
			mainCityRegionData.weatherCid = region.weatherCid;
			mainCityRegionData.npcs = new Dictionary<int, MainCityNpcData>();
			foreach (MainCityNpcPOD npc in region.npcs)
			{
				MainCityNpcData mainCityNpcData = new MainCityNpcData();
				mainCityNpcData.Init(npc);
				mainCityRegionData.npcs.Add(mainCityNpcData.id, mainCityNpcData);
			}
			regions.Add(mainCityRegionData.cid, mainCityRegionData);
		}
	}
}
