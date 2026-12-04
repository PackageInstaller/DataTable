using System;

namespace CSnap.Client;

public struct SideTipData : IEquatable<SideTipData>
{
	public int Icon;

	public int Title;

	public int Type;

	public int iParam1;

	public int iParam2;

	public const int K_SIDETIP_TYPE_MAIL = 1;

	public const int K_SIDETIP_TYPE_FRIEND = 2;

	public const int K_SIDETIP_TYPE_TASK = 3;

	public static SideTipData NewMail = new SideTipData
	{
		Icon = 607,
		Title = 970,
		Type = 1
	};

	public static SideTipData NewFriend = new SideTipData
	{
		Icon = 608,
		Title = 971,
		Type = 2
	};

	public static SideTipData UpdateTask = new SideTipData
	{
		Icon = 609,
		Title = 973,
		Type = 3
	};

	public bool Equals(SideTipData other)
	{
		if (Icon == other.Icon && Title == other.Title && Type == other.Type && iParam1 == other.iParam1)
		{
			return iParam2 == other.iParam2;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is SideTipData other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Icon, Title);
	}
}
