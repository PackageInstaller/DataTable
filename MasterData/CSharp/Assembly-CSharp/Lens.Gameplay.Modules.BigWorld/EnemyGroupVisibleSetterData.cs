using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class EnemyGroupVisibleSetterData : IVisibleSetterData, IClass
{
	public ulong id;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		id = 0uL;
	}
}
