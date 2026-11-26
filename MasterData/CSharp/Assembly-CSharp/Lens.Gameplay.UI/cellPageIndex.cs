using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class cellPageIndex : UIModule
{
	protected const string ACTIVE_NORMAL = "active_normal";

	protected const string ACTIVE_SEL = "active_sel";

	protected GameObjectBinderWrapBool m_activeNormal;

	protected GameObjectBinderWrapBool m_activeSel;

	protected const string CELL_ACTIVITY_POINT = "cellActivityPoint";

	protected RectTransform m_cellActivityPoint;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellActivityPoint = bind.GetComponent<RectTransform>("cellActivityPoint");
		m_activeNormal = new GameObjectBinderWrapBool("active_normal", bind);
		m_activeSel = new GameObjectBinderWrapBool("active_sel", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(bool selected)
	{
		m_activeNormal.Value = !selected;
		m_activeSel.Value = selected;
	}
}
