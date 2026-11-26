using Lens.Framework;

namespace Lens.Gameplay.UI;

public class GameActReDungeonLevelData : IClass
{
	public int id;

	public int normalPassTime;

	public int hardPassTime;

	public short fightNum;

	public bool isNormalFreeStaminaUsed;

	public bool isHardFreeStaminaUsed;

	public byte normalStar;

	public byte hardStar;

	public bool isFirstPassRewardFetched;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		id = 0;
		fightNum = 0;
		normalStar = 0;
		hardStar = 0;
		normalPassTime = 0;
		hardPassTime = 0;
	}

	public void OnChangeDay()
	{
		fightNum = 0;
	}
}
