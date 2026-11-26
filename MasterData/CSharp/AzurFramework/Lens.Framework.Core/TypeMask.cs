namespace Lens.Framework.Core;

public class TypeMask
{
	public int mask { get; private set; }

	public bool Contains(int other)
	{
		return (mask & other) != 0;
	}

	public void SetMask(int value)
	{
		mask = value;
	}

	public int Add(int other)
	{
		mask |= other;
		return mask;
	}

	public int Remove(int other)
	{
		mask &= ~other;
		return mask;
	}

	public int Reset()
	{
		return mask = 0;
	}

	public static bool Contain(int mask, int other)
	{
		return (mask & other) != 0;
	}

	public override string ToString()
	{
		return base.ToString();
	}
}
