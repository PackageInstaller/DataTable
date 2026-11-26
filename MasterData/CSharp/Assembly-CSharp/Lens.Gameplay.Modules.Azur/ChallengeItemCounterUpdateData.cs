namespace Lens.Gameplay.Modules.Azur;

public class ChallengeItemCounterUpdateData : IChallengeItemUpdateData
{
	public int DeltaNum;

	public int NewNum;

	public bool UseNewNum;

	public int Id { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Id = 0;
		UseNewNum = false;
	}
}
