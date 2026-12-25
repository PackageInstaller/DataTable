using System;
using UnityEngine;

[Serializable]
public class SerializableEnumSimple<T> where T : struct, IConvertible
{
	[SerializeField]
	protected T m_EnumValue;

	public T Value
	{
		get
		{
			return m_EnumValue;
		}
		set
		{
			m_EnumValue = value;
		}
	}
}
