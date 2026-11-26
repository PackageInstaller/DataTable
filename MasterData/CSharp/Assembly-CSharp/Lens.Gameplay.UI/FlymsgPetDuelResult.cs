using DG.Tweening;
using Lens.Gameplay.UI.PetDuel;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgPetDuelResult : FlymsgListModule<CellFlymsgPetDuelResult, PetDuelResultNotifyData>
{
	public override void Created()
	{
		base.Created();
		source = bind.GetComponent<RectTransform>("cell").gameObject;
	}

	protected override void SetData(CellFlymsgPetDuelResult cell, PetDuelResultNotifyData msg)
	{
		for (int i = 0; i < children.Count; i++)
		{
			int num = (children.Count - i) * 50;
			CellFlymsgPetDuelResult cellAt = children.GetCellAt(i);
			cellAt.moveTween?.Kill();
			cellAt.moveTween = cellAt.gameObject.transform.DOLocalMoveY(num, 0.33f);
			cellAt.moveTween.SetEase(Ease.OutQuart);
		}
	}
}
