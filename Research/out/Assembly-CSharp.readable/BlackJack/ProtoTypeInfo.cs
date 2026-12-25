using UnityEngine;

namespace BlackJack;

public class ProtoTypeInfo
{
	public ProtoType m_protoType;

	public Vector3 m_PosOffset;

	public Vector3 m_Rotation;

	public ProtoTypeInfo(ProtoType p1, Vector3 p2, Vector3 p3)
	{
		m_protoType = p1;
		m_PosOffset = p3;
		m_Rotation = p2;
	}
}
