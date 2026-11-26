using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using XLua;

namespace Azur.Gameplay.Jump;

public class JumpTypeFavorabilityHero : JumpTypeForHero
{
	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.FavorabilityHero;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		HeroData topFavorHero = GetTopFavorHero();
		if (topFavorHero == null)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("residual_code_jumpmanager_02");
			return false;
		}
		List<string> param = jumpCfg.param;
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("heroId", topFavorHero.guid);
		SetJumpParam(luaTable, param);
		UIManager.Open("pageHero", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
		return true;
	}
}
