using GameLogic.Model;

namespace GameLogic.Controller;

public class Ctrl_Reward : UIController<EmptyModel>
{
	public enum RewardType
	{
		LevelLine
	}

	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_RequestData()
	{
	}

	public void RP_Check(RewardType type)
	{
	}
}
