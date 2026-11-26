using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMedicine
{
	public int rowOffset;

	public int id => TDBaseTable<TDMedicineTable, TDMedicine, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("medicine", TDBaseTable<TDMedicineTable, TDMedicine, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("medicine", TDBaseTable<TDMedicineTable, TDMedicine, int>.GetInstance().GetVString(rowOffset, 2));

	public int medicineIcon => TDBaseTable<TDMedicineTable, TDMedicine, int>.GetInstance().GetInt(rowOffset, 3);

	public int medicineTarget => TDBaseTable<TDMedicineTable, TDMedicine, int>.GetInstance().GetInt(rowOffset, 4);

	public int medicinType => TDBaseTable<TDMedicineTable, TDMedicine, int>.GetInstance().GetInt(rowOffset, 5);

	public int buffType => TDBaseTable<TDMedicineTable, TDMedicine, int>.GetInstance().GetInt(rowOffset, 6);

	public int buffId => TDBaseTable<TDMedicineTable, TDMedicine, int>.GetInstance().GetInt(rowOffset, 7);

	public int coolDown => TDBaseTable<TDMedicineTable, TDMedicine, int>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDMedicine left, TDMedicine right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMedicine left, TDMedicine right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMedicine? left, TDMedicine? right)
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

	public static bool operator !=(TDMedicine? left, TDMedicine? right)
	{
		return !(left == right);
	}
}
