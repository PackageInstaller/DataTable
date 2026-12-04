using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class UniAnimActionState_Timer : UniAnimActionFsmBaseState
{
	private const int CheckFrameInterval = 10;

	private bool _exitRequested;

	private bool _isPlayingFinalMilestone;

	private int _checkFrame;

	private int _lastHandledMilestoneIndex;

	public override EUniAnimActionState stateId => EUniAnimActionState.Timer;

	public UniAnimActionState_Timer(UniAnim uniAnim)
		: base(uniAnim)
	{
	}

	public override void OnEnter(EUniAnimActionState prevStateId)
	{
		base.OnEnter(prevStateId);
		_exitRequested = false;
		_isPlayingFinalMilestone = false;
		_checkFrame = 0;
		_lastHandledMilestoneIndex = -1;
	}

	public override void OnExit()
	{
		base.OnExit();
		_exitRequested = true;
		_isPlayingFinalMilestone = false;
		_checkFrame = 0;
	}

	public override void OnEvent(EUniAnimActionEvent eventId, params object[] args)
	{
		base.OnEvent(eventId, args);
		if (eventId == EUniAnimActionEvent.TimerExit)
		{
			_exitRequested = true;
			if (!_isPlayingFinalMilestone)
			{
				ChangeState(EUniAnimActionState.Idle);
			}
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

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (_exitRequested)
		{
			if (!_isPlayingFinalMilestone)
			{
				ChangeState(EUniAnimActionState.Idle);
			}
		}
		else
		{
			if (_isPlayingFinalMilestone)
			{
				return;
			}
			_checkFrame++;
			if (_checkFrame >= 10)
			{
				_checkFrame = 0;
				int elapsedSec = Singleton<GameServerModule>.Instance.ServerTimestampSec - curUniAnim.timerStartServerTimeSec;
				int reachedMilestoneIndex = GetReachedMilestoneIndex(elapsedSec);
				if (reachedMilestoneIndex > _lastHandledMilestoneIndex)
				{
					PlayReachedMilestones(reachedMilestoneIndex);
				}
			}
		}
	}

	private int GetReachedMilestoneIndex(int elapsedSec)
	{
		int result = -1;
		for (int i = 0; i < UniAnimTimerMilestones.Seconds.Length && elapsedSec >= UniAnimTimerMilestones.Seconds[i]; i++)
		{
			result = i;
		}
		return result;
	}

	private void PlayReachedMilestones(int reachedMilestoneIndex)
	{
		int num = UniAnimTimerMilestones.Seconds.Length - 1;
		for (int i = _lastHandledMilestoneIndex + 1; i <= reachedMilestoneIndex; i++)
		{
			if (!active)
			{
				break;
			}
			if (_exitRequested)
			{
				break;
			}
			_lastHandledMilestoneIndex = i;
			if (i >= num)
			{
				PlayFinalMilestone(i).Forget();
				break;
			}
			PlayMilestone(i);
		}
	}

	private void PlayMilestone(int milestoneIndex)
	{
		if (!active || _exitRequested)
		{
			return;
		}
		UniAnimTimerRequest timerRequest = curUniAnim.timerRequest;
		if (curUniAnim.formId != timerRequest.formId)
		{
			_exitRequested = true;
		}
		else if (timerRequest.actionIds != null && milestoneIndex >= 0 && milestoneIndex < timerRequest.actionIds.Count)
		{
			int num = timerRequest.actionIds.get_Item(milestoneIndex);
			if (num > 0 && TableCenter.uniAnimAction.GetWithoutError(num) != null)
			{
				curUniAnim.PlayAction(num).Forget();
			}
		}
	}

	private async UniTaskVoid PlayFinalMilestone(int milestoneIndex)
	{
		_isPlayingFinalMilestone = true;
		try
		{
			if (!active || _exitRequested)
			{
				return;
			}
			UniAnimTimerRequest timerRequest = curUniAnim.timerRequest;
			if (curUniAnim.formId != timerRequest.formId)
			{
				_exitRequested = true;
				return;
			}
			if (timerRequest.actionIds != null && milestoneIndex >= 0 && milestoneIndex < timerRequest.actionIds.Count)
			{
				int num = timerRequest.actionIds.get_Item(milestoneIndex);
				if (num > 0 && TableCenter.uniAnimAction.GetWithoutError(num) != null)
				{
					await curUniAnim.PlayAction(num);
				}
			}
			if (!_exitRequested)
			{
				curUniAnim.SetTimerCompleted();
			}
		}
		finally
		{
			_isPlayingFinalMilestone = false;
			if (active)
			{
				ChangeState(EUniAnimActionState.Idle);
			}
		}
	}
}
