using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldObjTypeVisibleIgnorePlayableSetterData : IVisibleSetterData, IClass
{
	public EWorldObjectType type;

	public int keepVisiblePlayableId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		type = EWorldObjectType.None;
		keepVisiblePlayableId = 0;
	}
}
