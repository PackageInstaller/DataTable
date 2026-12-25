using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

internal struct TaiWuXiShuaiHandbookKey(TaiWuXiShuaiCricketType p1, int p2, int p3, int p4) : IEquatable<TaiWuXiShuaiHandbookKey>
{
	public TaiWuXiShuaiCricketType CricketType = p1;

	public int ColorId = p2;

	public int PartId = p3;

	public int SpecialId = p4;

	public static TaiWuXiShuaiHandbookKey FromCricket(TaiWuXiShuaiCricketInfo p1)
	{
		if (p1 == null)
		{
			return default;
		}
		return new TaiWuXiShuaiHandbookKey(p1.CricketType, p1.ColorId, p1.PartId, p1.SpecialId);
	}

	public static TaiWuXiShuaiHandbookKey FromHandbookInfo(TaiWuXiShuaiHandbookInfo p1)
	{
		return new TaiWuXiShuaiHandbookKey(p1.CricketType, p1.ColorId, p1.PartId, p1.SpecialId);
	}

	public bool Equals(TaiWuXiShuaiHandbookKey p1)
	{
		if (CricketType == p1.CricketType && ColorId == p1.ColorId && PartId == p1.PartId)
		{
			return SpecialId == p1.SpecialId;
		}
		return false;
	}

	public override bool Equals(object p1)
	{
		if (p1 is TaiWuXiShuaiHandbookKey)
		{
			return Equals((TaiWuXiShuaiHandbookKey)p1);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((17 * 31 + CricketType.GetHashCode()) * 31 + ColorId) * 31 + PartId) * 31 + SpecialId;
	}
}
