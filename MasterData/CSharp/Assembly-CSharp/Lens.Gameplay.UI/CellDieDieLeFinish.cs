using Azur.Gameplay;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

[CSPage("CellDieDieLeFinish")]
public class CellDieDieLeFinish : UIModule
{
	private const string ACTIVE_IS_CHECK = "active_isCheck";

	private GameObjectBinderWrapBool m_activeIsCheck;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeIsCheck = new GameObjectBinderWrapBool("active_isCheck", bind);
	}

	public override void Created()
	{
	}

	public void ShowReward(bool isDone)
	{
		m_activeIsCheck.Value = isDone;
	}
}
