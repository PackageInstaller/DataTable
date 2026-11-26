using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("广播事件")]
public class TBoardCastElementParams : TElementParams
{
	[Label("事件类型")]
	public ElementBoardCastEventType eventType = ElementBoardCastEventType.CastHitTarget;

	[Label("事件自定义值")]
	public int eventValue;

	public override EElementType EElementType => EElementType.BoardCastElement;

	public override Type RuntimeType => typeof(BoardCastElement);
}
