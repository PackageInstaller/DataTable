using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class LinkElementEffect
{
	public string mediaPackName;

	public string audioPackName;

	public bool adGround;

	public int effectScaleType;

	public Vector3 scale = Vector3.one;

	public int duration;

	public int unitId;

	public bool isScaleByCfg;

	public float playSpeedRatio;

	public LinkEffectTransformInfo start;

	public LinkEffectTransformInfo end;
}
