using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Jump;

public class JumpTypePage : JumpTypeBase
{
	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.Page;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		LuaUIOptions luaUIOptions = BuildLuaOptions(extraParam, jumpCfg, ignoreProxyType);
		string page = jumpCfg.page;
		List<string> param = jumpCfg.param;
		if (page.Equals(PageHomeScienceEnter.Name, StringComparison.Ordinal))
		{
			HomeUtil.OpenHomeTechnology();
			return true;
		}
		if (page.Equals("pageActivityNDaySign") && int.TryParse(param.get_Item(0), out var result))
		{
			luaUIOptions.Set("gameEventType", result);
		}
		UIManager.Open(page, luaUIOptions);
		return true;
	}
}
