using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.GamePlay;

public class UniAnimActionState_QuestionAction : UniAnimActionFsmBaseState
{
	public override EUniAnimActionState stateId => EUniAnimActionState.QuestionAction;

	public UniAnimActionState_QuestionAction(UniAnim uniAnim)
		: base(uniAnim)
	{
	}

	public override void OnEnter(EUniAnimActionState prevStateId)
	{
		base.OnEnter(prevStateId);
		DoQuestionAction().Forget();
	}

	public override void OnExit()
	{
	}

	public override bool IsNextStateValid(EUniAnimActionState nextId)
	{
		if (nextId != EUniAnimActionState.Idle)
		{
			return nextId == EUniAnimActionState.Pause;
		}
		return true;
	}

	private async UniTaskVoid DoQuestionAction()
	{
		if (curUniAnim != null && curUniAnim.questionAction > 0)
		{
			await curUniAnim.PlayAction(curUniAnim.questionAction);
		}
		if (active)
		{
			ChangeState(EUniAnimActionState.Idle);
		}
	}
}
