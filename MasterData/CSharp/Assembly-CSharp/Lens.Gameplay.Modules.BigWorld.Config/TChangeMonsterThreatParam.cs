using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("修改对目标怪物的仇恨值")]
public class TChangeMonsterThreatParam : TElementParams
{
	public override EElementType EElementType => EElementType.ChangeMonsterThreat;

	public override Type RuntimeType => typeof(ChangeMonsterThreatElement);
}
