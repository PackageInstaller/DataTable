using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPhotoFilter
{
	public int rowOffset;

	public int id => TDBaseTable<TDPhotoFilterTable, TDPhotoFilter, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("photo_filter", TDBaseTable<TDPhotoFilterTable, TDPhotoFilter, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDPhotoFilter left, TDPhotoFilter right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPhotoFilter left, TDPhotoFilter right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPhotoFilter? left, TDPhotoFilter? right)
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

	public static bool operator !=(TDPhotoFilter? left, TDPhotoFilter? right)
	{
		return !(left == right);
	}
}
