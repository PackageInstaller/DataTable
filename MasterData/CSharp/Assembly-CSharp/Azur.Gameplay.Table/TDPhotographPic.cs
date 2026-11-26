using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPhotographPic
{
	public int rowOffset;

	public int id => TDBaseTable<TDPhotographPicTable, TDPhotographPic, int>.GetInstance().GetInt(rowOffset, 0);

	public string systemUnlock => TDBaseTable<TDPhotographPicTable, TDPhotographPic, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString systemUnlockVStr => TDBaseTable<TDPhotographPicTable, TDPhotographPic, int>.GetInstance().GetVString(rowOffset, 1);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPhotographPicTable, TDPhotographPic, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDPhotographPic left, TDPhotographPic right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPhotographPic left, TDPhotographPic right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPhotographPic? left, TDPhotographPic? right)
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

	public static bool operator !=(TDPhotographPic? left, TDPhotographPic? right)
	{
		return !(left == right);
	}
}
