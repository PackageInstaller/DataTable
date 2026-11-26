using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class PagePhotographPlayableOption : PagePhotographOption
{
	public string keyInRange;

	public string keyOutRange;

	public int playableId;

	public readonly List<int> playableObjectList = new List<int>();

	public readonly List<float> cameraAngleList = new List<float>();

	public readonly List<float> cameraOffsetList = new List<float>();

	public readonly List<float> cameraFovRangeList = new List<float>();

	public readonly List<float> otherParams = new List<float>();

	public bool isSearchTarget;

	public GameObject targetGo;

	public Action<bool> photoCallback;

	public Action<bool> targetAlertCallback;

	public override void OnReset()
	{
		base.OnReset();
		playableId = 0;
		keyInRange = null;
		keyOutRange = null;
		playableObjectList.Clear();
		cameraAngleList.Clear();
		cameraOffsetList.Clear();
		cameraFovRangeList.Clear();
		otherParams.Clear();
		isSearchTarget = false;
		targetGo = null;
		photoCallback = null;
		targetAlertCallback = null;
	}
}
