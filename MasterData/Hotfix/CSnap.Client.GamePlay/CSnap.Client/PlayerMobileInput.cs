using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class PlayerMobileInput : IRecycle
{
	public int FingerID;

	public InputPhase Phase;

	public Vector2 InitialPosition;

	public Vector2 CurrentPosition;

	public Vector2 LastPosition;

	public Vector2 DeltaPosition;

	public float DeltaTime;

	public float InitTime;

	public int InitFrameNum;

	public int LastUpdateFrameNum;

	public bool IgnoreUICollider;

	public int MiddleTouchUpFrameNum;

	public bool isOverGo;

	public bool ExistTouchUpBeforeTouch()
	{
		if (MiddleTouchUpFrameNum != 0)
		{
			return MiddleTouchUpFrameNum < LastUpdateFrameNum;
		}
		return false;
	}

	public bool IsFinalInTouch()
	{
		if (MiddleTouchUpFrameNum != 0)
		{
			return MiddleTouchUpFrameNum < LastUpdateFrameNum;
		}
		return true;
	}

	public override string ToString()
	{
		return $"({FingerID} ({InitFrameNum}->{LastUpdateFrameNum}): {Phase} | {InitialPosition} | {CurrentPosition} | {DeltaPosition} | {MiddleTouchUpFrameNum})";
	}

	public void Setup(int fingerID, Vector2 position, int initFrameNum, float initTime, bool ignoreUICollider = false)
	{
		FingerID = fingerID;
		InitialPosition = position;
		LastPosition = position;
		InitFrameNum = initFrameNum;
		InitTime = initTime;
		IgnoreUICollider = ignoreUICollider;
		MiddleTouchUpFrameNum = 0;
		LastUpdateFrameNum = initFrameNum;
	}

	public void OnGet()
	{
	}

	public void OnRelease()
	{
		FingerID = 0;
		Phase = InputPhase.Canceled;
		InitialPosition = Vector2.zero;
		CurrentPosition = Vector2.zero;
		LastPosition = Vector2.zero;
		DeltaPosition = Vector2.zero;
		DeltaTime = 0f;
		InitTime = 0f;
		InitFrameNum = 0;
		LastUpdateFrameNum = 0;
		IgnoreUICollider = false;
		MiddleTouchUpFrameNum = 0;
		isOverGo = false;
	}

	public void OnDestroy()
	{
	}
}
