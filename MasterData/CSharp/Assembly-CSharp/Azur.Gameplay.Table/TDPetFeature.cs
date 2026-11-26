using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetFeature
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetFeatureTable, TDPetFeature, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString feature => Singleton<TableMgr>.Instance.GetLangStr("pet_feature", TDBaseTable<TDPetFeatureTable, TDPetFeature, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDPetFeature left, TDPetFeature right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetFeature left, TDPetFeature right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetFeature? left, TDPetFeature? right)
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

	public static bool operator !=(TDPetFeature? left, TDPetFeature? right)
	{
		return !(left == right);
	}
}
