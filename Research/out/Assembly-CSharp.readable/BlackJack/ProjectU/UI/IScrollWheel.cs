using UnityEngine;
using UnityEngine.Events;

namespace BlackJack.ProjectU.UI;

public interface IScrollWheel
{
	Vector3 velocity { get; }

	UnityEvent<Vector2> evt { get; }
}
