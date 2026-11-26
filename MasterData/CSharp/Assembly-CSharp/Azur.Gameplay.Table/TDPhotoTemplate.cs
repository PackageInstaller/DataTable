using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPhotoTemplate
{
	public int rowOffset;

	public int id => TDBaseTable<TDPhotoTemplateTable, TDPhotoTemplate, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("photo_template", TDBaseTable<TDPhotoTemplateTable, TDPhotoTemplate, int>.GetInstance().GetVString(rowOffset, 1));

	public int show => TDBaseTable<TDPhotoTemplateTable, TDPhotoTemplate, int>.GetInstance().GetInt(rowOffset, 2);

	public string fullStr => TDBaseTable<TDPhotoTemplateTable, TDPhotoTemplate, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString fullStrVStr => TDBaseTable<TDPhotoTemplateTable, TDPhotoTemplate, int>.GetInstance().GetVString(rowOffset, 3);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPhotoTemplateTable, TDPhotoTemplate, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDPhotoTemplate left, TDPhotoTemplate right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPhotoTemplate left, TDPhotoTemplate right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPhotoTemplate? left, TDPhotoTemplate? right)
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

	public static bool operator !=(TDPhotoTemplate? left, TDPhotoTemplate? right)
	{
		return !(left == right);
	}
}
