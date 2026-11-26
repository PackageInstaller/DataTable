using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Obsolete("仅供旧数据序列化使用，请使用Lens.Gameplay.ECompositeAbortType")]
public enum EAbortType
{
	None,
	Self,
	LowerPriority,
	Both
}
