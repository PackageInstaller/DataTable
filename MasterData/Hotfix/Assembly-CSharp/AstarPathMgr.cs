using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using Pathfinding;
using UnityEngine;

public class AstarPathMgr : MonoBehaviour
{
	private RecastGraph _nowGraph;

	public RecastGraph NowGraph => _nowGraph;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_World__ArtSceneEnable>(Callback_WorldArtSceneEnable);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__ArtSceneEnable>(Callback_WorldArtSceneEnable);
	}

	private void Callback_WorldArtSceneEnable(GameData_World world, string sceneName)
	{
		if (world.type != 1 && world.type != 4)
		{
			return;
		}
		AstarData data = AstarPath.active.data;
		if (data != null)
		{
			RecastGraph recastGraph = data.recastGraph;
			if (recastGraph != null)
			{
				data.RemoveGraph(recastGraph);
			}
			TextAsset textAsset = Singleton<AssetsManager>.Get().Load<TextAsset>("NavmeshData/" + sceneName + "_nav");
			if (textAsset != null)
			{
				data.DeserializeGraphs(textAsset.bytes);
			}
			_nowGraph = data.recastGraph;
		}
	}
}
