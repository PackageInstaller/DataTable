using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMonthlyCard
{
	public int rowOffset;

	public int id => TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("monthly_card", TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetVString(rowOffset, 1));

	public int charge => TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetInt(rowOffset, 2);

	public int purchaseSdkID => TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetInt(rowOffset, 3);

	public string reward => TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString rewardVStr => TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetVString(rowOffset, 4);

	public string buff => TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString buffVStr => TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetVString(rowOffset, 5);

	public string dailyReward => TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString dailyRewardVStr => TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetVString(rowOffset, 6);

	public int day => TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetInt(rowOffset, 7);

	public int remindMail => TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetInt(rowOffset, 8);

	public int expireMail => TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetInt(rowOffset, 9);

	public int maxDay => TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetInstance().GetInt(rowOffset, 10);

	public static bool operator ==(TDMonthlyCard left, TDMonthlyCard right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMonthlyCard left, TDMonthlyCard right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMonthlyCard? left, TDMonthlyCard? right)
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

	public static bool operator !=(TDMonthlyCard? left, TDMonthlyCard? right)
	{
		return !(left == right);
	}
}
