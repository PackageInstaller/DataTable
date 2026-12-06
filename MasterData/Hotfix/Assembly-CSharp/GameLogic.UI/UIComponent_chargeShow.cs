using System;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_chargeShow : UIComponentBase
{
	private static readonly float CHARGE_POSITION_OFFSET_H = -0.825f;

	private static readonly float CHARGE_POSITION_OFFSET_V = -1.035f;

	private static readonly int MAX_EFFECT_COUNR = 2;

	public UIWidget uiWidget;

	public UI2DSprite uiSprite_bg;

	public UI2DSprite uiSprite_charge;

	public UI2DSprite[] arrSprite_effect = new UI2DSprite[UIChargeShowManager.CHARGE_PERIOD_MAX];

	public GameObject[] arrObj_effectMax = new GameObject[MAX_EFFECT_COUNR];

	private TweenAlpha _tweenShow;

	private TweenFillAmount _tweenFill;

	public bool Visible => uiWidget.alpha > 0f;

	public override void Reset()
	{
		Hide();
		SetPeriod(0, 0, isLast: false);
	}

	public void Show()
	{
		_tweenShow = TweenAlpha.Begin(uiWidget.gameObject, 0.2f, 1f);
	}

	public void Hide()
	{
		if (_tweenShow != null)
		{
			_tweenShow.Finish();
		}
		if (_tweenFill != null)
		{
			_tweenFill.Finish();
		}
		uiWidget.alpha = 0f;
		for (int i = 0; i < UIChargeShowManager.CHARGE_PERIOD_MAX; i++)
		{
			GLMisc.SetActive(arrSprite_effect[i], in_enable: false);
		}
		for (int j = 0; j < arrObj_effectMax.Length; j++)
		{
			GLMisc.SetActive(arrObj_effectMax[j], in_enable: false);
		}
	}

	public void SetPeriod(int ori, int aft, bool isLast)
	{
		PlayEffect(ori - 1, isLast, () =>
		{
			switch (ori)
			{
			case 1:
				uiSprite_bg.color = CommonColor.C_F6F6F0;
				break;
			case 2:
				uiSprite_bg.color = CommonColor.C_FFAD39;
				break;
			default:
				uiSprite_bg.color = CommonColor.C_666666;
				break;
			}
			switch (aft)
			{
			case 2:
				uiSprite_charge.color = CommonColor.C_FFAD39;
				break;
			case 3:
			case 4:
				uiSprite_charge.color = CommonColor.C_FF3939;
				break;
			default:
				uiSprite_charge.color = CommonColor.C_F6F6F0;
				break;
			}
		});
	}

	public void SetProgress(float current, float max)
	{
		uiSprite_charge.fillAmount = ((max > 0f) ? (current / max) : 1f);
	}

	private void PlayEffect(int index, bool isLast, Action finish = null)
	{
		if (index < 0 || index >= UIChargeShowManager.CHARGE_PERIOD_MAX)
		{
			for (int i = 0; i < UIChargeShowManager.CHARGE_PERIOD_MAX; i++)
			{
				GLMisc.SetActive(arrSprite_effect[i], in_enable: false);
			}
			for (int j = 0; j < arrObj_effectMax.Length; j++)
			{
				GLMisc.SetActive(arrObj_effectMax[j], in_enable: false);
			}
			finish?.Invoke();
			return;
		}
		GLMisc.SetActive(arrSprite_effect[index].gameObject, in_enable: true);
		arrSprite_effect[index].alpha = 0f;
		TweenAlpha.Begin(arrSprite_effect[index].gameObject, 0.3f, 1f).AddOnFinished(() =>
		{
			GLMisc.SetActive(arrSprite_effect[index].gameObject, isLast);
			for (int k = 0; k < arrObj_effectMax.Length; k++)
			{
				GLMisc.SetActive(arrObj_effectMax[k], (k == index - 1) & isLast);
			}
		});
		finish?.Invoke();
	}

	public void UpdatePosition(Vector3 pos)
	{
		pos += transform.right * CHARGE_POSITION_OFFSET_H;
		pos += transform.up * CHARGE_POSITION_OFFSET_V;
		transform.position = pos;
	}
}
