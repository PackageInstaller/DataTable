using System;
using UnityEngine;

namespace Lens.Framework.Manager;

[Serializable]
public struct CommonProperty : IEquatable<CommonProperty>, IComparable<CommonProperty>
{
	public string name;

	public EMatPropertyType type;

	public Vector4 vector;

	public Texture texture;

	public Color color
	{
		get
		{
			return vector;
		}
		set
		{
			vector = value;
		}
	}

	public float scalar
	{
		get
		{
			return vector.x;
		}
		set
		{
			vector.x = value;
		}
	}

	public bool Equals(CommonProperty other)
	{
		if (name != other.name || type != other.type)
		{
			return false;
		}
		switch (type)
		{
		case EMatPropertyType.Int:
		case EMatPropertyType.Float:
			return scalar == other.scalar;
		case EMatPropertyType.Color:
		case EMatPropertyType.Vector:
			return vector == other.vector;
		case EMatPropertyType.Texture:
			return texture == other.texture;
		default:
			return true;
		}
	}

	public int CompareTo(CommonProperty other)
	{
		return string.Compare(name, other.name, StringComparison.Ordinal);
	}

	public override int GetHashCode()
	{
		int num = HashCode.Combine(name, type);
		switch (type)
		{
		case EMatPropertyType.Int:
		case EMatPropertyType.Float:
			return HashCode.Combine(num, scalar);
		case EMatPropertyType.Color:
		case EMatPropertyType.Vector:
			return HashCode.Combine(num, vector);
		case EMatPropertyType.Texture:
			return HashCode.Combine(num, texture);
		default:
			return num;
		}
	}
}
