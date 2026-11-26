using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("改变奇波对战当前Cost值")]
public class TChangeKiBoVersusCostParams : TElementParams
{
	public override EElementType EElementType => EElementType.ChangeKiBoVersusCostElement;

	public override Type RuntimeType => typeof(ChangeKiBoVersusCostElement);
}
