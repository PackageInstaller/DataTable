using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("复活")]
public class TReviveElementParams : TElementParams
{
	public override EElementType EElementType => EElementType.Revive;

	public override Type RuntimeType => typeof(ReviveElement);
}
