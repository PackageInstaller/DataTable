using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

[InputBinder(typeof(LToggleGroup))]
public enum ELToggleGroupInputBinderType
{
	onNext,
	onPrev,
	onNextCycle,
	onPrevCycle
}
