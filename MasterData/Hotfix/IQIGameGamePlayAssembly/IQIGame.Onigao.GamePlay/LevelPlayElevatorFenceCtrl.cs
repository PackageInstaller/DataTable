using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayElevatorFenceCtrl : LevelPlaySubBaseCtrl
{
	private Dictionary<int, GameObject[]> _fenceMap = new Dictionary<int, GameObject[]>();

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
	}

	public GameObject[] InitFence(LevelPlayRealityEntity elevator, IReadOnlyList<ElevatorFloorData> floors)
	{
		if (_fenceMap.TryGetValue(elevator.id, out var value))
		{
			GameObject[] array = value;
			for (int i = 0; i < array.Length; i++)
			{
				array[i]?.SetActive(value: true);
			}
			return value;
		}
		value = new GameObject[floors.Count];
		_fenceMap.Add(elevator.id, value);
		for (int j = 0; j < floors.Count; j++)
		{
			ElevatorFloorData floorData = floors.get_Item(j);
			Transform transform = regionCtrl.sceneCtrl.sceneExtraRoot.transform;
			DynLevelEntity dynLevelEntity = elevator.GetDynLevelEntity();
			string name = dynLevelEntity.name;
			GameObject gameObject = LevelPlayUtil.GenElevatorFloorGO(goName: string.Format("[{0}][{1}]floor_{2}", dynLevelEntity.mcid, string.IsNullOrEmpty(name) ? "Null" : name, j), floorData: floorData, elevatorRotation: elevator.transform.rotation);
			if (gameObject != null)
			{
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				value[j] = gameObject;
			}
		}
		return value;
	}

	protected override void OnDispose()
	{
		_fenceMap = null;
	}
}
