using System;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class DialogueBehaviour : PlayableBehaviour
{
	private enum E_STATE
	{
		E_INIT,
		E_PLAY,
		E_END
	}

	public int dialogueId;

	public bool hasToPause;

	private bool pauseScheduled;

	private PlayableDirector director;

	private E_STATE meState;

	public override void OnPlayableCreate(Playable p1)
	{
		Debug.Log("[Dialogue] Init.");
		director = p1.GetGraph().GetResolver() as PlayableDirector;
		Singleton<EventManager>.Instance._0024wob(EventID.Timeline_Dialog_Resume, ResumeTimeline);
	}

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		meState = E_STATE.E_PLAY;
		Debug.Log("[Dialogue] Play. ID: " + dialogueId);
		Singleton<EventManager>.Instance._0024BOb(EventID.Timeline_Dialog_Open, dialogueId);
		if (Application.isPlaying && hasToPause)
		{
			pauseScheduled = true;
		}
		base.OnBehaviourPlay(p1, p2);
	}

	public override void OnBehaviourPause(Playable p1, FrameData p2)
	{
		if (meState == E_STATE.E_PLAY)
		{
			if (pauseScheduled)
			{
				pauseScheduled = false;
				PauseTimeline();
				Singleton<EventManager>.Instance._0024bOb(EventID.Timeline_Dialog_Pause);
			}
			else
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.Timeline_Dialog_Close);
			}
			Debug.Log("[Dialogue] End....ID: " + dialogueId);
			meState = E_STATE.E_END;
		}
	}

	public override void OnPlayableDestroy(Playable p1)
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Timeline_Dialog_Resume, ResumeTimeline);
		Debug.Log("[Dialogue] Destroy.");
		base.OnPlayableDestroy(p1);
	}

	private void PauseTimeline()
	{
		if (director != null)
		{
			director.playableGraph.GetRootPlayable(0).SetSpeed(0.0);
		}
	}

	private void ResumeTimeline()
	{
		if (director != null && director.playableGraph.IsValid())
		{
			director.playableGraph.GetRootPlayable(0).SetSpeed(1.0);
		}
		pauseScheduled = false;
		Singleton<EventManager>.Instance._0024bOb(EventID.Timeline_Dialog_Close);
	}
}
