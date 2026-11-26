using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;

namespace Lens.Gameplay.UI;

public class CellCatchLeftRightHud : UIModule
{
	private const string GAME_OBJ = "gameObj";

	private const string PLAY_ANIMATION = "playAnimation";

	private const string ANIM_SIDEBTN_SHOW = "anim_sidebtn_show";

	private const string ANIM_SIDEBTN_HIDE = "anim_sidebtn_hide";

	private const float HIDE_DELAY = 0.5f;

	private PetCatchLeftAndRightHud m_hud;

	private EntityHandle m_monster;

	private bool m_gameObj = true;

	private string m_playAnimation = string.Empty;

	private int m_visibilityVersion;

	public override void BindComponent()
	{
		base.BindComponent();
		m_hud = bind.GetComponent<PetCatchLeftAndRightHud>("cellCapturetHud");
	}

	public override void Created()
	{
		ApplyBindState(gameObj: true, string.Empty);
	}

	public void SetMonster(EntityHandle monster)
	{
		m_monster = monster;
		m_hud?.SetTargetMonster(monster);
		ApplyBindState(gameObj: true, string.Empty);
	}

	public EntityHandle GetMonster()
	{
		return m_monster;
	}

	public void ProcessPresence(bool isInMonsters)
	{
		if (isInMonsters)
		{
			m_visibilityVersion++;
			if (m_playAnimation == "anim_sidebtn_hide" || !m_gameObj)
			{
				ApplyBindState(gameObj: true, "anim_sidebtn_show");
				m_hud?.SetTargetMonster(m_monster);
			}
		}
		else
		{
			if (!m_gameObj || m_playAnimation == "anim_sidebtn_hide")
			{
				return;
			}
			ApplyBindState(gameObj: true, "anim_sidebtn_hide");
			int version = ++m_visibilityVersion;
			NewOrResetTimer("timer_sidebtn_hide", (float _) =>
			{
				if (version == m_visibilityVersion)
				{
					ApplyBindState(gameObj: false, string.Empty);
				}
			}, 0.5f);
		}
	}

	private void ApplyBindState(bool gameObj, string playAnimation)
	{
		m_gameObj = gameObj;
		m_playAnimation = playAnimation ?? string.Empty;
		bind.SetBool("gameObj", m_gameObj);
		bind.SetString("playAnimation", m_playAnimation);
	}
}
