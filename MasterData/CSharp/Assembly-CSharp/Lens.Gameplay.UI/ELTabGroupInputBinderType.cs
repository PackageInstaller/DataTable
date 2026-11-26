using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

[InputBinder(typeof(LTabGroup))]
public enum ELTabGroupInputBinderType
{
	onNext,
	onPrev,
	onNextCycle,
	onPrevCycle
}
