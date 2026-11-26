using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("锁血")]
public class TLockHpElementParams : TElementParams
{
	public int duration;

	public int hpPercent;

	public int hpFull;

	public bool lockTotalHp;

	public override EElementType EElementType => EElementType.LockHpElement;

	public override Type RuntimeType => typeof(LockHpElement);
}
