using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeCropType
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeCropTypeTable, TDHomeCropType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString cropType => Singleton<TableMgr>.Instance.GetLangStr("home_crop_type", TDBaseTable<TDHomeCropTypeTable, TDHomeCropType, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDHomeCropType left, TDHomeCropType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeCropType left, TDHomeCropType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeCropType? left, TDHomeCropType? right)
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

	public static bool operator !=(TDHomeCropType? left, TDHomeCropType? right)
	{
		return !(left == right);
	}
}
