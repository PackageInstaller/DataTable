using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.GamePlay;

public class UniAnimActionState_EnterTimeline : UniAnimActionFsmBaseState
{
	public override EUniAnimActionState stateId => EUniAnimActionState.EnterTimeline;

	public UniAnimActionState_EnterTimeline(UniAnim uniAnim)
		: base(uniAnim)
	{
	}

	public override void OnEnter(EUniAnimActionState prevStateId)
	{
		base.OnEnter(prevStateId);
		PlayTimeline().Forget();
	}

	private async UniTaskVoid PlayTimeline()
	{
		UniAnim rUniAnim = curUniAnim;
		UniTaskCompletionSource<bool> source = rUniAnim?.timelineTaskSource;
		bool bResult = false;
		try
		{
			if (rUniAnim != null)
			{
				bResult = await rUniAnim.ExecuteTimeline();
			}
		}
		finally
		{
			if (active && rUniAnim != null && rUniAnim.IsTimelinePlaybackCurrent(source))
			{
				ChangeState(EUniAnimActionState.Idle);
			}
			rUniAnim?.CompleteTimelinePlayback(bResult, source);
		}
	}

	public override bool IsNextStateValid(EUniAnimActionState nextId)
	{
		if (nextId != EUniAnimActionState.Idle)
		{
			return nextId == EUniAnimActionState.Pause;
		}
		return true;
	}
}
