using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class CaveRaidProcesserNode : CaveRaidProcesser
{
	public int nodeIndex;

	public GameObject sceneObj;

	public ConfigDataMountainModelInfo sceneObjConfig;

	public virtual void SetNodeInfo(CaveRaidNodeInfo p1)
	{
	}

	protected void AddSceneObj(int p1, float p2)
	{
		sceneObjConfig = ConfigDataLoader.Instance.GetConfigDataMountainModelInfo(p1);
		sceneObj = sceneTask.CreateSceneObj(sceneObjConfig, p2);
	}
}
