using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellKinsAtkPoint : UIModule
{
	protected const string GO_ICON = "go_icon";

	protected const string GO_VX = "go_vx";

	protected GameObjectBinderWrapBool m_goIcon;

	protected GameObjectBinderWrapBool m_goVx;

	protected const string RECT_POINT_ICON = "rectPointIcon";

	protected RectTransform m_rectPointIcon;

	private Vector2 m_anchorV2 = new Vector2(0f, 0.5f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectPointIcon = bind.GetComponent<RectTransform>("rectPointIcon");
		m_goIcon = new GameObjectBinderWrapBool("go_icon", bind);
		m_goVx = new GameObjectBinderWrapBool("go_vx", bind);
	}

	public override void Created()
	{
		ApplyStatusVisibility(0);
	}

	public void SetPointInfo(KinsAtkPointArgs info)
	{
		m_anchorV2.x = info.anchorX;
		m_rectPointIcon.anchorMin = m_anchorV2;
		m_rectPointIcon.anchorMax = m_anchorV2;
		m_rectPointIcon.anchoredPosition = Vector2.zero;
		ApplyStatusVisibility(info.status);
	}

	private void ApplyStatusVisibility(int status)
	{
		switch (status)
		{
		case 1:
			m_rectPointIcon.gameObject.SetActive(value: true);
			m_goIcon.Value = true;
			m_goVx.Value = false;
			break;
		case 2:
			m_rectPointIcon.gameObject.SetActive(value: true);
			m_goIcon.Value = false;
			m_goVx.Value = true;
			break;
		default:
			m_rectPointIcon.gameObject.SetActive(value: false);
			m_goIcon.Value = false;
			m_goVx.Value = false;
			break;
		}
	}
}
