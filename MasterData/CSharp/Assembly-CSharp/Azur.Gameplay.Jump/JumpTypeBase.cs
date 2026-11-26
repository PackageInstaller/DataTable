using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;
using XLua;

namespace Azur.Gameplay.Jump;

public abstract class JumpTypeBase
{
	public abstract DataConst.CommonJumpType jumpType { get; }

	public abstract bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType);

	public virtual bool CheckCanJump(JumpManager jumpManager, TDCommonJump jumpData)
	{
		return true;
	}

	protected LuaUIOptions BuildLuaOptions(JumpParamBase extraParam, TDCommonJump jumpCfg, bool ignoreProxyType)
	{
		LuaTable luaTable = ((!(extraParam is JumpParamLuaShit jumpParamLuaShit)) ? LuaManager.GetLuaEnv().NewTable() : jumpParamLuaShit.luaTable);
		List<string> param = jumpCfg.param;
		SetJumpParam(luaTable, param);
		if (ignoreProxyType)
		{
			luaTable.Set("ignoreProxyType", value: true);
		}
		return ClassManager.Get<LuaUIOptions>().SetTable(luaTable);
	}

	protected void SetJumpParam(LuaTable table, List<string> jumpParamCfg)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		for (int i = 0; i < jumpParamCfg.Count; i++)
		{
			luaTable.Set(i + 1, jumpParamCfg.get_Item(i));
		}
		table.Set("jumpParams", luaTable);
	}
}
