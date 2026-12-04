using System.Collections.Generic;

namespace CustomGamePlay;

public static class PointDistributionTemplates
{
	public static bool FirstFilter(List<PointWrapper> points, int index, int arg0)
	{
		return index == 0;
	}

	public static bool LastFilter(List<PointWrapper> points, int index, int arg0)
	{
		return index == points.Count - 1;
	}

	public static bool NumFilter(List<PointWrapper> points, int index, int arg0)
	{
		return index + 1 == arg0;
	}

	public static int DistanceComparison(PointWrapper pointWrapperA, PointWrapper pointWrapperB)
	{
		if (!(pointWrapperA.RelativeDistanceSq <= pointWrapperB.RelativeDistanceSq))
		{
			return 1;
		}
		return -1;
	}

	public static int ReverseDistanceComparison(PointWrapper pointWrapperA, PointWrapper pointWrapperB)
	{
		return -1 * DistanceComparison(pointWrapperA, pointWrapperB);
	}

	public static int RowColumnComparison(PointWrapper pointWrapperA, PointWrapper pointWrapperB)
	{
		if (pointWrapperA.OptionalRow != pointWrapperB.OptionalRow)
		{
			if (pointWrapperA.OptionalRow > pointWrapperB.OptionalRow)
			{
				return 1;
			}
			return -1;
		}
		if (pointWrapperA.OptionalColumn > pointWrapperB.OptionalColumn)
		{
			return 1;
		}
		return -1;
	}

	public static int ReverseRowColumnComparison(PointWrapper pointWrapperA, PointWrapper pointWrapperB)
	{
		return -1 * RowColumnComparison(pointWrapperA, pointWrapperB);
	}

	public static int ColumnRowComparison(PointWrapper pointWrapperA, PointWrapper pointWrapperB)
	{
		if (pointWrapperA.OptionalColumn != pointWrapperB.OptionalColumn)
		{
			if (pointWrapperA.OptionalColumn > pointWrapperB.OptionalColumn)
			{
				return 1;
			}
			return -1;
		}
		if (pointWrapperA.OptionalRow > pointWrapperB.OptionalRow)
		{
			return 1;
		}
		return -1;
	}

	public static int ReverseColumnRowComparison(PointWrapper pointWrapperA, PointWrapper pointWrapperB)
	{
		return -1 * ColumnRowComparison(pointWrapperA, pointWrapperB);
	}

	public static int RowReverseColumnComparison(PointWrapper pointWrapperA, PointWrapper pointWrapperB)
	{
		if (pointWrapperA.OptionalRow != pointWrapperB.OptionalRow)
		{
			if (pointWrapperA.OptionalRow < pointWrapperB.OptionalRow)
			{
				return 1;
			}
			return -1;
		}
		if (pointWrapperA.OptionalColumn > pointWrapperB.OptionalColumn)
		{
			return 1;
		}
		return -1;
	}

	public static int RowColumnReverseComparison(PointWrapper pointWrapperA, PointWrapper pointWrapperB)
	{
		return -1 * RowReverseColumnComparison(pointWrapperA, pointWrapperB);
	}

	public static int ColumnReverseRowComparison(PointWrapper pointWrapperA, PointWrapper pointWrapperB)
	{
		if (pointWrapperA.OptionalColumn != pointWrapperB.OptionalColumn)
		{
			if (pointWrapperA.OptionalColumn < pointWrapperB.OptionalColumn)
			{
				return 1;
			}
			return -1;
		}
		if (pointWrapperA.OptionalRow > pointWrapperB.OptionalRow)
		{
			return 1;
		}
		return -1;
	}

	public static int ColumnRowReverseComparison(PointWrapper pointWrapperA, PointWrapper pointWrapperB)
	{
		return -1 * ColumnReverseRowComparison(pointWrapperA, pointWrapperB);
	}
}
