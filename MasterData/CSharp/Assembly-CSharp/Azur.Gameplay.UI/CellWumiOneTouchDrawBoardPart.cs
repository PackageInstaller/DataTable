using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellWumiOneTouchDrawBoardPart : UIModule
{
	private const string IMG_COLOR = "img_color";

	private const string ACTIVE = "active";

	private const string RECT_POS = "rect_pos";

	private LImageBinderWrapColor m_imgColor;

	private GameObjectBinderWrapBool m_active;

	private RectTransformBinderWrapVector3 m_rectPos;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgColor = new LImageBinderWrapColor("img_color", bind);
		m_active = new GameObjectBinderWrapBool("active", bind);
		m_rectPos = new RectTransformBinderWrapVector3("rect_pos", bind);
	}

	public override void Created()
	{
		BindComponent();
	}

	public void SetActive(bool isActive)
	{
		m_active.Value = isActive;
	}

	public void SetCapture(bool isCaptured)
	{
		m_imgColor.Value = (isCaptured ? new Color(180f, 180f, 180f, 255f) : Color.white);
	}

	public void SetPosition(Vector2 position)
	{
		m_rectPos.Value = new Vector3(position.x, position.y, 0f);
	}
}
