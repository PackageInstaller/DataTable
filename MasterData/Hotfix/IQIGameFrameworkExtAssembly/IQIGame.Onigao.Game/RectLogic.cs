using System;

namespace IQIGame.Onigao.Game;

public struct RectLogic : IEquatable<RectLogic>
{
	private float m_XMin;

	private float m_YMin;

	private float m_Width;

	private float m_Height;

	public static RectLogic zero => new RectLogic(0f, 0f, 0f, 0f);

	public float x
	{
		get
		{
			return m_XMin;
		}
		set
		{
			m_XMin = value;
		}
	}

	public float y
	{
		get
		{
			return m_YMin;
		}
		set
		{
			m_YMin = value;
		}
	}

	public Vector2Logic position
	{
		get
		{
			return new Vector2Logic(m_XMin, m_YMin);
		}
		set
		{
			m_XMin = value.x;
			m_YMin = value.y;
		}
	}

	public Vector2Logic center
	{
		get
		{
			return new Vector2Logic(x + m_Width / 2f, y + m_Height / 2f);
		}
		set
		{
			m_XMin = value.x - m_Width / 2f;
			m_YMin = value.y - m_Height / 2f;
		}
	}

	public Vector2Logic min
	{
		get
		{
			return new Vector2Logic(xMin, yMin);
		}
		set
		{
			xMin = value.x;
			yMin = value.y;
		}
	}

	public Vector2Logic max
	{
		get
		{
			return new Vector2Logic(xMax, yMax);
		}
		set
		{
			xMax = value.x;
			yMax = value.y;
		}
	}

	public float width
	{
		get
		{
			return m_Width;
		}
		set
		{
			m_Width = value;
		}
	}

	public float height
	{
		get
		{
			return m_Height;
		}
		set
		{
			m_Height = value;
		}
	}

	public Vector2Logic size
	{
		get
		{
			return new Vector2Logic(m_Width, m_Height);
		}
		set
		{
			m_Width = value.x;
			m_Height = value.y;
		}
	}

	public float xMin
	{
		get
		{
			return m_XMin;
		}
		set
		{
			float num = xMax;
			m_XMin = value;
			m_Width = num - m_XMin;
		}
	}

	public float yMin
	{
		get
		{
			return m_YMin;
		}
		set
		{
			float num = yMax;
			m_YMin = value;
			m_Height = num - m_YMin;
		}
	}

	public float xMax
	{
		get
		{
			return m_Width + m_XMin;
		}
		set
		{
			m_Width = value - m_XMin;
		}
	}

	public float yMax
	{
		get
		{
			return m_Height + m_YMin;
		}
		set
		{
			m_Height = value - m_YMin;
		}
	}

	[Obsolete("use xMin")]
	public float left => m_XMin;

	[Obsolete("use xMax")]
	public float right => m_XMin + m_Width;

	[Obsolete("use yMin")]
	public float top => m_YMin;

	[Obsolete("use yMax")]
	public float bottom => m_YMin + m_Height;

	public RectLogic(float x, float y, float width, float height)
	{
		m_XMin = x;
		m_YMin = y;
		m_Width = width;
		m_Height = height;
	}

	public RectLogic(Vector2Logic position, Vector2Logic size)
	{
		m_XMin = position.x;
		m_YMin = position.y;
		m_Width = size.x;
		m_Height = size.y;
	}

	public RectLogic(RectLogic source)
	{
		m_XMin = source.m_XMin;
		m_YMin = source.m_YMin;
		m_Width = source.m_Width;
		m_Height = source.m_Height;
	}

	public static RectLogic MinMaxRect(float xmin, float ymin, float xmax, float ymax)
	{
		return new RectLogic(xmin, ymin, xmax - xmin, ymax - ymin);
	}

	public void Set(float x, float y, float width, float height)
	{
		m_XMin = x;
		m_YMin = y;
		m_Width = width;
		m_Height = height;
	}

	public bool Contains(Vector2Logic point)
	{
		if (point.x >= xMin && point.x <= xMax && point.y >= yMin)
		{
			return point.y <= yMax;
		}
		return false;
	}

	public bool Contains(Vector3Logic point)
	{
		if (point.x >= xMin && point.x <= xMax && point.y >= yMin)
		{
			return point.y <= yMax;
		}
		return false;
	}

	public bool Contains(Vector3Logic point, bool allowInverse)
	{
		if (!allowInverse)
		{
			return Contains(point);
		}
		bool num = (width < 0f && point.x <= xMin && point.x >= xMax) || (width >= 0f && point.x >= xMin && point.x <= xMax);
		bool flag = (height < 0f && point.y <= yMin && point.y >= yMax) || (height >= 0f && point.y >= yMin && point.y <= yMax);
		return num & flag;
	}

	private static RectLogic OrderMinMax(RectLogic rect)
	{
		if (rect.xMin > rect.xMax)
		{
			float num = rect.xMin;
			rect.xMin = rect.xMax;
			rect.xMax = num;
		}
		if (rect.yMin > rect.yMax)
		{
			float num2 = rect.yMin;
			rect.yMin = rect.yMax;
			rect.yMax = num2;
		}
		return rect;
	}

	public bool Overlaps(RectLogic other)
	{
		if (other.xMax > xMin && other.xMin < xMax && other.yMax > yMin)
		{
			return other.yMin < yMax;
		}
		return false;
	}

	public bool Overlaps(RectLogic other, bool allowInverse)
	{
		RectLogic rect = this;
		if (allowInverse)
		{
			rect = OrderMinMax(rect);
			other = OrderMinMax(other);
		}
		return rect.Overlaps(other);
	}

	public static Vector2Logic NormalizedToPoint(RectLogic rectangle, Vector2Logic normalizedRectCoordinates)
	{
		return new Vector2Logic(MathLogic.Lerp(rectangle.x, rectangle.xMax, normalizedRectCoordinates.x), MathLogic.Lerp(rectangle.y, rectangle.yMax, normalizedRectCoordinates.y));
	}

	public static Vector2Logic PointToNormalized(RectLogic rectangle, Vector2Logic point)
	{
		return new Vector2Logic(MathLogic.InverseLerp(rectangle.x, rectangle.xMax, point.x), MathLogic.InverseLerp(rectangle.y, rectangle.yMax, point.y));
	}

	public static bool operator !=(RectLogic lhs, RectLogic rhs)
	{
		return !(lhs == rhs);
	}

	public static bool operator ==(RectLogic lhs, RectLogic rhs)
	{
		if (lhs.x == rhs.x && lhs.y == rhs.y && lhs.width == rhs.width)
		{
			return lhs.height == rhs.height;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ (width.GetHashCode() << 2) ^ (y.GetHashCode() >> 2) ^ (height.GetHashCode() >> 1);
	}

	public override bool Equals(object other)
	{
		if (!(other is RectLogic))
		{
			return false;
		}
		return Equals((RectLogic)other);
	}

	public bool Equals(RectLogic other)
	{
		if (x.Equals(other.x) && y.Equals(other.y) && width.Equals(other.width))
		{
			return height.Equals(other.height);
		}
		return false;
	}

	public override string ToString()
	{
		return $"(x:{x}, y:{y}, width:{width}, height:{height})";
	}
}
