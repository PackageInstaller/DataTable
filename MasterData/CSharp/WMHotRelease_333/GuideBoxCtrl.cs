using UnityEngine;
using UnityEngine.UI;

public class GuideBoxCtrl : HotBehaviour
{
	public RectTransform Box;

	public Text TipText;

	public Transform Tangle;

	public static GuideBoxCtrl GetItem(Transform parent, Vector2 boxPos, Vector2 boxSize, string textTip, Vector2 textPos, Vector2 textSize, Vector2 tanglePos, Vector3 TangleDirection)
	{
		GuideBoxCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/UICommon/GuideBox.prefab", -1, string.Empty).GetHotComponent<GuideBoxCtrl>();
		hotComponent.Init(boxPos, boxSize, textTip, textPos, textSize, tanglePos, TangleDirection);
		return hotComponent;
	}

	public void Init(Vector2 boxPos, Vector2 boxSize, string textTip, Vector2 textPos, Vector2 textSize, Vector2 tanglePos, Vector3 TangleDirection)
	{
		Box.localPosition = boxPos;
		Box.sizeDelta = boxSize;
		TipText.text = textTip;
		TipText.transform.localPosition = textPos;
		TipText.rectTransform.sizeDelta = textSize;
		Tangle.localPosition = tanglePos;
		Tangle.eulerAngles = TangleDirection;
	}
}
