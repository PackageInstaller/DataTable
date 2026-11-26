using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMountSaddle
{
	public int rowOffset;

	public int id => TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("mount_saddle", TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("mount_saddle", TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString specialDesc => Singleton<TableMgr>.Instance.GetLangStr("mount_saddle", TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetInstance().GetVString(rowOffset, 4));

	public int rarity => TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetInstance().GetInt(rowOffset, 5);

	public string[] defaultSaddle => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetInstance().GetVString(rowOffset, 6));

	public int defaultID => TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDMountSaddle left, TDMountSaddle right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMountSaddle left, TDMountSaddle right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMountSaddle? left, TDMountSaddle? right)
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

	public static bool operator !=(TDMountSaddle? left, TDMountSaddle? right)
	{
		return !(left == right);
	}
}
