using Lens.Framework;

namespace Lens.Gameplay.UI;

public class HarvestBoxStateMachine : StateMachine
{
	public const string BK_ANI_BOX = "aniBox";

	public const string BK_HAS_REWARD = "hasRewards";

	public const string BK_NEXT_STATE = "nextState";

	public HarvestBoxStateMachine(object owner)
		: base(owner)
	{
	}

	public void Build()
	{
		AddNode<HarvestBoxIdle>();
		AddNode<HarvestBoxShake>();
		AddNode<HarvestBoxRandomAnim>();
		AddNode<HarvestBoxBomb>();
	}

	public void Run()
	{
		Run<HarvestBoxIdle>();
	}
}
