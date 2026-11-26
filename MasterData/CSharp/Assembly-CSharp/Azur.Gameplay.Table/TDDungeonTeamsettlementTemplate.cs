using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDDungeonTeamsettlementTemplate
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonTeamsettlementTemplateTable, TDDungeonTeamsettlementTemplate, int>.GetInstance().GetInt(rowOffset, 0);

	public int sceneID => TDBaseTable<TDDungeonTeamsettlementTemplateTable, TDDungeonTeamsettlementTemplate, int>.GetInstance().GetInt(rowOffset, 1);

	public List<float> pos1 => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonTeamsettlementTemplateTable, TDDungeonTeamsettlementTemplate, int>.GetInstance().GetVString(rowOffset, 2));

	public List<float> pos2 => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonTeamsettlementTemplateTable, TDDungeonTeamsettlementTemplate, int>.GetInstance().GetVString(rowOffset, 3));

	public List<float> pos3 => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonTeamsettlementTemplateTable, TDDungeonTeamsettlementTemplate, int>.GetInstance().GetVString(rowOffset, 4));

	public List<float> rot1 => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonTeamsettlementTemplateTable, TDDungeonTeamsettlementTemplate, int>.GetInstance().GetVString(rowOffset, 5));

	public List<float> rot2 => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonTeamsettlementTemplateTable, TDDungeonTeamsettlementTemplate, int>.GetInstance().GetVString(rowOffset, 6));

	public List<float> rot3 => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonTeamsettlementTemplateTable, TDDungeonTeamsettlementTemplate, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDDungeonTeamsettlementTemplate left, TDDungeonTeamsettlementTemplate right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonTeamsettlementTemplate left, TDDungeonTeamsettlementTemplate right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonTeamsettlementTemplate? left, TDDungeonTeamsettlementTemplate? right)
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

	public static bool operator !=(TDDungeonTeamsettlementTemplate? left, TDDungeonTeamsettlementTemplate? right)
	{
		return !(left == right);
	}
}
