namespace Lens.Gameplay.Modules.Azur;

public class ChallengeItemHpUpdateData : IChallengeItemUpdateData
{
	public int curHp;

	public bool sucFlag;

	public bool failFlag;

	public int Id { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Reset()
	{
		curHp = 0;
		sucFlag = false;
		failFlag = false;
	}

	public void OnReset()
	{
		Id = 0;
		Reset();
	}
}
