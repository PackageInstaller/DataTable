using UnityEngine;

namespace Azur.Gameplay.UI;

public class JigsawPuzzle
{
	public JigsawPuzzleType type;

	private Vector2 m_OriginPosition;

	private Vector2 m_CurrentPosition;

	public Vector2 CurrentPosition
	{
		get
		{
			return m_CurrentPosition;
		}
		set
		{
			m_CurrentPosition = value;
		}
	}

	public Vector2 OriginPosition
	{
		get
		{
			return m_OriginPosition;
		}
		set
		{
			m_OriginPosition = value;
		}
	}

	public JigsawPuzzle(JigsawPuzzleType jigsawPuzzleType, Vector2 originPos)
	{
		type = jigsawPuzzleType;
		m_OriginPosition = originPos;
	}
}
