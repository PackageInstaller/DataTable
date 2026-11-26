using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleBossSkill : UIModule
{
	private const string TXT_SKILL = "txt_skill";

	private const string GO_CONTENT = "goContent";

	private const string IMG_BAR_FILL_AMOUNT = "imgBar_fillAmount";

	private LTextMeshProUGUIBinderWrap<string> m_txtSkill;

	private GameObjectBinderWrapBool m_goContent;

	private LImageBinderWrapFloat m_imgBarFillAmount;

	private const string FX = "FX";

	private const string SHOW_ANIM = "showAnim";

	private RectTransform m_fx;

	private Animation m_showAnim;

	private TimerComponent m_timer;

	private int m_skillId;

	private int m_entityId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_fx = bind.GetComponent<RectTransform>("FX");
		m_showAnim = bind.GetComponent<Animation>("showAnim");
		m_txtSkill = new LTextMeshProUGUIBinderWrap<string>("txt_skill", bind);
		m_goContent = new GameObjectBinderWrapBool("goContent", bind);
		m_imgBarFillAmount = new LImageBinderWrapFloat("imgBar_fillAmount", bind);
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

	public void ShowBossSKill(int skillId, float process, int entityId)
	{
		m_skillId = skillId;
		m_entityId = entityId;
		if (1f - process >= 0.9999f)
		{
			HideSkill(finished: true);
			return;
		}
		TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillId);
		m_txtSkill.Value = data.name.value;
		m_goContent.Value = true;
		m_imgBarFillAmount.Value = 1f - process;
		m_fx.anchoredPosition = new Vector2(-1.995f + 251.185f * (1f - process), 0.31f);
	}

	private void HideSkill(bool finished)
	{
		m_showAnim.Play(finished ? "anim_battle_bossskill_finish" : "anim_battle_bossskill_hide");
		ResetTimer();
		m_timer.AddTimerOnce("BossSkillTimer", (float deltaTime) =>
		{
			HideContent();
		}, 0.4f);
	}

	public void StopSkill(int skillId, int entityId)
	{
		if (m_skillId == skillId && m_entityId == entityId)
		{
			HideSkill(finished: false);
		}
	}

	public void HideContent()
	{
		m_goContent.Value = false;
	}

	private void ResetTimer()
	{
		if (m_timer.FindTimer("BossSkillTimer"))
		{
			m_timer.RemoveTimer("BossSkillTimer");
		}
	}
}
