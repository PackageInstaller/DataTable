using DG.Tweening;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgPetEatFinish : FlymsgListModule<CellPetEatFinish, PetEatInfo>
{
	private RectTransform moveRoot;

	private LCustomTween customTween;

	private float moveRootPosY;

	private WaitForSeconds waitForSeconds_1;

	private WaitForSeconds waitForSeconds_2;

	private WaitForSeconds waitForSeconds_3;

	public override void Created()
	{
		base.Created();
		source = bind.GetComponent<RectTransform>("cell").gameObject;
		moveRoot = gameObject.transform.parent.Find("rectArea/petEatFinishMoveRoot") as RectTransform;
		customTween = moveRoot.gameObject.GetComponent<LCustomTween>();
		waitForSeconds_1 = new WaitForSeconds(0.165f);
		waitForSeconds_2 = new WaitForSeconds(1.335f);
		waitForSeconds_3 = new WaitForSeconds(0.28f);
		moveRootPosY = 0f;
	}

	protected override void SetData(CellPetEatFinish cell, PetEatInfo m)
	{
		cell.waitForSeconds_1 = waitForSeconds_1;
		cell.waitForSeconds_2 = waitForSeconds_2;
		cell.waitForSeconds_3 = waitForSeconds_3;
		cell.OnPrepare = OnChildLoadComplete;
	}

	private void OnChildLoadComplete()
	{
		CellPetEatFinish cellAt = children.GetCellAt(children.Count - 2);
		if (cellAt != null)
		{
			RectTransform obj = cellAt.gameObject.transform as RectTransform;
			obj.SetParent(moveRoot);
			obj.anchoredPosition = new Vector2(0f, -35f - moveRootPosY);
			moveRootPosY -= 45f;
			customTween.DoKill_NoGCAlloc();
			customTween.DOLocalMoveY_NoGCAlloc(moveRootPosY, 0.333f, null, Ease.OutCubic);
		}
		else
		{
			moveRootPosY = 0f;
			moveRoot.anchoredPosition = Vector2.zero;
		}
	}
}
