using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("变色元素")]
public class TChangeMaterialParamsElementParams : TElementParams
{
	public ChangeMaterialParamBehaviorData.ESkillChangeMatType changeMatType;

	public string configPath;

	public float lerpTime;

	public int time = -1;

	public override EElementType EElementType => EElementType.ChangeMaterialParams;

	public override Type RuntimeType => typeof(ChangeMaterialParamsElement);
}
