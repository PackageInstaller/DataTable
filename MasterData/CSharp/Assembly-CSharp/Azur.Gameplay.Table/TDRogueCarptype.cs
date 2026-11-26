using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDRogueCarptype
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueCarptypeTable, TDRogueCarptype, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] littleicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRogueCarptypeTable, TDRogueCarptype, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDRogueCarptype left, TDRogueCarptype right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueCarptype left, TDRogueCarptype right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueCarptype? left, TDRogueCarptype? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDRogueCarptype? left, TDRogueCarptype? right)
	{
		return !(left == right);
	}
}
