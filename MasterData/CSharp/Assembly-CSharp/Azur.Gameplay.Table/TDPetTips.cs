using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetTips
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetTipsTable, TDPetTips, int>.GetInstance().GetInt(rowOffset, 0);

	public int heroId => TDBaseTable<TDPetTipsTable, TDPetTips, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString tips => Singleton<TableMgr>.Instance.GetLangStr("pet_tips", TDBaseTable<TDPetTipsTable, TDPetTips, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDPetTips left, TDPetTips right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetTips left, TDPetTips right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetTips? left, TDPetTips? right)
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

	public static bool operator !=(TDPetTips? left, TDPetTips? right)
	{
		return !(left == right);
	}
}
