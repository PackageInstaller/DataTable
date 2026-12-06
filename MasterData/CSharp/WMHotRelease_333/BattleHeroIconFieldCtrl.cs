using DG.Tweening;
using UnityEngine;

public class BattleHeroIconFieldCtrl : HotBehaviour
{
	public RectTransform FieldRect;

	public RectTransform Btn;

	public void ShowHead(Vector2 maxFieldSize)
	{
		FieldRect.DOSizeDelta(maxFieldSize, 0.5f).OnComplete(() =>
		{
		});
	}

	public void SetUIOnUnitLeave(Vector2 maxFieldSize)
	{
	}
}
