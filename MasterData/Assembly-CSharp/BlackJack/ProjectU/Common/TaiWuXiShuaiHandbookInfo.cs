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

	public bool Equals(TaiWuXiShuaiHandbookInfo _1)
	{
		if (CricketType == _1.CricketType && ColorId == _1.ColorId && PartId == _1.PartId)
		{
			return SpecialId == _1.SpecialId;
		}
		return false;
	}

	public override bool Equals(object _1)
	{
		if (_1 is TaiWuXiShuaiHandbookInfo taiWuXiShuaiHandbookInfo)
		{
			return Equals(taiWuXiShuaiHandbookInfo);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((int)(17 * 31 + CricketType) * 31 + ColorId) * 31 + PartId) * 31 + SpecialId;
	}
}
