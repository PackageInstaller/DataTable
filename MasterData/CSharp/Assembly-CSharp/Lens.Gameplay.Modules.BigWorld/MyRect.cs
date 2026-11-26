namespace Lens.Gameplay.Modules.BigWorld;

public struct MyRect
{
	public MyFloat x;

	public MyFloat y;

	public MyFloat xMax;

	public MyFloat yMax;

	public MyFloat width
	{
		get
		{
			return xMax - x;
		}
		set
		{
			xMax = x + width;
		}
	}

	public MyFloat height
	{
		get
		{
			return yMax - y;
		}
		set
		{
			yMax = y + width;
		}
	}

	public static MyRect zero => new MyRect(MyFloat.Zero, MyFloat.Zero, MyFloat.Zero, MyFloat.Zero);

	public MyVector2 position
	{
		get
		{
			return new MyVector2(x, y);
		}
		set
		{
			x = value.x;
			y = value.y;
		}
	}

	public MyVector2 center
	{
		get
		{
			return new MyVector2((x + xMax) / 2, (y + yMax) / 2);
		}
		set
		{
			MyFloat myFloat = width;
			MyFloat myFloat2 = height;
			x = value.x - width / 2;
			y = value.y - height / 2;
			xMax = x + myFloat;
			yMax = y + myFloat2;
		}
	}

	public MyVector2 min
	{
		get
		{
			return new MyVector2(x, y);
		}
		set
		{
			x = value.x;
			y = value.y;
		}
	}

	public MyVector2 max
	{
		get
		{
			return new MyVector2(xMax, yMax);
		}
		set
		{
			xMax = value.x;
			yMax = value.y;
		}
	}

	public MyVector2 size
	{
		get
		{
			return new MyVector2(xMax - x, yMax - y);
		}
		set
		{
			xMax = value.x + x;
			yMax = value.y + y;
		}
	}

	public MyVector2 halfSize => new MyVector2(xMax - x, yMax - y) / 2;

	public MyRect(MyFloat x, MyFloat y, MyFloat width, MyFloat heigh)
	{
		this.x = x;
		this.y = y;
		xMax = x + width;
		yMax = y + heigh;
	}

	public MyRect(MyVector2 position, MyVector2 size)
	{
		x = position.x;
		y = position.y;
		xMax = x + size.x;
		yMax = y + size.y;
	}

	public static MyRect CreateRect(MyVector2 center, MyVector2 halfSize)
	{
		return new MyRect(center - halfSize, halfSize * 2);
	}

	public static MyRect CreateRect(MyVector2 center, MyFloat halfSize)
	{
		return new MyRect(center - new MyVector2(halfSize, halfSize), new MyVector2(halfSize, halfSize) * 2);
	}

	public static MyRect MinMaxRect(MyFloat xmin, MyFloat ymin, MyFloat xmax, MyFloat ymax)
	{
		return new MyRect(xmin, ymin, xmax - xmin, ymax - ymin);
	}

	public static MyRect MinMaxRect(MyVector2 min, MyVector2 max)
	{
		return new MyRect(min.x, min.y, max.x - min.x, max.y - min.y);
	}

	public void Set(MyFloat x, MyFloat y, MyFloat width, MyFloat height)
	{
		this.x = x;
		this.y = y;
		xMax = x + width;
		yMax = y + height;
	}

	public bool Contains(MyVector2 point)
	{
		if (point.x >= x && point.x <= xMax && point.y >= y)
		{
			return point.y <= yMax;
		}
		return false;
	}

	public bool Contains(MyVector3 point)
	{
		if (point.x >= x && point.x <= xMax && point.y >= y)
		{
			return point.y <= yMax;
		}
		return false;
	}

	public bool Contains(MyRect other)
	{
		if (other.x >= x && other.y >= y && other.xMax <= xMax)
		{
			return other.yMax <= yMax;
		}
		return false;
	}

	private static MyRect OrderMinMax(MyRect rect)
	{
		if (rect.x > rect.xMax)
		{
			MyFloat myFloat = rect.x;
			rect.x = rect.xMax;
			rect.xMax = myFloat;
		}
		if (rect.y > rect.yMax)
		{
			MyFloat myFloat2 = rect.y;
			rect.y = rect.yMax;
			rect.yMax = myFloat2;
		}
		return rect;
	}

	public bool Overlaps(MyRect other)
	{
		if (other.xMax > x && other.x < xMax && other.yMax > y)
		{
			return other.y < yMax;
		}
		return false;
	}

	public bool Overlaps(MyRect other, bool allowInverse)
	{
		MyRect rect = this;
		if (allowInverse)
		{
			rect = OrderMinMax(rect);
			other = OrderMinMax(other);
		}
		return rect.Overlaps(other);
	}

	public static MyVector2 NormalizedToPoint(MyRect rectangle, MyVector2 normalizedRectCoordinates)
	{
		return new MyVector2(MyMath.Lerp(rectangle.x, rectangle.xMax, normalizedRectCoordinates.x), MyMath.Lerp(rectangle.y, rectangle.yMax, normalizedRectCoordinates.y));
	}

	public static bool operator !=(MyRect lhs, MyRect rhs)
	{
		return !(lhs == rhs);
	}

	public static bool operator ==(MyRect lhs, MyRect rhs)
	{
		if (lhs.x == rhs.x && lhs.y == rhs.y && lhs.xMax == rhs.xMax)
		{
			return lhs.yMax == rhs.yMax;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ (xMax.GetHashCode() << 2) ^ (y.GetHashCode() >> 2) ^ (yMax.GetHashCode() >> 1);
	}

	public override bool Equals(object other)
	{
		if (!(other is MyRect))
		{
			return false;
		}
		return Equals((MyRect)other);
	}

	public bool Equals(MyRect other)
	{
		if (x.Equals(other.x) && y.Equals(other.y) && xMax.Equals(other.xMax))
		{
			return yMax.Equals(other.yMax);
		}
		return false;
	}

	public override string ToString()
	{
		return $"(x:{x:F2}, y:{y:F2}, xMax:{xMax:F2}, yMax:{yMax:F2})";
	}
}
