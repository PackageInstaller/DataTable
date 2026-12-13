using System;
using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.UI;

public class FestivalTimeLinePlayer
{
	public PlayableDirector mDirector;

	public GameObject mRoot;

	public Action onTimeLineEnd;

	public Action onTimeLineDestroy;

	public bool mHasStarted;

	public Transform mTriggerActor;

	public Transform mCameraPosition;

	private CinemachineBrain mCameraBrain;

	private bool mRestoreBlend;

	private CinemachineBlendDefinition mSaveBlend;

	private CinemachineBlendDefinition mCutBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f);

	public bool IsStarted => mHasStarted;

	private bool IsEnd
	{
		get
		{
			if (mDirector == null)
			{
				return true;
			}
			if (mDirector.state != PlayState.Playing)
			{
				return true;
			}
			return mDirector.time >= mDirector.duration;
		}
	}

	private void BindCamera(GameObject _1)
	{
		Transform transform = _1.transform.Find("CameraPos");
		if (transform != null && transform.childCount > 0)
		{
			mCameraPosition = transform.GetChild(0);
		}
	}

	private void BindCameraBrain(GameObject _1, CinemachineBrain _1)
	{
		mDirector = _1.GetComponent<PlayableDirector>();
		mCameraBrain = _1;
		foreach (PlayableBinding output in mDirector.playableAsset.outputs)
		{
			if (output.outputTargetType != null && output.outputTargetType == typeof(CinemachineBrain))
			{
				mDirector.SetGenericBinding(output.sourceObject, mCameraBrain);
			}
		}
	}

	public void PlayTimeLine(GameObject _1, bool _1, FestivalUITask _1, Action _1, Action _1)
	{
		BindCamera(_1);
		BindCameraBrain(_1, _1.GetCampCamera().GetComponent<CinemachineBrain>());
		mHasStarted = true;
		mDirector.Play();
	}

	public void Update()
	{
		if (mHasStarted && IsEnd && onTimeLineEnd != null)
		{
			onTimeLineEnd();
			onTimeLineEnd = null;
		}
	}

	private void ForceStop()
	{
		if (mHasStarted)
		{
			if (onTimeLineEnd != null)
			{
				onTimeLineEnd();
				onTimeLineEnd = null;
			}
			Destroy();
		}
	}

	private void Destroy()
	{
		if (mRoot != null)
		{
			mDirector.Stop();
			mRoot.SetActiveSafely(_1: false);
			mDirector = null;
			if (onTimeLineDestroy != null)
			{
				onTimeLineDestroy();
			}
		}
		if (mRestoreBlend && mCameraBrain != null)
		{
			mCameraBrain.m_DefaultBlend = mSaveBlend;
		}
		mHasStarted = false;
	}
}
