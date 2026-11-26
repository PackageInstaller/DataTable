using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellScenarioSettlementTrophy : UIModule
{
	private const string GO_DOWN = "go_down";

	private const string GO_NO_DOWN = "go_noDown";

	private GameObjectBinderWrapBool m_goDown;

	private GameObjectBinderWrapBool m_goNoDown;

	private int _badgeId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goDown = new GameObjectBinderWrapBool("go_down", bind);
		m_goNoDown = new GameObjectBinderWrapBool("go_noDown", bind);
	}

	public override void Created()
	{
	}

	public void Init(int badgeId)
	{
		_badgeId = badgeId;
		RefreshView();
	}

	private void RefreshView()
	{
		m_goDown.Value = false;
		m_goNoDown.Value = true;
	}
}
