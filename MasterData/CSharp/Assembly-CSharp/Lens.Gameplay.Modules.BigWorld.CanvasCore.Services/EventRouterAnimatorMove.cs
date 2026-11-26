using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Services;

public class EventRouterAnimatorMove : MonoBehaviour
{
	public event EventRouter.EventDelegate onAnimatorMove;

	private void OnAnimatorMove()
	{
		if (onAnimatorMove != null)
		{
			onAnimatorMove(new EventData(gameObject, this));
		}
	}
}
