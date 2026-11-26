using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRogueEmergenciesEffect
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueEmergenciesEffectTable, TDRogueEmergenciesEffect, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("rogue_emergencies_effect", TDBaseTable<TDRogueEmergenciesEffectTable, TDRogueEmergenciesEffect, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> effectcasegroup => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueEmergenciesEffectTable, TDRogueEmergenciesEffect, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDRogueEmergenciesEffect left, TDRogueEmergenciesEffect right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueEmergenciesEffect left, TDRogueEmergenciesEffect right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueEmergenciesEffect? left, TDRogueEmergenciesEffect? right)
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

	public static bool operator !=(TDRogueEmergenciesEffect? left, TDRogueEmergenciesEffect? right)
	{
		return !(left == right);
	}
}
