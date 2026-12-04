using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class BattleLoopBehaviour : PlayableBehaviour
{
	public BattleTimelineComponent timelineComp;

	private bool _previousEnableState;

	private PlayableDirector _director;

	private double _startTime;

	private double _duration;

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		_director = playable.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (timelineComp.curState == BattleTimelineComponent.ETimelineState.Loop)
		{
			if (!timelineComp.isPause)
			{
				if (!_previousEnableState)
				{
					_startTime = _director.time;
					_previousEnableState = true;
				}
				if (_director.time >= _startTime + playable.GetDuration())
				{
					BackToStart();
				}
			}
		}
		else if (_previousEnableState)
		{
			_director.time = _startTime + playable.GetDuration();
			_previousEnableState = false;
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (timelineComp.curState == BattleTimelineComponent.ETimelineState.Loop && !timelineComp.isPause && _previousEnableState)
		{
			BackToStart();
		}
	}

	private void BackToStart()
	{
		_director.time = _startTime;
		_director.Evaluate();
	}
}
