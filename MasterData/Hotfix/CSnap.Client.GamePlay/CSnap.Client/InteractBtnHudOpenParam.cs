using CSnap.UIFramework;
using Entitas;

namespace CSnap.Client;

public class InteractBtnHudOpenParam : IParameterData, IResetable
{
	public EInteractBtnHudDataType DataType;

	public uint EntityId;

	public void Reset()
	{
		EntityId = 0u;
	}
}
