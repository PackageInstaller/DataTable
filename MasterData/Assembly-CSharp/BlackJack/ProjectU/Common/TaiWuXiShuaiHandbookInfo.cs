using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public struct TaiWuXiShuaiHandbookInfo : IEquatable<TaiWuXiShuaiHandbookInfo>
{
	public TaiWuXiShuaiCricketType CricketType;

	public int ColorId;

	public int PartId;

	public int SpecialId;

	public int Count;

	public int Grade;

	public int FirstGotTime;

	public bool Equals(TaiWuXiShuaiHandbookInfo p1)
	{
		if (CricketType == p1.CricketType && ColorId == p1.ColorId && PartId == p1.PartId)
		{
			return SpecialId == p1.SpecialId;
		}
		return false;
	}

	public override bool Equals(object p1)
	{
		if (p1 is TaiWuXiShuaiHandbookInfo p2)
		{
			return Equals(p2);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((int)(17 * 31 + CricketType) * 31 + ColorId) * 31 + PartId) * 31 + SpecialId;
	}
}
