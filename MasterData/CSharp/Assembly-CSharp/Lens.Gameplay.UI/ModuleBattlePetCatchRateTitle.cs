using AK.Wwise;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattlePetCatchRateTitle : UIModule
{
	private enum RateColorType
	{
		Green = 1,
		Yellow,
		Red
	}

	private const string BIND_TXT_RATE_VALUE = "txt_rate_value";

	private const string BIND_COLOR_DES_TXT = "color_desTxt";

	private const string BIND_COLOR_BG = "color_bg";

	private const string BIND_COMPONENT_TEXT_RATE = "Text_rate";

	private const string BIND_COMPONENT_ANIM_CURVE_HOLDER = "animCurveHolder";

	private float m_rateValue;

	private bool m_hasRate;

	private RateColorType m_lastColorType;

	private LTextMeshProUGUI m_textRate;

	private LAnimationCurveHolder m_animCurveHolder;

	private Tween m_doTxtTween;

	public override void BindComponent()
	{
		base.BindComponent();
		m_textRate = bind.GetComponent<LTextMeshProUGUI>("Text_rate");
		m_animCurveHolder = bind.GetComponent<LAnimationCurveHolder>("animCurveHolder");
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		if (m_doTxtTween != null)
		{
			m_doTxtTween.Kill();
			m_doTxtTween = null;
		}
		base.OnClose();
	}

	public void SetData(float rateValue)
	{
		if (!m_hasRate || Mathf.Abs(rateValue - m_rateValue) > 0.001f)
		{
			DoTxtRate(rateValue);
			if (m_hasRate)
			{
				float b = Mathf.Floor(m_rateValue * 10f + 0.5f) / 10f;
				if (!Mathf.Approximately(rateValue, b))
				{
					AudioManager.Play("Play_SFX_System_UI_CatchLens_Probability");
				}
			}
		}
		else
		{
			RefreshRate(rateValue);
		}
	}

	public void SetTxtRate(float rateValue)
	{
		m_rateValue = rateValue;
		m_hasRate = true;
		RefreshRate(rateValue);
	}

	private void RefreshRate(float rateValue)
	{
		string val;
		if (rateValue >= 100f)
		{
			val = "100%";
		}
		else
		{
			val = ((!(Mathf.Abs(rateValue) >= 1f) || HasTwoDecimalPlaces(rateValue)) ? $"{rateValue:F2}%" : $"{rateValue:F1}%");
		}
		bind.SetString("txt_rate_value", val);
		RefreshColor(rateValue);
	}

	private void RefreshColor(float rateValue)
	{
		BattleConfigData data = BattleConfigManager.Data;
		RateColorType rateColorType = ((rateValue < (float)data.catchYellowColor) ? RateColorType.Red : ((!(rateValue < (float)data.catchGreenColor)) ? RateColorType.Green : RateColorType.Yellow));
		if (rateColorType == m_lastColorType)
		{
			return;
		}
		m_lastColorType = rateColorType;
		string htmlString;
		string htmlString2;
		string htmlString3;
		switch (rateColorType)
		{
		case RateColorType.Red:
			htmlString = "#da796e";
			htmlString2 = "#da796e";
			htmlString3 = "#FF7161";
			break;
		case RateColorType.Yellow:
			htmlString = "#e78739";
			htmlString2 = "#e78739";
			htmlString3 = "#FF9C00";
			break;
		default:
			htmlString = "#3bcea2";
			htmlString2 = "#3bcea2";
			htmlString3 = "#3BCEA2";
			break;
		}
		ColorUtility.TryParseHtmlString(htmlString3, out var color);
		bind.SetColor("color_desTxt", color);
		bind.SetColor("color_bg", color);
		if (m_textRate?.style != null)
		{
			if (ColorUtility.TryParseHtmlString(htmlString, out var color2))
			{
				m_textRate.style.outlineColor = color2;
			}
			if (ColorUtility.TryParseHtmlString(htmlString2, out var color3))
			{
				m_textRate.style.glowColor = color3;
			}
			m_textRate.RefreshStyle();
		}
	}

	private void DoTxtRate(float rateValue)
	{
		if (m_doTxtTween != null)
		{
			m_doTxtTween.Kill();
			m_doTxtTween = null;
		}
		float rateValue2 = (m_hasRate ? m_rateValue : 0f);
		m_rateValue = rateValue2;
		m_hasRate = true;
		Tween t = DOTween.To(() => m_rateValue, (float value) =>
		{
			m_rateValue = value;
			RefreshRate(value);
		}, rateValue, 0.5f);
		AnimationCurve animCurve = GetAnimCurve();
		if (animCurve != null)
		{
			t.SetEase(animCurve);
		}
		else
		{
			t.SetEase(Ease.OutQuad);
		}
		m_doTxtTween = t.OnComplete(() =>
		{
			m_rateValue = rateValue;
			RefreshRate(rateValue);
			m_doTxtTween = null;
		});
	}

	private AnimationCurve GetAnimCurve()
	{
		if (m_animCurveHolder != null && m_animCurveHolder.curves != null && m_animCurveHolder.curves.Count > 0)
		{
			return m_animCurveHolder.curves.get_Item(0);
		}
		return null;
	}

	private static bool HasTwoDecimalPlaces(float value)
	{
		float num = Mathf.Floor(value * 100f + 0.5f) / 100f;
		float num2 = Mathf.Floor(value * 10f + 0.5f) / 10f;
		return Mathf.Abs(num - num2) > 1E-07f;
	}
}
