using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCharKibo
{
	public int rowOffset;

	public int id => TDBaseTable<TDCharKiboTable, TDCharKibo, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString characterName => Singleton<TableMgr>.Instance.GetLangStr("char_kibo", TDBaseTable<TDCharKiboTable, TDCharKibo, int>.GetInstance().GetVString(rowOffset, 1));

	public int getType => TDBaseTable<TDCharKiboTable, TDCharKibo, int>.GetInstance().GetInt(rowOffset, 2);

	public string unlockCondition => TDBaseTable<TDCharKiboTable, TDCharKibo, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString unlockConditionVStr => TDBaseTable<TDCharKiboTable, TDCharKibo, int>.GetInstance().GetVString(rowOffset, 3);

	public LangString unlockDesc => Singleton<TableMgr>.Instance.GetLangStr("char_kibo", TDBaseTable<TDCharKiboTable, TDCharKibo, int>.GetInstance().GetVString(rowOffset, 4));

	public string unlockReward => TDBaseTable<TDCharKiboTable, TDCharKibo, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString unlockRewardVStr => TDBaseTable<TDCharKiboTable, TDCharKibo, int>.GetInstance().GetVString(rowOffset, 5);

	public int systemJump => TDBaseTable<TDCharKiboTable, TDCharKibo, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDCharKibo left, TDCharKibo right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCharKibo left, TDCharKibo right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCharKibo? left, TDCharKibo? right)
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

	public static bool operator !=(TDCharKibo? left, TDCharKibo? right)
	{
		return !(left == right);
	}
}
