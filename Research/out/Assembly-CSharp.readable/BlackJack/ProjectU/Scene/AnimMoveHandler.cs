using System;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class AnimMoveHandler : MonoBehaviour
{
	public Action<GameObject> actionOnAnimatorMove;

	protected void OnAnimatorMove()
	{
		if (actionOnAnimatorMove != null)
		{
			actionOnAnimatorMove(gameObject);
		}
	}
}
