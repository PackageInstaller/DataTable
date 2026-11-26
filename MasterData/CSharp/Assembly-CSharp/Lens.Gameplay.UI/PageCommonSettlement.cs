using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

[CSPage("PageCommonSettlement")]
public class PageCommonSettlement : Page, IEscSystem, IUISystem
{
	protected const string FAIL_ACTIVE = "FailActive";

	protected const string DRAW_ACTIVE = "DrawActive";

	protected const string SUCESS_ACTIVE = "SucessActive";

	protected GameObjectBinderWrapBool m_failActive;

	protected GameObjectBinderWrapBool m_drawActive;

	protected GameObjectBinderWrapBool m_sucessActive;

	public override void BindComponent()
	{
		base.BindComponent();
		m_failActive = new GameObjectBinderWrapBool("FailActive", bind);
		m_drawActive = new GameObjectBinderWrapBool("DrawActive", bind);
		m_sucessActive = new GameObjectBinderWrapBool("SucessActive", bind);
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		if (options is CommonUIOptions<EKiboArenaResult> { value1: var value })
		{
			m_sucessActive.Value = value == EKiboArenaResult.Win;
			m_drawActive.Value = value == EKiboArenaResult.Draw;
			m_failActive.Value = value == EKiboArenaResult.Lose;
			switch (value)
			{
			case EKiboArenaResult.Win:
				AudioManager.Play("Play_SFX_System_QiboBattle_RoleSkill_FirstAid");
				break;
			case EKiboArenaResult.Draw:
				AudioManager.Play("Play_SFX_System_QiboBattle_RoleSkill_Draw");
				break;
			case EKiboArenaResult.Lose:
				AudioManager.Play("Play_SFX_System_QiboBattle_RoleSkill_Defense");
				break;
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void OnEsc()
	{
	}
}
