using Lens.Framework;

namespace Lens.Gameplay.UI;

public class NestCoopPetData : IClass
{
	public uint Id;

	public int Level;

	public int Special;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Id = 0u;
		Level = 0;
		Special = 0;
	}
}
