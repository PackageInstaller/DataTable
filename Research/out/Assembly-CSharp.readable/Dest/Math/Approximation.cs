using System.Collections.Generic;

namespace Dest.Math;

public static class Approximation
{
	public static Box2 GaussPointsFit2(IList<Vector2D> p1)
	{
		Box2 result = new Box2(Vector2Dex.Zero, Vector2Dex.UnitX, Vector2Dex.UnitY, Vector2Dex.One);
		int count = p1.Count;
		result.Center = p1.get_Item(0);
		for (int i = 1; i < count; i++)
		{
			result.Center += p1.get_Item(i);
		}
		double num = 1f / (float)count;
		result.Center *= num;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		for (int j = 0; j < count; j++)
		{
			Vector2D vector2D = p1.get_Item(j) - result.Center;
			num2 += vector2D.x * vector2D.x;
			num3 += vector2D.x * vector2D.y;
			num4 += vector2D.y * vector2D.y;
		}
		num2 *= num;
		num3 *= num;
		num4 *= num;
		EigenData eigenData = EigenDecomposition.Solve(new double[2, 2]
		{
			{ num2, num3 },
			{ num3, num4 }
		}, p2: true);
		result.Extents.x = eigenData.GetEigenvalue(0);
		result.Extents.y = eigenData.GetEigenvalue(1);
		result.Axis0 = eigenData.GetEigenvector2(0);
		result.Axis1 = eigenData.GetEigenvector2(1);
		return result;
	}

	internal static bool HeightLineFit2(IList<Vector2D> p1, out double p2, out double p3)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		int count = p1.Count;
		for (int i = 0; i < count; i++)
		{
			num += p1.get_Item(i).x;
			num2 += p1.get_Item(i).y;
			num3 += p1.get_Item(i).x * p1.get_Item(i).x;
			num4 += p1.get_Item(i).x * p1.get_Item(i).y;
		}
		double[,] p4 = new double[2, 2]
		{
			{ num3, num },
			{ num, count }
		};
		double[] p5 = new double[2] { num4, num2 };
		bool flag = LinearSystem.Solve2(p4, p5, out double[] p6, 1E-05);
		if (flag)
		{
			p2 = p6[0];
			p3 = p6[1];
			return flag;
		}
		p2 = double.MaxValue;
		p3 = double.MaxValue;
		return flag;
	}

	public static Line2 LeastSquaresLineFit2(IList<Vector2D> p1)
	{
		Line2 result = default;
		int count = p1.Count;
		result.Center = p1.get_Item(0);
		for (int i = 1; i < count; i++)
		{
			result.Center += p1.get_Item(i);
		}
		double num = 1.0 / (double)count;
		result.Center *= num;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		for (int i = 0; i < count; i++)
		{
			Vector2D vector2D = p1.get_Item(i) - result.Center;
			num2 += vector2D.x * vector2D.x;
			num3 += vector2D.x * vector2D.y;
			num4 += vector2D.y * vector2D.y;
		}
		num2 *= num;
		num3 *= num;
		num4 *= num;
		EigenData eigenData = EigenDecomposition.Solve(new double[2, 2]
		{
			{
				num4,
				0.0 - num3
			},
			{ num3, num2 }
		}, p2: false);
		result.Direction = eigenData.GetEigenvector2(1);
		return result;
	}

	public static Box3 GaussPointsFit3(IList<Vector3D> p1)
	{
		Box3 result = new Box3(Vector3Dex.Zero, Vector3Dex.UnitX, Vector3Dex.UnitY, Vector3Dex.UnitZ, Vector3Dex.One);
		int count = p1.Count;
		result.Center = p1.get_Item(0);
		for (int i = 1; i < count; i++)
		{
			result.Center += p1.get_Item(i);
		}
		double num = 1f / (float)count;
		result.Center *= num;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		for (int j = 0; j < count; j++)
		{
			Vector3D vector3D = p1.get_Item(j) - result.Center;
			num2 += vector3D.x * vector3D.x;
			num3 += vector3D.x * vector3D.y;
			num4 += vector3D.x * vector3D.z;
			num5 += vector3D.y * vector3D.y;
			num6 += vector3D.y * vector3D.z;
			num7 += vector3D.z * vector3D.z;
		}
		num2 *= num;
		num3 *= num;
		num4 *= num;
		num5 *= num;
		num6 *= num;
		num7 *= num;
		EigenData eigenData = EigenDecomposition.Solve(new double[3, 3]
		{
			{ num2, num3, num4 },
			{ num3, num5, num6 },
			{ num4, num6, num7 }
		}, p2: true);
		result.Extents.x = eigenData.GetEigenvalue(0);
		result.Axis0 = eigenData.GetEigenvector3(0);
		result.Extents.y = eigenData.GetEigenvalue(1);
		result.Axis1 = eigenData.GetEigenvector3(1);
		result.Extents.z = eigenData.GetEigenvalue(2);
		result.Axis2 = eigenData.GetEigenvector3(2);
		return result;
	}

	public static Line3 LeastsSquaresLineFit3(IList<Vector3D> p1)
	{
		Line3 result = default;
		int count = p1.Count;
		result.Center = p1.get_Item(0);
		for (int i = 1; i < count; i++)
		{
			result.Center += p1.get_Item(i);
		}
		double num = 1.0 / (double)count;
		result.Center *= num;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		for (int i = 0; i < count; i++)
		{
			Vector3D vector3D = p1.get_Item(i) - result.Center;
			num2 += vector3D.x * vector3D.x;
			num3 += vector3D.x * vector3D.y;
			num4 += vector3D.x * vector3D.z;
			num5 += vector3D.y * vector3D.y;
			num6 += vector3D.y * vector3D.z;
			num7 += vector3D.z * vector3D.z;
		}
		num2 *= num;
		num3 *= num;
		num4 *= num;
		num5 *= num;
		num6 *= num;
		num7 *= num;
		double[,] array = new double[3, 3];
		array[0, 0] = num5 + num7;
		array[0, 1] = 0.0 - num3;
		array[0, 2] = 0.0 - num4;
		array[1, 0] = array[0, 1];
		array[1, 1] = num2 + num7;
		array[1, 2] = 0.0 - num6;
		array[2, 0] = array[0, 2];
		array[2, 1] = array[1, 2];
		array[2, 2] = num2 + num5;
		EigenData eigenData = EigenDecomposition.Solve(array, p2: false);
		result.Direction = eigenData.GetEigenvector3(2);
		return result;
	}

	internal static bool HeightPlaneFit3(IList<Vector3D> p1, out double p2, out double p3, out double p4)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		int count = p1.Count;
		for (int i = 0; i < count; i++)
		{
			num += p1.get_Item(i).x;
			num2 += p1.get_Item(i).y;
			num3 += p1.get_Item(i).z;
			num4 += p1.get_Item(i).x * p1.get_Item(i).x;
			num5 += p1.get_Item(i).x * p1.get_Item(i).y;
			num6 += p1.get_Item(i).x * p1.get_Item(i).z;
			num7 += p1.get_Item(i).y * p1.get_Item(i).y;
			num8 += p1.get_Item(i).y * p1.get_Item(i).z;
		}
		double[,] p5 = new double[3, 3]
		{
			{ num4, num5, num },
			{ num5, num7, num2 },
			{ num, num2, count }
		};
		double[] p6 = new double[3] { num6, num8, num3 };
		bool flag = LinearSystem.Solve3(p5, p6, out double[] p7, 1E-05);
		if (flag)
		{
			p2 = p7[0];
			p3 = p7[1];
			p4 = p7[2];
			return flag;
		}
		p2 = double.MaxValue;
		p3 = double.MaxValue;
		p4 = double.MaxValue;
		return flag;
	}

	public static Plane3 LeastSquaresPlaneFit3(IList<Vector3D> p1)
	{
		Vector3D p2 = Vector3Dex.Zero;
		int count = p1.Count;
		for (int i = 0; i < count; i++)
		{
			p2 += p1.get_Item(i);
		}
		double num = 1.0 / (double)count;
		p2 *= num;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		for (int i = 0; i < count; i++)
		{
			Vector3D vector3D = p1.get_Item(i) - p2;
			num2 += vector3D.x * vector3D.x;
			num3 += vector3D.x * vector3D.y;
			num4 += vector3D.x * vector3D.z;
			num5 += vector3D.y * vector3D.y;
			num6 += vector3D.y * vector3D.z;
			num7 += vector3D.z * vector3D.z;
		}
		num2 *= num;
		num3 *= num;
		num4 *= num;
		num5 *= num;
		num6 *= num;
		num7 *= num;
		Vector3D p3 = EigenDecomposition.Solve(new double[3, 3]
		{
			{ num2, num3, num4 },
			{ num3, num5, num6 },
			{ num4, num6, num7 }
		}, p2: false).GetEigenvector3(2);
		return new Plane3(ref p3, ref p2);
	}
}
