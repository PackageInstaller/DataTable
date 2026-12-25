using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public struct BattleLineData
{
	public int m_fromId;

	public int m_toId;

	public int m_effectId;

	public Vector3 m_from;

	public Vector3 m_to;

	public float LineHeight => Vector3.Distance(m_from, m_to) * 0.4f;
}
