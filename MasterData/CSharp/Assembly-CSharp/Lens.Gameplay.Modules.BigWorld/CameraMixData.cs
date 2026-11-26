using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class CameraMixData : SkillBehaviorData
{
	public string camera;

	public int remainTime;

	public int weight;

	public MyCurve enterCurves;

	public int enterTime;

	public MyCurve exitCurves;

	public int exitTime;

	public bool needRemainTime;

	public bool needWeight;

	public bool needEnterCurves;

	public bool needEnterTime;

	public bool needExitCurves;

	public bool needExitTime;

	public List<CameraMixTargetData> lookAtTarget = new List<CameraMixTargetData>();

	public override Type runtimeType => typeof(CameraMixBehavior);

	public override bool runOnRemote => false;
}
