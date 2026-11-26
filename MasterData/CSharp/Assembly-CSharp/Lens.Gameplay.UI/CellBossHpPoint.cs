using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellBossHpPoint : UIModule
{
	private const string ACTIVE_POINT = "active_point";

	private const string ACTIVE_CUR_POINT = "active_curPoint";

	private GameObjectBinderWrapBool m_activePoint;

	private GameObjectBinderWrapBool m_activeCurPoint;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activePoint = new GameObjectBinderWrapBool("active_point", bind);
		m_activeCurPoint = new GameObjectBinderWrapBool("active_curPoint", bind);
	}

	public override void Created()
	{
		m_activePoint.Value = false;
		m_activeCurPoint.Value = false;
	}

	public void SetBossHpInfo(BossHpInfoArgs info)
	{
		m_activePoint.Value = info.active_point;
		m_activeCurPoint.Value = info.active_curPoint;
	}
}
