using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDRogueEmergenciesEffectcase
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueEmergenciesEffectcaseTable, TDRogueEmergenciesEffectcase, int>.GetInstance().GetInt(rowOffset, 0);

	public int effectcasetype => TDBaseTable<TDRogueEmergenciesEffectcaseTable, TDRogueEmergenciesEffectcase, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> effectcasepara => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueEmergenciesEffectcaseTable, TDRogueEmergenciesEffectcase, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDRogueEmergenciesEffectcase left, TDRogueEmergenciesEffectcase right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueEmergenciesEffectcase left, TDRogueEmergenciesEffectcase right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueEmergenciesEffectcase? left, TDRogueEmergenciesEffectcase? right)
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

	public static bool operator !=(TDRogueEmergenciesEffectcase? left, TDRogueEmergenciesEffectcase? right)
	{
		return !(left == right);
	}
}
