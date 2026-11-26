using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("改变索敌目标")]
public class TChangeLockTargetElementParams : TElementParams
{
	public EEntityElementalType lockElementType;

	public bool immediate;

	public bool onlyLockSelect;

	public int battlePropertyType;

	public EBattlePropertyPriority battlePropertyPriority = EBattlePropertyPriority.Max;

	public EPetType petType = EPetType.Normal;

	public override EElementType EElementType => EElementType.ChangeLockTargetElement;

	public override Type RuntimeType => typeof(ChangeLockTargetElement);
}
