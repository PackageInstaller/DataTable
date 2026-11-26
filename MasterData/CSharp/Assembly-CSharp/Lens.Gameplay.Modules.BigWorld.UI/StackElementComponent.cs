using System;
using Azur.Gameplay.Table;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class StackElementComponent : BuffComponent
{
	public Color DebuffColor = new Color(1f, 0.388f, 0.392f, 1f);

	public Color BuffColor = new Color(0.294f, 0.776f, 1f, 1f);

	public LImage img_num;

	public LImage img_icon;

	public LImage color_border;

	public LImage img_border;

	public LImage value_fill;

	public GameObject bg_normal;

	public GameObject bg_over;

	public Animation changeAni;

	public Animation jumpAni;

	public LToggle toggleFXisRed1;

	public LToggle toggleFXisRed2;

	public LImage img_bgNormal;

	public LImage img_bgOver;

	public Action<int> onStackElementLayerChange;

	private bool m_animating;

	private int curLayer;

	private StackElementStep curLayerStep = StackElementStep.NORMAL;

	private string[] RankRomeChar = new string[13]
	{
		"0", "Ⅰ", "Ⅱ", "Ⅲ", "Ⅳ", "Ⅴ", "Ⅵ", "Ⅶ", "Ⅷ", "Ⅸ",
		"Ⅹ", "Ⅺ", "Ⅻ"
	};

	private string BorderGMNormalPath = "UI/Atlas/BuffS/tex_battle_bar_gm1.png";

	private string BorderGMOverPath = "UI/Atlas/BuffS/tex_battle_bar_gm2.png";

	private string BorderCXNormalPath = "UI/Atlas/BuffS/tex_battle_bar_cx1.png";

	private string BorderCXOverPath = "UI/Atlas/BuffS/tex_battle_bar_cx2.png";

	private string BgGMNormalPath = "UI/Atlas/BuffS/tex_battle_bg_gm1.png";

	private string BgGMOverPath = "UI/Atlas/BuffS/tex_battle_bg_gm2.png";

	private string BgCXNormalPath = "UI/Atlas/BuffS/tex_battle_bg_cx1.png";

	private string BgCXOverPath = "UI/Atlas/BuffS/tex_battle_bg_cx2.png";

	private TweenerCore<float, float, FloatOptions> tweenCore;

	public void onStackElementLayerChangeHandle(int value)
	{
		if (element != null && !element.free)
		{
			RefreshShowView(force: false, noAni: false);
		}
	}

	public void ResetHandle()
	{
		if (element != null)
		{
			_ = element.free;
		}
	}

	public void SetHandle()
	{
		if (onStackElementLayerChange == null)
		{
			onStackElementLayerChange = onStackElementLayerChangeHandle;
		}
	}

	public override void DoReset()
	{
		ResetHandle();
		ClearAniObjs();
	}

	private void Start()
	{
	}

	public override void Init()
	{
		transform.localScale = Vector3.one;
		curLayerStep = StackElementStep.NORMAL;
		curLayer = 0;
		img_bgNormal.LoadSprite(BgGMNormalPath);
		img_bgOver.LoadSprite(BgGMOverPath);
		changeAni.Play("anim_battle_buff_show");
	}

	public override void OnReset()
	{
		ResetHandle();
		ClearAniObjs();
	}

	public void ClearAniObjs()
	{
		m_ani1Timer.Stop();
		m_ani2Timer.Stop();
		m_ani3Timer.Stop();
		if (tweenCore != null)
		{
			tweenCore.Kill();
			tweenCore = null;
		}
	}

	public override void Refresh()
	{
		ResetHandle();
		if (element != null && !element.free && !(element.config == null))
		{
			SetHandle();
			TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(element.elementConfigId);
			img_icon.LoadSprite(data.specialIcon[0]);
			img_bgNormal.LoadSprite((data.type == 3) ? BgGMNormalPath : BgCXNormalPath);
			img_bgOver.LoadSprite((data.type == 3) ? BgGMOverPath : BgCXOverPath);
			toggleFXisRed1.isOn = data.type == 4;
			toggleFXisRed2.isOn = data.type == 4;
			RefreshShowView(force: false, noAni: false);
		}
	}

	public void RefreshShowView(bool force, bool noAni)
	{
		if (m_animating && !force)
		{
			return;
		}
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(element.elementConfigId);
		bool flag = data.type != 4;
		StackElementStep step = GetStep(curLayer);
		int num = curLayer;
		int num2 = Mathf.FloorToInt((float)curLayer / 10f);
		int numberLayers = element.numberLayers;
		if (curLayer == numberLayers && !force)
		{
			return;
		}
		m_ani1Timer.Stop();
		curLayer = numberLayers;
		StackElementStep step2 = GetStep(curLayer);
		int num3 = Mathf.FloorToInt((float)curLayer / 10f);
		if (step2 > step && step2 == StackElementStep.OVER)
		{
			PlayStepAni(StackElementStep.OVER);
			return;
		}
		if (step2 < step && step == StackElementStep.MAX)
		{
			PlayStepAni(StackElementStep.MAX);
			return;
		}
		bool flag2 = element.GetLayerType() == 1;
		bg_over.SetActive(flag2);
		bg_normal.SetActive(!flag2);
		LImage lImage = img_border;
		string path;
		if (flag2)
		{
			path = (flag ? BorderGMOverPath : BorderCXOverPath);
		}
		else
		{
			path = (flag ? BorderGMNormalPath : BorderCXNormalPath);
		}
		lImage.LoadSprite(path);
		float targetFill = Mathf.Min((curLayer < 100) ? ((float)curLayer % 10f / 10f) : 1f, 1f);
		string numStr = ((data.stages == 1 && curLayer > 0) ? LoadNumSprite((curLayer < 100) ? (num3 % 5) : 5) : "");
		if (noAni || num3 == 10)
		{
			img_num.LoadSprite(numStr);
			value_fill.fillAmount = targetFill;
			img_num.rectTransform.anchoredPosition = new Vector2(22.5f, -18.7f);
			img_num.rectTransform.localScale = Vector2.one;
		}
		else if (num3 > num2)
		{
			jumpAni.Play("anim_battle_buff_changejump");
			StopTween();
			tweenCore = value_fill.DOFillAmount(targetFill, 0.2f);
			tweenCore.Play();
			img_num.LoadSprite(numStr);
		}
		else if (num3 < num2)
		{
			jumpAni.Play("anim_battle_buff_decLayer");
			value_fill.fillAmount = 1f;
			m_ani1Timer.Start(0.033f, () =>
			{
				tweenCore = value_fill.DOFillAmount(targetFill, 0.2f);
				tweenCore.Play();
				img_num.LoadSprite(numStr);
				m_ani1Timer.Start(0.066f, () =>
				{
					StopTween();
					tweenCore = value_fill.DOFillAmount(targetFill, 0.233f);
					tweenCore.Play();
				});
			});
		}
		else
		{
			StopTween();
			tweenCore = value_fill.DOFillAmount(targetFill, (curLayer > num) ? 0.4f : 1f);
			tweenCore.SetEase(Ease.Linear);
			tweenCore.Play();
			img_num.LoadSprite(numStr);
		}
	}

	public string LoadNumSprite(int num)
	{
		if (num < 0 || num > 12)
		{
			return "";
		}
		return "UI/Atlas/BuffS/tex_battle_word_cxgm" + num + ".png";
	}

	private void RefreshLayerLevelTxt()
	{
		if (curLayer < 100)
		{
			Mathf.FloorToInt((float)(curLayer % 50) / 10f);
		}
		TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(element.elementConfigId);
		value_fill.fillAmount = ((curLayer < 100) ? ((float)(curLayer % 10) / 10f) : 1f);
	}

	private void PlayStepAni(StackElementStep step)
	{
		ClearAniObjs();
		m_animating = true;
		if (step == StackElementStep.OVER)
		{
			changeAni.Play("anim_battle_buff_change1");
			m_animating = true;
			tweenCore = value_fill.DOFillAmount(1f, 0.2f);
			m_ani1Timer.Stop();
			m_ani1Timer.Start(0.429f, () =>
			{
				m_animating = false;
				RefreshShowView(force: true, noAni: false);
			});
			return;
		}
		changeAni.Play("anim_battle_buff_change2");
		tweenCore = value_fill.DOFillAmount(1f, 0.2f);
		m_ani1Timer.Stop();
		m_ani1Timer.Start(0.5f, () =>
		{
			StopTween();
			value_fill.fillAmount = 1f;
			tweenCore = DOTween.To(() => value_fill.fillAmount, (float x) =>
			{
				value_fill.fillAmount = x;
			}, 0f, 0.825f);
			tweenCore.SetEase(Ease.InOutCubic);
			tweenCore.onComplete = () =>
			{
				m_animating = false;
				RefreshShowView(force: true, noAni: false);
			};
			tweenCore.Play();
		});
	}

	public void StopTween()
	{
		if (tweenCore != null)
		{
			tweenCore.Kill();
			tweenCore = null;
		}
	}

	private StackElementStep GetStep(int layer)
	{
		if (layer < 50)
		{
			return StackElementStep.NORMAL;
		}
		if (layer < 100)
		{
			return StackElementStep.OVER;
		}
		return StackElementStep.MAX;
	}
}
