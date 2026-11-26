using Azur.Gameplay.Core;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class MoveVehicleControlData : ITransmitArgs, IClass
{
	public EMoveVehicleActionType actionType;

	public VarList varList;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		actionType = EMoveVehicleActionType.Wait;
		varList = null;
	}
}
