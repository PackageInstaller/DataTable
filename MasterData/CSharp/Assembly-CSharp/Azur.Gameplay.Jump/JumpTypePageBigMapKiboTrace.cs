using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Jump;

public class JumpTypePageBigMapKiboTrace : JumpTypeBase
{
	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.PageBigMap_KiboTrace;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		if (!(extraParam is JumpParamLuaShit jumpParamLuaShit))
		{
			MJLog.LogError("跳转, 奇波追踪缺少奇波参数");
			return false;
		}
		int num = jumpParamLuaShit.luaTable.SafeGet<int>("petId");
		if (num <= 0)
		{
			MJLog.LogError("跳转, 奇波追踪缺少奇波参数");
			return false;
		}
		AzurWorld.MapMgr.TrackKibo(num);
		return true;
	}
}
