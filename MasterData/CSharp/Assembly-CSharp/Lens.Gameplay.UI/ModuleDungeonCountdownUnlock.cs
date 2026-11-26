using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleDungeonCountdownUnlock : BaseUIModulesUnlock
{
	public ModuleDungeonCountdownUnlock()
	{
		m_moduleName = "moduleDungeonCountdown";
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		LuaShitManager.GetTable("L_DungeonStore");
		LuaShitManager.GetTable("L_MultiDungeonStore");
		if (isRegist)
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnDungeonStoreSyncCurDungeon, refreshTrackAchieveFuncGroup);
		}
		else
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnDungeonStoreSyncCurDungeon, refreshTrackAchieveFuncGroup);
		}
	}

	private void refreshTrackAchieveFuncGroup(EWorldEvent id, VarList args)
	{
		refreshTrackAchieve();
	}

	public override bool IsUnlock()
	{
		return false;
	}

	private void refreshTrackAchieve()
	{
		LuaTable table = LuaShitManager.GetTable("L_WorldManager");
		CampaignStatusType state = AzurWorld.DungeonMgr.GetServerDungeonInfo().state;
		int num = table.DoFunc<int>("getCurModule");
		int num2 = LuaShitManager.LuaConst.Get<LuaTable>("worldModule").Get<int>("dungeon");
		bool flag = state == CampaignStatusType.CstWin && num == num2;
		isUnlocked = flag;
	}
}
