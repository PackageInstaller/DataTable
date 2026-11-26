using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Azur.Core.MMap;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct UObjectId : IEquatable<UObjectId>
{
	public long localId;

	public VString assetPath;

	public bool isValid => assetPath.isValid;

	public UObjectId(string assetPath, long localId = 0L)
		: this(VString.AssetPathToVString(assetPath), localId)
	{
	}

	public UObjectId(VString assetPath, long localId = 0L)
	{
		this.assetPath = assetPath;
		this.localId = localId;
	}

	public bool Equals(UObjectId other)
	{
		if (assetPath == other.assetPath)
		{
			return localId == other.localId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return assetPath.GetHashCode() ^ localId.GetHashCode();
	}

	public override string ToString()
	{
		Hash128 hash = Hash128.Compute(assetPath.value);
		if (localId != 0L)
		{
			return $"{hash}.{(ulong)localId:X}";
		}
		return hash.ToString();
	}

	public string ToLogString()
	{
		if (localId != 0L)
		{
			return $"{assetPath.value}.{(ulong)localId:X}";
		}
		return assetPath.value;
	}

	public static bool operator ==(UObjectId a, UObjectId b)
	{
		if (a.assetPath == b.assetPath)
		{
			return a.localId == b.localId;
		}
		return false;
	}

	public static bool operator !=(UObjectId a, UObjectId b)
	{
		return !(a == b);
	}

	public static bool operator ==(UObjectId? a, UObjectId? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return !b.Value.isValid;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return !a.Value.isValid;
		}
		return a.Value == b.Value;
	}

	public static bool operator !=(UObjectId? a, UObjectId? b)
	{
		return !(a == b);
	}
}
