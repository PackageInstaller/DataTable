using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class IKInfoBehaviorData : SkillBehaviorData
{
	public float lookAtAngelLimit;

	public float maxRootAngel;

	public float targetSwitchSmoothTime;

	public float weightSmoothTime;

	public string target = "";

	public float rotateAngelLimit;

	public override Type runtimeType => typeof(IKInfoBehavior);

	public override bool runOnRemote => true;
}
