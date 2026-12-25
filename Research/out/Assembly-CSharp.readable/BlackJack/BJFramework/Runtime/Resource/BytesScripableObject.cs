using UnityEngine;

namespace BlackJack.BJFramework.Runtime.Resource;

public class BytesScripableObject : ScriptableObject
{
	public int m_size;

	[SerializeField]
	protected byte[] m_bytes;

	public virtual void SetBytes(byte[] p1)
	{
		m_bytes = p1;
		m_size = p1.Length;
	}

	public byte[] GetBytes()
	{
		return m_bytes;
	}
}
