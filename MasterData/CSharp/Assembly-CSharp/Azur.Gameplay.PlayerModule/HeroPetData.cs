using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public class HeroPetData : IClass
{
	public EntityManager.CreatePetData data;

	public int index;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		index = 0;
		data = default;
	}
}
