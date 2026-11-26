using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWorldText
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldTextTable, TDWorldText, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("world_text", TDBaseTable<TDWorldTextTable, TDWorldText, int>.GetInstance().GetVString(rowOffset, 1));

	public string voiceEventId => TDBaseTable<TDWorldTextTable, TDWorldText, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString voiceEventIdVStr => TDBaseTable<TDWorldTextTable, TDWorldText, int>.GetInstance().GetVString(rowOffset, 2);

	public int voiceNpcType => TDBaseTable<TDWorldTextTable, TDWorldText, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> voiceNpcId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldTextTable, TDWorldText, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDWorldText left, TDWorldText right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldText left, TDWorldText right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldText? left, TDWorldText? right)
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

	public static bool operator !=(TDWorldText? left, TDWorldText? right)
	{
		return !(left == right);
	}
}
