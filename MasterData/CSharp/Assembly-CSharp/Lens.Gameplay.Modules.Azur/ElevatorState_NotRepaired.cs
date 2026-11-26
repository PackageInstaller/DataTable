using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class ElevatorState_NotRepaired : ElevatorStateBase
{
	public List<Elevator_UnrepairedInteractPoint> unrepairedInteractPointList = new List<Elevator_UnrepairedInteractPoint>();

	public string repairAudioName = "Play_SFX_World_GPO_Build_Bridge";

	public override string GetStateName()
	{
		return "未修复";
	}
}
