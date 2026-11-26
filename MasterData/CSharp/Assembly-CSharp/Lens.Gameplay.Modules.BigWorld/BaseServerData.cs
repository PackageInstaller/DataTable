using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class BaseServerData : IClass
{
	public int hp;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		hp = 0;
	}
}
