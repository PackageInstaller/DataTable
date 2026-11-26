using Lens.Framework.Managers;
using Protocal.Cs;
using XLua;

namespace Azur.Gameplay.Rogue;

public class RogueTeamData : BaseRogueData
{
	private CSRogueTeam m_teamInfo;

	public CSRogueTeam TeamInfo => m_teamInfo;

	public void RefreshTeamInfo(CSRogueTeam teamInfo)
	{
		m_teamInfo = teamInfo;
	}

	public LuaTable GetTeamInfoLua()
	{
		if (m_teamInfo == null)
		{
			return null;
		}
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		for (int i = 0; i < 3; i++)
		{
			LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
			ulong value = 0uL;
			ulong value2 = 0uL;
			if (m_teamInfo.members != null && m_teamInfo.members.Count > i)
			{
				value = m_teamInfo.members.get_Item(i).heroGuid;
				value2 = m_teamInfo.members.get_Item(i).petGuid;
			}
			luaTable2.Set("hero_guid", value);
			luaTable2.Set("pet_guid", value2);
			luaTable.Set(i + 1, luaTable2);
		}
		return luaTable;
	}

	public override void OnReset()
	{
	}
}
