using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class CharacterMotion
{
	[Header("动作Name")]
	public string m_animationClipName;

	[Header("动作最大允许距离")]
	public float m_maxDistance;

	[Header("动作最小需要距离")]
	public float m_minDistance;

	[Header("动作移动的总距离")]
	public float m_moveLength;

	[Header("节奏点")]
	public List<MotionInterruptUnit> m_units = new List<MotionInterruptUnit>();

	public float SuitDistance => (m_maxDistance + m_minDistance) / 2f;

	public bool _0024xSb(float _1)
	{
		if (_1 >= m_minDistance)
		{
			return _1 <= m_maxDistance;
		}
		return false;
	}
}
