using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PuzzleAdvEntity : Entity
{
	public PuzzleBehaviorController controller { get; private set; }

	public override void OnLoadComplete()
	{
		base.OnLoadComplete();
		controller = gameObject.GetComponent<PuzzleBehaviorController>();
	}

	public void SetSortingOrder(ExCanvas canvas)
	{
		foreach (Renderer renderer in controller.renderers)
		{
			renderer.sortingLayerName = canvas.sortingLayerName;
			renderer.sortingOrder = canvas.sortingOrder + 1;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		controller = null;
	}
}
