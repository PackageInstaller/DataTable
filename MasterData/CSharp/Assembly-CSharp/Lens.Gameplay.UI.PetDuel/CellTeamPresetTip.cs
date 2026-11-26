using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI.PetDuel;

public class CellTeamPresetTip : UIModule
{
	private const string NORMAL = "normal";

	private const string ACTIVE = "active";

	private GameObjectBinderWrapBool m_normal;

	private GameObjectBinderWrapBool m_active;

	public int index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_normal = new GameObjectBinderWrapBool("normal", bind);
		m_active = new GameObjectBinderWrapBool("active", bind);
	}

	public override void Created()
	{
	}

	public void SetActive(bool active)
	{
		m_normal.Value = !active;
		m_active.Value = active;
	}
}
