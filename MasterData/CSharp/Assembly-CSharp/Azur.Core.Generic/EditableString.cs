using System;
using Cysharp.Text;

namespace Azur.Core.Generic;

public struct EditableString
{
	private const int MinCapacity = 32;

	private string m_String = null;

	private int m_Capacity = 0;

	public string value => m_String;

	public EditableString(int capacity)
	{
		EnsureCapacity(capacity);
	}

	private void EnsureCapacity(int capacity)
	{
		capacity = Math.Max(capacity, 32);
		if (m_Capacity < capacity)
		{
			capacity = Math.Max(m_Capacity * 2, capacity);
			m_Capacity = capacity;
			m_String = new string('\0', capacity);
		}
	}

	public unsafe void SetValue(in Utf16ValueStringBuilder builder)
	{
		EnsureCapacity(builder.Length);
		fixed (char* ptr = m_String)
		{
			Span<char> destination = new Span<char>(ptr, m_Capacity);
			if (builder.TryCopyTo(destination, out var charsWritten))
			{
				*(int*)(ptr - 2) = charsWritten;
				ptr[charsWritten] = '\0';
			}
		}
	}
}
