using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("改变当前Break")]
public class TChangeBreakParams : TElementParams
{
	public bool forceChange;

	public override EElementType EElementType => EElementType.ChangeBreak;

	public override Type RuntimeType => typeof(ChangeBreakElement);
}
