using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class SpecialCameraBehaviorData : SkillBehaviorData
{
	public string camera;

	public int blendTime;

	public float weight;

	public MyCurve blendCurve;

	public float offsetRatio;

	public float cameraFOV;

	public float cameraDistance;

	public float cameraVerticalValue;

	public MyCurve lookAtBlendCurve;

	public int lookAtBlendFrameCount;

	public override Type runtimeType => typeof(SpecialCameraBehavior);

	public override bool runOnRemote => false;
}
