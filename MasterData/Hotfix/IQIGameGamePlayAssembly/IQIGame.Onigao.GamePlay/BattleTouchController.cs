using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lean.Touch;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleTouchController : BattleRenderBaseController
{
	private Vector2 mTouchLastPos;

	private bool mDraging;

	private HashSet<LeanFinger> noStartGuiTouchs = new HashSet<LeanFinger>();

	private List<LeanFinger> tempTouchs = new List<LeanFinger>();

	protected override UniTask OnInitialize(CancellationToken cancel)
	{
		LeanTouch.OnGesture += OnTouch;
		LeanTouch.OnFingerTap += OnTouchEnd;
		LeanTouch.OnFingerUp += OnTouchEnd;
		return UniTask.CompletedTask;
	}

	public override void Dispose()
	{
		base.Dispose();
		LeanTouch.OnGesture -= OnTouch;
		LeanTouch.OnFingerTap -= OnTouchEnd;
		LeanTouch.OnFingerUp -= OnTouchEnd;
	}

	protected override void OnBeforeRestart(BattleEnterPOD result)
	{
		mTouchLastPos = Vector2.zero;
		mDraging = false;
		noStartGuiTouchs.Clear();
		tempTouchs.Clear();
	}

	public void OnTouch(List<LeanFinger> touchs)
	{
		tempTouchs.Clear();
		foreach (LeanFinger touch in touchs)
		{
			if (!touch.StartedOverGui && !touch.Up)
			{
				tempTouchs.Add(touch);
				noStartGuiTouchs.Add(touch);
			}
		}
		if (tempTouchs.Count != 0)
		{
			Vector2 screenPosition = tempTouchs.get_Item(0).ScreenPosition;
			if (mTouchLastPos == Vector2.zero)
			{
				mTouchLastPos = screenPosition;
			}
			Vector2 vector = mTouchLastPos;
			Vector2 delta = screenPosition - vector;
			if (!mDraging && Math.Abs(delta.x) + Math.Abs(delta.y) > 10f)
			{
				mDraging = true;
			}
			else if (mDraging)
			{
				OnDrag(delta);
			}
			mTouchLastPos = screenPosition;
		}
	}

	private void OnTouchEnd(LeanFinger touch)
	{
		if (noStartGuiTouchs.Remove(touch) && noStartGuiTouchs.Count == 0)
		{
			if (mDraging)
			{
				OnDragEnd();
				mDraging = false;
			}
			mTouchLastPos = Vector2.zero;
		}
	}

	private void OnDrag(Vector2 delta)
	{
		ctrl.cameraCtrl.DragCamera(-delta);
	}

	private void OnDragEnd()
	{
		mDraging = false;
		if (ctrl.cameraCtrl.dragCamera)
		{
			ctrl.cameraCtrl.ResetCamera();
		}
	}
}
