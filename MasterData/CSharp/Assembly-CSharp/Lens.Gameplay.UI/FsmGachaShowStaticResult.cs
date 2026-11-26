using Lens.Framework;

namespace Lens.Gameplay.UI;

public class FsmGachaShowStaticResult : IStateNode
{
	private GachaShowOptions options;

	private StateMachine stateMachine;

	private float time;

	private const float showTime = 3f;

	public void OnCreate(StateMachine machine)
	{
		stateMachine = machine;
	}

	public void OnEnter()
	{
		options = (GachaShowOptions)stateMachine.GetBlackboardValue("GachaShowOptions");
		if (options.showSkip != null)
		{
			options.showSkip(obj: true);
		}
		time = 0f;
		if (options.onShowStaticResult != null)
		{
			options.onShowStaticResult();
		}
	}

	public void OnExit()
	{
	}

	public void OnUpdate()
	{
	}

	private void NextState()
	{
		stateMachine.ChangeState<FsmGachaShowEnd>();
	}
}
