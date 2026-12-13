using System;
using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.ActivityCamp;

public class ActivityCampTimeLinePlayer
{
	public PlayableDirector mDirector;

	public GameObject mRoot;

	public bool ServerReturn;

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

	private void BindTriggerActor(GameObject _1, ActivityCampMapTask _1)
	{
		mTriggerActor = null;
		Transform transform = _1.transform.Find("ActorRoot");
		if (!(transform != null))
		{
			return;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			int result = 0;
			Transform child = transform.GetChild(i);
			if (int.TryParse(child.name, out result))
			{
				ActivityCampCharacter activityCampCharacter = _1.FindCharacter(result);
				if (activityCampCharacter != null)
				{
					child.position = activityCampCharacter.ChrObj.transform.position;
					child.rotation = activityCampCharacter.ChrObj.transform.rotation;
				}
			}
			else if (child.name == "Triggeractor")
			{
				mTriggerActor = child;
			}
		}
	}

	private void BindCamera(GameObject _1)
	{
		Transform transform = _1.transform.Find("CameraPos");
		if (transform != null && transform.childCount > 0)
		{
			mCameraPosition = transform.GetChild(0);
			Transform transform2 = ActivityCampMapTask.Instance.FindCameraBindPos(mCameraPosition.name);
			if (transform2 != null)
			{
				mCameraPosition.transform.position = transform2.transform.position;
			}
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

	public void PlayTimeLine(GameObject _1, bool _1, ActivityCampMapTask _1, Action _1, Action _1)
	{
		Debug.Log("PlayTimeline:" + _1.name + ":" + Time.frameCount);
		ForceStop();
		BindTriggerActor(_1, _1);
		BindCamera(_1);
		BindCameraBrain(_1, _1.CampCamera.GetComponent<CinemachineBrain>());
		onTimeLineEnd = _1;
		onTimeLineDestroy = _1;
		mRestoreBlend = false;
		if (!_1 && mCameraBrain != null)
		{
			mRestoreBlend = true;
			mSaveBlend = mCameraBrain.m_DefaultBlend;
			mCameraBrain.m_DefaultBlend = mCutBlend;
		}
		mHasStarted = true;
		mDirector.Play();
		SetRootObject(_1);
		ServerReturn = true;
	}

	public void PlayTimeLine(GameObject _1, bool _1, CinemachineBrain _1, Action _1, Action _1)
	{
		Debug.Log("PlayTimeline:" + _1.name + ":" + Time.frameCount);
		ForceStop();
		BindCameraBrain(_1, _1);
		onTimeLineEnd = _1;
		onTimeLineDestroy = _1;
		mRestoreBlend = false;
		if (!_1 && mCameraBrain != null)
		{
			mRestoreBlend = true;
			mSaveBlend = mCameraBrain.m_DefaultBlend;
			mCameraBrain.m_DefaultBlend = mCutBlend;
		}
		mHasStarted = true;
		mDirector.Play();
		SetRootObject(_1);
		ServerReturn = true;
	}

	public void Update(ActivityCharacterSlotSetting _1)
	{
		if (!mHasStarted)
		{
			return;
		}
		if (mTriggerActor != null && _1 != null && _1.Character.ChrObj != null)
		{
			mTriggerActor.position = _1.Character.ChrObj.transform.position;
		}
		if (IsEnd)
		{
			if (onTimeLineEnd != null)
			{
				onTimeLineEnd();
				onTimeLineEnd = null;
			}
			if (ServerReturn)
			{
				Destroy();
			}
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

	private void SetRootObject(GameObject _1)
	{
		if (mRoot != null)
		{
			UnityEngine.Object.DestroyImmediate(mRoot);
		}
		mRoot = _1;
	}
}
