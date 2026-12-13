using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

internal struct TaiWuXiShuaiHandbookKey(TaiWuXiShuaiCricketType _1, int _1, int _1, int _1) : IEquatable<TaiWuXiShuaiHandbookKey>
{
	public TaiWuXiShuaiCricketType CricketType = _1;

	public int ColorId = _1;

	public int PartId = _1;

	public int SpecialId = _1;

	public static TaiWuXiShuaiHandbookKey FromCricket(TaiWuXiShuaiCricketInfo _1)
	{
		if (_1 == null)
		{
			return default;
		}
		return new TaiWuXiShuaiHandbookKey(_1.CricketType, _1.ColorId, _1.PartId, _1.SpecialId);
	}

	public static TaiWuXiShuaiHandbookKey FromHandbookInfo(TaiWuXiShuaiHandbookInfo _1)
	{
		return new TaiWuXiShuaiHandbookKey(_1.CricketType, _1.ColorId, _1.PartId, _1.SpecialId);
	}

	public bool Equals(TaiWuXiShuaiHandbookKey _1)
	{
		if (CricketType == _1.CricketType && ColorId == _1.ColorId && PartId == _1.PartId)
		{
			return SpecialId == _1.SpecialId;
		}
		return false;
	}

	public override bool Equals(object _1)
	{
		if (_1 is TaiWuXiShuaiHandbookKey)
		{
			return Equals((TaiWuXiShuaiHandbookKey)_1);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((17 * 31 + CricketType.GetHashCode()) * 31 + ColorId) * 31 + PartId) * 31 + SpecialId;
	}
}
