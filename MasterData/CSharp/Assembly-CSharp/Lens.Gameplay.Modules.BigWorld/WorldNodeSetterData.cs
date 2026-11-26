using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldNodeSetterData : IVisibleSetterData, IClass
{
	public int id;

	public string NodeName;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		id = -1;
	}
}
