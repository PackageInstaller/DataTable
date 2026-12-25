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

	private void BindTriggerActor(GameObject p1, ActivityCampMapTask p2)
	{
		mTriggerActor = null;
		Transform transform = p1.transform.Find("ActorRoot");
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
				ActivityCampCharacter activityCampCharacter = p2.FindCharacter(result);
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

	private void BindCamera(GameObject p1)
	{
		Transform transform = p1.transform.Find("CameraPos");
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

	private void BindCameraBrain(GameObject p1, CinemachineBrain p2)
	{
		mDirector = p1.GetComponent<PlayableDirector>();
		mCameraBrain = p2;
		foreach (PlayableBinding output in mDirector.playableAsset.outputs)
		{
			if (output.outputTargetType != null && output.outputTargetType == typeof(CinemachineBrain))
			{
				mDirector.SetGenericBinding(output.sourceObject, mCameraBrain);
			}
		}
	}

	public void PlayTimeLine(GameObject p1, bool p2, ActivityCampMapTask p3, Action p4, Action p5)
	{
		Debug.Log("PlayTimeline:" + p1.name + ":" + Time.frameCount);
		ForceStop();
		BindTriggerActor(p1, p3);
		BindCamera(p1);
		BindCameraBrain(p1, p3.CampCamera.GetComponent<CinemachineBrain>());
		onTimeLineEnd = p4;
		onTimeLineDestroy = p5;
		mRestoreBlend = false;
		if (!p2 && mCameraBrain != null)
		{
			mRestoreBlend = true;
			mSaveBlend = mCameraBrain.m_DefaultBlend;
			mCameraBrain.m_DefaultBlend = mCutBlend;
		}
		mHasStarted = true;
		mDirector.Play();
		SetRootObject(p1);
		ServerReturn = true;
	}

	public void PlayTimeLine(GameObject p1, bool p2, CinemachineBrain p3, Action p4, Action p5)
	{
		Debug.Log("PlayTimeline:" + p1.name + ":" + Time.frameCount);
		ForceStop();
		BindCameraBrain(p1, p3);
		onTimeLineEnd = p4;
		onTimeLineDestroy = p5;
		mRestoreBlend = false;
		if (!p2 && mCameraBrain != null)
		{
			mRestoreBlend = true;
			mSaveBlend = mCameraBrain.m_DefaultBlend;
			mCameraBrain.m_DefaultBlend = mCutBlend;
		}
		mHasStarted = true;
		mDirector.Play();
		SetRootObject(p1);
		ServerReturn = true;
	}

	public void Update(ActivityCharacterSlotSetting p1)
	{
		if (!mHasStarted)
		{
			return;
		}
		if (mTriggerActor != null && p1 != null && p1.Character.ChrObj != null)
		{
			mTriggerActor.position = p1.Character.ChrObj.transform.position;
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
			mRoot.SetActiveSafely(p2: false);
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

	private void SetRootObject(GameObject p1)
	{
		if (mRoot != null)
		{
			UnityEngine.Object.DestroyImmediate(mRoot);
		}
		mRoot = p1;
	}
}
