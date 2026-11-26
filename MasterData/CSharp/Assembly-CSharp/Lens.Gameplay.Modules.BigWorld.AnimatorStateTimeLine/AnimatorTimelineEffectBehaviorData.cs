using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public class AnimatorTimelineEffectBehaviorData : AnimatorTimelineBehaviorData
{
	public bool exitEffect;

	public bool freeOnStatePreExit;

	public int effectStartFrame;

	public bool timelineEffect;

	public EffectType effectType;

	public string path;

	public int effectBindType;

	public int effectScaleType;

	public string bindPoint;

	public Vector3 offset;

	public Vector3 euler;

	public int duration;

	public int layer;

	public bool freezeRotX;

	public bool freezeRotY;

	public bool freezeRotZ;

	public Vector3 scale = Vector3.one;

	public EEffectRotateType rotateType;

	public bool isScaleByModelScale;

	public string mediaPackName;

	public string audioPackName;

	public bool ownDeadRemove;

	public EEffectBindTarget effectBindTarget;

	public bool autoUpdate;

	public bool manualUpdate;

	public bool baseOnParam;

	public string paramName;

	public float paramMinValue;

	public float paramMaxValue;

	public bool isLoop = true;

	public bool useBone;

	public bool setTarget;

	public string targetBoneName;
}
