using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Jump;

public class JumpTypeAbyssMain : JumpTypeBase
{
	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.AbyssMain;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		UIManager.Open<PageAbbysMain>(ClassManager.Get<PageAbbysMainOptions>());
		return true;
	}
}
