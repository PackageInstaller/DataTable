using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Option;

namespace Lens.Gameplay.Setting;

public class SettingItem_OutStuck : SettingItemButton
{
	public override void ApplyCommon()
	{
		if (KiBoDuelLuaWrapper.IsInKiBoDuel())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_kibo_duel_in_battle_13"));
		}
		else if (!AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.PlayerToOutStuck, isRefuseReq: true))
		{
			AzurWorld.mountMgr.ReqLeaveMount(isForce: true);
			AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchOutKiBoTransformMainControl(null, isForce: true);
			AzurWorld.playerMgr.myPlayerUnit.TriggerEvent(EPlayerInternalEvent.PlayerToOutStuck);
			UIManager.Close<PageOption>();
		}
	}
}
