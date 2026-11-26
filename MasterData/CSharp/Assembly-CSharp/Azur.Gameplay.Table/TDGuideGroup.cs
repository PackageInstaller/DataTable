using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGuideGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] bavTreePath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public bool isWorking => TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetBool(rowOffset, 2);

	public int guideType => TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetInt(rowOffset, 3);

	public int guidePriority => TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetInt(rowOffset, 4);

	public bool isBreak => TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetBool(rowOffset, 5);

	public int triggerSource => TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetInt(rowOffset, 6);

	public List<int> guideAndCondition => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetVString(rowOffset, 7));

	public List<int> guideOrCondition => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetVString(rowOffset, 8));

	public List<int> triggerScene => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetVString(rowOffset, 9));

	public bool isRepeat => TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetBool(rowOffset, 10);

	public List<int> guideAndDisableCondition => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetVString(rowOffset, 11));

	public List<int> guideOrDisableCondition => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetVString(rowOffset, 12));

	public bool isBattle => TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetBool(rowOffset, 13);

	public bool isNoBattle => TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetBool(rowOffset, 14);

	public List<int> tutorialId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetVString(rowOffset, 15));

	public List<int> mutualExclusion => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetVString(rowOffset, 16));

	public List<int> playableId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetVString(rowOffset, 17));

	public bool isHome => TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetBool(rowOffset, 18);

	public int isBattleGuide => TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetInt(rowOffset, 19);

	public bool reviewModeIsWorking_tishen => TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetBool(rowOffset, 20);

	public bool isGuideFallbackSkipEnabled => TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetInstance().GetBool(rowOffset, 21);

	public static bool operator ==(TDGuideGroup left, TDGuideGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGuideGroup left, TDGuideGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGuideGroup? left, TDGuideGroup? right)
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

	public static bool operator !=(TDGuideGroup? left, TDGuideGroup? right)
	{
		return !(left == right);
	}
}
