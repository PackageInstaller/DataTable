using System;
using DG.Tweening;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRaisingActorAttributeTrainPre : CellRaisingActorAttribute
{
	protected const string TXT_TRAIN = "txt_train";

	protected const string ACTIVE_ADD = "active_add";

	protected const string IMG_FILL_2 = "img_fill_2";

	protected const string GO_ADDITION = "go_addition";

	protected const string GO_NORMAL = "go_normal";

	protected const string POS_SLIDER_ICON = "pos_sliderIcon";

	protected const string ROT_SLIDER_ICON = "rot_sliderIcon";

	protected const string GO_SLIDER = "go_slider";

	protected const string VX_SELECTION = "vx_selection";

	protected const string VX_SELECTION_FILLED = "vx_selection_filled";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTrain;

	protected GameObjectBinderWrapBool m_activeAdd;

	protected LImageBinderWrapFloat m_imgFill2;

	protected GameObjectBinderWrapBool m_goAddition;

	protected GameObjectBinderWrapBool m_goNormal;

	protected RectTransformBinderWrapVector2 m_posSliderIcon;

	protected RectTransformBinderWrapQuaternion m_rotSliderIcon;

	protected GameObjectBinderWrapBool m_goSlider;

	protected GameObjectBinderWrapBool m_vxSelection;

	protected GameObjectBinderWrapBool m_vxSelectionFilled;

	private Tween m_trainValueTween;

	private Tween m_trainBarTween;

	protected override string LevelIconPath => "ScenarioIcon/tex_cul{0}_common_word_1{1}";

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTrain = new LTextMeshProUGUIBinderWrap<string>("txt_train", bind);
		m_activeAdd = new GameObjectBinderWrapBool("active_add", bind);
		m_imgFill2 = new LImageBinderWrapFloat("img_fill_2", bind);
		m_goAddition = new GameObjectBinderWrapBool("go_addition", bind);
		m_posSliderIcon = new RectTransformBinderWrapVector2("pos_sliderIcon", bind);
		m_rotSliderIcon = new RectTransformBinderWrapQuaternion("rot_sliderIcon", bind);
		m_goSlider = new GameObjectBinderWrapBool("go_slider", bind);
		m_vxSelection = new GameObjectBinderWrapBool("vx_selection", bind);
		m_vxSelectionFilled = new GameObjectBinderWrapBool("vx_selection_filled", bind);
	}

	public override void OnClose()
	{
		StopAddValueTweens();
		base.OnClose();
	}

	public override void SetAddValue(int value)
	{
		StopAddValueTweens();
		if (value <= 0)
		{
			base.SetAddValue(value);
			UpdateFillRed(m_imgFill1.Value);
			ResetAddValueShow();
			return;
		}
		PrepareAddValueShow(value);
		int currentAttributeValue = GetCurrentAttributeValue();
		int attributeValue = currentAttributeValue + value;
		GetAttrFillInfo(currentAttributeValue, out var _, out var startFill, out var rateConfig);
		GetAttrFillInfo(attributeValue, out var curAttrRate2, out var fill, out rateConfig);
		if (currentPreLevel == curAttrRate2)
		{
			m_trainBarTween = DOTween.To(() => m_imgFill2.Value, UpdateFillRed, fill, 0.167f).SetEase(Ease.OutQuart);
			return;
		}
		Sequence sequence = DOTween.Sequence();
		float num = m_imgFill2.Value;
		int num2 = currentPreLevel;
		bool isLevelUp = num2 < curAttrRate2;
		while (num2 != curAttrRate2)
		{
			float from = num;
			float endValue = (isLevelUp ? 0.88f : 0.12f);
			int nextLevel = (isLevelUp ? (num2 + 1) : (num2 - 1));
			bool isFinal = nextLevel == curAttrRate2;
			sequence.Append(DOTween.To(() => from, UpdateFillRed, endValue, 0.2f).SetEase(Ease.OutQuart));
			sequence.AppendCallback(() =>
			{
				UpdateFillWhite((isFinal && !isLevelUp) ? startFill : 0.12f);
				UpdateFillRed(isLevelUp ? 0.12f : 0.88f);
				UpdateLevelIcon(nextLevel);
			});
			num2 = nextLevel;
			num = (isLevelUp ? 0.12f : 0.88f);
		}
		float finalFrom = num;
		sequence.Append(DOTween.To(() => finalFrom, UpdateFillRed, fill, 0.2f).SetEase(Ease.OutQuart));
		m_trainBarTween = sequence;
	}

	protected override void OnLevelChanged(int previousLevel, int currentLevel)
	{
		if (previousLevel < currentLevel)
		{
			m_vxSelectionFilled.Value = false;
			m_vxSelectionFilled.Value = true;
		}
	}

	private void StopAddValueTweens()
	{
		m_trainValueTween?.Kill();
		m_trainValueTween = null;
		m_trainBarTween?.Kill();
		m_trainBarTween = null;
	}

	private void PrepareAddValueShow(int value)
	{
		m_goAddition.Value = true;
		m_activeAdd.Value = true;
		m_vxSelection.Value = false;
		m_vxSelection.Value = true;
		m_goSlider.Value = true;
		m_trainValueTween = DOTween.To(() => 0f, UpdateTrainValue, value, 0.5f).SetEase(Ease.OutCubic);
	}

	private void ResetAddValueShow()
	{
		m_goAddition.Value = false;
		m_activeAdd.Value = false;
		m_goSlider.Value = false;
		m_txtTrain.Value = string.Empty;
		m_vxSelection.Value = false;
		m_vxSelectionFilled.Value = false;
	}

	private void UpdateTrainValue(float value)
	{
		m_txtTrain.Value = "+" + Mathf.RoundToInt(value);
	}

	private void UpdateFillRed(float value)
	{
		m_imgFill2.Value = value;
		UpdateSliderIcon();
	}

	private void UpdateSliderIcon()
	{
		if (m_imgFill2.Value != 0f)
		{
			float num = -90f - m_imgFill2.Value * 360f;
			float f = num * (MathF.PI / 180f);
			m_posSliderIcon.Value = new Vector2(Mathf.Cos(f) * 65f, Mathf.Sin(f) * 65f - 5f);
			m_rotSliderIcon.Value = Quaternion.Euler(0f, 0f, num);
		}
	}
}
