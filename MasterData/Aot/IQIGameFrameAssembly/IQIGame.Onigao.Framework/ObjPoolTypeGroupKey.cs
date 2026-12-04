using System;

namespace IQIGame.Onigao.Framework;

public struct ObjPoolTypeGroupKey(Type type, int groupId) : IEquatable<ObjPoolTypeGroupKey>
{
	public Type Type = type;

	public int GroupId = groupId;

	public bool Equals(ObjPoolTypeGroupKey other)
	{
		if (Type == other.Type)
		{
			return GroupId == other.GroupId;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is ObjPoolTypeGroupKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((Type != null) ? Type.GetHashCode() : 0) * 397) ^ GroupId.GetHashCode();
	}
}
