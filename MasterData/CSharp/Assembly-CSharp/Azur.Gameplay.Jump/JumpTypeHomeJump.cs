using Azur.Gameplay.Core.Net;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.ProtoID;

namespace Azur.Gameplay.Jump;

public class JumpTypeHomeJump : JumpTypeBase
{
	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.HomeJump;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.checkAndTip(7))
		{
			return false;
		}
		if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.Home, isRefuseReq: true))
		{
			return false;
		}
		if (AzurWorld.playerMgr.myPlayerData.mainControlType == EPlayerMainControlType.KiBoTransform)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_transform_05");
			return false;
		}
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_cannot_gohome");
			return false;
		}
		if (AzurWorld.proxyCenter.curWorldType == EWorldType.Home)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("ui_systemBreakManager_01");
			return false;
		}
		GameUtil.ShowCommonTip(new PageCommonTipParams
		{
			txtContent = TDWordsTable.GetValue("notice_home_transfer_enter"),
			confirmCallback = OnCommonTipConfirm
		});
		return true;
	}

	private void OnCommonTipConfirm()
	{
		if (AzurWorld.Instance.WorldStarted)
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoEnterHome);
		}
		else
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_noActive_01");
		}
	}
}
