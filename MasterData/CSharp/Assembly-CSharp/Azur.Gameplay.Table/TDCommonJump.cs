using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCommonJump
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetInstance().GetInt(rowOffset, 1);

	public string condition => TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString conditionVStr => TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetInstance().GetVString(rowOffset, 2);

	public string page => TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString pageVStr => TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetInstance().GetVString(rowOffset, 3);

	public List<string> param => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetInstance().GetVString(rowOffset, 4));

	public List<LangString> text => Singleton<TableMgr>.Instance.GetListLangStr("common_jump", TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetInstance().GetVString(rowOffset, 5));

	public int main => TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetInstance().GetInt(rowOffset, 6);

	public List<LangString> lockTips => Singleton<TableMgr>.Instance.GetListLangStr("common_jump", TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] bavTreePath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDCommonJump left, TDCommonJump right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonJump left, TDCommonJump right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonJump? left, TDCommonJump? right)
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

	public static bool operator !=(TDCommonJump? left, TDCommonJump? right)
	{
		return !(left == right);
	}
}
