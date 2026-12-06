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
using GameLogic.Model;
using GameLogic.UI;

public class Ctrl_DailyDungeonEntrance : UIController<DailyDungeonModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_SelectDungeon>(CallBack_SelectDungeon);
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__MasterDataChangeLevel>(CallBack_RefreshDungeonState);
		Singleton<SignalManager>.Get().Subscribe<Signal_DialyBoss_Enter>(CallBack_DialyBoss_Enter);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_SelectDungeon>(CallBack_SelectDungeon);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__MasterDataChangeLevel>(CallBack_RefreshDungeonState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DialyBoss_Enter>(CallBack_DialyBoss_Enter);
	}

	private void CallBack_SelectDungeon(int index)
	{
		index--;
		List<GameData_DungeonGeneral> dungeonDataInGroup = Model.GetDungeonDataInGroup(Model.DungeonType, Model.DungeonCareer);
		if (dungeonDataInGroup == null)
		{
			return;
		}
		List<GameData_Dungeon> list = new List<GameData_Dungeon>();
		for (int i = 0; i < dungeonDataInGroup.Count; i++)
		{
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonDataInGroup.get_Item(i).ID);
			if (data != null)
			{
				list.Add(data);
			}
		}
		if (index >= 0 && index < list.Count)
		{
			GameData_DungeonGeneral gameData_DungeonGeneral = dungeonDataInGroup.get_Item(index);
			if (DataMisc.IsDungeonUnlock(gameData_DungeonGeneral))
			{
				RP_OpenDetailPop(list.get_Item(index), dungeonDataInGroup.get_Item(index));
			}
			else
			{
				CommonUI.ShowFloatText(DataMisc.GetDungeonLockStr(gameData_DungeonGeneral));
			}
		}
	}

	private void CallBack_RefreshDungeonState()
	{
		List<GameData_DungeonGeneral> dungeonDataInGroup = Model.GetDungeonDataInGroup(Model.DungeonType, Model.DungeonCareer);
		if (dungeonDataInGroup == null)
		{
			return;
		}
		List<GameData_Dungeon> list = new List<GameData_Dungeon>();
		for (int i = 0; i < dungeonDataInGroup.Count; i++)
		{
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonDataInGroup.get_Item(i).ID);
			if (data != null)
			{
				list.Add(data);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_RefreshChildState>()?.Invoke(list, dungeonDataInGroup);
	}

	private void CallBack_DialyBoss_Enter(int type, int index)
	{
		if (GLMisc.IsDailyBossDifficulty(type))
		{
			Model.SwitchDailyBossMode(1);
		}
		else
		{
			Model.SwitchDailyBossMode(0);
		}
		SwitchBoss(type);
	}

	public void SetDungeonType(int index)
	{
		Model.SetDataGroupType(index);
	}

	public void RP_InitChildData()
	{
		List<GameData_DungeonGeneral> dungeonDataInGroup = Model.GetDungeonDataInGroup(Model.DungeonType, Model.DungeonCareer);
		if (dungeonDataInGroup != null)
		{
			List<GameData_Dungeon> list = new List<GameData_Dungeon>();
			for (int i = 0; i < dungeonDataInGroup.Count; i++)
			{
				GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonDataInGroup.get_Item(i).ID);
				if (data != null)
				{
					list.Add(data);
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_RefreshChildData>()?.Invoke(list, dungeonDataInGroup);
			if (dungeonDataInGroup.Count > 0)
			{
				DungeonHistory dungeonHistory = Singleton<DungeonDataManager>.Get().GetDungeonHistory(dungeonDataInGroup.get_Item(0).ID);
				Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_RefreshBaseInfo>()?.Invoke(dungeonDataInGroup.get_Item(0), dungeonHistory.ExtraRewardCount, 0, Model.DungeonType);
			}
			MasterPlayer master = Singleton<PlayerManager>.Get().Master;
			Singleton<SignalManager>.Get().Find<Signal_Player__MasterDataChangeStamina>()?.Invoke(master.Stamina, master.MaxStaminia);
			FlushData_RefreshExtraDrop();
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_FloatText_NotOpen",
				string.Empty
			});
		}
	}

	public void SetDefalutBossIndex(int index = -1)
	{
		Model.SetDungeonBossIndex(0);
		List<GameData_DungeonGeneral> dungeonDataInGroup = Model.GetDungeonDataInGroup(Model.DungeonType);
		if (dungeonDataInGroup == null)
		{
			return;
		}
		if (index < 0 || index >= dungeonDataInGroup.Count)
		{
			for (int i = 0; i < dungeonDataInGroup.Count; i++)
			{
				GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonDataInGroup.get_Item(i).ID);
				if (data != null && DataMisc.IsDungeonUnlock(data, isDrama: false))
				{
					Model.SetDungeonBossIndex(i);
				}
			}
		}
		else
		{
			Model.SetDungeonBossIndex(index);
		}
	}

	public void RP_SelectDefalutBoss()
	{
		List<GameData_DungeonGeneral> dungeonDataInGroup = Model.GetDungeonDataInGroup(Model.DungeonType);
		if (dungeonDataInGroup == null)
		{
			return;
		}
		for (int i = 0; i < dungeonDataInGroup.Count; i++)
		{
			if (i == Model.DungeonBossIndex)
			{
				GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonDataInGroup.get_Item(i).ID);
				if (data != null)
				{
					Model.SetNowGameDataDungeon(data);
					Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_BossClickDungeon>()?.Invoke(data, dungeonDataInGroup.get_Item(i));
				}
			}
		}
	}

	public void RP_SelectBossItem(int index, GameData_DungeonGeneral dungeonData, GameData_Dungeon baseData)
	{
		Model.SetDungeonBossIndex(index);
		Model.SetNowGameDataDungeon(baseData);
		Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_BossClickDungeon>()?.Invoke(baseData, dungeonData);
	}

	public int GetCurrSelectBossIndex()
	{
		return Model.DungeonBossIndex;
	}

	public void RP_OpenDetailPop(GameData_Dungeon baseData, GameData_DungeonGeneral dungeonData)
	{
		Model.SetNowGameDataDungeon(baseData);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonEntrancePop });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_RefreshDaily>()?.Invoke(baseData, dungeonData);
	}

	public void RP_OpenBossDetails()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonInfo });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_DungeonInfo>()?.Invoke(Model.GameDataDungeon);
	}

	public void RP_TryEnterBoss()
	{
		if (Model.GameDataDungeon == null)
		{
			return;
		}
		GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(Model.GameDataDungeon.ID);
		if (data != null && GLMisc.IsDailyBossDifficulty(data.type))
		{
			int dailyBossLimit = Singleton<DungeonDataManager>.Get().DailyBossLimit;
			int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_DUNGEON_DAILY_LIMIT_I);
			if (dailyBossLimit >= num)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_DailyBossDifficultText1"));
				return;
			}
		}
		Singleton<DataModelManager>.Get().GetModel<TeamModel>().InitData(Model.GameDataDungeon.ID, EnumDungeonType.Daily);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
	}

	public void RP_SweepOverBoss()
	{
		GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(Model.GameDataDungeon.ID);
		if (data != null)
		{
			if (Singleton<DungeonDataManager>.Get().IsDungeonPassed(data.ID))
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SweepPop });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_SweepPop__SetContent>(new object[2] { Model.GameDataDungeon, data });
			}
			else
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Localization.Get("UI_CatalogStoryList_LockTip"),
					string.Empty
				});
			}
		}
	}

	public void RP_SwitchLeftBoss()
	{
		List<int> unlockTypeList = GetUnlockTypeList();
		if (unlockTypeList.Count <= 1)
		{
			return;
		}
		for (int i = 0; i < unlockTypeList.Count; i++)
		{
			if (unlockTypeList.get_Item(i) == Model.DungeonType && i != 0)
			{
				SwitchBoss(unlockTypeList.get_Item(i - 1));
				break;
			}
		}
	}

	public void RP_SwitchRightBoss()
	{
		List<int> unlockTypeList = GetUnlockTypeList();
		if (unlockTypeList.Count <= 1)
		{
			return;
		}
		for (int i = 0; i < unlockTypeList.Count; i++)
		{
			if (unlockTypeList.get_Item(i) == Model.DungeonType && i != unlockTypeList.Count - 1)
			{
				SwitchBoss(unlockTypeList.get_Item(i + 1));
				break;
			}
		}
	}

	private void FlushData_RefreshArrow()
	{
		List<int> unlockTypeList = GetUnlockTypeList();
		if (unlockTypeList.Count <= 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_DialyBoss_RefreshArrow>()?.Invoke(left: false, right: false);
			return;
		}
		for (int i = 0; i < unlockTypeList.Count; i++)
		{
			if (unlockTypeList.get_Item(i) == Model.DungeonType)
			{
				if (i == 0)
				{
					Singleton<SignalManager>.Get().Find<Signal_DialyBoss_RefreshArrow>()?.Invoke(left: false, right: true);
				}
				else if (i == unlockTypeList.Count - 1)
				{
					Singleton<SignalManager>.Get().Find<Signal_DialyBoss_RefreshArrow>()?.Invoke(left: true, right: false);
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_DialyBoss_RefreshArrow>()?.Invoke(left: true, right: true);
				}
			}
		}
	}

	private void SwitchBoss(int switchType, int index = -1)
	{
		SetDungeonType(switchType);
		SetDefalutBossIndex(index);
		RP_InitChildData();
		RP_SelectDefalutBoss();
		FlushData_RefreshArrow();
		FlushData_RefreshDailyBossModeBtn();
	}

	public bool RP_ChangeDailyBossMode()
	{
		if (Model.DailyBossMode == 0)
		{
			int type = GLMisc.ChangeDailyBossDungeonType(Model.DungeonType);
			List<GameData_DungeonGeneral> dungeonDataInGroup = Model.GetDungeonDataInGroup(type);
			if (dungeonDataInGroup != null && dungeonDataInGroup.Count > 0)
			{
				GameData_DungeonGeneral gameData_DungeonGeneral = dungeonDataInGroup.get_Item(0);
				if (!DataMisc.IsDungeonUnlock(gameData_DungeonGeneral))
				{
					CommonUI.ShowFloatText(DataMisc.GetDungeonLockStr(gameData_DungeonGeneral));
					return false;
				}
			}
		}
		int mode = ((Model.DailyBossMode == 0) ? 1 : 0);
		Model.SwitchDailyBossMode(mode);
		int switchType = GLMisc.ChangeDailyBossDungeonType(Model.DungeonType);
		SwitchBoss(switchType);
		return true;
	}

	private void FlushData_RefreshDailyBossModeBtn()
	{
		if (Model.DailyBossMode == 0)
		{
			int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_EQUIP_SWITCH_DIFFICULT_CONDITION);
			int num2 = 0;
			List<GameData_DungeonGeneral> dungeonDataInGroup = Model.GetDungeonDataInGroup(Model.DungeonType);
			if (dungeonDataInGroup != null)
			{
				for (int i = 0; i < dungeonDataInGroup.Count; i++)
				{
					if (Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonDataInGroup.get_Item(i).ID))
					{
						num2++;
					}
				}
			}
			bool active = num2 >= num;
			bool isLock = false;
			int num3 = GLMisc.ChangeDailyBossDungeonType(Model.DungeonType);
			if (num3 == Model.DungeonType)
			{
				Singleton<SignalManager>.Get().Find<Signal_DialyBoss_RefreshModelChangeBtn>()?.Invoke(active: false, isLock: false, Model.DailyBossMode);
				return;
			}
			List<GameData_DungeonGeneral> dungeonDataInGroup2 = Model.GetDungeonDataInGroup(num3);
			if (dungeonDataInGroup2 != null && dungeonDataInGroup2.Count > 0)
			{
				isLock = DataMisc.IsDungeonUnlock(dungeonDataInGroup2.get_Item(0));
			}
			Singleton<SignalManager>.Get().Find<Signal_DialyBoss_RefreshModelChangeBtn>()?.Invoke(active, isLock, Model.DailyBossMode);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_DialyBoss_RefreshModelChangeBtn>()?.Invoke(active: true, isLock: true, Model.DailyBossMode);
		}
	}

	private void FlushData_RefreshExtraDrop()
	{
		bool item = Singleton<ActivityCharacterManager>.Get().IsExtraDrop().drop;
		Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_RefreshExtraDrop>()?.Invoke(item);
	}

	public int GetDungeonCareerIndex()
	{
		return Model.DungeonCareer;
	}

	public int GetDungeonType()
	{
		return Model.DungeonType;
	}

	public string GetDungeonTitle()
	{
		if (Model.DungeonType == 4)
		{
			return "UI_CareerDungeonName" + Model.DungeonCareer;
		}
		return "UI_DailyText" + Model.DungeonType;
	}

	private bool IsDailyBossUnlock(int diffType)
	{
		List<GameData_DungeonGeneral> dungeonDataInGroup = Model.GetDungeonDataInGroup(diffType);
		if (dungeonDataInGroup != null && dungeonDataInGroup.Count > 0)
		{
			return DataMisc.IsDungeonUnlock(dungeonDataInGroup.get_Item(0));
		}
		return false;
	}

	private List<int> GetUnlockTypeList()
	{
		List<int> list = new List<int>();
		if (GLMisc.IsDailyBossDifficulty(Model.DungeonType))
		{
			if (IsDailyBossUnlock(601))
			{
				list.Add(601);
			}
			if (IsDailyBossUnlock(701))
			{
				list.Add(701);
			}
			if (IsDailyBossUnlock(801))
			{
				list.Add(801);
			}
			if (IsDailyBossUnlock(901))
			{
				list.Add(901);
			}
		}
		else
		{
			if (IsDailyBossUnlock(6))
			{
				list.Add(6);
			}
			if (IsDailyBossUnlock(7))
			{
				list.Add(7);
			}
			if (IsDailyBossUnlock(8))
			{
				list.Add(8);
			}
			if (IsDailyBossUnlock(9))
			{
				list.Add(9);
			}
			if (IsDailyBossUnlock(12))
			{
				list.Add(12);
			}
		}
		return list;
	}
}
