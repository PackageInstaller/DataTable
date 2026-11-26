using DG.Tweening;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgPetFavorLevelUp : FlymsgListModule<CellPetFavorLevelUp, FlymsgPetFavorLevelUp.PetFavorLevelUpMsg>
{
	public class PetFavorLevelUpMsg
	{
		public ulong petGuid;

		public bool isLeft;
	}

	private RectTransform moveRoot;

	private RectTransform moveRootLeft;

	private LCustomTween customTween;

	private LCustomTween customTweenLeft;

	private float moveRootPosY;

	private bool isLeft;

	private WaitForSeconds waitForSeconds_1;

	private WaitForSeconds waitForSeconds_2;

	private WaitForSeconds waitForSeconds_3;

	public override void Created()
	{
		base.Created();
		source = bind.GetComponent<RectTransform>("cell").gameObject;
		moveRoot = gameObject.transform.parent.Find("rectArea/petFavorLevelUpMoveRoot") as RectTransform;
		moveRootLeft = gameObject.transform.parent.Find("rectArea_Left/petFavorLevelUpMoveRoot") as RectTransform;
		customTween = moveRoot.gameObject.GetComponent<LCustomTween>();
		customTweenLeft = moveRootLeft.gameObject.GetComponent<LCustomTween>();
		moveRootPosY = 0f;
		waitForSeconds_1 = new WaitForSeconds(0.165f);
		waitForSeconds_2 = new WaitForSeconds(1.335f);
		waitForSeconds_3 = new WaitForSeconds(0.28f);
	}

	protected override void SetData(CellPetFavorLevelUp cell, PetFavorLevelUpMsg msg)
	{
		cell.waitForSeconds_1 = waitForSeconds_1;
		cell.waitForSeconds_2 = waitForSeconds_2;
		cell.waitForSeconds_3 = waitForSeconds_3;
		cell.OnPrepare = OnPrepareCell;
		isLeft = msg.isLeft;
	}

	private void OnPrepareCell()
	{
		CellPetFavorLevelUp cellAt = children.GetCellAt(children.Count - 2);
		if (isLeft)
		{
			isLeft = false;
			children.GetCellAt(children.Count - 1).gameObject.transform.SetParent(moveRootLeft);
		}
		else if (cellAt != null)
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
