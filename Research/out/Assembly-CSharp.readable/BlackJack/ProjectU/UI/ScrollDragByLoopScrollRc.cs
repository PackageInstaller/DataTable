using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ScrollDragByLoopScrollRc : IScrollWheel
{
	public LoopScrollRect mRc;

	public Vector3 velocity => mRc.velocity;

	public UnityEvent<Vector2> evt => mRc.onValueChanged;
}
