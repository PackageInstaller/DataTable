using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("清除自身血量衰减累计数值元素")]
public class TClearBloodDecayCountElementParams : TElementParams
{
	[Label("目标元素ID")]
	public int targetElementId;

	public override EElementType EElementType => EElementType.ClearBloodDecayCount;

	public override Type RuntimeType => typeof(ClearBloodDecayCountElement);
}
