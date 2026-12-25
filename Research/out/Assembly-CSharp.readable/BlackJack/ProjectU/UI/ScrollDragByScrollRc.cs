using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ScrollDragByScrollRc : IScrollWheel
{
	public ScrollRect mRc;

	public Vector3 velocity => mRc.velocity;

	public UnityEvent<Vector2> evt => mRc.onValueChanged;
}
