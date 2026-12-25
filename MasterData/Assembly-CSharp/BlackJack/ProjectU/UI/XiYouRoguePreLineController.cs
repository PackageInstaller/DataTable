using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouRoguePreLineController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rect;

	public int StartWayPointId { get; private set; }

	public int EndWayPointId { get; private set; }

	public void UpdateLine(int p1, int p2, Vector2 p3, Vector2 p4)
	{
		StartWayPointId = p1;
		EndWayPointId = p2;
		Vector2 to = p4 - p3;
		float num = Mathf.Sqrt((to.sqrMagnitude - m_rect.rect.width * m_rect.rect.width) / (m_rect.rect.height * m_rect.rect.height));
		int num2 = ((to.x > 0f) ? 1 : (-1));
		Vector2 vector = new Vector2(m_rect.rect.width * (float)num2, num * m_rect.rect.height);
		float num3 = Vector2.Angle(vector, to);
		m_rect.anchoredPosition = p3;
		int num4 = ((!(vector.y > to.y)) ? 1 : (-1));
		Vector2 vector2 = new Vector2((to.x > 0f) ? 1 : (-1), num);
		Quaternion rotation = Quaternion.Euler(0f, 0f, num3 * (float)num4 * (float)num2);
		m_rect.localScale = vector2;
		m_rect.rotation = rotation;
	}

	public void RefreshLine(bool p1, bool p2, bool p3)
	{
		string p4 = "Normal";
		if (p3 & p1)
		{
			p4 = "Next";
		}
		else if (p2)
		{
			p4 = "Complete";
		}
		else if (!p1)
		{
			p4 = "Gray";
		}
		m_stateCtrl.SetToUIStateExtra(p4);
	}
}
