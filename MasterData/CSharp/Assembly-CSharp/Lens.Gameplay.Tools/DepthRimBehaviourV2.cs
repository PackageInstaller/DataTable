using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class DepthRimBehaviourV2 : PlayableBehaviour
{
	public bool enable = true;

	public bool frontWidth_Enabled = true;

	[Range(0f, 0.01f)]
	public float frontWidth = 0.0035f;

	public bool frontColor_Enabled = true;

	[ColorUsage(false, true)]
	public Color frontColor;

	public bool backWidth_Enabled = true;

	[Range(0f, 0.01f)]
	public float backWidth = 0.0015f;

	public bool backColor_Enabled = true;

	[ColorUsage(false, true)]
	public Color backColor;

	public bool brightParams_Enabled = true;

	public Vector2 brightParams = new Vector2(1.5f, 0.02f);

	public bool fovAdjust_Enabled = true;

	[Range(1f, 3f)]
	public float fovAdjust = 2f;

	public bool fadeStart_Enabled = true;

	[Range(0f, 20f)]
	public float fadeStart = 6f;

	public bool fadeDistance_Enabled = true;

	[Range(0f, 20f)]
	public float fadeDistance = 19f;

	public bool minDistance_Enabled = true;

	public float minDistance = 2f;

	public bool hairRim;
}
