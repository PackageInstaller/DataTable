using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelTemplate
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelTemplateTable, TDKiboDuelTemplate, int>.GetInstance().GetInt(rowOffset, 0);

	public string kiboBaseAttribute => TDBaseTable<TDKiboDuelTemplateTable, TDKiboDuelTemplate, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString kiboBaseAttributeVStr => TDBaseTable<TDKiboDuelTemplateTable, TDKiboDuelTemplate, int>.GetInstance().GetVString(rowOffset, 1);

	public float toweratk => TDBaseTable<TDKiboDuelTemplateTable, TDKiboDuelTemplate, int>.GetInstance().GetFloat(rowOffset, 2);

	public Dictionary<int, float> GetKiboBaseAttributeCoefficient()
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(kiboBaseAttributeVStr);
	}

	public static bool operator ==(TDKiboDuelTemplate left, TDKiboDuelTemplate right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelTemplate left, TDKiboDuelTemplate right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelTemplate? left, TDKiboDuelTemplate? right)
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

	public static bool operator !=(TDKiboDuelTemplate? left, TDKiboDuelTemplate? right)
	{
		return !(left == right);
	}
}
