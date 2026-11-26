using UnityEngine;

namespace Lens.Gameplay.Story;

public enum PlayStoryMode
{
	[InspectorName("Callback(回调)")]
	Callback,
	[InspectorName("Interrupt(打断)")]
	Interrupt
}
