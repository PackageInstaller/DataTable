namespace Dest.Math;

internal class Query
{
	protected Query()
	{
	}

	public static bool Sort(ref int p1, ref int p2)
	{
		if (p1 < p2)
		{
			return true;
		}
		int num = p1;
		p1 = p2;
		p2 = num;
		return false;
	}

	public static bool Sort(ref int p1, ref int p2, ref int p3)
	{
		int num;
		int num2;
		int num3;
		bool result;
		if (p1 < p2)
		{
			if (p3 < p1)
			{
				num = p3;
				num2 = p1;
				num3 = p2;
				result = true;
			}
			else if (p3 < p2)
			{
				num = p1;
				num2 = p3;
				num3 = p2;
				result = false;
			}
			else
			{
				num = p1;
				num2 = p2;
				num3 = p3;
				result = true;
			}
		}
		else if (p3 < p2)
		{
			num = p3;
			num2 = p2;
			num3 = p1;
			result = false;
		}
		else if (p3 < p1)
		{
			num = p2;
			num2 = p3;
			num3 = p1;
			result = true;
		}
		else
		{
			num = p2;
			num2 = p1;
			num3 = p3;
			result = false;
		}
		p1 = num;
		p2 = num2;
		p3 = num3;
		return result;
	}

	public static bool Sort(ref int p1, ref int p2, ref int p3, ref int p4)
	{
		int num;
		int num2;
		int num3;
		int num4;
		bool result;
		if (p1 < p2)
		{
			if (p3 < p4)
			{
				if (p2 < p3)
				{
					num = p1;
					num2 = p2;
					num3 = p3;
					num4 = p4;
					result = true;
				}
				else if (p4 < p1)
				{
					num = p3;
					num2 = p4;
					num3 = p1;
					num4 = p2;
					result = true;
				}
				else if (p3 < p1)
				{
					if (p4 < p2)
					{
						num = p3;
						num2 = p1;
						num3 = p4;
						num4 = p2;
						result = false;
					}
					else
					{
						num = p3;
						num2 = p1;
						num3 = p2;
						num4 = p4;
						result = true;
					}
				}
				else if (p4 < p2)
				{
					num = p1;
					num2 = p3;
					num3 = p4;
					num4 = p2;
					result = true;
				}
				else
				{
					num = p1;
					num2 = p3;
					num3 = p2;
					num4 = p4;
					result = false;
				}
			}
			else if (p2 < p4)
			{
				num = p1;
				num2 = p2;
				num3 = p4;
				num4 = p3;
				result = false;
			}
			else if (p3 < p1)
			{
				num = p4;
				num2 = p3;
				num3 = p1;
				num4 = p2;
				result = false;
			}
			else if (p4 < p1)
			{
				if (p3 < p2)
				{
					num = p4;
					num2 = p1;
					num3 = p3;
					num4 = p2;
					result = true;
				}
				else
				{
					num = p4;
					num2 = p1;
					num3 = p2;
					num4 = p3;
					result = false;
				}
			}
			else if (p3 < p2)
			{
				num = p1;
				num2 = p4;
				num3 = p3;
				num4 = p2;
				result = false;
			}
			else
			{
				num = p1;
				num2 = p4;
				num3 = p2;
				num4 = p3;
				result = true;
			}
		}
		else if (p3 < p4)
		{
			if (p1 < p3)
			{
				num = p2;
				num2 = p1;
				num3 = p3;
				num4 = p4;
				result = false;
			}
			else if (p4 < p2)
			{
				num = p3;
				num2 = p4;
				num3 = p2;
				num4 = p1;
				result = false;
			}
			else if (p3 < p2)
			{
				if (p4 < p1)
				{
					num = p3;
					num2 = p2;
					num3 = p4;
					num4 = p1;
					result = true;
				}
				else
				{
					num = p3;
					num2 = p2;
					num3 = p1;
					num4 = p4;
					result = false;
				}
			}
			else if (p4 < p1)
			{
				num = p2;
				num2 = p3;
				num3 = p4;
				num4 = p1;
				result = false;
			}
			else
			{
				num = p2;
				num2 = p3;
				num3 = p1;
				num4 = p4;
				result = true;
			}
		}
		else if (p1 < p4)
		{
			num = p2;
			num2 = p1;
			num3 = p4;
			num4 = p3;
			result = true;
		}
		else if (p3 < p2)
		{
			num = p4;
			num2 = p3;
			num3 = p2;
			num4 = p1;
			result = true;
		}
		else if (p4 < p2)
		{
			if (p3 < p1)
			{
				num = p4;
				num2 = p2;
				num3 = p3;
				num4 = p1;
				result = false;
			}
			else
			{
				num = p4;
				num2 = p2;
				num3 = p1;
				num4 = p3;
				result = true;
			}
		}
		else if (p3 < p1)
		{
			num = p2;
			num2 = p4;
			num3 = p3;
			num4 = p1;
			result = true;
		}
		else
		{
			num = p2;
			num2 = p4;
			num3 = p1;
			num4 = p3;
			result = false;
		}
		p1 = num;
		p2 = num2;
		p3 = num3;
		p4 = num4;
		return result;
	}
}
