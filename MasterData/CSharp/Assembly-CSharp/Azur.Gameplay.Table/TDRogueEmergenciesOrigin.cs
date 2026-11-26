using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRogueEmergenciesOrigin
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>.GetInstance().GetInt(rowOffset, 0);

	public int nextid => TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>.GetInstance().GetInt(rowOffset, 1);

	public int gatherid => TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>.GetInstance().GetInt(rowOffset, 2);

	public int gatherfirstid => TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString gathertitle => Singleton<TableMgr>.Instance.GetLangStr("rogue_emergencies_origin", TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>.GetInstance().GetVString(rowOffset, 4));

	public int type => TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString description => Singleton<TableMgr>.Instance.GetLangStr("rogue_emergencies_origin", TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] cG => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] handBookImg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDRogueEmergenciesOrigin left, TDRogueEmergenciesOrigin right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueEmergenciesOrigin left, TDRogueEmergenciesOrigin right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueEmergenciesOrigin? left, TDRogueEmergenciesOrigin? right)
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

	public static bool operator !=(TDRogueEmergenciesOrigin? left, TDRogueEmergenciesOrigin? right)
	{
		return !(left == right);
	}
}
