using System;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class TeleportFullScreenPanelController : APanelController
{
	private enum ETeleportPlayState
	{
		NotPlay,
		PlayStart,
		PlayStartFinish,
		PlayEnd
	}

	private MonoTeleportFullScreenPanelController monoData;

	private Camera mMainCam;

	private Animation mTransBlackAnim;

	private AnimationState mAnimationState;

	private bool mEndWaiting;

	private ETeleportPlayState mCurPlayState;

	private Vector3 mTargetTransPos;

	private Vector3 mTargetTransEuler;

	private float mWaitTime;

	private Action mCallBack;

	private const string mAnimName = "Ani_TeleportBlackVolume_In";

	protected override void OnOpen()
	{
		base.OnOpen();
		mEndWaiting = false;
		mTransBlackAnim = monoData.transBlackVolume.GetComponentInChildren<Animation>();
		mAnimationState = mTransBlackAnim.get_Item("Ani_TeleportBlackVolume_In");
		mMainCam = Camera.main;
		mTransBlackAnim.transform.parent = mMainCam.transform;
		mTransBlackAnim.transform.localPosition = Vector3.zero;
		mCurPlayState = ETeleportPlayState.NotPlay;
		mWaitTime = -1f;
		mCallBack = null;
		Signals.Get<TeleportEventSignal>().AddListener(OnTelePortEvent);
		AddUpdate();
	}

	protected override void OnClose()
	{
		Signals.Get<TeleportEventSignal>().RemoveListener(OnTelePortEvent);
		RemoveUpdate();
		mCallBack = null;
		mWaitTime = -1f;
		mEndWaiting = false;
		mCurPlayState = ETeleportPlayState.NotPlay;
		mAnimationState = null;
		mTransBlackAnim.transform.parent = monoData.transBlackVolume;
		mTransBlackAnim = null;
		mMainCam = null;
		base.OnClose();
	}

	private void CloseSelf()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("TeleportFullScreenPanelController");
	}

	private void OnTelePortEvent(bool _isStart, Vector3 _pos, Vector3 _euler)
	{
		if (_isStart)
		{
			PlayTransStart(_pos, _euler);
		}
		else
		{
			PlayTransEnd();
		}
	}

	private void PlayTransStart(Vector3 _pos, Vector3 _euler)
	{
		mTargetTransPos = _pos;
		mTargetTransEuler = _euler;
		if (ETeleportPlayState.PlayStart != mCurPlayState)
		{
			if (ETeleportPlayState.PlayStartFinish == mCurPlayState)
			{
				OnTransStartAnimFinished();
			}
			else if (ETeleportPlayState.PlayEnd == mCurPlayState)
			{
				mTransBlackAnim.Stop();
				mAnimationState.speed = 1f;
				mTransBlackAnim.Play();
				mCurPlayState = ETeleportPlayState.PlayStart;
				mWaitTime = mAnimationState.length - mAnimationState.time;
				mCallBack = OnTransStartAnimFinished;
			}
			else
			{
				mAnimationState.speed = 1f;
				mAnimationState.time = 0f;
				mTransBlackAnim.Play();
				MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IInputService>(EServiceType.Input).ChangeInputServiceState(state: false);
				mCurPlayState = ETeleportPlayState.PlayStart;
				mWaitTime = mAnimationState.length;
				mCallBack = OnTransStartAnimFinished;
			}
		}
	}

	private void PlayTransEnd()
	{
		if (mCurPlayState != ETeleportPlayState.NotPlay && ETeleportPlayState.PlayEnd != mCurPlayState)
		{
			if (ETeleportPlayState.PlayStart == mCurPlayState)
			{
				mEndWaiting = true;
			}
			else if (ETeleportPlayState.PlayStartFinish == mCurPlayState)
			{
				mAnimationState.speed = -1f;
				mAnimationState.time = mTransBlackAnim.get_Item("Ani_TeleportBlackVolume_In").length;
				mTransBlackAnim.Play();
				mEndWaiting = false;
				mWaitTime = mAnimationState.length;
				mCallBack = OnTransEndAnimFinished;
			}
		}
	}

	private void OnTransStartAnimFinished()
	{
		mWaitTime = -1f;
		mCallBack = null;
		mCurPlayState = ETeleportPlayState.PlayStartFinish;
		mTransBlackAnim.Stop();
		Entity entity = PawnUtil.LocalRoleEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity != null)
		{
			PawnUtil.GetCombatActor(entity).PawnTeleport(mTargetTransPos.ToFloat3(), mTargetTransEuler.ToFloat3());
		}
		if (mEndWaiting)
		{
			PlayTransEnd();
			return;
		}
		mWaitTime = 3f;
		mCallBack = PlayTransEnd;
	}

	private void OnTransEndAnimFinished()
	{
		mWaitTime = -1f;
		mCallBack = null;
		mCurPlayState = ETeleportPlayState.NotPlay;
		mTransBlackAnim.Stop();
		MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IInputService>(EServiceType.Input).ChangeInputServiceState(state: true);
		CloseSelf();
	}

	protected override void OnUpdate()
	{
		if (!(mWaitTime < 0f))
		{
			mWaitTime -= Time.deltaTime;
			if (mWaitTime < 0f)
			{
				mCallBack?.Invoke();
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTeleportFullScreenPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
