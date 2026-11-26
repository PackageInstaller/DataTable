using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("护盾血条")]
public class TShieldBarElementParams : TElementParams
{
	public int shieldElementid;

	public float shieldBarExistTime;

	public override EElementType EElementType => EElementType.ShieldBarElement;

	public override Type RuntimeType => typeof(ShieldBarElement);
}
