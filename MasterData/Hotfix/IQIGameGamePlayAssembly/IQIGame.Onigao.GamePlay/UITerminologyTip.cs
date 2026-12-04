using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UITerminologyTip : UIBaseWindow
{
	protected class UIB_UITerminologyTip
	{
		public ExButtonBack button_Close { get; protected set; }

		public GameObject panel_WithImage { get; protected set; }

		public ExText text_TitleWithImg { get; protected set; }

		public ExText text_DesWithImg { get; protected set; }

		public ExText text_TitleNoneImg { get; protected set; }

		public ExText text_DesNoneImg { get; protected set; }

		public ExRawImage image_Icon { get; protected set; }

		public GameObject panel_NoneImage { get; protected set; }

		public RectTransform panel_NoneRect { get; protected set; }

		public ScrollRect withImageScrollRect { get; protected set; }

		public ScrollRect noneImageScrollRect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("button_Close", out var value);
			button_Close = value;
			__binding.TryGetVariableValue<GameObject>("panel_WithImage", out var value2);
			panel_WithImage = value2;
			__binding.TryGetVariableValue<ExText>("text_TitleWithImg", out var value3);
			text_TitleWithImg = value3;
			__binding.TryGetVariableValue<ExText>("text_DesWithImg", out var value4);
			text_DesWithImg = value4;
			__binding.TryGetVariableValue<ExText>("text_TitleNoneImg", out var value5);
			text_TitleNoneImg = value5;
			__binding.TryGetVariableValue<ExText>("text_DesNoneImg", out var value6);
			text_DesNoneImg = value6;
			__binding.TryGetVariableValue<ExRawImage>("image_Icon", out var value7);
			image_Icon = value7;
			__binding.TryGetVariableValue<GameObject>("panel_NoneImage", out var value8);
			panel_NoneImage = value8;
			__binding.TryGetVariableValue<RectTransform>("panel_NoneRect", out var value9);
			panel_NoneRect = value9;
			__binding.TryGetVariableValue<ScrollRect>("withImageScrollRect", out var value10);
			withImageScrollRect = value10;
			__binding.TryGetVariableValue<ScrollRect>("noneImageScrollRect", out var value11);
			noneImageScrollRect = value11;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UITerminologyTip",
		layer = EUILayer.Pop
	};

	private int _cfgTerminologyID;

	private Vector2 _screenPosition;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UITerminologyTip ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UITerminologyTip();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_TerminologyTip uD_TerminologyTip = data as UD_TerminologyTip;
		_cfgTerminologyID = uD_TerminologyTip.cfgTerminologyID;
		_screenPosition = uD_TerminologyTip.screenPosition;
		RefreshView();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(OnClickBtnClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickBtnClose()
	{
		Close();
	}

	private void RefreshView()
	{
		CfgTerminology cfgTerminology = TableCenter.terminology.Get(_cfgTerminologyID);
		if (cfgTerminology == null)
		{
			ui.panel_WithImage.SetActive(value: false);
			ui.panel_NoneImage.SetActive(value: false);
			return;
		}
		bool flag = !string.IsNullOrEmpty(cfgTerminology.Image);
		ui.panel_WithImage.SetActive(flag);
		ui.panel_NoneImage.SetActive(!flag);
		if (flag)
		{
			ui.text_TitleWithImg.text = cfgTerminology.Name;
			ui.text_DesWithImg.text = ui.text_DesWithImg.FormationPunctuationInLine(cfgTerminology.Describe);
			SetRawImageTexture(ui.image_Icon, cfgTerminology.Image_fullPath);
		}
		else
		{
			ui.text_TitleNoneImg.text = cfgTerminology.Name;
			ui.text_DesNoneImg.text = ui.text_DesNoneImg.FormationPunctuationInLine(cfgTerminology.Describe);
			float y = Mathf.Clamp(ui.text_DesNoneImg.preferredHeight + APITerminologyTip.textTopY, APITerminologyTip.textMinHeight, APITerminologyTip.textMaxHeight);
			Vector2 sizeDelta = ui.panel_NoneRect.sizeDelta;
			sizeDelta.y = y;
			ui.panel_NoneRect.sizeDelta = sizeDelta;
		}
		RefreshPosition();
		ResetScrollPosition(flag);
	}

	private void ResetScrollPosition(bool hasImage)
	{
		ScrollRect scrollRect = (hasImage ? ui.withImageScrollRect : ui.noneImageScrollRect);
		if (!(scrollRect == null))
		{
			scrollRect.StopMovement();
			Canvas.ForceUpdateCanvases();
			scrollRect.verticalNormalizedPosition = 1f;
		}
	}

	private void RefreshPosition()
	{
		RectTransform rectTransform = (ui.panel_WithImage.activeSelf ? (ui.panel_WithImage.transform as RectTransform) : ui.panel_NoneRect);
		if (rectTransform == null)
		{
			return;
		}
		RectTransform rectTransform2 = rectTransform.parent as RectTransform;
		if (rectTransform2 == null)
		{
			return;
		}
		Vector2 vector = ManagerCenter.UI.Screen2UIPosition(_screenPosition, rectTransform2);
		Vector2 size = rectTransform.rect.size;
		Vector2 pivot = rectTransform.pivot;
		Rect rect = rectTransform2.rect;
		rect.xMin += APITerminologyTip.screenPadding;
		rect.xMax -= APITerminologyTip.screenPadding;
		rect.yMin += APITerminologyTip.screenPadding;
		rect.yMax -= APITerminologyTip.screenPadding;
		Vector2[] array = new Vector2[4]
		{
			new Vector2(vector.x, vector.y + APITerminologyTip.positionGap + size.y * pivot.y),
			new Vector2(vector.x, vector.y - APITerminologyTip.positionGap - size.y * (1f - pivot.y)),
			new Vector2(vector.x + APITerminologyTip.positionGap + size.x * pivot.x, vector.y),
			new Vector2(vector.x - APITerminologyTip.positionGap - size.x * (1f - pivot.x), vector.y)
		};
		Vector2 anchoredPosition = array[0];
		float num = float.MaxValue;
		for (int i = 0; i < array.Length; i++)
		{
			float num2 = CalculateOverflow(array[i], size, pivot, rect);
			if (num2 <= Mathf.Epsilon)
			{
				anchoredPosition = array[i];
				break;
			}
			if (num2 < num)
			{
				num = num2;
				anchoredPosition = array[i];
			}
		}
		anchoredPosition.x = ClampPanelPosition(anchoredPosition.x, size.x, pivot.x, rect.xMin, rect.xMax);
		anchoredPosition.y = ClampPanelPosition(anchoredPosition.y, size.y, pivot.y, rect.yMin, rect.yMax);
		rectTransform.anchoredPosition = anchoredPosition;
	}

	private static float CalculateOverflow(Vector2 position, Vector2 size, Vector2 pivot, Rect availableRect)
	{
		float num = position.x - size.x * pivot.x;
		float num2 = num + size.x;
		float num3 = position.y - size.y * pivot.y;
		float num4 = num3 + size.y;
		return Mathf.Max(0f, availableRect.xMin - num) + Mathf.Max(0f, num2 - availableRect.xMax) + Mathf.Max(0f, availableRect.yMin - num3) + Mathf.Max(0f, num4 - availableRect.yMax);
	}

	private static float ClampPanelPosition(float position, float size, float pivot, float min, float max)
	{
		float num = min + size * pivot;
		float num2 = max - size * (1f - pivot);
		if (num > num2)
		{
			return (min + max) * 0.5f + size * (pivot - 0.5f);
		}
		return Mathf.Clamp(position, num, num2);
	}
}
