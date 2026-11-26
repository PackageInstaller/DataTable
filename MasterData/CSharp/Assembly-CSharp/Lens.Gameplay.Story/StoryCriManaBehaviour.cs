using System;
using CriWare;
using CriWare.CriMana;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCriManaBehaviour : PlayableBehaviour, IStoryFragmentLifecycle
{
	public string videoPath = "";

	public bool keepPlaying;

	public StoryFragment.EMovieBGColor bgColor = StoryFragment.EMovieBGColor.EBlack;

	[NonSerialized]
	private StoryMovieController m_StoryMovieController;

	[NonSerialized]
	private CriManaMovieControllerForUI m_MovieController;

	[NonSerialized]
	private Player m_Player;

	[NonSerialized]
	private bool m_IsPreparingOrPlaying;

	private static bool IsEditMode => !Application.isPlaying;

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		if (!IsEditMode)
		{
			AzurWorld.StoryMgr.Section?.CurrentFragment?.RegisterLifecycle(this);
		}
	}

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		m_StoryMovieController = info.output.GetUserData() as StoryMovieController;
		if (m_StoryMovieController == null)
		{
			Debug.LogError("[StoryCriMana] CriMana视频 Track 未绑定 StoryMovieController");
			return;
		}
		if (!IsEditMode)
		{
			StoryManager.StorySetMovieObjParent(m_StoryMovieController.transform);
		}
		SetMovieActive(active: true);
		if (m_StoryMovieController.bg != null)
		{
			m_StoryMovieController.bg.color = ((bgColor == StoryFragment.EMovieBGColor.EBlack) ? Color.black : Color.white);
		}
		m_MovieController = m_StoryMovieController.movieCtrl;
		if (m_MovieController == null)
		{
			Debug.LogError("[StoryCriMana] StoryMovieController 的 movieCtrl 为空");
			return;
		}
		m_Player = m_MovieController.player;
		if (m_Player == null)
		{
			Debug.LogError("[StoryCriMana] CriManaMovieControllerForUI 的 player 为空");
			return;
		}
		m_StoryMovieController.Acquire(this);
		switch (m_Player.status)
		{
		case Player.Status.Playing:
		case Player.Status.ReadyForRendering:
			m_Player.Pause(sw: false);
			m_IsPreparingOrPlaying = true;
			return;
		default:
			m_Player.Stop();
			break;
		case Player.Status.Stop:
			break;
		}
		m_Player.SetFile(null, videoPath);
		m_Player.Prepare();
		m_IsPreparingOrPlaying = true;
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (!(m_StoryMovieController == null) && m_StoryMovieController.IsOwner(this) && !keepPlaying)
		{
			m_StoryMovieController.Release(this);
			StopVideo();
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (m_Player != null && m_IsPreparingOrPlaying && !(m_MovieController == null))
		{
			RuntimeProcessFrame();
		}
	}

	private void RuntimeProcessFrame()
	{
		Player.Status status = m_Player.status;
		if (status == Player.Status.Ready || status == Player.Status.ReadyForRendering)
		{
			m_Player.Start();
		}
	}

	void IStoryFragmentLifecycle.OnPause(bool isPause)
	{
		if (m_Player != null && m_IsPreparingOrPlaying)
		{
			m_Player.Pause(isPause);
		}
	}

	void IStoryFragmentLifecycle.OnSetSpeed(float speed)
	{
		if (m_Player != null && m_IsPreparingOrPlaying)
		{
			m_Player.SetSpeed(speed);
		}
	}

	private void SetMovieActive(bool active)
	{
		if (m_StoryMovieController != null)
		{
			m_StoryMovieController.gameObject.SetActive(active);
		}
	}

	private void StopVideo()
	{
		if (m_Player != null)
		{
			Player.Status status = m_Player.status;
			if (status != Player.Status.Stop && status != Player.Status.PlayEnd && status != Player.Status.StopProcessing)
			{
				m_Player.Stop();
			}
		}
		SetMovieActive(active: false);
		m_IsPreparingOrPlaying = false;
	}
}
