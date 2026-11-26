using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

[InputBinder(typeof(LButton))]
[InputBinder(typeof(LDragButton))]
public enum ELButtonInputBinderType
{
	onClick,
	onDoubleClick,
	onLongClick,
	onLongPress,
	onPointerEnter,
	OnPointerLeave
}
