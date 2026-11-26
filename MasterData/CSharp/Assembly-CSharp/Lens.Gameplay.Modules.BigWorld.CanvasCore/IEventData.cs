using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore;

public interface IEventData
{
	GameObject receiver { get; }

	object sender { get; }

	object valueBoxed { get; }
}
