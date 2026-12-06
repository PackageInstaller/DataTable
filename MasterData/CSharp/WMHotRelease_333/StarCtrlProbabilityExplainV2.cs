using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StarCtrlProbabilityExplainV2 : HotBehaviour
{
	public RectTransform Rect;

	public Image Stars;

	public Transform Line;

	public Text Number;

	public GridLayoutGroup CardGroup;

	private Vector2 _tempSize = Vector2.zero;

	public static StarCtrlProbabilityExplainV2 GetItem(GameObject parent, int index)
	{
		return LogicUtils.AddChild<StarCtrlProbabilityExplainV2>(parent.transform, "ScenePrefabs/DrawCard/StarCtrlProbabilityExplainV2.prefab", -1, $"Item_{index}", isSetSizeZero: false);
	}

	public void ShowItem(int star, int number, bool isEnd, List<int> cardList, float relativeNum, Dictionary<int, int> cardUpDic, bool isHot = false)
	{
		Line.gameObject.SetActive(!isEnd);
		string text = star.ToString();
		string spriteName = "ui-ckzt-" + text;
		WMResourcesHelper.LoadSpriteToImage(Stars, "ProbabilityExplainDialog", spriteName);
		RectTransform component = Stars.GetComponent<RectTransform>();
		if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			component.sizeDelta = new Vector2(800f, component.sizeDelta.y);
		}
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			Number.GetComponent<RectTransform>().anchoredPosition = new Vector3(552f, -30f, 0f);
			Number.GetComponent<RectTransform>().sizeDelta = new Vector2(414f, 34f);
			Number.alignment = TextAnchor.MiddleCenter;
		}
		if (star >= 4 && isHot)
		{
			Number.text = string.Format(HotBehaviour.LANG("1070"), star, relativeNum.ToString("#.#"));
		}
		else
		{
			Number.text = string.Format(HotBehaviour.LANG("1070"), star, 100);
		}
		for (int i = 0; i < cardList.Count; i++)
		{
			ProbabilityCardItemCtrl.Show(CardGroup.gameObject, cardList.get_Item(i), cardUpDic.ContainsKey(cardList.get_Item(i)), star);
		}
		SetSize(cardList, isEnd);
	}

	private void SetSize(List<int> cardList, bool isEnd)
	{
		_tempSize.x = Rect.sizeDelta.x;
		_tempSize.y = Rect.sizeDelta.y;
		RectTransform rectTransform = CardGroup.transform as RectTransform;
		int num = (int)Mathf.Floor(rectTransform.sizeDelta.x / (CardGroup.cellSize.x + CardGroup.spacing.x));
		CardGroup.constraintCount = num;
		float y = SetGrid(num, cardList.Count, isEnd, Rect, CardGroup);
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
		num3 += 148f;
		parentRect.SetSizeWithCurrentAnchors(axis, num3);
		return num3;
	}
}
