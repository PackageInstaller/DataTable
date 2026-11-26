using System.Collections;
using System.Collections.Generic;
using Unity.Collections;

namespace SamDriver.Decal;

internal struct Triangle : IEnumerable<Vertex>, IEnumerable
{
	[ReadOnly]
	public readonly bool IsPresent;

	[ReadOnly]
	public readonly Vertex A;

	[ReadOnly]
	public readonly Vertex B;

	[ReadOnly]
	public readonly Vertex C;

	private Float3? _geometryNormal;

	public Float3 GeometryNormal
	{
		get
		{
			if (!_geometryNormal.HasValue)
			{
				_geometryNormal = Float3.Normalize(Float3.CrossProduct(B.Position - A.Position, C.Position - A.Position));
			}
			return _geometryNormal.Value;
		}
	}

	public Triangle(Vertex a_, Vertex b_, Vertex c_)
	{
		A = a_;
		B = b_;
		C = c_;
		_geometryNormal = null;
		IsPresent = true;
	}

	public IEnumerator<Vertex> GetEnumerator()
	{
		yield return A;
		yield return B;
		yield return C;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IEnumerable<Edge> EnumerateEdges()
	{
		yield return new Edge(A, B);
		yield return new Edge(B, C);
		yield return new Edge(C, A);
	}

	public bool IsAxialXLineWithin(float y, float z)
	{
		return IsProjectedVertexWithinTriangle(Float3.SetXZero(A.Position), Float3.SetXZero(B.Position), Float3.SetXZero(C.Position), new Float3(0f, y, z));
	}

	public bool IsAxialYLineWithin(float x, float z)
	{
		return IsProjectedVertexWithinTriangle(Float3.SetYZero(A.Position), Float3.SetYZero(B.Position), Float3.SetYZero(C.Position), new Float3(x, 0f, z));
	}

	public bool IsAxialZLineWithin(float x, float y)
	{
		return IsProjectedVertexWithinTriangle(Float3.SetZZero(A.Position), Float3.SetZZero(B.Position), Float3.SetZZero(C.Position), new Float3(x, y, 0f));
	}

	public float getXAtYZ(float y, float z)
	{
		return (Float3.DotProduct(GeometryNormal, A.Position) - GeometryNormal.y * y - GeometryNormal.z * z) / GeometryNormal.x;
	}

	public float getYAtXZ(float x, float z)
	{
		return (Float3.DotProduct(GeometryNormal, A.Position) - GeometryNormal.x * x - GeometryNormal.z * z) / GeometryNormal.y;
	}

	public float GetZAtXY(float x, float y)
	{
		return (Float3.DotProduct(GeometryNormal, A.Position) - GeometryNormal.x * x - GeometryNormal.y * y) / GeometryNormal.z;
	}

	public Float3 InterpolateNormal(Float3 targetPoint)
	{
		Float3 a = B.Position - A.Position;
		Float3 b = C.Position - A.Position;
		Float3 b2 = Float3.CrossProduct(a, b);
		Float3 @float = targetPoint - A.Position;
		float num = Float3.DotProduct(Float3.CrossProduct(a, @float), b2) / b2.MagnitudeSquared;
		float num2 = Float3.DotProduct(Float3.CrossProduct(@float, b), b2) / b2.MagnitudeSquared;
		return Float3.Normalize((1f - num - num2) * A.Normal + num2 * B.Normal + num * C.Normal);
	}

	public static bool IsProjectedVertexWithinTriangle(Float3 A, Float3 B, Float3 C, Float3 P)
	{
		Float3 a = B - A;
		Float3 b = C - A;
		Float3 b2 = Float3.CrossProduct(a, b);
		Float3 @float = P - A;
		float num = Float3.DotProduct(Float3.CrossProduct(a, @float), b2) / b2.MagnitudeSquared;
		float num2 = Float3.DotProduct(Float3.CrossProduct(@float, b), b2) / b2.MagnitudeSquared;
		float num3 = 1f - num - num2;
		if (num3 >= 0f && num3 <= 1f && num2 >= 0f && num2 <= 1f && num >= 0f)
		{
			return num <= 1f;
		}
		return false;
	}
}
