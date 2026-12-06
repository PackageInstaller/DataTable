using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StarCtrlProbabilityExplain : HotBehaviour
{
	public RectTransform Rect;

	public Image Stars;

	public Text Number;

	public GridLayoutGroup Right;

	public Transform Line;

	private Vector2 _tempSize = Vector2.zero;

	public static StarCtrlProbabilityExplain GetItem(GameObject parent, int index)
	{
		return LogicUtils.AddChild<StarCtrlProbabilityExplain>(parent.transform, "ScenePrefabs/DrawCard/StarCtrlProbabilityExplain.prefab", -1, $"Item_{index}", isSetSizeZero: false);
	}

	public void ShowItem(int star, int number, bool isEnd, List<int> cardList)
	{
		Line.gameObject.SetActive(!isEnd);
		string arg = star.ToString();
		string spriteName = $"UI-ck-{arg}x";
		WMResourcesHelper.LoadSpriteToImage(Stars, "ProbabilityExplainDialog", spriteName);
		Stars.SetNativeSize();
		Number.text = number + "%";
		for (int i = 0; i < cardList.Count; i++)
		{
			CardCtrlProbabilityExplain item = CardCtrlProbabilityExplain.GetItem(Right.gameObject);
			item.ShowCard(star, cardList.get_Item(i));
		}
		SetSize(cardList, isEnd);
	}

	private void SetSize(List<int> cardList, bool isEnd)
	{
		_tempSize.x = Rect.sizeDelta.x;
		_tempSize.y = Rect.sizeDelta.y;
		RectTransform rectTransform = Right.transform as RectTransform;
		int num = (int)Mathf.Floor(rectTransform.sizeDelta.x / (Right.cellSize.x + Right.spacing.x));
		Right.constraintCount = num;
		float y = SetGrid(num, cardList.Count, isEnd, Rect, Right);
		_tempSize.y = y;
	}

	private float SetGrid(int num, int childCount, bool isEnd, RectTransform parentRect, GridLayoutGroup grid)
	{
		int num2 = (childCount + num - 1) / num;
		float num3 = 0f;
		RectTransform.Axis axis = RectTransform.Axis.Horizontal;
		switch (grid.constraint)
		{
		case GridLayoutGroup.Constraint.FixedColumnCount:
			num3 = (float)num2 * grid.cellSize.y;
			num3 += (float)(num2 - 1) * grid.spacing.y;
			num3 += (float)(grid.padding.top + grid.padding.bottom);
			axis = RectTransform.Axis.Vertical;
			break;
		case GridLayoutGroup.Constraint.FixedRowCount:
			num3 = (float)num2 * grid.cellSize.x;
			num3 += (float)(num2 - 1) * grid.spacing.x;
			num3 += (float)(grid.padding.left + grid.padding.right);
			axis = RectTransform.Axis.Horizontal;
			break;
		default:
			Debug.LogError(grid.name + "的约束为：Flexibl！");
			break;
		}
		if (!isEnd)
		{
			num3 += 32f;
		}
		parentRect.SetSizeWithCurrentAnchors(axis, num3);
		return num3;
	}
}
