using UnityEngine;

namespace BlackJack.ProjectU.UI;

public struct LinkClickAutoShowData
{
	private const int NOAUTO = 0;

	private const int BATTLE = 1;

	private const int COMMON = 2;

	private int m_autoShowStyle;

	public static LinkClickAutoShowData NoAuto = new LinkClickAutoShowData
	{
		m_autoShowStyle = 0
	};

	public Vector2 AnchorPos { get; private set; }

	public RectTransform AnchorTran { get; private set; }

	public bool IsAnchorByPos
	{
		get
		{
			if (AnchorPos.x >= 2.1474836E+09f)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsAuto => m_autoShowStyle != 0;

	public bool IsBattleStype => m_autoShowStyle == 1;

	public LinkClickAutoShowData(bool p1, Vector2 p2)
	{
		m_autoShowStyle = (p1 ? 1 : 2);
		AnchorPos = p2;
		AnchorTran = null;
	}

	public LinkClickAutoShowData(bool p1, RectTransform p2 = null)
	{
		m_autoShowStyle = (p1 ? 1 : 2);
		AnchorPos = new Vector2(2.1474836E+09f, 2.1474836E+09f);
		AnchorTran = p2;
	}
}
