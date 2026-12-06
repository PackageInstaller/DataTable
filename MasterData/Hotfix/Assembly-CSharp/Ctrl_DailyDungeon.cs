using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;

public class Ctrl_DailyDungeon : UIController<DailyDungeonModel>
{
	private static readonly int BOSS_DUNGEON_COUNT = 5;

	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_InitData()
	{
		RefreshData();
		FlushData_RefreshDailyDungeonDrop();
		FlushData_RefreshDailyDungeonExtraDrop();
	}

	private void RefreshData()
	{
		List<GameData_DungeonGeneral> dungeonDataGroups = Model.GetDungeonDataGroups(needUnlock: true);
		GameData_Dungeon[] array = new GameData_Dungeon[7];
		GameData_DungeonGeneral[] array2 = new GameData_DungeonGeneral[7];
		for (int i = 0; i < dungeonDataGroups.Count; i++)
		{
			GameData_DungeonGeneral gameData_DungeonGeneral = dungeonDataGroups.get_Item(i);
			if (gameData_DungeonGeneral != null && gameData_DungeonGeneral.type < 6 && array2[gameData_DungeonGeneral.type] == null)
			{
				GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(gameData_DungeonGeneral.ID);
				if (data != null)
				{
					array2[gameData_DungeonGeneral.type - 1] = gameData_DungeonGeneral;
					array[gameData_DungeonGeneral.type - 1] = data;
				}
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_RefreshDatas>()?.Invoke(array, array2);
	}

	public void RP_RefreshBossData()
	{
		List<GameData_DungeonGeneral> dungeonDataGroups = Model.GetDungeonDataGroups(needUnlock: true);
		GameData_Dungeon[] array = new GameData_Dungeon[BOSS_DUNGEON_COUNT];
		GameData_DungeonGeneral[] array2 = new GameData_DungeonGeneral[BOSS_DUNGEON_COUNT];
		int num = 0;
		for (int i = 0; i < dungeonDataGroups.Count; i++)
		{
			GameData_DungeonGeneral gameData_DungeonGeneral = dungeonDataGroups.get_Item(i);
			if ((gameData_DungeonGeneral.type >= 6 && gameData_DungeonGeneral.type <= 9) || gameData_DungeonGeneral.type == 12)
			{
				GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(gameData_DungeonGeneral.ID);
				array[num] = data;
				array2[num] = gameData_DungeonGeneral;
				num++;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_DialyBoss_RefreshDatas>()?.Invoke(array, array2);
		FlushData_RefreshSuitDungeonDrop();
		FlushData_RefreshSuitDungeonExtraDrop();
	}

	public void RP_EnterActivity(int type)
	{
		EnumSystemOpen enumSystemOpen = EnumSystemOpen.DailyDungeon_Exp;
		enumSystemOpen = type switch
		{
			3 => EnumSystemOpen.DailyDungeon_Gold, 
			2 => EnumSystemOpen.DailyDungeon_Equip, 
			5 => EnumSystemOpen.DailyDungeon_Talent, 
			_ => EnumSystemOpen.DailyDungeon_Exp, 
		};
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(enumSystemOpen))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Singleton<SystemOpenManager>.Get().GetCloseNotifyText(enumSystemOpen),
				string.Empty
			});
			return;
		}
		int num = 0;
		List<GameData_DungeonGeneral> dungeonDataGroups = Model.GetDungeonDataGroups(needUnlock: true);
		for (int i = 0; i < dungeonDataGroups.Count; i++)
		{
			GameData_DungeonGeneral gameData_DungeonGeneral = dungeonDataGroups.get_Item(i);
			if (gameData_DungeonGeneral != null && gameData_DungeonGeneral.type == type)
			{
				num = gameData_DungeonGeneral.playerLevel;
				break;
			}
		}
		if (Singleton<PlayerManager>.Get().Master.Level >= num)
		{
			Model.SetDataGroupType(type);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyDungeonEntrance });
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("CS_AutoExportText74") + num + Localization.Get("CS_AutoExportText75"),
				string.Empty
			});
		}
	}

	public void RP_EnterCareerDungeon(int career)
	{
		if (CheckCareerDungeonOpen(career))
		{
			Model.SetDataGroupType(4);
			Model.SetDungeonCareer(career);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyDungeonEntrance });
		}
	}

	public bool CheckCareerDungeonOpen(int career)
	{
		List<GameData_DungeonGeneral> dungeonDataInGroup = Model.GetDungeonDataInGroup(4, career);
		if (dungeonDataInGroup.Count > 0)
		{
			if (!DataMisc.IsDungeonUnlock(dungeonDataInGroup.get_Item(0)))
			{
				CommonUI.ShowFloatText(DataMisc.GetDungeonLockStr(dungeonDataInGroup.get_Item(0)));
				return false;
			}
			return true;
		}
		return false;
	}

	private void FlushData_RefreshSuitDungeonDrop()
	{
		int dungeonDropExtraTimes = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetDungeonDropExtraTimes(EnumActivitySubType.SuitDungeonDrop);
		Singleton<SignalManager>.Get().Find<Signal_DialyBoss_RefreshDungeonDrop>()?.Invoke(dungeonDropExtraTimes);
	}

	private void FlushData_RefreshSuitDungeonExtraDrop()
	{
		bool item = Singleton<ActivityCharacterManager>.Get().IsExtraDrop().drop;
		Singleton<SignalManager>.Get().Find<Signal_DialyBoss_RefreshDungeonExtraDrop>()?.Invoke(item);
	}

	private void FlushData_RefreshDailyDungeonDrop()
	{
		int dungeonDropExtraTimes = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetDungeonDropExtraTimes(EnumActivitySubType.DailyDungeonDrop);
		Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_RefreshDungeonDrop>()?.Invoke(dungeonDropExtraTimes);
	}

	private void FlushData_RefreshDailyDungeonExtraDrop()
	{
		bool item = Singleton<ActivityCharacterManager>.Get().IsExtraDrop().drop;
		Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_RefreshDungeonExtraDrop>()?.Invoke(item);
	}

	public int GetDailyDungeonType()
	{
		return Model.DungeonType;
	}

	public int GetDailyDungeonCareer()
	{
		return Model.DungeonCareer;
	}
}
