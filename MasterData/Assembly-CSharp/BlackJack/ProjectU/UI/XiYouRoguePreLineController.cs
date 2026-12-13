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

	public void UpdateLine(int _1, int _1, Vector2 _1, Vector2 _1)
	{
		StartWayPointId = _1;
		EndWayPointId = _1;
		Vector2 to = _1 - _1;
		float num = Mathf.Sqrt((to.sqrMagnitude - m_rect.rect.width * m_rect.rect.width) / (m_rect.rect.height * m_rect.rect.height));
		int num2 = ((to.x > 0f) ? 1 : (-1));
		Vector2 vector = new Vector2(m_rect.rect.width * (float)num2, num * m_rect.rect.height);
		float num3 = Vector2.Angle(vector, to);
		m_rect.anchoredPosition = _1;
		int num4 = ((!(vector.y > to.y)) ? 1 : (-1));
		Vector2 vector2 = new Vector2((to.x > 0f) ? 1 : (-1), num);
		Quaternion rotation = Quaternion.Euler(0f, 0f, num3 * (float)num4 * (float)num2);
		m_rect.localScale = vector2;
		m_rect.rotation = rotation;
	}

	public void RefreshLine(bool _1, bool _1, bool _1)
	{
		string text = "Normal";
		if (_1 & _1)
		{
			text = "Next";
		}
		else if (_1)
		{
			text = "Complete";
		}
		else if (!_1)
		{
			text = "Gray";
		}
		m_stateCtrl.SetToUIStateExtra(text);
	}
}
