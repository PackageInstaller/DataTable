using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class FxBehaviorData : SkillBehaviorData
{
	public int intParam1;

	public int intParam2;

	public int intParam3;

	public int intParam4;

	public int intParam5;

	public float floatParam1;

	public bool boolParam1;

	public MyVector3 paramVector3 = Vector3.zero;

	public MyCurve animationCurve1;

	public MyCurve animationCurve2;

	public string stringParam1 = string.Empty;

	public int chargingCount;

	public int chargingIndex;

	public EFxBehaviorType fxBehaviorType;

	public override Type runtimeType => typeof(FxBehavior);

	public override Type runtimeRemoteType => typeof(RemoteFxBehavior);

	public override bool runOnRemote => true;
}
