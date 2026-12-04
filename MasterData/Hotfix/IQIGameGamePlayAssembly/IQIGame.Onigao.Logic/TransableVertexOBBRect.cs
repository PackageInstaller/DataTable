using System;
using System.Numerics;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public class TransableVertexOBBRect : IReusableClass
{
	private Matrix3x2 inverseMatrix = Matrix3x2.Identity;

	private Vector2Logic newOrigin = Vector2Logic.zero;

	private Vector2Logic axisY;

	public uint MaxStore => 20u;

	public float width { get; private set; }

	public float height { get; private set; }

	public Vector2Logic originalCenter { get; private set; }

	public Vector2Logic[] originalVertices { get; } = new Vector2Logic[4];

	public Vector2Logic center { get; private set; }

	public Vector2Logic[] vertices { get; } = new Vector2Logic[4];

	public float minX { get; private set; } = float.MaxValue;

	public float maxX { get; private set; } = float.MinValue;

	public float minY { get; private set; } = float.MaxValue;

	public float maxY { get; private set; } = float.MinValue;

	public void Init(Vector2Logic center, float width, float height, float rotation)
	{
		this.width = width;
		this.height = height;
		originalCenter = center;
		this.center = center;
		float num = width / 2f;
		float num2 = height / 2f;
		originalVertices[0] = new Vector2Logic(center.x - num, center.y - num2);
		originalVertices[1] = new Vector2Logic(center.x + num, center.y - num2);
		originalVertices[2] = new Vector2Logic(center.x + num, center.y + num2);
		originalVertices[3] = new Vector2Logic(center.x - num, center.y + num2);
		if (rotation == 0f)
		{
			axisY = new Vector2Logic(0f, 1f);
		}
		else
		{
			float num3 = rotation * MathLogic.Deg2Rad;
			Vector2Logic rhs = new Vector2Logic((float)Math.Cos(num3), 0f - (float)Math.Sin(num3));
			axisY = new Vector2Logic(0f - rhs.y, rhs.x);
			for (int i = 0; i < originalVertices.Length; i++)
			{
				Vector2Logic lhs = originalVertices[i] - originalCenter;
				Vector2Logic vector2Logic = new Vector2Logic(Vector2Logic.Dot(lhs, rhs), Vector2Logic.Dot(lhs, axisY));
				originalVertices[i] = vector2Logic + originalCenter;
			}
		}
		for (int j = 0; j < originalVertices.Length; j++)
		{
			Vector2Logic vector2Logic2 = originalVertices[j];
			vertices[j] = vector2Logic2;
			minX = Math.Min(minX, vector2Logic2.x);
			maxX = Math.Max(maxX, vector2Logic2.x);
			minY = Math.Min(minY, vector2Logic2.y);
			maxY = Math.Max(maxY, vector2Logic2.y);
		}
	}

	public void TransformByNewAxis(Vector2Logic newOrigin, Vector2Logic newAxisY)
	{
		this.newOrigin = newOrigin;
		if (axisY == newAxisY)
		{
			for (int i = 0; i < originalVertices.Length; i++)
			{
				vertices[i] = originalVertices[i] - newOrigin;
			}
			center = originalCenter - newOrigin;
		}
		else
		{
			axisY = newAxisY;
			Vector2Logic vector2Logic = new Vector2Logic(newAxisY.y, 0f - newAxisY.x);
			Matrix3x2 matrix = new Matrix3x2(vector2Logic.x, 0f - vector2Logic.y, 0f - newAxisY.x, newAxisY.y, 0f, 0f);
			inverseMatrix = new Matrix3x2(vector2Logic.x, 0f - newAxisY.x, 0f - vector2Logic.y, newAxisY.y, 0f, 0f);
			for (int j = 0; j < originalVertices.Length; j++)
			{
				Vector2Logic vector2Logic2 = Transform(originalVertices[j] - newOrigin, matrix);
				vertices[j] = vector2Logic2;
			}
			center = Transform(originalCenter - newOrigin, matrix);
		}
		minX = float.MaxValue;
		maxX = float.MinValue;
		minY = float.MaxValue;
		maxY = float.MinValue;
		for (int k = 0; k < vertices.Length; k++)
		{
			Vector2Logic vector2Logic3 = vertices[k];
			minX = Math.Min(minX, vector2Logic3.x);
			maxX = Math.Max(maxX, vector2Logic3.x);
			minY = Math.Min(minY, vector2Logic3.y);
			maxY = Math.Max(maxY, vector2Logic3.y);
		}
	}

	private static Vector2Logic Transform(Vector2Logic position, Matrix3x2 matrix)
	{
		return new Vector2Logic(position.x * matrix.M11 + position.y * matrix.M21 + matrix.M31, position.x * matrix.M12 + position.y * matrix.M22 + matrix.M32);
	}

	public Vector2Logic RevertVectorToOrigin(Vector2Logic v1)
	{
		return Transform(v1, inverseMatrix) + newOrigin;
	}

	public void OnReset()
	{
		minX = float.MaxValue;
		maxX = float.MinValue;
		minY = float.MaxValue;
		maxY = float.MinValue;
		width = 0f;
		height = 0f;
		axisY = default;
		originalCenter = default;
		center = default;
		for (int i = 0; i < originalVertices.Length; i++)
		{
			originalVertices[i] = default;
			vertices[i] = default;
		}
	}
}
