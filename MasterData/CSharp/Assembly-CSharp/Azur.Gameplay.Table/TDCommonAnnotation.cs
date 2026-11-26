using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCommonAnnotation
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonAnnotationTable, TDCommonAnnotation, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("common_annotation", TDBaseTable<TDCommonAnnotationTable, TDCommonAnnotation, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("common_annotation", TDBaseTable<TDCommonAnnotationTable, TDCommonAnnotation, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDCommonAnnotation left, TDCommonAnnotation right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonAnnotation left, TDCommonAnnotation right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonAnnotation? left, TDCommonAnnotation? right)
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

	public static bool operator !=(TDCommonAnnotation? left, TDCommonAnnotation? right)
	{
		return !(left == right);
	}
}
