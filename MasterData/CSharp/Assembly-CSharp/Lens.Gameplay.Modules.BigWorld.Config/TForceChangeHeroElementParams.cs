using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("强制切换主控角色")]
public class TForceChangeHeroElementParams : TElementParams
{
	public int heroIndex;

	public override EElementType EElementType => EElementType.LockHpElement;

	public override Type RuntimeType => typeof(ForceChangeHeroElement);
}
