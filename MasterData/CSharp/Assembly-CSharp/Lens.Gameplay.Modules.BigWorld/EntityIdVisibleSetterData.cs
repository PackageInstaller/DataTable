using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityIdVisibleSetterData : IVisibleSetterData, IClass
{
	public int id;

	public bool isShow;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		id = -1;
		isShow = false;
	}
}
