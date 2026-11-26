using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("隐身元素")]
public class StealthElementParamas : TElementParams
{
	public bool hitExitStealth = true;

	public EStealthType stealthType;

	public int time;

	public float transitionTime;

	public float exitTransitionTime;

	public bool cannotBeSelected;

	public bool threatDisabled;

	public bool ignoreCollision;

	public bool cannotLookAt;

	public bool alertDisabled;

	public int percent;

	public int remotePercent;

	public override EElementType EElementType => EElementType.Stealth;

	public override Type RuntimeType => typeof(StealthElement);
}
