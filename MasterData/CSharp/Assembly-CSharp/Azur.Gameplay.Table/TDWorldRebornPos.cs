using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldRebornPos
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetInstance().GetInt(rowOffset, 1);

	public int sceneId => TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetInstance().GetInt(rowOffset, 2);

	public List<float> position => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetInstance().GetVString(rowOffset, 3));

	public List<float> rotation => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetInstance().GetVString(rowOffset, 4));

	public List<List<int>> actionList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetInstance().GetVString(rowOffset, 5));

	public Dictionary<int, int> worldDiffRule => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetInstance().GetVString(rowOffset, 6));

	public Dictionary<string, int> extraConfig => Singleton<TableMgr>.Instance.GetStrIntDict(TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDWorldRebornPos left, TDWorldRebornPos right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldRebornPos left, TDWorldRebornPos right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldRebornPos? left, TDWorldRebornPos? right)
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

	public static bool operator !=(TDWorldRebornPos? left, TDWorldRebornPos? right)
	{
		return !(left == right);
	}
}
