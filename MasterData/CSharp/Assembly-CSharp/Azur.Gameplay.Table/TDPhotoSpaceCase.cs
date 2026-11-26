using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPhotoSpaceCase
{
	public int rowOffset;

	public int id => TDBaseTable<TDPhotoSpaceCaseTable, TDPhotoSpaceCase, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString caseName => Singleton<TableMgr>.Instance.GetLangStr("photo_space_case", TDBaseTable<TDPhotoSpaceCaseTable, TDPhotoSpaceCase, int>.GetInstance().GetVString(rowOffset, 1));

	public int defaultParam => TDBaseTable<TDPhotoSpaceCaseTable, TDPhotoSpaceCase, int>.GetInstance().GetInt(rowOffset, 2);

	public string unlock => TDBaseTable<TDPhotoSpaceCaseTable, TDPhotoSpaceCase, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString unlockVStr => TDBaseTable<TDPhotoSpaceCaseTable, TDPhotoSpaceCase, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDPhotoSpaceCase left, TDPhotoSpaceCase right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPhotoSpaceCase left, TDPhotoSpaceCase right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPhotoSpaceCase? left, TDPhotoSpaceCase? right)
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

	public static bool operator !=(TDPhotoSpaceCase? left, TDPhotoSpaceCase? right)
	{
		return !(left == right);
	}
}
