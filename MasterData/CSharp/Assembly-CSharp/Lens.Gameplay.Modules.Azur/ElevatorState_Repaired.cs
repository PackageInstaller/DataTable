using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class ElevatorState_Repaired : ElevatorStateBase
{
	public List<Elevator_RepairedSingleFloorConfig> repairedFloorConfigList = new List<Elevator_RepairedSingleFloorConfig>();

	public List<GameObject> moveInteractScanLightRootList;

	public List<Renderer> moveInteractScanLightRendererList = new List<Renderer>();

	public string elevatorStartAudioName = "Play_SFX_World_GPO_Facility_Elevator_Begin";

	public string elevatorRunningAudioName = "Play_SFX_World_GPO_Facility_Elevator_Loop";

	public string elevatorEndAudioName = "Play_SFX_World_GPO_Facility_Elevator_End";

	public float elevatorAudioTime = 1.1f;

	public override string GetStateName()
	{
		return "修复";
	}

	public bool TryGetRepairedFloorConfig(int floorIndex, out Elevator_RepairedSingleFloorConfig config)
	{
		for (int i = 0; i < repairedFloorConfigList.Count; i++)
		{
			if (repairedFloorConfigList.get_Item(i).floorIndex == floorIndex)
			{
				config = repairedFloorConfigList.get_Item(i);
				return true;
			}
		}
		config = null;
		return false;
	}
}
