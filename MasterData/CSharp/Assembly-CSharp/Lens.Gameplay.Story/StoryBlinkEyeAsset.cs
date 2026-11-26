using System;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryBlinkEyeAsset : PlayableBehaviour, IStoryFragmentLifecycle
{
	[NonSerialized]
	public TimelineClip clip;

	public bool IsDisableBlinkDuringClip;

	public bool IsKeepCloseOnDisableBlickClipEnd;

	public bool IsOnlyOpenBlickEye;

	public bool IsEnableBlink;

	public bool ResetToOpen;

	public bool ResetToClose;

	public float MinBlink;

	public float MaxBlink;

	public float BlinkDuration;

	private CharacterActor m_CharacterActor;

	private bool m_NeedRevertBlink;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!(playerData is CharacterActor characterActor) || !(m_CharacterActor == null))
		{
			return;
		}
		m_CharacterActor = characterActor;
		if (!(m_CharacterActor != null))
		{
			return;
		}
		if (IsDisableBlinkDuringClip && m_CharacterActor.BlinkEye.enabled)
		{
			m_CharacterActor.CloseBlinkEye(CharacterActor.EBlinkEyeCloseMask.BlinkClip);
			if (!IsKeepCloseOnDisableBlickClipEnd)
			{
				m_NeedRevertBlink = true;
			}
		}
		else if (IsOnlyOpenBlickEye)
		{
			m_CharacterActor.OpenBlinkEye(CharacterActor.EBlinkEyeCloseMask.BlinkClip);
		}
		else
		{
			SetBlinkEye(m_CharacterActor);
		}
	}

	private void SetBlinkEye(CharacterActor actor)
	{
		if (actor == null)
		{
			return;
		}
		if (!IsEnableBlink)
		{
			actor.CloseBlinkEye(CharacterActor.EBlinkEyeCloseMask.BlinkClip);
			return;
		}
		actor.OpenBlinkEye(CharacterActor.EBlinkEyeCloseMask.BlinkClip);
		if (ResetToOpen)
		{
			actor.SetBlinkOpen();
		}
		else if (ResetToClose)
		{
			actor.SetBlinkClose();
		}
		actor.SetMinMaxBlink(MinBlink, MaxBlink);
		actor.SetBlinkDuration(BlinkDuration);
	}

	public override void OnGraphStart(Playable playable)
	{
		AzurWorld.StoryMgr.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		PlayableDirector playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
		if (playableDirector != null && clip != null && clip.end < playableDirector.duration && playableDirector.time >= clip.end)
		{
			RevertTempCloseBlick();
		}
	}

	void IStoryFragmentLifecycle.OnFragmentEnd(StoryFragment fragment)
	{
		RevertTempCloseBlick();
	}

	private void RevertTempCloseBlick()
	{
		if (m_CharacterActor != null && m_NeedRevertBlink)
		{
			m_CharacterActor.OpenBlinkEye(CharacterActor.EBlinkEyeCloseMask.BlinkClip);
			m_CharacterActor.ResetToOpenStatus();
		}
		m_CharacterActor = null;
		m_NeedRevertBlink = false;
	}
}
