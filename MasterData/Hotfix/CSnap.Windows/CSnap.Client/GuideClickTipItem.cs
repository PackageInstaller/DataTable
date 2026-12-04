using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class GuideClickTipItem : AUIItemView
{
	public UITextMeshPro txtDes;

	private Vector3 sourcePos;

	private float localOffsetX;

	private float localOffsetY;

	private int XReverse;

	public float minWidth = 100f;

	public float maxWidth = 300f;

	public float minHeight = 50f;

	public float maxHeight = 200f;

	public float leftMargin = 10f;

	public float rightMargin = 10f;

	public float topMargin = 5f;

	public float bottomMargin = 5f;

	public float currentFontSize = 24f;

	private RectTransform rectTransform;

	private bool startUpdate;

	protected override void OnOpen()
	{
		GetComponent<Canvas>().sortingLayerName = "UI";
		Signals.Get<GuideClickTipDataChangeSignal>().AddListener(ChangeContent);
		AddUpdate();
		rectTransform = GetComponent<RectTransform>();
	}

	protected override void OnClose()
	{
		startUpdate = false;
		rectTransform = null;
		RemoveUpdate();
		Signals.Get<GuideClickTipDataChangeSignal>().RemoveListener(ChangeContent);
	}

	public void ChangeContent(GuideClickTipPanelParameterData data)
	{
		transform.SetParent(data.ParentTrans);
		gameObject.SetActive(data.LanguageId != 0);
		if (data.LanguageId != 0)
		{
			txtDes.SetText((ulong)data.LanguageId);
			txtDes.GetComponent<UILanguageText>().textId = (ulong)data.LanguageId;
			minWidth = data.MinWidth;
			maxWidth = data.MaxWidth;
			minHeight = data.MinHeight;
			maxHeight = data.MaxHeight;
			leftMargin = data.LeftMargin;
			rightMargin = data.RightMargin;
			topMargin = data.TopMargin;
			bottomMargin = data.BottomMargin;
			currentFontSize = data.CurrentFontSize;
			txtDes.fontSize = currentFontSize;
			XReverse = data.XReverse;
			InitPos(data.Pos, data.X, data.Y);
			startUpdate = true;
		}
	}

	private void InitPos(Vector3 posData, float offsetX, float offsetY)
	{
		Vector3 localPosition = (transform.parent as RectTransform).InverseTransformPoint(posData);
		localPosition.x += offsetX * (float)XReverse;
		localPosition.y += offsetY;
		GetComponent<RectTransform>().localPosition = localPosition;
		LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
	}

	private void AutoFixPosition(RectTransform targetTrans, Vector2 pos)
	{
		int num = 100;
		Vector2 vector = new Vector2(Screen.width, Screen.height);
		pos.x = Mathf.Clamp(min: (0f - vector.x) / 2f + targetTrans.rect.width / 2f + (float)num, max: vector.x / 2f - targetTrans.rect.width / 2f - (float)num, value: pos.x);
		float min = (0f - vector.y) / 2f + targetTrans.rect.height / 2f + (float)num;
		float max = vector.y / 2f - targetTrans.rect.height / 2f - (float)num;
		pos.y = Mathf.Clamp(pos.y, min, max);
		targetTrans.localPosition = new Vector3(pos.x, pos.y, 0f);
	}

	protected override void OnUpdate()
	{
		if (startUpdate)
		{
			AdjustSize();
		}
	}

	private void AdjustSize()
	{
		if ((object)rectTransform == null)
		{
			rectTransform = GetComponent<RectTransform>();
		}
		txtDes.enableAutoSizing = false;
		float size = maxWidth - (leftMargin + rightMargin);
		txtDes.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
		txtDes.ForceMeshUpdate();
		float num = txtDes.preferredWidth + leftMargin + rightMargin;
		float value = txtDes.preferredHeight + topMargin + bottomMargin;
		float num2 = Mathf.Clamp(num, minWidth, maxWidth);
		float num3 = Mathf.Clamp(value, minHeight, maxHeight);
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num2);
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num3);
		txtDes.enableWordWrapping = num > maxWidth;
		txtDes.rectTransform.sizeDelta = new Vector2(num2 - (leftMargin + rightMargin), num3 - (topMargin + bottomMargin));
		txtDes.rectTransform.anchoredPosition = new Vector2(leftMargin - rightMargin, 0f - (topMargin - bottomMargin)) / 2f;
	}
}
