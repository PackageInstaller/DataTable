using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldObjTypeVisibleSetterData : IVisibleSetterData, IClass
{
	public EWorldObjectType type;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		type = EWorldObjectType.None;
	}
}
