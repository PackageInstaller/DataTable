using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TDamageEffect
{
	public int id;

	public string des;

	public string mediaPackName;

	public string audioPackName;

	public string point;

	public int effectBindType;

	public int effectRotateType;

	public List<float> offset;

	public List<float> euler;

	public List<float> scale;

	public bool isScaleByCfg;

	public int duration;

	public bool freezeRot;

	public int interruptPriority;

	public int selectKnockIndex;

	public int knockBackForce;

	public int rotateType;

	public int hitType;

	public float amp;

	public bool useOneBreak;

	public bool useConfigHeight;

	public float damageEffectHeight;

	public int fxRandomID;

	public bool isModifyKnockBackConfig;

	public List<float> groundCurveRatio;

	public List<float> airCurveRatio;

	public bool isLimitHeight;

	public float limitHeight;

	public float limitFallSpeed;

	public int entityRotateType;

	public float displacementRotation;

	public float playSpeedRatio;

	public Vector3 ListToVector3(List<float> value)
	{
		return new Vector3(value.get_Item(0), value.get_Item(1), value.get_Item(2));
	}
}
