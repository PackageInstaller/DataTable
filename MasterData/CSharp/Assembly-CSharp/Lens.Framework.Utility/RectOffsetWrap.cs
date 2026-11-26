using System;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public struct RectOffsetWrap : IEquatable<RectOffsetWrap>
{
	public bool m_isValid;

	public int m_Left;

	public int m_Right;

	public int m_Top;

	public int m_Bottom;

	public bool isValid
	{
		get
		{
			if (!m_isValid && (m_Left & m_Right & m_Top & m_Bottom) != 0)
			{
				m_isValid = true;
			}
			return m_isValid;
		}
	}

	public static implicit operator RectOffsetWrap(RectOffset rectOffset)
	{
		if (rectOffset == null)
		{
			return default;
		}
		return new RectOffsetWrap
		{
			m_isValid = true,
			m_Left = rectOffset.left,
			m_Right = rectOffset.right,
			m_Top = rectOffset.top,
			m_Bottom = rectOffset.bottom
		};
	}

	public static implicit operator RectOffset(RectOffsetWrap wrap)
	{
		if (!wrap.isValid)
		{
			return null;
		}
		return new RectOffset(wrap.m_Left, wrap.m_Right, wrap.m_Top, wrap.m_Bottom);
	}

	public bool Equals(RectOffsetWrap other)
	{
		if (isValid != other.isValid)
		{
			return false;
		}
		if (!isValid)
		{
			return true;
		}
		if (m_Left == other.m_Left && m_Right == other.m_Right && m_Top == other.m_Top)
		{
			return m_Bottom == other.m_Bottom;
		}
		return false;
	}

	public static bool operator ==(RectOffsetWrap? a, RectOffsetWrap? b)
	{
		return a.GetValueOrDefault().Equals(b.GetValueOrDefault());
	}

	public static bool operator !=(RectOffsetWrap? a, RectOffsetWrap? b)
	{
		return !a.GetValueOrDefault().Equals(b.GetValueOrDefault());
	}

	public override string ToString()
	{
		if (!isValid)
		{
			return "null";
		}
		return $"(l:{m_Left} r:{m_Right} t:{m_Top} b:{m_Bottom})";
	}

	public override int GetHashCode()
	{
		if (!isValid)
		{
			return 0;
		}
		return HashCode.Combine(m_Left, m_Right, m_Top, m_Bottom);
	}
}
