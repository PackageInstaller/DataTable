using System;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

[Serializable]
public struct OverridePosition
{
	public int m_actorId;

	public Vector3 m_offsetPos;

	public Vector3 m_dirPos;

	public Vector3 Dir => m_dirPos - m_offsetPos;
}
