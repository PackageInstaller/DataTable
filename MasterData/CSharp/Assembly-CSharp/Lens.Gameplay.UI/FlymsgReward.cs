using System;
using DG.Tweening;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgReward : FlymsgListModule<CellRewardMsg, CellRewardParamOptions>
{
	private WaitForSeconds[] waitForSeconds_1;

	private WaitForSeconds waitForSeconds_2;

	private WaitForSeconds waitForSeconds_3;

	private const int MAX = 5;

	private RectTransform moveRoot;

	private LCustomTween customTween;

	private float moveRootPosY;

	public override void Created()
	{
		base.Created();
		source = bind.GetComponent<RectTransform>("cell").gameObject;
		moveRoot = gameObject.transform.parent.Find("rectArea/rewardMoveRoot") as RectTransform;
		waitForSeconds_1 = new WaitForSeconds[5]
		{
			new WaitForSeconds(0.2f),
			new WaitForSeconds(0.3f),
			new WaitForSeconds(0.4f),
			new WaitForSeconds(0.5f),
			new WaitForSeconds(0.75f)
		};
		waitForSeconds_2 = new WaitForSeconds(0.885f);
		waitForSeconds_3 = new WaitForSeconds(0.28f);
		customTween = moveRoot.gameObject.GetComponent<LCustomTween>();
		moveRootPosY = 0f;
	}

	protected override void SetData(CellRewardMsg cell, CellRewardParamOptions msg)
	{
		cell.waitForSeconds_1 = waitForSeconds_1[Math.Clamp(msg.quality, 0, waitForSeconds_1.Length - 1)];
		cell.waitForSeconds_2 = waitForSeconds_2;
		cell.waitForSeconds_3 = waitForSeconds_3;
		cell.OnPrepare = FillRewardTween;
		if (children.Count < 5)
		{
			return;
		}
		for (int i = 0; i < children.Count && children.Count - i >= 5; i++)
		{
			if (!children.GetCellAt(i).waitingClose)
			{
				children.GetCellAt(i).RewardFlowEnd();
				break;
			}
		}
	}

	private void FillRewardTween()
	{
		CellRewardMsg cellAt = children.GetCellAt(children.Count - 1);
		if (cellAt != null)
		{
			RectTransform obj = cellAt.gameObject.transform as RectTransform;
			obj.SetParent(moveRoot);
			obj.anchoredPosition = new Vector2(7f, 35f - moveRootPosY);
			moveRootPosY -= 51f;
			customTween.DoKill_NoGCAlloc();
			customTween.DOLocalMoveY_NoGCAlloc(moveRootPosY, 0.333f, null, Ease.OutCubic);
		}
		else
		{
			moveRootPosY = 0f;
			moveRoot.anchoredPosition = Vector2.zero;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		customTween.DoKill_NoGCAlloc();
		moveRootPosY = 0f;
	}
}
