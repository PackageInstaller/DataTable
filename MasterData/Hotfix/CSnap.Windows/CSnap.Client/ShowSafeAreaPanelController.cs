using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ShowSafeAreaPanelController : APanelController
{
	private MonoShowSafeAreaPanelController monoData;

	private CanvasScaler _canvasScaler;

	protected override void OnInit()
	{
		_canvasScaler = MonoSingleton<UIViewManager>.Instance.UIFrame.GetComponent<CanvasScaler>();
	}

	protected override void OnOpen()
	{
		ShowLog();
		SetSafeAreaImg();
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void ShowLog()
	{
		monoData.txtScreen.SetText($"SafeArea X:{Screen.safeArea.x} xMax:{Screen.safeArea.xMax} xMin:{Screen.safeArea.xMin}\n" + $"SafeArea Y:{Screen.safeArea.y} yMax:{Screen.safeArea.yMax} yMin:{Screen.safeArea.yMin}\n" + $"SafeArea Size:{Screen.safeArea.size.x} , {Screen.safeArea.size.y}\n" + $"SafeArea Width:{Screen.safeArea.width} Height:{Screen.safeArea.height}\n" + $"SafeArea Position:{Screen.safeArea.position.x} , {Screen.safeArea.position.y}\n" + $"Screen a Width:{Screen.width} Height:{Screen.height}");
	}

	private void SetSafeAreaImg()
	{
		float num = (float)Screen.width / (float)Screen.height;
		Vector2 referenceResolution = _canvasScaler.referenceResolution;
		float matchWidthOrHeight = _canvasScaler.matchWidthOrHeight;
		float b = referenceResolution.y * num;
		float a = referenceResolution.x / num;
		float num2 = Mathf.Lerp(referenceResolution.x, b, matchWidthOrHeight);
		float num3 = Mathf.Lerp(a, referenceResolution.y, matchWidthOrHeight);
		float x = Screen.safeArea.width / (float)Screen.width * num2;
		float y = Screen.safeArea.height / (float)Screen.height * num3;
		RectTransform component = monoData.imgSafeArea.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(x, y);
		RectTransform component2 = monoData.SafeAreaAdjuster.GetComponent<RectTransform>();
		monoData.txtScreenWidth.SetText($"Screen Width:{Screen.width}");
		monoData.txtScreenHeight.SetText($"Screen Height:{Screen.height}");
		monoData.txtAdjusterWidth.SetText($"Adjuster Width:{component2.rect.width / num2 * (float)Screen.width}");
		monoData.txtAdjusterHeight.SetText($"Adjuster Height:{component2.rect.height / num3 * (float)Screen.height}");
		monoData.txtSafeAreaWidth.SetText($"SafeArea Width:{Screen.safeArea.width}");
		monoData.txtSafeAreaHeight.SetText($"SafeArea Height:{Screen.safeArea.height}");
		AdjustTransformWidth(monoData.lineDisX1.GetComponent<RectTransform>(), component2, monoData.txtDisX1, num2);
		AdjustTransformWidth(monoData.lineDisX2.GetComponent<RectTransform>(), component, monoData.txtDisX2, num2);
		UIUtils.SetActive(monoData.lineDisY1.gameObject, flag: false);
		UIUtils.SetActive(monoData.lineDisY2.gameObject, flag: false);
	}

	private void AdjustTransformWidth(RectTransform trans, RectTransform target, UITextMeshPro text, float effectiveRefWidth)
	{
		RectTransform obj = trans.parent as RectTransform;
		Vector2 vector = obj.InverseTransformPoint(trans.position);
		Vector3[] array = new Vector3[4];
		target.GetWorldCorners(array);
		Vector2 vector2 = (array[0] + array[1]) * 0.5f;
		float size = ((Vector2)obj.InverseTransformPoint(vector2)).x - vector.x;
		Vector2 anchoredPosition = trans.anchoredPosition;
		trans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
		trans.anchoredPosition = new Vector2(anchoredPosition.x, trans.anchoredPosition.y);
		string text2 = (trans.rect.width / effectiveRefWidth * (float)Screen.width).ToString();
		text.SetText(text2);
	}

	private void AdjustTransformHeight(RectTransform trans, RectTransform target, UITextMeshPro text, float effectiveRefHeight)
	{
		trans.anchorMin = new Vector2(0.5f, 1f);
		trans.anchorMax = new Vector2(0.5f, 1f);
		Vector3[] array = new Vector3[4];
		trans.GetWorldCorners(array);
		Vector2 vector = (array[1] + array[2]) * 0.5f;
		Vector3[] array2 = new Vector3[4];
		target.GetWorldCorners(array2);
		Vector2 vector2 = (array2[1] + array2[2]) * 0.5f;
		float num = vector.y - vector2.y;
		trans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num);
		trans.anchoredPosition = new Vector2(0f, (0f - num) * 0.5f);
		string text2 = (trans.rect.height / effectiveRefHeight * (float)Screen.height).ToString();
		text.SetText(text2);
	}

	private void OnBtnCloseClick()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoShowSafeAreaPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
	}
}
