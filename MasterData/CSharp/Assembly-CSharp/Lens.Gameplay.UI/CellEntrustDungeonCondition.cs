using AK.Wwise;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellEntrustDungeonCondition : UIModule
{
	protected const string TXT_CONDITION = "txt_condition";

	protected const string COLOR_CONDITION = "color_condition";

	protected const string ACTIVE_BG = "active_bg";

	protected LTextMeshProUGUIBinderWrap<string> m_txtCondition;

	protected LTextMeshProUGUIBinderWrapColor m_colorCondition;

	protected GameObjectBinderWrapBool m_activeBg;

	protected const string CONDITION_ANIM = "conditionAnim";

	protected const string TOGGLE_CONDITION = "toggle_condition";

	protected const string TXT_RECT = "txt_rect";

	protected Animation m_conditionAnim;

	protected LToggle m_toggleCondition;

	protected RectTransform m_txtRect;

	private Color32 conditionFinishColor = new Color32(246, 216, 101, byte.MaxValue);

	private Color32 conditionUnFinishColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 178);

	private LTextMeshProUGUI txt_condition;

	private TimerComponent m_Timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_conditionAnim = bind.GetComponent<Animation>("conditionAnim");
		m_toggleCondition = bind.GetComponent<LToggle>("toggle_condition");
		m_txtRect = bind.GetComponent<RectTransform>("txt_rect");
		m_txtCondition = new LTextMeshProUGUIBinderWrap<string>("txt_condition", bind);
		m_colorCondition = new LTextMeshProUGUIBinderWrapColor("color_condition", bind);
		m_activeBg = new GameObjectBinderWrapBool("active_bg", bind);
	}

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
	}

	public override void OnPreOpen()
	{
		if (m_txtRect != null)
		{
			txt_condition = m_txtRect.GetComponent<LTextMeshProUGUI>();
		}
	}

	public void Refresh(string condition, bool isOn, int index, bool playAudio = true)
	{
		m_txtCondition.Value = condition;
		m_colorCondition.Value = (isOn ? conditionFinishColor : conditionUnFinishColor);
		m_activeBg.Value = true;
		m_toggleCondition.isOn = isOn;
		if (txt_condition != null)
		{
			txt_condition.style.useUnderlay = isOn;
		}
		m_Timer.AddTimerOnce($"refreshCondition{index}", (float d) =>
		{
			PlayConditionAnim();
		}, 0.165f * (float)index);
		if (!playAudio)
		{
			return;
		}
		m_Timer.AddTimerOnce($"refreshConditionAudio{index}", (float d) =>
		{
			if (isOn)
			{
				AudioManager.Play("Play_SFX_System_UI_EnTrust_Settlement_Achievement");
			}
		}, 0.3f * (float)(index + 1));
	}

	public void RefreshWithAnimTime(string condition, bool isOn, int index, float interval)
	{
		m_txtCondition.Value = condition;
		m_colorCondition.Value = (isOn ? conditionFinishColor : conditionUnFinishColor);
		m_activeBg.Value = true;
		m_toggleCondition.isOn = isOn;
		if (txt_condition != null)
		{
			txt_condition.style.useUnderlay = isOn;
		}
		PlayConditionAnim();
		m_Timer.AddTimerOnce($"refreshConditionAudio{index}", (float d) =>
		{
			AudioManager.Play("Play_SFX_System_UI_EnTrust_Settlement_Achievement");
		}, 0.15f);
	}

	private void PlayConditionAnim()
	{
		m_toggleCondition.gameObject.SetActive(value: true);
		_ = m_conditionAnim == null;
	}

	public void Refresh2(string condition, bool isOn, int index, Color32 color)
	{
		m_txtCondition.Value = condition;
		m_colorCondition.Value = color;
		m_activeBg.Value = true;
		m_toggleCondition.isOn = isOn;
		if (txt_condition != null)
		{
			txt_condition.style.useUnderlay = isOn;
		}
	}

	private void PlayConditionAnim2()
	{
		m_toggleCondition.gameObject.SetActive(value: true);
		_ = m_conditionAnim == null;
		m_conditionAnim?.Play();
	}

	public override void Destroy()
	{
		m_Timer.ClearTimer();
		base.Destroy();
	}
}
