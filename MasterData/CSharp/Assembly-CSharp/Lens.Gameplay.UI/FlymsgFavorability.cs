using System;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgFavorability : FlymsgListModule<CellFavorability, FlymsgFavorability.FavorabilityMsg>
{
	public class FavorabilityMsg
	{
		public string targetTip;

		public string valueTip;
	}

	private float[] tweenSize = new float[3] { 1f, 0.9f, 0.8f };

	private float[] tweenPos = new float[3] { 350f, 450f, 560f };

	public override void Created()
	{
		base.Created();
		source = bind.GetComponent<RectTransform>("cell").gameObject;
	}

	protected override void SetData(CellFavorability cell, FavorabilityMsg msg)
	{
		base.SetData(cell, msg);
		for (int i = 0; i < 3; i++)
		{
			int num = Math.Clamp(i, 0, tweenPos.Length - 1);
			int num2 = Math.Clamp(i, 0, tweenSize.Length - 1);
			children.GetCellAt(children.Count - i - 1)?.MoveTween(tweenPos[num], tweenSize[num2]);
		}
	}
}
