using Azur.Gameplay.Core;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class AzurGraphOwnerEventData : ITransmitArgs, IClass
{
	public enum EAzurGraphEventType
	{
		None,
		CallElevator,
		MoveElevator,
		RepairWorldItem
	}

	public VarList varList;

	public EAzurGraphEventType azurGraphEventType;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		azurGraphEventType = EAzurGraphEventType.None;
		varList = null;
	}
}
