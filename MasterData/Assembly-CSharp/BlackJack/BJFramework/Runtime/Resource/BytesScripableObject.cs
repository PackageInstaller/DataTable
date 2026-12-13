using UnityEngine;

namespace BlackJack.BJFramework.Runtime.Resource;

public class BytesScripableObject : ScriptableObject
{
	public int m_size;

	[SerializeField]
	protected byte[] m_bytes;

	public virtual void SetBytes(byte[] _1)
	{
		m_bytes = _1;
		m_size = _1.Length;
	}

	public byte[] GetBytes()
	{
		return m_bytes;
	}
}
