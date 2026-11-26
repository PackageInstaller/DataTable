using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetSpecial
{
	public int rowOffset;

	public string id => TDBaseTable<TDPetSpecialTable, TDPetSpecial, VString>.GetInstance().GetVString(rowOffset, 0).value;

	public VString idVStr => TDBaseTable<TDPetSpecialTable, TDPetSpecial, VString>.GetInstance().GetVString(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pet_special", TDBaseTable<TDPetSpecialTable, TDPetSpecial, VString>.GetInstance().GetVString(rowOffset, 1));

	public string specialParam => TDBaseTable<TDPetSpecialTable, TDPetSpecial, VString>.GetInstance().GetVString(rowOffset, 2).value;

	public VString specialParamVStr => TDBaseTable<TDPetSpecialTable, TDPetSpecial, VString>.GetInstance().GetVString(rowOffset, 2);

	public int areaId => TDBaseTable<TDPetSpecialTable, TDPetSpecial, VString>.GetInstance().GetInt(rowOffset, 3);

	public int element => TDBaseTable<TDPetSpecialTable, TDPetSpecial, VString>.GetInstance().GetInt(rowOffset, 4);

	public int mail => TDBaseTable<TDPetSpecialTable, TDPetSpecial, VString>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDPetSpecial left, TDPetSpecial right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetSpecial left, TDPetSpecial right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetSpecial? left, TDPetSpecial? right)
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

	public static bool operator !=(TDPetSpecial? left, TDPetSpecial? right)
	{
		return !(left == right);
	}
}
