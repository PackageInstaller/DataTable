using Lens.Framework;

namespace Lens.Gameplay.UI;

public class RewardStateData : IClass
{
	public int ID { get; private set; }

	public int GroupId { get; private set; }

	public int RewardVal { get; private set; }

	public int RewardShowType { get; private set; }

	public int RewardState { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		ID = 0;
		GroupId = 0;
		RewardVal = 0;
		RewardShowType = 0;
		RewardState = 0;
	}
}
