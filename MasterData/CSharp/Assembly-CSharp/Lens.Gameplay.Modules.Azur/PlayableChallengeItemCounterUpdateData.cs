using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableChallengeItemCounterUpdateData : IChallengeItemUpdateData, IClass
{
	public int newValue;

	public int Id { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Id = 0;
		newValue = 0;
	}
}
