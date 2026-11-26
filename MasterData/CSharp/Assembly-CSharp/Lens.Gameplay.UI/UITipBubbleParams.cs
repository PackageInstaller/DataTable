using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class UITipBubbleParams : UIOptions
{
	public string prefabPath;

	public Type moduleType;

	public UIModuleOptions moduleOptions;

	public Transform trans;

	public int pointTo;

	public bool bCanTouch;

	public float alpha;

	public float bgBorderAlpha = -1f;

	public Vector2 borderDistance;

	public Vector2 transSize;

	public Vector3 posOffset;

	public bool bHideArrow;

	public bool bFollowTargetTrans;

	public int[] fitScreenIndexs;

	public bool delayClickHideSelf;

	public int delayClickHideSelfFrameNum;

	public Vector2 bubbleOffset;

	public override void OnReset()
	{
		prefabPath = null;
		moduleType = null;
		moduleOptions = null;
		trans = null;
		pointTo = 0;
		bCanTouch = false;
		alpha = 0f;
		bgBorderAlpha = -1f;
		borderDistance = Vector2.zero;
		transSize = Vector2.zero;
		posOffset = Vector3.zero;
		bHideArrow = false;
		bFollowTargetTrans = false;
		fitScreenIndexs = null;
		delayClickHideSelf = false;
		delayClickHideSelfFrameNum = 0;
		bubbleOffset = Vector2.zero;
		base.OnReset();
	}
}
