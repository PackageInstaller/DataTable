using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class CombatOverridePosition : MonoBehaviour
{
	[SerializeField]
	public List<OverridePosition> m_positions = new List<OverridePosition>();

	public OverridePosition GetOverridePosition(int _1)
	{
		OverridePosition result = default;
		foreach (OverridePosition position in m_positions)
		{
			if (position.m_actorId == _1)
			{
				result = position;
				return result;
			}
		}
		return result;
	}

	public bool IsNeedOverridePosition(int _1)
	{
		bool result = false;
		foreach (OverridePosition position in m_positions)
		{
			if (position.m_actorId == _1)
			{
				result = true;
				break;
			}
		}
		return result;
	}
}
