using System;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleLevelExpBar : UIModule
{
	protected const string TXT_CUR_EXP = "txtCurExp";

	protected const string TXT_EXP = "txtExp";

	protected const string TXT_DELTA_EXP = "txtDeltaExp";

	protected const string BAR_EXP_VALUE = "barExpValue";

	protected const string BAR_EXP_MAX = "barExpMax";

	protected const string GO_DELTA_EXP = "goDeltaExp";

	protected const string IMG_BAR_PERCENT = "imgBarPercent";

	protected const string FX_FULL = "fxFull";

	protected const string FX_MAX = "fxMax";

	protected const string GO_SLIDE_HANDLE = "goSlideHandle";

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurExp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDeltaExp;

	protected LSliderBinderWrapFloat m_barExpValue;

	protected LSliderBinderWrapFloat m_barExpMax;

	protected GameObjectBinderWrapBool m_goDeltaExp;

	protected LImageBinderWrapFloat m_imgBarPercent;

	protected GameObjectBinderWrapBool m_fxFull;

	protected GameObjectBinderWrapBool m_fxMax;

	protected GameObjectBinderWrapBool m_goSlideHandle;

	protected const string ANIMATION = "animation";

	protected Animation m_animation;

	private TweenerCore<float, float, FloatOptions> expBarAnim;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animation = bind.GetComponent<Animation>("animation");
		m_txtCurExp = new LTextMeshProUGUIBinderWrap<string>("txtCurExp", bind);
		m_txtExp = new LTextMeshProUGUIBinderWrap<string>("txtExp", bind);
		m_txtDeltaExp = new LTextMeshProUGUIBinderWrap<string>("txtDeltaExp", bind);
		m_barExpValue = new LSliderBinderWrapFloat("barExpValue", bind);
		m_barExpMax = new LSliderBinderWrapFloat("barExpMax", bind);
		m_goDeltaExp = new GameObjectBinderWrapBool("goDeltaExp", bind);
		m_imgBarPercent = new LImageBinderWrapFloat("imgBarPercent", bind);
		m_fxFull = new GameObjectBinderWrapBool("fxFull", bind);
		m_fxMax = new GameObjectBinderWrapBool("fxMax", bind);
		m_goSlideHandle = new GameObjectBinderWrapBool("goSlideHandle", bind);
	}

	public override void Created()
	{
	}

	public override void OnHide()
	{
		base.OnHide();
		expBarAnim?.Kill();
	}

	public void SetDataHideDeltaExp(int maxExp, int latestExp, int deltaExp = 0, bool isLevelUp = false)
	{
		int num = latestExp - deltaExp;
		m_barExpMax.Value = maxExp;
		m_barExpValue.Value = num;
		m_imgBarPercent.Value = (float)num / (float)maxExp;
		m_txtExp.Value = maxExp.ToString();
		m_txtCurExp.Value = num.ToString();
		float tempExp = ((!isLevelUp) ? num : 0);
		expBarAnim?.Kill();
		GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_Exp");
		expBarAnim = DOTween.To(() => tempExp, (float v) =>
		{
			tempExp = v;
		}, latestExp, 0.5f).SetEase(Ease.OutQuad).OnUpdate(() =>
		{
			m_barExpValue.Value = tempExp;
			m_txtCurExp.Value = ((int)tempExp).ToString();
			m_imgBarPercent.Value = tempExp / (float)maxExp;
		});
		m_goDeltaExp.Value = false;
		m_txtCurExp.Value = latestExp.ToString();
	}

	public void SetData(int maxExp, int targetExp, long deltaExp, long curExp, Action onComplete = null)
	{
		m_barExpMax.Value = maxExp;
		m_barExpValue.Value = curExp;
		m_imgBarPercent.Value = (float)curExp / (float)maxExp;
		m_txtExp.Value = maxExp.ToString();
		m_txtCurExp.Value = curExp.ToString();
		bool isMaxExp = targetExp >= maxExp;
		if (deltaExp != 0L)
		{
			float tempExp = ((curExp > targetExp) ? 0 : curExp);
			expBarAnim?.Kill();
			GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_Exp");
			expBarAnim = DOTween.To(() => tempExp, (float v) =>
			{
				tempExp = v;
			}, targetExp, 0.5f).SetEase(Ease.OutQuad).OnUpdate(() =>
			{
				m_barExpValue.Value = tempExp;
				m_txtCurExp.Value = ((int)tempExp).ToString();
				m_imgBarPercent.Value = tempExp / (float)maxExp;
			})
				.OnComplete(() =>
				{
					if (isMaxExp)
					{
						m_animation.Play("anim_homelevel_expbar_full");
						GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_ExpFull");
					}
					m_goSlideHandle.Value = targetExp != maxExp;
					onComplete?.Invoke();
				});
			m_goDeltaExp.Value = true;
			m_txtDeltaExp.Value = "+" + deltaExp;
		}
		else
		{
			m_goDeltaExp.Value = false;
		}
	}

	public void SetBasicData(int max, int value)
	{
		m_barExpMax.Value = max;
		m_barExpValue.Value = value;
		m_imgBarPercent.Value = (float)value / (float)max;
		m_txtExp.Value = max.ToString();
		m_txtCurExp.Value = value.ToString();
		m_goDeltaExp.Value = false;
	}

	public void SetMax()
	{
		m_barExpMax.Value = 100f;
		m_barExpValue.Value = 100f;
		m_imgBarPercent.Value = 1f;
		m_goDeltaExp.Value = false;
		m_txtExp.Value = "MAX";
		m_txtCurExp.Value = "MAX";
		m_fxMax.Value = true;
		m_fxFull.Value = true;
		m_goSlideHandle.Value = false;
	}
}
