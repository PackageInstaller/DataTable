using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPhotographParam
{
	public int rowOffset;

	public int id => TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetInt(rowOffset, 1);

	public int sequence => TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("photograph_param", TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetVString(rowOffset, 3));

	public string systemUnlock => TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString systemUnlockVStr => TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetVString(rowOffset, 4);

	public int paramType => TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetInt(rowOffset, 5);

	public int show => TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetInt(rowOffset, 6);

	public string param => TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString paramVStr => TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetVString(rowOffset, 7);

	public int paramMin => TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetInt(rowOffset, 8);

	public int paramMax => TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetInt(rowOffset, 9);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetVString(rowOffset, 10));

	public int type => TDBaseTable<TDPhotographParamTable, TDPhotographParam, int>.GetInstance().GetInt(rowOffset, 11);

	public static bool operator ==(TDPhotographParam left, TDPhotographParam right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPhotographParam left, TDPhotographParam right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPhotographParam? left, TDPhotographParam? right)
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

	public static bool operator !=(TDPhotographParam? left, TDPhotographParam? right)
	{
		return !(left == right);
	}
}
