using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeLandscapeTree
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetInstance().GetInt(rowOffset, 0);

	public int landscapeTreeStage => TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString landscapeName => Singleton<TableMgr>.Instance.GetLangStr("home_landscape_tree", TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetInstance().GetVString(rowOffset, 2));

	public int upNeedschedule => TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetInstance().GetInt(rowOffset, 3);

	public string landscapeLayer => TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString landscapeLayerVStr => TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetInstance().GetVString(rowOffset, 4);

	public List<int> otherResource => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetInstance().GetVString(rowOffset, 5));

	public int storyId => TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDHomeLandscapeTree left, TDHomeLandscapeTree right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeLandscapeTree left, TDHomeLandscapeTree right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeLandscapeTree? left, TDHomeLandscapeTree? right)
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

	public static bool operator !=(TDHomeLandscapeTree? left, TDHomeLandscapeTree? right)
	{
		return !(left == right);
	}
}
