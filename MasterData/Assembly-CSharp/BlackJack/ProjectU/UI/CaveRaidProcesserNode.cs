using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class CaveRaidProcesserNode : CaveRaidProcesser
{
	public int nodeIndex;

	public GameObject sceneObj;

	public ConfigDataMountainModelInfo sceneObjConfig;

	public virtual void SetNodeInfo(CaveRaidNodeInfo _1)
	{
	}

	protected void AddSceneObj(int _1, float _1)
	{
		sceneObjConfig = ConfigDataLoader.Instance.GetConfigDataMountainModelInfo(_1);
		sceneObj = sceneTask.CreateSceneObj(sceneObjConfig, _1);
	}
}
