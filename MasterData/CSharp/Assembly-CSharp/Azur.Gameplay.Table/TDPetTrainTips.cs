using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetTrainTips
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetTrainTipsTable, TDPetTrainTips, int>.GetInstance().GetInt(rowOffset, 0);

	public int probabilityMin => TDBaseTable<TDPetTrainTipsTable, TDPetTrainTips, int>.GetInstance().GetInt(rowOffset, 1);

	public int probabilityMax => TDBaseTable<TDPetTrainTipsTable, TDPetTrainTips, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString probabilityTip => Singleton<TableMgr>.Instance.GetLangStr("pet_train_tips", TDBaseTable<TDPetTrainTipsTable, TDPetTrainTips, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDPetTrainTips left, TDPetTrainTips right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetTrainTips left, TDPetTrainTips right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetTrainTips? left, TDPetTrainTips? right)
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

	public static bool operator !=(TDPetTrainTips? left, TDPetTrainTips? right)
	{
		return !(left == right);
	}
}
