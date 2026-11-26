using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetHomeSize
{
	public int rowOffset;

	public int sizeType => TDBaseTable<TDPetHomeSizeTable, TDPetHomeSize, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString sizeName => Singleton<TableMgr>.Instance.GetLangStr("pet_home_size", TDBaseTable<TDPetHomeSizeTable, TDPetHomeSize, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetHomeSizeTable, TDPetHomeSize, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDPetHomeSize left, TDPetHomeSize right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetHomeSize left, TDPetHomeSize right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetHomeSize? left, TDPetHomeSize? right)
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

	public static bool operator !=(TDPetHomeSize? left, TDPetHomeSize? right)
	{
		return !(left == right);
	}
}
