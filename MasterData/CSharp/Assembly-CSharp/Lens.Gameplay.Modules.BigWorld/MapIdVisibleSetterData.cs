using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class MapIdVisibleSetterData : IVisibleSetterData, IClass
{
	public int id;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		id = -1;
	}
}
