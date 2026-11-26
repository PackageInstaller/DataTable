using System.Collections.Generic;
using Gameplay.Tools.RailEditor;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Modules.BigWorld;

[ExecuteAlways]
public class RailEditorTest : MonoBehaviour
{
	public RailConfig railConfig;

	public RuntimeRail mainRail;

	public RuntimeRail subRail;

	[FormerlySerializedAs("controlIndexes")]
	public List<int> controlIds = new List<int>();

	[FormerlySerializedAs("subControlIndexes")]
	public List<int> subControlIds = new List<int>();

	public Vector3 offset;

	public GameObject mainCube;

	public GameObject offsetCube;

	public GameObject subCube;

	public bool isPlay;

	public void Play()
	{
		for (int i = 0; i < railConfig.railGroups.rails.Count; i++)
		{
			Rail rail = railConfig.railGroups.rails.get_Item(i);
			if (rail.mainRailId == -1)
			{
				mainRail = new RuntimeRail();
				mainRail.SetConfig(rail, railConfig.railGroups.position, railConfig.railGroups.rotation);
				mainRail.onCompleted.Add(OnCompleted);
				mainRail.Start();
				continue;
			}
			subRail = new RuntimeRail();
			subRail.SetConfig(rail, railConfig.railGroups.position, railConfig.railGroups.rotation);
			subRail.Start();
			controlIds.Clear();
			subControlIds.Clear();
			for (int j = 0; j < rail.controlPoints.Count; j++)
			{
				if (rail.controlPoints.get_Item(j).mainControlPointId != -1)
				{
					controlIds.Add(rail.controlPoints.get_Item(j).mainControlPointId);
					subControlIds.Add(rail.controlPoints.get_Item(j).ID);
				}
			}
		}
		isPlay = true;
	}

	public void OnCompleted(int railId)
	{
		mainRail.Start();
		subRail.Start();
	}

	public void Update()
	{
		_ = isPlay;
	}
}
