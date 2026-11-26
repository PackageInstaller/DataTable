using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFishRodBuff
{
	public int rowOffset;

	public int id => TDBaseTable<TDFishRodBuffTable, TDFishRodBuff, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDFishRodBuffTable, TDFishRodBuff, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("fish_rod_buff", TDBaseTable<TDFishRodBuffTable, TDFishRodBuff, int>.GetInstance().GetVString(rowOffset, 2));

	public List<int> pondId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDFishRodBuffTable, TDFishRodBuff, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDFishRodBuff left, TDFishRodBuff right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFishRodBuff left, TDFishRodBuff right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFishRodBuff? left, TDFishRodBuff? right)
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

	public static bool operator !=(TDFishRodBuff? left, TDFishRodBuff? right)
	{
		return !(left == right);
	}
}
