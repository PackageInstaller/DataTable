using System;
using UnityEngine;

[Serializable]
public class TimelineLightGroupAction
{
	[Range(1f, 15f)]
	public int groupIndex = 1;

	public bool enabledState = true;
}
