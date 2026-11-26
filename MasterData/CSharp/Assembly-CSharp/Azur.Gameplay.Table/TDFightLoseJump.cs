using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFightLoseJump
{
	public int rowOffset;

	public int id => TDBaseTable<TDFightLoseJumpTable, TDFightLoseJump, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("fight_lose_jump", TDBaseTable<TDFightLoseJumpTable, TDFightLoseJump, int>.GetInstance().GetVString(rowOffset, 1));

	public int common_jump => TDBaseTable<TDFightLoseJumpTable, TDFightLoseJump, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] resource => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDFightLoseJumpTable, TDFightLoseJump, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDFightLoseJump left, TDFightLoseJump right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFightLoseJump left, TDFightLoseJump right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFightLoseJump? left, TDFightLoseJump? right)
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

	public static bool operator !=(TDFightLoseJump? left, TDFightLoseJump? right)
	{
		return !(left == right);
	}
}
