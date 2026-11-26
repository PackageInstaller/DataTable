using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetAttributeinheritance
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetAttributeinheritanceTable, TDPetAttributeinheritance, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pet_attributeinheritance", TDBaseTable<TDPetAttributeinheritanceTable, TDPetAttributeinheritance, int>.GetInstance().GetVString(rowOffset, 1));

	public int attrVal => TDBaseTable<TDPetAttributeinheritanceTable, TDPetAttributeinheritance, int>.GetInstance().GetInt(rowOffset, 2);

	public string attrId => TDBaseTable<TDPetAttributeinheritanceTable, TDPetAttributeinheritance, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString attrIdVStr => TDBaseTable<TDPetAttributeinheritanceTable, TDPetAttributeinheritance, int>.GetInstance().GetVString(rowOffset, 3);

	public int adjustment => TDBaseTable<TDPetAttributeinheritanceTable, TDPetAttributeinheritance, int>.GetInstance().GetInt(rowOffset, 4);

	public int petAttrVal => TDBaseTable<TDPetAttributeinheritanceTable, TDPetAttributeinheritance, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDPetAttributeinheritance left, TDPetAttributeinheritance right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetAttributeinheritance left, TDPetAttributeinheritance right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetAttributeinheritance? left, TDPetAttributeinheritance? right)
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

	public static bool operator !=(TDPetAttributeinheritance? left, TDPetAttributeinheritance? right)
	{
		return !(left == right);
	}
}
