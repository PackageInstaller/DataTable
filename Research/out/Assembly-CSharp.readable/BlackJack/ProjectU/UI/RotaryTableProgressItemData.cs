using System;

namespace BlackJack.ProjectU.UI;

[Serializable]
public class RotaryTableProgressItemData
{
	public enum RewardState
	{
		Cant,
		CanGet,
		Got
	}

	public int id;

	public int value;

	public int dropId;

	public RewardState rewardState;
}
