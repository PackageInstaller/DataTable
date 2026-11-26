using System;

namespace Azur.Core.MMap;

public struct VString4 : IEquatable<VString4>
{
	public VString v0;

	public VString v1;

	public VString v2;

	public VString v3;

	public VString4(VString v0, VString v1, VString v2, VString v3)
	{
		this.v0 = v0;
		this.v1 = v1;
		this.v2 = v2;
		this.v3 = v3;
	}

	public VString4(string s0, string s1, string s2, string s3)
	{
		v0 = ToVString(s0);
		v1 = ToVString(s1);
		v2 = ToVString(s2);
		v3 = ToVString(s3);
	}

	public bool Equals(VString4 other)
	{
		if (v0.Equals(other.v0) && v1.Equals(other.v1) && v2.Equals(other.v2))
		{
			return v3.Equals(other.v3);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return v0.GetHashCode() ^ v1.GetHashCode() ^ v2.GetHashCode() ^ v3.GetHashCode();
	}

	private static VString ToVString(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s.ToVString();
		}
		return VString.Invalid;
	}
}
