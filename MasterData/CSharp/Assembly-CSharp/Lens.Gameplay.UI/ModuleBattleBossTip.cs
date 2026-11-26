using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleBossTip : UIModule
{
	private const string TXT_SKILL = "txt_skill";

	private const string GO_CONTENT = "goContent";

	private LTextMeshProUGUIBinderWrap<string> m_txtSkill;

	private GameObjectBinderWrapBool m_goContent;

	private const string SHOW_ANIM = "showAnim";

	private Animation m_showAnim;

	private const string TIMER_SHOW = "NewTimer";

	private const string TIMER_VISIBLE = "BossTipVisible";

	private TimerComponent m_timer;

	private bool m_waitVisible;

	private float m_showTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_showAnim = bind.GetComponent<Animation>("showAnim");
		m_txtSkill = new LTextMeshProUGUIBinderWrap<string>("txt_skill", bind);
		m_goContent = new GameObjectBinderWrapBool("goContent", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_goContent.Value = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer.ClearTimer();
	}

	public void ShowSKill(int skillId, float time)
	{
		ResetTimer();
		m_waitVisible = false;
		TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillId);
		if (!(data == null))
		{
			m_txtSkill.Value = data.name.value;
			m_goContent.Value = true;
			m_showTime = time;
			if (gameObject.activeInHierarchy)
			{
				BeginShow();
				return;
			}
			m_waitVisible = true;
			m_timer.AddTimer("BossTipVisible", OnWaitVisible);
		}
	}

	public void HidePlayAnim()
	{
		if (!gameObject.activeInHierarchy)
		{
			HideContent();
		}
		else
		{
			m_showAnim.Play("anim_battle_bosstip_hide");
		}
	}

	public void HideContent()
	{
		m_waitVisible = false;
		ResetTimer();
		m_goContent.Value = false;
	}

	private void BeginShow()
	{
		m_showAnim.Play("anim_battle_bosstip_show");
		m_timer.AddTimerOnce("NewTimer", (float deltaTime) =>
		{
			HidePlayAnim();
		}, m_showTime);
	}

	private void OnWaitVisible(float deltaTime)
	{
		if (m_waitVisible && gameObject.activeInHierarchy)
		{
			m_waitVisible = false;
			RemoveTimer("BossTipVisible");
			BeginShow();
		}
	}

	private void RemoveTimer(string timerName)
	{
		if (m_timer.FindTimer(timerName))
		{
			m_timer.RemoveTimer(timerName);
		}
	}

	private void ResetTimer()
	{
		RemoveTimer("NewTimer");
		RemoveTimer("BossTipVisible");
	}
}
