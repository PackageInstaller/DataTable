using System;
using System.Collections.Generic;
using App.GameLogic.Controller;
using App.GameLogic.Model;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class RedManager : IDisposable
{
	private class CharacterRedData
	{
		public bool levelUpRed;

		public bool levelBreakRed;

		public bool awakenRed;

		public bool talentRed;

		public bool skillLvUpRed;

		public bool CoreLvUpRed;

		public bool CoreLvBreakRed;

		public bool coreWearRed;

		public bool coreAwakenRed;

		public bool archiveVoiceRed;

		public bool breakRewardRed;

		public bool likeRewardRed;

		public bool[] suitPosReplaceList = new bool[GlobalConfig.SUIT_SEAT_MAX];

		public bool[] suitPosWearList = new bool[GlobalConfig.SUIT_SEAT_MAX];

		public bool suitPosReplaceRed
		{
			get
			{
				for (int i = 0; i < suitPosReplaceList.Length; i++)
				{
					if (suitPosReplaceList[i])
					{
						return true;
					}
				}
				return false;
			}
		}

		public bool suitPosWearRed
		{
			get
			{
				for (int i = 0; i < suitPosWearList.Length; i++)
				{
					if (suitPosWearList[i])
					{
						return true;
					}
				}
				return false;
			}
		}
	}

	private bool isInited;

	private PackageSystem _myPackage;

	private Dictionary<int, CharacterRedData> characterRedList = new Dictionary<int, CharacterRedData>();

	private List<CSV_shop> freeShopItemList = new List<CSV_shop>();

	private List<CSV_shop> newShopItemList = new List<CSV_shop>();

	private Ctrl_Shop _ctrlShop;

	private List<int> _totalRechargeRedList = new List<int>();

	private bool _applyFriendRed;

	private bool _reciveFriendGiftRed;

	private List<int> _completeTaskTypeList = new List<int>();

	private bool _taskDailyStageRed;

	private bool _taskWeekStageRed;

	private bool[] _achieveRedList = new bool[4];

	private bool _getNewShowGrilRed;

	private List<int> _newPortraitList = new List<int>();

	private List<ProtoData_NoticeData> _noReadNoticeList = new List<ProtoData_NoticeData>();

	private List<int> _newGachaPool = new List<int>();

	private List<int> _gachaPoolRedList = new List<int>();

	private List<int> _gachaPoolTenTimesRedList = new List<int>();

	private List<int> _mailRedList = new List<int>();

	private Dictionary<int, List<int>> _dicSevenDaysRedList = new Dictionary<int, List<int>>();

	private Dictionary<int, List<int>> _dicSevenDaysStageRedList = new Dictionary<int, List<int>>();

	private Dictionary<EnumActivitySubType, bool> _dicActivityRed = new Dictionary<EnumActivitySubType, bool>();

	private Dictionary<int, bool> _dictActivityIdRed = new Dictionary<int, bool>();

	private Dictionary<int, List<int>> _dictGuideBookRedList = new Dictionary<int, List<int>>();

	private Dictionary<int, List<int>> _dictDailyDungeonNewRed = new Dictionary<int, List<int>>();

	private List<int> _rogueBonusRewardList = new List<int>();

	private bool isRogueTalentRed;

	private List<int> _abyssRewardRedList = new List<int>();

	private bool _isPassportRewardRed;

	private List<int> _passportTaskRedList = new List<int>();

	private bool _rotationNormalRewardRed;

	private bool _rotationHardRewardRed;

	private bool _activityCharacterDailyTaskRed;

	private List<(int, bool)> _listActivityCharacterAchievementRed = new List<(int, bool)>();

	private bool _activityCharacterTaskRed;

	private bool _hasCircuitActivityRewardRed;

	private PackageSystem MyPackage
	{
		get
		{
			if (_myPackage == null)
			{
				_myPackage = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
			}
			return _myPackage;
		}
	}

	private Ctrl_Shop CtrlShop
	{
		get
		{
			if (_ctrlShop == null)
			{
				_ctrlShop = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
			}
			return _ctrlShop;
		}
	}

	private RedManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__MasterDataChangeLevel>(CallBack_PlayerLevelChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Tutorial__tutorialComplete>(CallBack_TutorialComplete);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__CompleteDungeon>(CallBack_DungeonComplete);
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__NewSystemOpened>(CallBack_SystemOpen);
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__MasterDataChangeLevel>(CallBack_PlayerLevelChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Tutorial__tutorialComplete>(CallBack_TutorialComplete);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__CompleteDungeon>(CallBack_DungeonComplete);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__NewSystemOpened>(CallBack_SystemOpen);
		isInited = false;
		characterRedList.Clear();
		_applyFriendRed = false;
		_reciveFriendGiftRed = false;
		freeShopItemList.Clear();
		newShopItemList.Clear();
		_getNewShowGrilRed = false;
		_newPortraitList.Clear();
		_noReadNoticeList.Clear();
		_newGachaPool.Clear();
		_mailRedList.Clear();
		_taskDailyStageRed = false;
		_taskWeekStageRed = false;
		_dictGuideBookRedList.Clear();
		_dictDailyDungeonNewRed.Clear();
		_rogueBonusRewardList.Clear();
		_abyssRewardRedList.Clear();
		_totalRechargeRedList.Clear();
		isRogueTalentRed = false;
		Array.Clear(_achieveRedList, 0, _achieveRedList.Length);
	}

	public void InitAllRedPoint()
	{
		if (!isInited)
		{
			isInited = true;
			UpdateAllCharacterRed();
			UpdateAllShopFreeItemRedList();
			UpdateAllShopNewItemRedList();
			InitFriendRed();
			UpdateGetNewShowGrilRed();
			UpdateAllPortraitGetNewRed();
			UpdateNoReadNoticeRed();
			UpdateCompleteTaskRed();
			UpdateAchieveRewardRed();
			UpdateGuideBookRewardRed();
			UpdateDailyDungeonNewRed();
			UpdateTotalRechargeRed();
			UpdateActivityMaiQiSignRed();
		}
	}

	public void UpdateServerRed(Action success)
	{
		InitRogueRed();
		UpdatePassportRed();
		UpdateNewGachaPoolOpenRed();
		InitSevenDaysRed();
		InitAbyssBounsRewardRed();
		InitBountyEventRed();
		InitRotationActivityRed();
		InitActivityCircuitData();
		Singleton<MailManager>.Get().Refresh(success);
	}

	private void CallBack_PlayerLevelChange()
	{
		UpdateDailyDungeonNewRed();
	}

	private void CallBack_TutorialComplete(long in_tutoId)
	{
	}

	private void CallBack_DungeonComplete()
	{
		UpdateDailyDungeonNewRed();
		Singleton<SignalManager>.Get().Find<RedUpdate_Dungeon_RewardRed>()?.Invoke();
	}

	private void CallBack_SystemOpen(int sysTypeId)
	{
		UpdateGuideBookRewardRed();
		switch (sysTypeId)
		{
		case 36:
			MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().UpdateActivatedDataList();
			UpdateSevenDaySignRed();
			Singleton<SignalManager>.Get().Find<RedUpdate_Activity_RewardGet>()?.Invoke();
			break;
		case 46:
			InitRotationActivityRed();
			break;
		}
	}

	public bool CheckItemsEnough(string items)
	{
		List<ItemData> list = GLMisc.ParseItemListFromStr_noCache(items);
		for (int i = 0; i < list.Count; i++)
		{
			int itemId = list.get_Item(i).itemId;
			int itemNum = list.get_Item(i).itemNum;
			int itemNumber = MyPackage.GetItemNumber(itemId);
			if (itemNum > itemNumber)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckItemsEnoughWithFree(string items)
	{
		List<ItemData> list = GLMisc.ParseItemListFromStr_noCache(items);
		for (int i = 0; i < list.Count; i++)
		{
			int itemId = list.get_Item(i).itemId;
			int itemNum = list.get_Item(i).itemNum;
			if (GetFreeItemNumber(itemId) < itemNum)
			{
				return false;
			}
		}
		return true;
	}

	public int GetFreeItemNumber(int itemId)
	{
		int num = 0;
		List<ProtoData_Item> itemList = MyPackage.GetItemList(itemId);
		for (int i = 0; i < itemList.Count; i++)
		{
			ProtoData_Item protoData_Item = itemList.get_Item(i);
			if (Singleton<EquipManager>.Get().GetEquipOwner(protoData_Item.itemId) == null && protoData_Item.locked == 0)
			{
				num++;
			}
		}
		return num;
	}

	public int GetItemUseCostCoin(int itemId)
	{
		List<ItemData> itemUseCostItems = DataMisc.GetItemUseCostItems(itemId);
		if (itemUseCostItems.Count > 0)
		{
			return itemUseCostItems.get_Item(0).itemNum;
		}
		return 0;
	}

	public bool CheckHaveFreeCoreCanWear()
	{
		List<ProtoData_Item> listPlayerItem = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPlayerItem;
		for (int i = 0; i < listPlayerItem.Count; i++)
		{
			ProtoData_Item protoData_Item = listPlayerItem.get_Item(i);
			if (protoData_Item == null)
			{
				continue;
			}
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData_Item.cItemId);
			if (data != null && data.itemType == 102)
			{
				CompWeaponData compWeaponData = new CompWeaponData(protoData_Item);
				if (compWeaponData.Valid() && compWeaponData.Wear == null)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckHaveFreeSuitCanWear()
	{
		List<ProtoData_Item> listPlayerItem = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPlayerItem;
		for (int i = 0; i < listPlayerItem.Count; i++)
		{
			ProtoData_Item protoData_Item = listPlayerItem.get_Item(i);
			if (protoData_Item == null)
			{
				continue;
			}
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData_Item.cItemId);
			if (data != null && data.itemType == 103)
			{
				CompWeaponData compWeaponData = new CompWeaponData(protoData_Item);
				if (compWeaponData.Valid() && compWeaponData.Wear == null)
				{
					return true;
				}
			}
		}
		return false;
	}

	public CompSuitData GetMaxFreeSuitData(int pos)
	{
		List<ProtoData_Item> listPlayerItem = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPlayerItem;
		int num = 0;
		int num2 = 0;
		CompSuitData result = default;
		for (int i = 0; i < listPlayerItem.Count; i++)
		{
			ProtoData_Item protoData_Item = listPlayerItem.get_Item(i);
			if (protoData_Item == null)
			{
				continue;
			}
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData_Item.cItemId);
			if (data == null || data.itemType != 103)
			{
				continue;
			}
			CompSuitData compSuitData = new CompSuitData(protoData_Item);
			if (compSuitData.Valid() && compSuitData.Owner == null && compSuitData.Suit.seat == pos)
			{
				if (num < compSuitData.Rarity)
				{
					num = compSuitData.Rarity;
					result = compSuitData;
				}
				else if (num == compSuitData.Rarity && num2 < compSuitData.Proto.level)
				{
					num2 = compSuitData.Proto.level;
					result = compSuitData;
				}
			}
		}
		return result;
	}

	public void UpdateAllCharacterRed()
	{
		if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null)
		{
			Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
			if (collection != null)
			{
				foreach (Buddy buddy in collection)
				{
					UpdateCharacterUpgradeLevelRed(buddy);
					UpdateCharacterAwakenRed(buddy);
					UpdateCharacterSkillLvUpRed(buddy);
					UpdateCharacterCoreLevelUpRed(buddy);
					UpdateCharacterLikeRed(buddy);
				}
			}
		}
		UpdateAllCharacterTalentRed();
		UpdateAllCharacterCoreAwaken();
		UpdateAllCharacterSuitReplaceRed();
	}

	public bool CheckCharacterRed(int buddyId)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			CharacterRedData characterRedData = characterRedList.get_Item(buddyId);
			if (characterRedData.awakenRed || characterRedData.breakRewardRed || characterRedData.likeRewardRed)
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateAllCharacterUpgradeLevelRed()
	{
		if (Singleton<PlayerManager>.Get().Master == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection == null)
		{
			return;
		}
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		if (collection != null)
		{
			foreach (Buddy buddy in collection)
			{
				UpdateCharacterUpgradeLevelRed(buddy);
			}
		}
	}

	public void UpdateCharacterUpgradeLevelRed(Buddy buddy)
	{
		if (buddy == null)
		{
			return;
		}
		int iD = buddy.ID;
		SetCLRedData(iD, red: false);
		SetCLBRedData(iD, red: false);
		int levelBreak = buddy.LevelBreak;
		int buddyLvEdge = DataMisc.GetBuddyLvEdge(iD, levelBreak);
		int level = buddy.Level;
		if (level < buddyLvEdge)
		{
			int num = DataMisc.GetBetweenLevelExp(iD, level, level + 1) - buddy.Exp;
			List<GameData_Item> listExpItem = DataMisc.ListExpItem;
			int num2 = MyPackage.GetItemNumber(2);
			float num3 = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_EXP_CONVERT_GOLD_CHARACTER);
			for (int i = 0; i < listExpItem.Count && i < 1; i++)
			{
				int iD2 = listExpItem.get_Item(i).ID;
				int itemNumber = MyPackage.GetItemNumber(iD2);
				GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(iD2);
				int num4 = 0;
				if (data != null)
				{
					num4 += itemNumber * data.value;
				}
				if (num4 >= num)
				{
					if ((int)((float)num * num3) <= num2)
					{
						SetCLRedData(iD, red: true);
					}
					break;
				}
				num -= num4;
				num2 -= (int)((float)num4 * num3);
			}
		}
		else
		{
			if (DataMisc.GetCharacterLvBreak(iD, levelBreak + 1) == null)
			{
				return;
			}
			GameData_CharacterLevelBreak characterLvBreak = DataMisc.GetCharacterLvBreak(iD, levelBreak);
			if (characterLvBreak == null || Singleton<PlayerManager>.Get().Master.Level < characterLvBreak.playerLevel)
			{
				return;
			}
			List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(characterLvBreak.breakItem);
			if (list.Count <= 0)
			{
				return;
			}
			for (int j = 0; j < list.Count; j++)
			{
				int x = list.get_Item(j).x;
				int y = list.get_Item(j).y;
				if (MyPackage.GetItemNumber(x) < y)
				{
					return;
				}
			}
			SetCLBRedData(iD, red: true);
		}
	}

	public bool CheckAnyCharacterCanLevelUp()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Value.levelUpRed)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCharacterCanLevelUp(int buddyId)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			return characterRedList.get_Item(buddyId).levelUpRed;
		}
		return false;
	}

	public bool CheckAnyCharacterCanLevelBreak()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Value.levelBreakRed)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCharacterCanLevelBreak(int buddyId)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			return characterRedList.get_Item(buddyId).levelBreakRed;
		}
		return false;
	}

	public bool CheckCharacterCanGetBreakReward(int buddyId)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			return characterRedList.get_Item(buddyId).breakRewardRed;
		}
		return false;
	}

	public bool CheckAnyCharacterCanGetBreakReward()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Value.breakRewardRed)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCharacterCanGetLikeReward(int buddyId)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			return characterRedList.get_Item(buddyId).likeRewardRed;
		}
		return false;
	}

	public bool CheckAnyCharacterCanGetLikeReward()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Value.likeRewardRed)
			{
				return true;
			}
		}
		return false;
	}

	private void SetCLRedData(int buddyId, bool red)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			characterRedList.get_Item(buddyId).levelUpRed = red;
			return;
		}
		CharacterRedData characterRedData = new CharacterRedData();
		characterRedData.levelUpRed = red;
		characterRedList.Add(buddyId, characterRedData);
	}

	private void SetCLBRedData(int buddyId, bool red)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			characterRedList.get_Item(buddyId).levelBreakRed = red;
			return;
		}
		CharacterRedData characterRedData = new CharacterRedData();
		characterRedData.levelBreakRed = red;
		characterRedList.Add(buddyId, characterRedData);
	}

	private void SetBreakRewardRedData(int buddyId, bool red)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			characterRedList.get_Item(buddyId).breakRewardRed = red;
			return;
		}
		CharacterRedData characterRedData = new CharacterRedData();
		characterRedData.breakRewardRed = red;
		characterRedList.Add(buddyId, characterRedData);
	}

	private void SetLikeRewardRedData(int buddyId, bool red)
	{
		if (!characterRedList.TryGetValue(buddyId, out var value))
		{
			value = new CharacterRedData();
			value.likeRewardRed = false;
			characterRedList.Add(buddyId, value);
		}
		if (value.likeRewardRed != red)
		{
			value.likeRewardRed = red;
			Singleton<SignalManager>.Get().Find<RedUpdate_Character_LikeRed>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
		}
	}

	public void UpdateAllCharacterBreakTaskRed()
	{
		List<TaskData> taskListOfTaskType = Singleton<TaskManager>.Get().GetTaskListOfTaskType(EnumTaskType.CharacterBreak);
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		for (int i = 0; i < taskListOfTaskType.Count; i++)
		{
			TaskData taskData = taskListOfTaskType.get_Item(i);
			bool flag = taskData.Status == 10;
			List<string> list = taskData.goal.ParseCommonStrFromStr_cache();
			int result = -1;
			int num = 1;
			if (list != null && list.Count > num)
			{
				int.TryParse(list.get_Item(num), out result);
			}
			if (dictionary.TryGetValue(result, out var value))
			{
				dictionary.set_Item(result, value | flag);
			}
			else
			{
				dictionary.Add(result, taskData.Status == 10);
			}
		}
		foreach (KeyValuePair<int, bool> item in dictionary)
		{
			SetBreakRewardRedData(item.Key, item.Value);
		}
		Singleton<SignalManager>.Get().Find<RedUpdate_Character_ArchiveRed>()?.Invoke();
		Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
	}

	public void UpdateAllCharacterLikeRed()
	{
		if (Singleton<PlayerManager>.Get().Master == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection == null)
		{
			return;
		}
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		if (collection != null)
		{
			foreach (Buddy buddy in collection)
			{
				UpdateCharacterLikeRed(buddy);
			}
		}
	}

	public void UpdateCharacterLikeRed(Buddy buddy)
	{
		if (buddy != null)
		{
			SetLikeRewardRedData(buddy.ID, buddy.Archive.CanGetReward);
		}
	}

	public void UpdateAllCharacterAwakenRed()
	{
		if (Singleton<PlayerManager>.Get().Master == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection == null)
		{
			return;
		}
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		if (collection != null)
		{
			foreach (Buddy buddy in collection)
			{
				UpdateCharacterAwakenRed(buddy);
			}
		}
	}

	public void UpdateCharacterAwakenRed(Buddy buddy)
	{
		if (buddy != null)
		{
			int iD = buddy.ID;
			int awaken = buddy.Awaken;
			SetCWRedData(iD, red: false);
			GameData_CharacterAwaken awakenData = DataMisc.GetAwakenData(iD, awaken + 1);
			if (awakenData != null && CheckItemsEnough(awakenData.costItems))
			{
				SetCWRedData(iD, red: true);
			}
		}
	}

	public bool CheckAnyCharacterCanAwaken()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Value.awakenRed)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckAnyFateCanUnlock()
	{
		return Singleton<PlayerManager>.Get().Master.FateSystem.CheckIfUnlock();
	}

	public bool CheckCharacterCanAwaken(int buddyId)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			return characterRedList.get_Item(buddyId).awakenRed;
		}
		return false;
	}

	private void SetCWRedData(int buddyId, bool red)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			characterRedList.get_Item(buddyId).awakenRed = red;
			return;
		}
		CharacterRedData characterRedData = new CharacterRedData();
		characterRedData.awakenRed = red;
		characterRedList.Add(buddyId, characterRedData);
	}

	public void UpdateAllCharacterTalentRed()
	{
		if (Singleton<PlayerManager>.Get().Master == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection == null)
		{
			return;
		}
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		if (collection != null)
		{
			foreach (Buddy buddy in collection)
			{
				UpdateCharacterTalentRed(buddy);
			}
		}
	}

	public void UpdateCharacterTalentRed(Buddy buddy)
	{
		if (buddy == null)
		{
			return;
		}
		int iD = buddy.ID;
		SetCTRedData(iD, red: false);
		List<TalentNode> talentNodes = buddy.Talent.GetTalentNodes();
		if (talentNodes == null)
		{
			return;
		}
		for (int i = 0; i < talentNodes.Count; i++)
		{
			if (talentNodes.get_Item(i).Activable)
			{
				SetCTRedData(iD, red: true);
				break;
			}
		}
	}

	public bool CheckAnyCharacterHaveFreeTalent()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Value.talentRed)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCharacterHaveFreeTalent(int buddyId)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			return characterRedList.get_Item(buddyId).talentRed;
		}
		return false;
	}

	private void SetCTRedData(int buddyId, bool red)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			characterRedList.get_Item(buddyId).talentRed = red;
			return;
		}
		CharacterRedData characterRedData = new CharacterRedData();
		characterRedData.talentRed = red;
		characterRedList.Add(buddyId, characterRedData);
	}

	public void UpdataAllCharacterSkillLvUpRed()
	{
		if (Singleton<PlayerManager>.Get().Master == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection == null)
		{
			return;
		}
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		if (collection != null)
		{
			foreach (Buddy buddy in collection)
			{
				UpdateCharacterSkillLvUpRed(buddy);
			}
		}
	}

	public void UpdateCharacterSkillLvUpRed(Buddy buddy)
	{
		if (buddy == null)
		{
			return;
		}
		int iD = buddy.ID;
		List<GameData_Skill> buddySkillIDs = buddy.BindChar.SkillSystem.GetBuddySkillIDs();
		SetCSLRedData(iD, red: false);
		if (buddySkillIDs == null)
		{
			return;
		}
		for (int i = 0; i < buddySkillIDs.Count; i++)
		{
			int iD2 = buddySkillIDs.get_Item(i).ID;
			if (CheckCharacterSkillCanLevelUp(iD2, buddy))
			{
				SetCSLRedData(iD, red: true);
				break;
			}
		}
	}

	public bool CheckCharacterSkillCanLevelUp(int skillId, Buddy buddy)
	{
		if (buddy == null)
		{
			return false;
		}
		Dictionary<int, Skill> skillDict = buddy.BindChar.SkillSystem.SkillDict;
		Skill value = null;
		skillDict.TryGetValue(skillId, out value);
		if (value == null)
		{
			return false;
		}
		int rawLevel = value.RawLevel;
		if (DataMisc.GetSkillLevelData(skillId, rawLevel) != null)
		{
			GameData_SkillLevel skillLevelData = DataMisc.GetSkillLevelData(skillId, rawLevel);
			if (skillLevelData != null)
			{
				if (!CheckItemsEnough(skillLevelData.costItems))
				{
					return false;
				}
				if (buddy.Level < skillLevelData.charLevel)
				{
					return false;
				}
				if (buddy.Awaken < skillLevelData.awakenLevel)
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}

	public bool CheckAnyCharacterCanSkillUp()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Value.skillLvUpRed)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCharacterCanSkillUp(int buddyId)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			return characterRedList.get_Item(buddyId).skillLvUpRed;
		}
		return false;
	}

	private void SetCSLRedData(int buddyId, bool red)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			characterRedList.get_Item(buddyId).skillLvUpRed = red;
			return;
		}
		CharacterRedData characterRedData = new CharacterRedData();
		characterRedData.skillLvUpRed = red;
		characterRedList.Add(buddyId, characterRedData);
	}

	public void UpdateAllCharacterCoreLevelUpRed()
	{
		if (Singleton<PlayerManager>.Get().Master == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection == null)
		{
			return;
		}
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		if (collection != null)
		{
			foreach (Buddy buddy in collection)
			{
				UpdateCharacterCoreLevelUpRed(buddy);
			}
		}
	}

	public void UpdateCharacterCoreLevelUpRed(Buddy buddy)
	{
	}

	public bool CheckAnyCharacterCoreCanLevelUp()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Value.CoreLvUpRed)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCharacterWeaponCanLevelUp(int buddyId)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			return characterRedList.get_Item(buddyId).CoreLvUpRed;
		}
		return false;
	}

	public bool CheckAnyCharacterWeaponCanLevelBreak()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Value.CoreLvBreakRed)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCharacterWeaponCanLevelBreak(int buddyId)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			return characterRedList.get_Item(buddyId).CoreLvBreakRed;
		}
		return false;
	}

	private void SetCWLRedData(int buddyId, bool red)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			characterRedList.get_Item(buddyId).CoreLvUpRed = red;
			return;
		}
		CharacterRedData characterRedData = new CharacterRedData();
		characterRedData.CoreLvUpRed = red;
		characterRedList.Add(buddyId, characterRedData);
	}

	private void SetCWLBRedData(int buddyId, bool red)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			characterRedList.get_Item(buddyId).CoreLvBreakRed = red;
			return;
		}
		CharacterRedData characterRedData = new CharacterRedData();
		characterRedData.CoreLvBreakRed = red;
		characterRedList.Add(buddyId, characterRedData);
	}

	public bool CheckAnyCharacterCoreCanWear()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Value.coreWearRed)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCharacterCoreCanWear(int buddyId)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			return characterRedList.get_Item(buddyId).coreWearRed;
		}
		return false;
	}

	private void SetCCWRedData(int buddyId, bool red)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			characterRedList.get_Item(buddyId).coreWearRed = red;
			return;
		}
		CharacterRedData characterRedData = new CharacterRedData();
		characterRedData.coreWearRed = red;
		characterRedList.Add(buddyId, characterRedData);
	}

	public void UpdateAllCharacterCoreAwaken()
	{
		bool isHaveFreeCore = CheckHaveFreeCoreCanWear();
		if (Singleton<PlayerManager>.Get().Master == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem == null || Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection == null)
		{
			return;
		}
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		if (collection != null)
		{
			foreach (Buddy buddy in collection)
			{
				UpdateCharacterCoreAwakenRed(buddy, isHaveFreeCore);
			}
		}
	}

	public void UpdateCharacterCoreAwakenRed(Buddy buddy, bool isHaveFreeCore)
	{
		if (buddy != null)
		{
			int iD = buddy.ID;
			long in_itemId = buddy.EquipWear[EnumEquipSlot.Core];
			ProtoData_Item item = MyPackage.GetItem(in_itemId);
			SetCCARedData(iD, red: false);
			SetCCWRedData(buddy.ID, red: false);
			if (item == null)
			{
				SetCCWRedData(buddy.ID, isHaveFreeCore);
			}
		}
	}

	public bool CheckAnyCharacterCoreCanAwaken()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Value.coreAwakenRed)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCharacterCoreCanAwaken(int buddyId)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			return characterRedList.get_Item(buddyId).coreAwakenRed;
		}
		return false;
	}

	private void SetCCARedData(int buddyId, bool red)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			characterRedList.get_Item(buddyId).coreAwakenRed = red;
			return;
		}
		CharacterRedData characterRedData = new CharacterRedData();
		characterRedData.coreAwakenRed = red;
		characterRedList.Add(buddyId, characterRedData);
	}

	private void SetCAVRedData(int buddyId, bool red)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			characterRedList.get_Item(buddyId).archiveVoiceRed = red;
			return;
		}
		CharacterRedData characterRedData = new CharacterRedData();
		characterRedData.archiveVoiceRed = red;
		characterRedList.Add(buddyId, characterRedData);
	}

	public bool CheckAnyCharacterArchiveFileRed()
	{
		if (CheckAnyCharacterCanGetBreakReward() || CheckAnyCharacterCanGetLikeReward())
		{
			return true;
		}
		return false;
	}

	public bool CheckAnyCharacterArchiveVoiceRed()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Value.archiveVoiceRed)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCharacterArchiveVoiceRed(int buddyId)
	{
		if (characterRedList.ContainsKey(buddyId))
		{
			return characterRedList.get_Item(buddyId).archiveVoiceRed;
		}
		return false;
	}

	public void UpdateAllCharacterSuitReplaceRed()
	{
		if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null)
		{
			Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
			if (collection != null)
			{
				for (int i = 1; i <= GlobalConfig.SUIT_SEAT_MAX; i++)
				{
					CompSuitData maxFreeSuitData = GetMaxFreeSuitData(i);
					foreach (Buddy buddy in collection)
					{
						UpdateCharacterSuitReplaceRed(buddy, i, maxFreeSuitData);
					}
				}
			}
		}
		Singleton<SignalManager>.Get().Find<RedUpdate_Character_SuitReplaceRed>()?.Invoke(0);
	}

	public void UpdateCharacterSuitPosReplaceRed(int pos)
	{
		if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null)
		{
			Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
			if (collection != null)
			{
				CompSuitData maxFreeSuitData = GetMaxFreeSuitData(pos);
				foreach (Buddy buddy in collection)
				{
					UpdateCharacterSuitReplaceRed(buddy, pos, maxFreeSuitData);
				}
			}
		}
		Singleton<SignalManager>.Get().Find<RedUpdate_Character_SuitReplaceRed>()?.Invoke(pos);
	}

	public void UpdateCharacterSuitReplaceRed(Buddy buddy, int pos, CompSuitData suitData)
	{
		if (buddy == null)
		{
			return;
		}
		int iD = buddy.ID;
		long num = buddy.EquipWear[(EnumSuitSlot)pos];
		SetCSWRedData(iD, pos, red: false);
		SetCSRRedData(iD, pos, red: false);
		if ((pos > 4 && !Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.SuitSeat)) || !suitData.Valid())
		{
			return;
		}
		if (num == 0L)
		{
			SetCSWRedData(iD, pos, red: true);
			return;
		}
		ProtoData_Item item = MyPackage.GetItem(num);
		if (item != null && item.Csv.itemType == 103)
		{
			CompSuitData compSuitData = new CompSuitData(item);
			if (compSuitData.Rarity < suitData.Rarity)
			{
				SetCSRRedData(iD, pos, red: true);
			}
			else if (compSuitData.Rarity == suitData.Rarity && compSuitData.Proto.level < suitData.Proto.level)
			{
				SetCSRRedData(iD, pos, red: true);
			}
		}
	}

	private void SetCSWRedData(int buddyId, int pos, bool red)
	{
		pos--;
		if (characterRedList.ContainsKey(buddyId))
		{
			characterRedList.get_Item(buddyId).suitPosWearList[pos] = red;
			return;
		}
		CharacterRedData characterRedData = new CharacterRedData();
		characterRedData.suitPosWearList[pos] = red;
		characterRedList.Add(buddyId, characterRedData);
	}

	private void SetCSRRedData(int buddyId, int pos, bool red)
	{
		pos--;
		red = false;
		if (characterRedList.ContainsKey(buddyId))
		{
			characterRedList.get_Item(buddyId).suitPosReplaceList[pos] = red;
			return;
		}
		CharacterRedData characterRedData = new CharacterRedData();
		characterRedData.suitPosReplaceList[pos] = red;
		characterRedList.Add(buddyId, characterRedData);
	}

	public bool CheckAnyCharacterSuitCanReplaceRed()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			for (int i = 0; i < characterRed.Value.suitPosReplaceList.Length; i++)
			{
				if (characterRed.Value.suitPosReplaceList[i])
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckAnyCharacterSuitCanWearRed()
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			for (int i = 0; i < characterRed.Value.suitPosWearList.Length; i++)
			{
				if (characterRed.Value.suitPosWearList[i])
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckCharacterSuitCanWearRed(int buddyId)
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Key == buddyId)
			{
				return characterRed.Value.suitPosWearRed;
			}
		}
		return false;
	}

	public bool CheckCharacterSuitCanReplaceRed(int buddyId)
	{
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Key == buddyId)
			{
				return characterRed.Value.suitPosReplaceRed;
			}
		}
		return false;
	}

	public bool CheckCharacterSuitPosCanReplaceRed(int buddyId, int pos)
	{
		pos--;
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Key != buddyId)
			{
				continue;
			}
			for (int i = 0; i < characterRed.Value.suitPosReplaceList.Length; i++)
			{
				if (i == pos)
				{
					return characterRed.Value.suitPosReplaceList[i];
				}
			}
		}
		return false;
	}

	public bool CheckCharacterSuitPosCanWearRed(int buddyId, int pos)
	{
		pos--;
		foreach (KeyValuePair<int, CharacterRedData> characterRed in characterRedList)
		{
			if (characterRed.Key != buddyId)
			{
				continue;
			}
			for (int i = 0; i < characterRed.Value.suitPosWearList.Length; i++)
			{
				if (i == pos)
				{
					return characterRed.Value.suitPosWearList[i];
				}
			}
		}
		return false;
	}

	public void UpdateAllShopFreeItemRedList()
	{
		freeShopItemList.Clear();
		List<CSV_shop> all_shop = ClientCsvCacheSystem.GetAll_shop();
		for (int i = 0; i < all_shop.Count; i++)
		{
			CSV_shop csvShop = all_shop.get_Item(i);
			UpdateShopFreeItemRed(csvShop);
		}
	}

	public void UpdateShopFreeItemRed(CSV_shop csvShop)
	{
		if (csvShop == null)
		{
			return;
		}
		if (freeShopItemList.Contains(csvShop))
		{
			if (!CheckShopFreeItemCanBuy(csvShop))
			{
				freeShopItemList.Remove(csvShop);
			}
		}
		else if (CheckShopFreeItemCanBuy(csvShop))
		{
			freeShopItemList.Add(csvShop);
		}
	}

	public bool CheckShopFreeItemCanBuy(CSV_shop csvShop)
	{
		if (csvShop != null && csvShop.pay_value == 0 && CtrlShop.CheckShopItemCanBuy(csvShop))
		{
			return true;
		}
		return false;
	}

	public bool CheckHasFreeShopItemCanBuy()
	{
		for (int i = 0; i < freeShopItemList.Count; i++)
		{
			if (CtrlShop.CheckIsShopType(freeShopItemList.get_Item(i).shop_id))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHasFreeShopMallItemCanBuy()
	{
		for (int i = 0; i < freeShopItemList.Count; i++)
		{
			if (CtrlShop.CheckIsMallType(freeShopItemList.get_Item(i).shop_id))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHaveFreeShopItem(int shopId)
	{
		foreach (CSV_shop freeShopItem in freeShopItemList)
		{
			if (freeShopItem.shop_id == shopId)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckShopItemRed(CSV_shop csvShop)
	{
		return freeShopItemList.Contains(csvShop);
	}

	public void UpdateAllShopNewItemRedList()
	{
		newShopItemList.Clear();
		List<CSV_shop> all_shop = ClientCsvCacheSystem.GetAll_shop();
		for (int i = 0; i < all_shop.Count; i++)
		{
			CSV_shop csvShop = all_shop.get_Item(i);
			UpdateShopNewItemRed(csvShop);
		}
	}

	private void UpdateShopNewItemRed(CSV_shop csvShop)
	{
		if (csvShop != null && csvShop.benefit == 1 && CtrlShop.CheckShopItemCanBuy(csvShop) && !GLMisc.CheckTagNotValid("Shop_New_Item_" + csvShop.id))
		{
			newShopItemList.Add(csvShop);
		}
	}

	public void RemoveShopNewItemRed(CSV_shop csvShop)
	{
		if (csvShop != null && newShopItemList.Contains(csvShop))
		{
			GLMisc.SetTagNotValid("Shop_New_Item_" + csvShop.id);
			newShopItemList.Remove(csvShop);
		}
	}

	public bool CheckHasNewShopItem()
	{
		for (int i = 0; i < newShopItemList.Count; i++)
		{
			if (CtrlShop.CheckIsShopType(newShopItemList.get_Item(i).shop_id))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHasNewMallItem()
	{
		for (int i = 0; i < newShopItemList.Count; i++)
		{
			if (CtrlShop.CheckIsMallType(newShopItemList.get_Item(i).shop_id))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHaveNewShopItem(int shopId)
	{
		foreach (CSV_shop newShopItem in newShopItemList)
		{
			if (newShopItem.shop_id == shopId)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckShopNewItemRed(CSV_shop csvShop)
	{
		return newShopItemList.Contains(csvShop);
	}

	public void UpdateTotalRechargeRed()
	{
		_totalRechargeRedList.Clear();
		int totalRechargeNum = CtrlShop.GetTotalRechargeNum();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ShopPayExt> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			int amount_CNY = dataList.get_Item(i).Amount_CNY;
			if (totalRechargeNum >= amount_CNY && !CtrlShop.CheckIsGettedTotalRechargeReward(dataList.get_Item(i).ID))
			{
				_totalRechargeRedList.Add(dataList.get_Item(i).ID);
			}
		}
	}

	public bool CheckHasTotalRechargeRed()
	{
		return _totalRechargeRedList.Count > 0;
	}

	public void RemoveTotalRechargeRed(int id)
	{
		if (_totalRechargeRedList.Contains(id))
		{
			_totalRechargeRedList.Remove(id);
		}
	}

	private void InitFriendRed()
	{
		UpdateApplyFriendRed();
		UpdateReceiveFriendGiftRed();
	}

	public void UpdateApplyFriendRed()
	{
		_applyFriendRed = Singleton<FriendManager>.Get().ListApply.Count > 0;
	}

	public void UpdateReceiveFriendGiftRed()
	{
		_reciveFriendGiftRed = false;
		if (Singleton<FriendManager>.Get().IsReceiveStaminaMax())
		{
			return;
		}
		List<ProtoData_Friend__brief> listFriend = Singleton<FriendManager>.Get().ListFriend;
		for (int i = 0; i < listFriend.Count; i++)
		{
			if (listFriend.get_Item(i).receive_gift == 1)
			{
				_reciveFriendGiftRed = true;
				break;
			}
		}
	}

	public bool CheckShowApplyFriendRed()
	{
		return _applyFriendRed;
	}

	public bool CheckShowReceiveFriendGiftRed()
	{
		return _reciveFriendGiftRed;
	}

	public void DelayUpdateCompleteTaskRed()
	{
		GameTimer.CreateOnce("DelayUpdateCompleteTaskRed", 1f, null, () =>
		{
			UpdateCompleteTaskRed();
			UpdateSevenDaysCompleteRed();
			UpdateActivityTaskRed();
			UpdateAllCharacterBreakTaskRed();
			UpdateBattlePassTaskRed();
			UpdateActivityBattlePassRed();
			UpdateActivityCharacterDailyTaskRed();
			UpdateActivityCharacterAchievementRed();
			UpdateActivityCharacterTaskRed();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Task>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_Task_CanComplete>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_Passport_RewardRed>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_ActivityCharacter>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_ActivityCharacterSup_DailyTaskRed>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_ActivityCharacterSup_AchievementRed>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_ActivityCharacter_TaskRed>()?.Invoke();
		});
	}

	public void UpdateCompleteTaskRed()
	{
		_completeTaskTypeList.Clear();
		List<TaskData> allTaskData = Singleton<TaskManager>.Get().GetAllTaskData();
		if (allTaskData == null)
		{
			return;
		}
		for (int i = 0; i < allTaskData.Count; i++)
		{
			TaskData taskData = allTaskData.get_Item(i);
			if (taskData != null)
			{
				int taskType = taskData.taskType;
				if ((taskType == 12 || taskType == 11) && taskData.Status == 10 && !_completeTaskTypeList.Contains(taskType) && (taskType != 11 || Singleton<EveryDayTaskManager>.Get().NowActiveScore < 100) && (taskType != 12 || Singleton<EveryDayTaskManager>.Get().NowWeekScore < 100))
				{
					_completeTaskTypeList.Add(taskType);
				}
			}
		}
	}

	public bool CheckDailyTaskRed()
	{
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.TaskDay))
		{
			if (!CheckShowTaskCompleteRed(EnumTaskType.DailyActive))
			{
				return CheckHaveDailyStageRewardCanGet();
			}
			return true;
		}
		return false;
	}

	public bool CheckWeekTaskRed()
	{
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.TaskWeek))
		{
			if (!CheckHaveWeekStageRewardCanGet())
			{
				return CheckShowTaskCompleteRed(EnumTaskType.WeeklyActive);
			}
			return true;
		}
		return false;
	}

	public bool CheckShowTaskCompleteRed(EnumTaskType type)
	{
		if (_completeTaskTypeList.Count > 0)
		{
			return _completeTaskTypeList.Contains((int)type);
		}
		return false;
	}

	public void UpdateTaskDailyStageRed()
	{
		_taskDailyStageRed = false;
		int nowActiveScore = Singleton<EveryDayTaskManager>.Get().NowActiveScore;
		List<GameData_TaskType> allTaskTypeData = DataMisc.GetAllTaskTypeData(11);
		for (int i = 0; i < allTaskTypeData.Count; i++)
		{
			GameData_TaskType gameData_TaskType = allTaskTypeData.get_Item(i);
			if (gameData_TaskType.value <= nowActiveScore && !Singleton<EveryDayTaskManager>.Get().CheckDailyStageRewardGetted(gameData_TaskType.value))
			{
				_taskDailyStageRed = true;
				break;
			}
		}
	}

	public void UpdateTaskWeekStageRed()
	{
		_taskWeekStageRed = false;
		int nowWeekScore = Singleton<EveryDayTaskManager>.Get().NowWeekScore;
		List<GameData_TaskType> allTaskTypeData = DataMisc.GetAllTaskTypeData(11);
		for (int i = 0; i < allTaskTypeData.Count; i++)
		{
			GameData_TaskType gameData_TaskType = allTaskTypeData.get_Item(i);
			if (gameData_TaskType.value <= nowWeekScore && !Singleton<EveryDayTaskManager>.Get().CheckWeekStageRewardGetted(gameData_TaskType.value))
			{
				_taskWeekStageRed = true;
				break;
			}
		}
	}

	public bool CheckHaveDailyStageRewardCanGet()
	{
		return _taskDailyStageRed;
	}

	public bool CheckHaveWeekStageRewardCanGet()
	{
		return _taskWeekStageRed;
	}

	public void DelayUpdateAchieveRed()
	{
		GameTimer.CreateOnce("DelayUpdateAchieveRed", 1f, null, () =>
		{
			UpdateAchieveRewardRed();
		});
	}

	public void UpdateAchieveRewardRed()
	{
		for (int i = 0; i < 4; i++)
		{
			_achieveRedList[i] = false;
			List<TaskData> achieveDataList = Singleton<AchieveManager>.Get().GetAchieveDataList((AchieveType)i);
			for (int j = 0; j < achieveDataList.Count; j++)
			{
				if (achieveDataList.get_Item(j).Status == 10)
				{
					_achieveRedList[i] = true;
					break;
				}
			}
		}
		Singleton<SignalManager>.Get().Find<RedUpdate_Achieve_RewardGet>()?.Invoke();
	}

	public bool CheckAnyAchieveRewardCanGet()
	{
		for (int i = 0; i < _achieveRedList.Length; i++)
		{
			if (_achieveRedList[i])
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckAchieveRewardCanGet(AchieveType type)
	{
		if (_achieveRedList.Length > (int)type)
		{
			return _achieveRedList[(int)type];
		}
		return false;
	}

	public void UpdateGetNewShowGrilRed()
	{
		ShowGirlModel model = Singleton<DataModelManager>.Get().GetModel<ShowGirlModel>();
		if (model == null)
		{
			return;
		}
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		if (collection == null)
		{
			return;
		}
		for (int i = 0; i < collection.Length; i++)
		{
			int iD = collection[i].ID;
			if (model.ListShowGirl.Contains(collection[i]) && !GLMisc.CheckTagNotValid("GetNewShowGril" + iD))
			{
				_getNewShowGrilRed = true;
			}
		}
	}

	public void SetNoNewShowGrilRed()
	{
		if (!_getNewShowGrilRed)
		{
			return;
		}
		_getNewShowGrilRed = false;
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		if (collection == null)
		{
			return;
		}
		for (int i = 0; i < collection.Length; i++)
		{
			int iD = collection[i].ID;
			if (!GLMisc.CheckTagNotValid("GetNewShowGril" + iD))
			{
				GLMisc.SetTagNotValid("GetNewShowGril" + iD);
			}
		}
	}

	public bool CheckShowGetNewGrilRed()
	{
		return _getNewShowGrilRed;
	}

	public void UpdateAllPortraitGetNewRed()
	{
		if (MyPackage.ListPortraitState == null)
		{
			return;
		}
		for (int i = 0; i < MyPackage.ListPortraitState.Count; i++)
		{
			int id = MyPackage.ListPortraitState.get_Item(i).id;
			if (!CheckIsInitialPortrait(id) && !GLMisc.CheckTagNotValid("GetNewPortrait" + id) && Singleton<DataHub>.Get().GetData<GameData_Portrait>(id) != null)
			{
				_newPortraitList.Add(id);
			}
		}
	}

	public bool CheckShowGetNewPortraitRed(int type = -1)
	{
		if (_newPortraitList.Count > 0)
		{
			if (type == -1)
			{
				return true;
			}
			for (int i = 0; i < _newPortraitList.Count; i++)
			{
				GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(_newPortraitList.get_Item(i));
				if (data != null && type == data.type)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckIsNewPortrait(int id)
	{
		return _newPortraitList.Contains(id);
	}

	public void SetNoNewPortraitRed(int id)
	{
		if (!GLMisc.CheckTagNotValid("GetNewPortrait" + id))
		{
			GLMisc.SetTagNotValid("GetNewPortrait" + id);
			_newPortraitList.Remove(id);
		}
	}

	public void SetAllNoNewPortraitRed(int type = -1)
	{
		if (_newPortraitList.Count <= 0 || type == -1)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < _newPortraitList.Count; i++)
		{
			GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(_newPortraitList.get_Item(i));
			if (data != null && type == data.type)
			{
				list.Add(_newPortraitList.get_Item(i));
			}
		}
		if (list.Count > 0)
		{
			for (int j = 0; j < list.Count; j++)
			{
				SetNoNewPortraitRed(list.get_Item(j));
			}
		}
	}

	private bool CheckIsInitialPortrait(int id)
	{
		if (id == 1 || id == 1003 || id == 1004 || id == 1005 || id == 1006 || id == 1008)
		{
			return true;
		}
		return false;
	}

	public void UpdateNoReadNoticeRed()
	{
		List<ProtoData_NoticeData> commonData = Singleton<NoticeManager>.Get().GetCommonData();
		if (commonData == null)
		{
			return;
		}
		for (int i = 0; i < commonData.Count; i++)
		{
			ProtoData_NoticeData protoData_NoticeData = commonData.get_Item(i);
			int noticeId = protoData_NoticeData.noticeId;
			if (!GLMisc.CheckTagNotValid("GetNewNotice" + noticeId))
			{
				_noReadNoticeList.Add(protoData_NoticeData);
			}
		}
	}

	public bool CheckAnyNoticeNotReadRed()
	{
		return _noReadNoticeList.Count > 0;
	}

	public bool CheckNoticeNotReadRedByType(NoticeClassify activity)
	{
		foreach (ProtoData_NoticeData noReadNotice in _noReadNoticeList)
		{
			if ((NoticeClassify)noReadNotice.classify == activity)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckShowNoticeNotReadRed(int id)
	{
		foreach (ProtoData_NoticeData noReadNotice in _noReadNoticeList)
		{
			if (noReadNotice.noticeId == id)
			{
				return true;
			}
		}
		return false;
	}

	public void SetNoticeReaded(int id)
	{
		if (GLMisc.CheckTagNotValid("GetNewNotice" + id))
		{
			return;
		}
		GLMisc.SetTagNotValid("GetNewNotice" + id);
		for (int i = 0; i < _noReadNoticeList.Count; i++)
		{
			if (_noReadNoticeList.get_Item(i).noticeId == id)
			{
				_noReadNoticeList.Remove(_noReadNoticeList.get_Item(i));
			}
		}
	}

	public void UpdateNewGachaPoolOpenRed()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_GachaDetail> gachaDetailList);
		GachaModel gachaModel = Singleton<DataModelManager>.Get().GetModel<GachaModel>();
		gachaModel.Proto_GetGachaPoolList(() =>
		{
			for (int i = 0; i < gachaDetailList.Count; i++)
			{
				GameData_GachaDetail gameData_GachaDetail = gachaDetailList.get_Item(i);
				GameData_GachaPool data = Singleton<DataHub>.Get().GetData<GameData_GachaPool>(gameData_GachaDetail.detailId);
				if (gachaModel.IsGachaPoolActive(data))
				{
					if (!GLMisc.CheckTagNotValid("NewGachaPoolOpen" + data.ID))
					{
						_newGachaPool.Add(data.ID);
					}
					ProtoData_Gacha__optionalInfo gachaOptionalInfo = gachaModel.GetGachaOptionalInfo(gameData_GachaDetail.flag);
					GameData_GachaRuleExt data2 = Singleton<DataHub>.Get().GetData<GameData_GachaRuleExt>(gameData_GachaDetail.flag);
					if (gachaOptionalInfo != null && data2 != null)
					{
						int rewardCount = gachaOptionalInfo.rewardCount;
						int count = data2.Count;
						int count2 = gachaOptionalInfo.count;
						bool flag = false;
						if (data2.Repeat == 1)
						{
							int num = count * (rewardCount + 1);
							flag = count2 >= num;
						}
						else
						{
							flag = rewardCount < 1 && count2 >= count;
						}
						UpdateGachaPoolRed(data.ID, flag);
					}
				}
			}
			UpdateGachaPoolTenTimesRed();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Gacha>()?.Invoke();
		});
	}

	public void UpdateGachaPoolTenTimesRed()
	{
		_gachaPoolTenTimesRedList.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_GachaDetail> dataList);
		GachaModel model = Singleton<DataModelManager>.Get().GetModel<GachaModel>();
		Ctrl_Gacha controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Gacha>();
		for (int i = 0; i < dataList.Count; i++)
		{
			int detailId = dataList.get_Item(i).detailId;
			GameData_GachaPool data = Singleton<DataHub>.Get().GetData<GameData_GachaPool>(detailId);
			if (!model.IsGachaPoolActive(data))
			{
				continue;
			}
			int num = data.maxLotteryCount;
			ProtoData_Gacha__getPool gachaPoolInfo = model.GetGachaPoolInfo(detailId);
			if (gachaPoolInfo != null)
			{
				num = data.maxLotteryCount - gachaPoolInfo.count;
			}
			int gachaPoolTenCost = controller.GetGachaPoolTenCost(detailId);
			if (num >= gachaPoolTenCost)
			{
				int gachaCoinId = data.gachaCoinId;
				if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(gachaCoinId) >= gachaPoolTenCost)
				{
					_gachaPoolTenTimesRedList.Add(data.ID);
				}
			}
		}
	}

	public void UpdateGachaPoolRed(int poolId, bool isShowRed)
	{
		if (isShowRed)
		{
			if (!_gachaPoolRedList.Contains(poolId))
			{
				_gachaPoolRedList.Add(poolId);
			}
		}
		else
		{
			_gachaPoolRedList.Remove(poolId);
		}
		Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Gacha>()?.Invoke();
	}

	public bool CheckGachaTenTimesRed(int poolId = 0)
	{
		if (poolId != 0)
		{
			return _gachaPoolTenTimesRedList.Contains(poolId);
		}
		return _gachaPoolTenTimesRedList.Count > 0;
	}

	public bool CheckHaveNewGachaPoolOpen()
	{
		return _newGachaPool.Count > 0;
	}

	public bool CheckGachaPoolRed()
	{
		return _gachaPoolRedList.Count > 0;
	}

	public bool CheckGachaPoolRed(int poolId)
	{
		return _gachaPoolRedList.Contains(poolId);
	}

	public bool CheckGachaPoolIsNewOpen(int id)
	{
		return _newGachaPool.Contains(id);
	}

	public void RemoveNewOpenGachaPool(int id)
	{
		if (_newGachaPool.Contains(id))
		{
			_newGachaPool.Remove(id);
			GLMisc.SetTagNotValid("NewGachaPoolOpen" + id);
		}
	}

	private void InitMailRed()
	{
	}

	public void UpdateMailReadAndGetRed()
	{
		_mailRedList.Clear();
		List<ProtoData_Mail_BaseInfo> getData = Singleton<MailManager>.Get().GetData;
		for (int i = 0; i < getData.Count; i++)
		{
			ProtoData_Mail_BaseInfo protoData_Mail_BaseInfo = getData.get_Item(i);
			if (protoData_Mail_BaseInfo.status == 0)
			{
				_mailRedList.Add(protoData_Mail_BaseInfo.id);
			}
			else if (protoData_Mail_BaseInfo.status == 1 && protoData_Mail_BaseInfo._itemList != null && protoData_Mail_BaseInfo._itemList.Length != 0)
			{
				_mailRedList.Add(protoData_Mail_BaseInfo.id);
			}
		}
	}

	public void RemoveMailRed(int mailId)
	{
		if (_mailRedList.Contains(mailId))
		{
			_mailRedList.Remove(mailId);
		}
	}

	public bool CheckShowMailRed()
	{
		return _mailRedList.Count > 0;
	}

	public bool CheckMailIsExistRed(int mailId)
	{
		return _mailRedList.Contains(mailId);
	}

	public void InitSevenDaysRed()
	{
		Singleton<TaskManager>.Get().Proto_task_GetSevenDaysInfo();
	}

	public void UpdateSevenDaysCompleteRed(ProtoData_DaysInfoReward[] reward = null)
	{
		_dicSevenDaysRedList.Clear();
		_dicSevenDaysRedList.Add(1, new List<int>());
		List<int> list = new List<int>();
		List<TaskData> taskListOfActivitySubType = Singleton<TaskManager>.Get().GetTaskListOfActivitySubType(EnumActivitySubType.FiveDays);
		for (int i = 0; i < taskListOfActivitySubType.Count; i++)
		{
			TaskData taskData = taskListOfActivitySubType.get_Item(i);
			if (taskData.Status == 10)
			{
				int taskDaysStartDay = Singleton<TaskManager>.Get().GetTaskDaysStartDay(taskData.TaskId);
				if (!_dicSevenDaysRedList.get_Item(1).Contains(taskDaysStartDay))
				{
					_dicSevenDaysRedList.get_Item(1).Add(taskDaysStartDay);
				}
			}
			if (taskData.Status != 30)
			{
				int taskDaysStartDay2 = Singleton<TaskManager>.Get().GetTaskDaysStartDay(taskData.TaskId);
				if (!list.Contains(taskDaysStartDay2))
				{
					list.Add(taskDaysStartDay2);
				}
			}
		}
		List<int> list2 = new List<int>();
		int num = 0;
		List<TaskData> taskListOfActivitySubType2 = Singleton<TaskManager>.Get().GetTaskListOfActivitySubType(EnumActivitySubType.FiveDays);
		for (int j = 0; j < taskListOfActivitySubType2.Count; j++)
		{
			TaskData taskData2 = taskListOfActivitySubType2.get_Item(j);
			if (taskData2.Status == 10)
			{
				int taskDaysStartDay3 = Singleton<TaskManager>.Get().GetTaskDaysStartDay(taskData2.TaskId);
				int taskDaysMainId = Singleton<TaskManager>.Get().GetTaskDaysMainId(taskData2.TaskId);
				if (!_dicSevenDaysRedList.ContainsKey(taskDaysMainId))
				{
					num = taskDaysMainId;
					_dicSevenDaysRedList.Add(taskDaysMainId, new List<int>());
				}
				if (!_dicSevenDaysRedList.get_Item(taskDaysMainId).Contains(taskDaysStartDay3))
				{
					_dicSevenDaysRedList.get_Item(taskDaysMainId).Add(taskDaysStartDay3);
				}
			}
			if (taskData2.Status != 30)
			{
				int taskDaysStartDay4 = Singleton<TaskManager>.Get().GetTaskDaysStartDay(taskData2.TaskId);
				if (!list2.Contains(taskDaysStartDay4))
				{
					list2.Add(taskDaysStartDay4);
				}
			}
		}
		if (reward != null)
		{
			_dicSevenDaysStageRedList.Clear();
			_dicSevenDaysStageRedList.Add(1, new List<int>());
			int num2 = Math.Max(0, 5 - list.Count);
			for (int k = 1; k < num2 + 1; k++)
			{
				if (CheckSevenDaysStageRewardCompleted(k, 1, reward))
				{
					_dicSevenDaysStageRedList.get_Item(1).Add(k);
				}
			}
			int num3 = Math.Max(0, 5 - list2.Count);
			for (int l = 1; l < num3 + 1; l++)
			{
				if (CheckSevenDaysStageRewardCompleted(l, num, reward))
				{
					if (!_dicSevenDaysStageRedList.ContainsKey(num))
					{
						_dicSevenDaysStageRedList.Add(num, new List<int>());
					}
					_dicSevenDaysStageRedList.get_Item(num).Add(l);
				}
			}
		}
		Singleton<SignalManager>.Get().Find<RedUpdate_SevenDays_RewardGet>()?.Invoke();
	}

	private bool CheckSevenDaysStageRewardCompleted(int day, int mainId, ProtoData_DaysInfoReward[] reward)
	{
		if (reward != null)
		{
			for (int i = 0; i < reward.Length; i++)
			{
				if (reward[i].mainId == mainId && reward[i].day == day)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool HaveSevenDaysRewardCompleted(int mainId)
	{
		foreach (KeyValuePair<int, List<int>> dicSevenDaysRed in _dicSevenDaysRedList)
		{
			if (dicSevenDaysRed.Key == mainId)
			{
				return dicSevenDaysRed.Value.Count > 0;
			}
		}
		foreach (KeyValuePair<int, List<int>> dicSevenDaysStageRed in _dicSevenDaysStageRedList)
		{
			if (dicSevenDaysStageRed.Key == mainId)
			{
				return dicSevenDaysStageRed.Value.Count > 0;
			}
		}
		return false;
	}

	public bool CheckSevenDaysDailyTaskCompleted(int mainId, int day)
	{
		foreach (KeyValuePair<int, List<int>> dicSevenDaysRed in _dicSevenDaysRedList)
		{
			if (dicSevenDaysRed.Key == mainId)
			{
				return dicSevenDaysRed.Value.Contains(day);
			}
		}
		return false;
	}

	public void UpdateActivityTaskRed()
	{
		_dicActivityRed.Clear();
		_dictActivityIdRed.Clear();
		UpdateActivityTaskRed(EnumActivitySubType.Level);
		UpdateActivityTaskRed(EnumActivitySubType.Rogue);
		UpdateActivityTaskRed(EnumActivitySubType.Tower);
		UpdateSevenDaySignRed();
		UpdateNewPlayerTaskRed();
		UpdateMainLineTaskRed();
		UpdateActivityTotalRechargeRed();
		UpdateActivityBattlePassRed();
		UpdateActivityMaiQiSignRed();
		UpdateCircuitActivityRed();
		Singleton<SignalManager>.Get().Find<RedUpdate_Activity_RewardGet>()?.Invoke();
		Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Challenge>()?.Invoke();
	}

	private void UpdateActivityTaskRed(EnumActivitySubType enumActivitySubType)
	{
		if (!MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().IsActivitySubTypeOpen(enumActivitySubType))
		{
			return;
		}
		List<TaskData> taskListOfActivitySubType = Singleton<TaskManager>.Get().GetTaskListOfActivitySubType(enumActivitySubType);
		if (enumActivitySubType == EnumActivitySubType.Level && !UI_LevelTask.IsAdvanceOpen())
		{
			for (int num = taskListOfActivitySubType.Count - 1; num >= 0; num--)
			{
				TaskData taskData = taskListOfActivitySubType.get_Item(num);
				if (taskData != null)
				{
					bool flag = false;
					for (int i = 0; i < taskListOfActivitySubType.Count; i++)
					{
						if (taskListOfActivitySubType.get_Item(i) != null && taskListOfActivitySubType.get_Item(i).TaskId == taskData.TaskId - UI_LevelTask.ADVANCE_TASK_STEP)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						taskListOfActivitySubType.RemoveAt(num);
					}
				}
			}
		}
		bool value = CheckTaskRed(taskListOfActivitySubType);
		if (!_dicActivityRed.ContainsKey(enumActivitySubType))
		{
			_dicActivityRed.Add(enumActivitySubType, value);
		}
		else
		{
			_dicActivityRed.set_Item(enumActivitySubType, value);
		}
	}

	public void UpdateSevenDaySignRed()
	{
		if (MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().IsActivitySubTypeOpen(EnumActivitySubType.SignIn))
		{
			bool flag = Singleton<SignRewardManager>.Get().IsSevenDaySignCompleted();
			bool flag2 = Singleton<SignRewardManager>.Get().CanGetReward();
			bool flag3 = !flag & flag2;
			if (!_dicActivityRed.ContainsKey(EnumActivitySubType.SignIn))
			{
				_dicActivityRed.Add(EnumActivitySubType.SignIn, flag3);
			}
			else if (_dicActivityRed.get_Item(EnumActivitySubType.SignIn) != flag3)
			{
				_dicActivityRed.set_Item(EnumActivitySubType.SignIn, flag3);
				Singleton<SignalManager>.Get().Find<RedUpdate_Activity_RewardGet>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Challenge>()?.Invoke();
			}
		}
	}

	public void UpdateNewPlayerTaskRed()
	{
		Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		bool flag = false;
		if (controller.IsActivitySubTypeOpen(EnumActivitySubType.Guide))
		{
			Ctrl_Task controller2 = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>();
			if (controller2 != null && controller2.NewPlayer != null && controller2.NewPlayer.HasRewradCanGet())
			{
				flag = true;
			}
		}
		if (!_dicActivityRed.ContainsKey(EnumActivitySubType.Guide))
		{
			_dicActivityRed.Add(EnumActivitySubType.Guide, flag);
		}
		else if (_dicActivityRed.get_Item(EnumActivitySubType.Guide) != flag)
		{
			_dicActivityRed.set_Item(EnumActivitySubType.Guide, flag);
			Singleton<SignalManager>.Get().Find<RedUpdate_Activity_RewardGet>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Task>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_Task_CanComplete>()?.Invoke();
		}
	}

	public void UpdateMainLineTaskRed()
	{
		Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		bool flag = false;
		if (controller.IsActivitySubTypeOpen(EnumActivitySubType.MainLine))
		{
			Ctrl_Task controller2 = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>();
			if (controller2 != null && controller2.MainLine != null && controller2.MainLine.HasRewradCanGet())
			{
				flag = true;
			}
		}
		if (!_dicActivityRed.ContainsKey(EnumActivitySubType.MainLine))
		{
			_dicActivityRed.Add(EnumActivitySubType.MainLine, flag);
		}
		else if (_dicActivityRed.get_Item(EnumActivitySubType.MainLine) != flag)
		{
			_dicActivityRed.set_Item(EnumActivitySubType.MainLine, flag);
			Singleton<SignalManager>.Get().Find<RedUpdate_Activity_RewardGet>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Task>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_Task_CanComplete>()?.Invoke();
		}
	}

	public void UpdateActivityTotalRechargeRed()
	{
		Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		bool flag = false;
		if (controller.IsActivitySubTypeOpen(EnumActivitySubType.FirstRecharge))
		{
			flag = CheckHasTotalRechargeRed();
		}
		if (!_dicActivityRed.ContainsKey(EnumActivitySubType.FirstRecharge))
		{
			_dicActivityRed.Add(EnumActivitySubType.FirstRecharge, flag);
		}
		else if (_dicActivityRed.get_Item(EnumActivitySubType.FirstRecharge) != flag)
		{
			_dicActivityRed.set_Item(EnumActivitySubType.FirstRecharge, flag);
			Singleton<SignalManager>.Get().Find<RedUpdate_Activity_RewardGet>()?.Invoke();
		}
	}

	public void UpdateActivityBattlePassRed()
	{
		Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		bool flag = false;
		if (controller.IsActivitySubTypeOpen(EnumActivitySubType.BattlePass))
		{
			controller.GetActivatedData(EnumActivitySubType.BattlePass);
			flag = Singleton<RedManager>.Get().CheckPassportRewardRed() || Singleton<RedManager>.Get().CheckPassportTaskRed();
		}
		if (!_dicActivityRed.ContainsKey(EnumActivitySubType.BattlePass))
		{
			_dicActivityRed.Add(EnumActivitySubType.BattlePass, flag);
		}
		else if (_dicActivityRed.get_Item(EnumActivitySubType.BattlePass) != flag)
		{
			_dicActivityRed.set_Item(EnumActivitySubType.BattlePass, flag);
			Singleton<SignalManager>.Get().Find<RedUpdate_Activity_RewardGet>()?.Invoke();
		}
	}

	public void UpdateActivityMaiQiSignRed()
	{
		List<CommonActivityData> activatedDatas = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetActivatedDatas(EnumActivitySubType.MaiQiSign);
		if (activatedDatas.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < activatedDatas.Count; i++)
		{
			int iD = activatedDatas.get_Item(i).csvData.ID;
			bool flag = Singleton<ActivityManager>.Get().CheckActivitySignRewardCanGet(iD);
			if (!activatedDatas.get_Item(i).IsOpen)
			{
				flag = false;
			}
			if (!_dictActivityIdRed.ContainsKey(iD))
			{
				_dictActivityIdRed.Add(iD, flag);
			}
			else if (_dictActivityIdRed.get_Item(iD) != flag)
			{
				_dictActivityIdRed.set_Item(iD, flag);
				Singleton<SignalManager>.Get().Find<RedUpdate_Activity_RewardGet>()?.Invoke();
			}
		}
	}

	private bool CheckTaskRed(List<TaskData> taskList)
	{
		for (int i = 0; i < taskList.Count; i++)
		{
			if (taskList.get_Item(i).Status == 10)
			{
				return true;
			}
		}
		return false;
	}

	public bool HaveActivityRed()
	{
		foreach (KeyValuePair<EnumActivitySubType, bool> item in _dicActivityRed)
		{
			if (item.Value)
			{
				return true;
			}
		}
		foreach (KeyValuePair<int, bool> item2 in _dictActivityIdRed)
		{
			if (item2.Value)
			{
				return true;
			}
		}
		return false;
	}

	public bool HaveActivityRed(EnumActivitySubType enumActivitySubType)
	{
		if (_dicActivityRed.TryGetValue(enumActivitySubType, out var value))
		{
			return value;
		}
		return false;
	}

	public bool HaveActivityRed(int activity_id)
	{
		if (_dictActivityIdRed.TryGetValue(activity_id, out var value))
		{
			return value;
		}
		return false;
	}

	public bool CheckHasNewAcitityNewRed()
	{
		foreach (CommonActivityData activatedData in MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetActivatedDataList())
		{
			if (activatedData.csvData.showType == 0 && !activatedData.csvData.route_activitybanner.IsNullOrEmpty() && CheckHasNewAcitityNewRed(activatedData.csvData.ID))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHasNewAcitityNewRed(int activityId)
	{
		if (GLMisc.CheckTagNotValid("NewActivityOpen" + activityId))
		{
			return false;
		}
		Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		if (Singleton<ActivityManager>.Get().CheckIsSubActivity(activityId))
		{
			return false;
		}
		return controller.IsActivityOpen(activityId);
	}

	public void RemoveActivityNewRed(int activityId)
	{
		if (!GLMisc.CheckTagNotValid("NewActivityOpen" + activityId))
		{
			GLMisc.SetTagNotValid("NewActivityOpen" + activityId);
			Singleton<SignalManager>.Get().Find<RedUpdate_Activity_New>()?.Invoke();
		}
	}

	public void UpdateGuideBookRewardRed()
	{
		_dictGuideBookRedList.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_GuideBook> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_GuideBook gameData_GuideBook = dataList.get_Item(i);
			int type = gameData_GuideBook.Type;
			if (!_dictGuideBookRedList.ContainsKey(type))
			{
				_dictGuideBookRedList.Add(type, new List<int>());
			}
			if (!Singleton<GuideBookManager>.Get().IsGuideBookRewardGetted(gameData_GuideBook.ID) && Singleton<SystemOpenManager>.Get().IsSystemOpen((EnumSystemOpen)gameData_GuideBook.SystemOpen))
			{
				_dictGuideBookRedList.get_Item(type).Add(gameData_GuideBook.ID);
			}
		}
		Singleton<SignalManager>.Get().Find<RedUpdate_Notice_ReadNewNotice>()?.Invoke();
	}

	public bool IsGuideBookAnyRewardCanGet()
	{
		foreach (KeyValuePair<int, List<int>> dictGuideBookRed in _dictGuideBookRedList)
		{
			if (dictGuideBookRed.Value.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsGuideBookAnyRewardCanGetInType(int type)
	{
		if (_dictGuideBookRedList.ContainsKey(type))
		{
			return _dictGuideBookRedList.get_Item(type).Count > 0;
		}
		return false;
	}

	public bool IsGuideBookCanGetReward(int type, int id)
	{
		if (_dictGuideBookRedList.ContainsKey(type))
		{
			return _dictGuideBookRedList.get_Item(type).Contains(id);
		}
		return false;
	}

	public void RemoveGuidebookRewardRed(int id)
	{
		foreach (KeyValuePair<int, List<int>> dictGuideBookRed in _dictGuideBookRedList)
		{
			if (dictGuideBookRed.Value.Contains(id))
			{
				dictGuideBookRed.Value.Remove(id);
			}
		}
	}

	public void UpdateDailyDungeonNewRed()
	{
		_dictDailyDungeonNewRed.Clear();
		Singleton<SignalManager>.Get().Find<RedUpdate_Notice_ReadNewNotice>()?.Invoke();
	}

	public void RemoveDailyDungeonNewRed(int dungeonId)
	{
		foreach (KeyValuePair<int, List<int>> item in _dictDailyDungeonNewRed)
		{
			if (item.Value.Contains(dungeonId))
			{
				item.Value.Remove(dungeonId);
				GLMisc.SetTagNotValid("DailyDungeonOpenNew" + dungeonId);
			}
		}
	}

	public bool CheckDailyDungeonHasNewRed(int type)
	{
		if (_dictDailyDungeonNewRed.ContainsKey(type))
		{
			return _dictDailyDungeonNewRed.get_Item(type).Count > 0;
		}
		return false;
	}

	public bool CheckDailyDungeonIsNew(int dungeonId)
	{
		foreach (KeyValuePair<int, List<int>> item in _dictDailyDungeonNewRed)
		{
			if (item.Value.Contains(dungeonId))
			{
				return true;
			}
		}
		return false;
	}

	public void InitRogueRed()
	{
		Singleton<RogueManager>.Get().InitRogue((bool isSuccess) =>
		{
			UpdateRogueBonusRewardRed();
			UpdateRogueTalentRed();
			Singleton<SignalManager>.Get().Find<RedUpdate_Rogue_TalentActiveRed>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_Rogue_BonusRewardRed>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Challenge>()?.Invoke();
			if (isSuccess && Singleton<RogueManager>.Get().GetRogueBase().hasData)
			{
				Singleton<RogueManager>.Get().proto_Rogue_ResumeRogue(null);
			}
		});
	}

	public void UpdateRogueBonusRewardRed()
	{
		_rogueBonusRewardList.Clear();
		ProtoData_Rogue_baseInfo rogueBase = Singleton<RogueManager>.Get().GetRogueBase();
		if (rogueBase == null || rogueBase.scoreInfo == null)
		{
			return;
		}
		int level = rogueBase.scoreInfo.level;
		int score = rogueBase.scoreInfo.score;
		List<int> getList = new List<int>(rogueBase.scoreInfo.reward);
		List<GameData_RogueBonus> rogueBonusList = DataMisc.GetRogueBonusList(level);
		for (int i = 0; i < rogueBonusList.Count; i++)
		{
			if (CheckRewardIsCanGet(rogueBonusList.get_Item(i).Rank, getList, score))
			{
				_rogueBonusRewardList.Add(rogueBonusList.get_Item(i).Rank);
			}
		}
	}

	public void UpdateRogueTalentRed()
	{
		isRogueTalentRed = false;
		ProtoData_Rogue_baseInfo rogueBase = Singleton<RogueManager>.Get().GetRogueBase();
		if (rogueBase == null || rogueBase.info == null)
		{
			return;
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_RogueTalent> dataList);
		List<GameData_RogueTalent> list = new List<GameData_RogueTalent>();
		int num = rogueBase.info.talentPoint;
		int[] talents = rogueBase.info.talents;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (talents.ArrayContains(dataList.get_Item(i).ID))
			{
				num -= dataList.get_Item(i).cost;
			}
			else
			{
				list.Add(dataList.get_Item(i));
			}
		}
		if (list.Count > 0)
		{
			isRogueTalentRed = num >= list.get_Item(0).cost;
		}
	}

	private bool CheckRewardIsCanGet(int rank, List<int> getList, int score)
	{
		if (score >= rank)
		{
			return !getList.Contains(rank);
		}
		return false;
	}

	public bool CheckRogueBonusRewardCanGet()
	{
		return _rogueBonusRewardList.Count > 0;
	}

	public bool CheckRogueBonusRewardCanGet(int rank)
	{
		return _rogueBonusRewardList.Contains(rank);
	}

	public bool CheckRogueTalentActiveRed()
	{
		return isRogueTalentRed;
	}

	public bool CheckDungeonRewardRed(int chapterId)
	{
		bool result = false;
		Dictionary<int, List<int>> chapterReward = Singleton<DungeonDataManager>.Get().ChapterReward;
		GameData_DungeonChapter data = Singleton<DataHub>.Get().GetData<GameData_DungeonChapter>(chapterId);
		if (data != null)
		{
			List<int> list = new List<int>();
			string[] array = data.stageReward.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i].Split(";")[0], out var result2);
				if (result2 > 0)
				{
					list.Add(result2);
				}
			}
			int num = -1;
			int chapterPassedCount = Singleton<DungeonDataManager>.Get().GetChapterPassedCount(chapterId);
			for (int j = 0; j < list.Count; j++)
			{
				if (chapterPassedCount >= list.get_Item(j))
				{
					num++;
				}
			}
			if (num > -1)
			{
				if (chapterReward.ContainsKey(chapterId) && chapterReward.get_Item(chapterId) != null)
				{
					for (int k = 0; k <= num; k++)
					{
						if (!chapterReward.get_Item(chapterId).Contains(k))
						{
							result = true;
							break;
						}
					}
				}
				else
				{
					result = true;
				}
			}
			if (!string.IsNullOrEmpty(data.finishRewardShow) && Singleton<DungeonDataManager>.Get().IsChapterAllMainCompleted(chapterId))
			{
				if (chapterReward.ContainsKey(chapterId) && chapterReward.get_Item(chapterId) != null)
				{
					if (!chapterReward.get_Item(chapterId).Contains(-1))
					{
						result = true;
					}
				}
				else
				{
					result = true;
				}
			}
		}
		return result;
	}

	public bool CheckActDungeonRewardRed(int chapterId)
	{
		bool result = false;
		Dictionary<int, List<int>> chapterReward = Singleton<DungeonDataManager>.Get().ChapterReward;
		GameData_DungeonChapterActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonChapterActivity>(chapterId);
		if (data != null)
		{
			List<int> list = new List<int>();
			string[] array = data.stageReward.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i].Split(";")[0], out var result2);
				if (result2 > 0)
				{
					list.Add(result2);
				}
			}
			int num = -1;
			int actChapterPassedCount = Singleton<DungeonDataManager>.Get().GetActChapterPassedCount(chapterId);
			for (int j = 0; j < list.Count; j++)
			{
				if (actChapterPassedCount >= list.get_Item(j))
				{
					num++;
				}
			}
			if (num > -1)
			{
				if (chapterReward.ContainsKey(chapterId) && chapterReward.get_Item(chapterId) != null)
				{
					for (int k = 0; k <= num; k++)
					{
						if (!chapterReward.get_Item(chapterId).Contains(k))
						{
							result = true;
							break;
						}
					}
				}
				else
				{
					result = true;
				}
			}
			if (!string.IsNullOrEmpty(data.finishRewardShow) && Singleton<DungeonDataManager>.Get().IsActChapterAllMainCompleted(chapterId))
			{
				if (chapterReward.ContainsKey(chapterId) && chapterReward.get_Item(chapterId) != null)
				{
					if (!chapterReward.get_Item(chapterId).Contains(-1))
					{
						result = true;
					}
				}
				else
				{
					result = true;
				}
			}
		}
		return result;
	}

	public void InitAbyssBounsRewardRed()
	{
		Singleton<AbyssManager>.Get().InitAbyssSeasonData();
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Abyss) || Singleton<AbyssManager>.Get().CheckIsInSettleTime())
		{
			return;
		}
		GameData_AbyssSeason abyssSeasonData = Singleton<AbyssManager>.Get().AbyssSeasonData;
		if (abyssSeasonData != null && GLMisc.CheckTagNotValid("AbyssSeasonOpen" + abyssSeasonData.StartTime + abyssSeasonData.ID))
		{
			Singleton<AbyssManager>.Get().protoData_Abyss_getInfo((ProtoData_Abyss_info info) =>
			{
				UpdateAbyssBounsRewardRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Challenge>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Abyss_RewardRed>()?.Invoke();
			});
		}
	}

	public void UpdateAbyssBounsRewardRed()
	{
		_abyssRewardRedList.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_AbyssReward> dataList);
		int seasonId = Singleton<AbyssManager>.Get().GetSeasonId();
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_AbyssReward gameData_AbyssReward = dataList.get_Item(i);
			if (gameData_AbyssReward.SeasonId == seasonId)
			{
				if (Singleton<AbyssManager>.Get().GetAbyssRewardState(gameData_AbyssReward.ID) == RewardState.CanGet && !_abyssRewardRedList.Contains(gameData_AbyssReward.Page))
				{
					_abyssRewardRedList.Add(gameData_AbyssReward.Page);
				}
			}
			else if (gameData_AbyssReward.SeasonId > seasonId)
			{
				break;
			}
		}
	}

	public bool CheckHaveAbyssRewardCanGet(AbyssRankRewardType abyssRankRewardType)
	{
		return _abyssRewardRedList.Contains((int)(abyssRankRewardType + 1));
	}

	public bool CheckHaveAbyssRewardCanGet()
	{
		return _abyssRewardRedList.Count > 0;
	}

	public void ClearAbyssRed()
	{
		_abyssRewardRedList.Clear();
	}

	public bool CheckAllDispatchRewardRed()
	{
		bool flag = false;
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Dispatch))
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_DispatchArea> dataList);
			if (dataList != null || dataList.Count == 0)
			{
				for (int i = 0; i < dataList.Count; i++)
				{
					int iD = dataList.get_Item(i).ID;
					flag |= CheckAreaDispatchRewardRed(iD);
				}
			}
		}
		return flag;
	}

	public bool CheckAreaDispatchRewardRed(int areaId)
	{
		return (byte)(0u | (Singleton<DispatchManager>.Get().IsAreaDispatchFinish(areaId) ? 1u : 0u) | (Singleton<DispatchManager>.Get().CheckExistUnstartDispatchAndBuddyCanJoin(areaId) ? 1u : 0u)) != 0;
	}

	public void UpdatePassportRed()
	{
		PassportModel model = Singleton<DataModelManager>.Get().GetModel<PassportModel>();
		model.InitSeasonData();
		if (model.IsPassportOpen())
		{
			model.protoData_Passport_getInfo(() =>
			{
				UpdateBattlePassRewardRed();
				UpdateBattlePassTaskRed();
				UpdateActivityBattlePassRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_Passport_RewardRed>()?.Invoke();
			});
		}
	}

	public void UpdateBattlePassRewardRed()
	{
		_isPassportRewardRed = false;
		PassportModel model = Singleton<DataModelManager>.Get().GetModel<PassportModel>();
		model.InitSeasonData();
		if (!model.IsPassportOpen())
		{
			return;
		}
		model.InitRewardData();
		if (model.PassportRewards == null)
		{
			return;
		}
		int level = model.Level;
		int advance = model.Advance;
		for (int i = 0; i < model.PassportRewards.Count; i++)
		{
			GameData_PassportReward gameData_PassportReward = model.PassportRewards.get_Item(i);
			if (gameData_PassportReward.Level <= level)
			{
				if (!model.CheckRewardIsGetted(gameData_PassportReward.Level, isAdvance: false))
				{
					_isPassportRewardRed = true;
					break;
				}
				if (advance > 0 && !model.CheckRewardIsGetted(gameData_PassportReward.Level, isAdvance: true))
				{
					_isPassportRewardRed = true;
					break;
				}
			}
		}
	}

	public void UpdateBattlePassTaskRed()
	{
		_passportTaskRedList.Clear();
		PassportModel model = Singleton<DataModelManager>.Get().GetModel<PassportModel>();
		model.InitSeasonData();
		if (!model.IsPassportOpen() || model.IsMaxLevel())
		{
			return;
		}
		model.InitTaskData();
		if (model.AllPassportTasks == null)
		{
			return;
		}
		for (int i = 0; i < model.AllPassportTasks.Count; i++)
		{
			GameData_PassportTask gameData_PassportTask = model.AllPassportTasks.get_Item(i);
			TaskData task = Singleton<TaskManager>.Get().GetTask(gameData_PassportTask.TaskId);
			if (task != null && task.Status == 10 && !_passportTaskRedList.Contains(gameData_PassportTask.Type))
			{
				_passportTaskRedList.Add(gameData_PassportTask.Type);
			}
		}
	}

	public bool CheckPassportRewardRed()
	{
		return _isPassportRewardRed;
	}

	public bool CheckPassportTaskRed(int type = -1)
	{
		if (type != -1)
		{
			return _passportTaskRedList.Contains(type);
		}
		return _passportTaskRedList.Count > 0;
	}

	public void InitBountyEventRed()
	{
		Singleton<DataModelManager>.Get().GetModel<BountyEventModel>()?.Proto_BountyEvent_Info(null);
	}

	public bool CheckBountyEventTimesRed()
	{
		BountyEventModel model = Singleton<DataModelManager>.Get().GetModel<BountyEventModel>();
		if (model == null)
		{
			return false;
		}
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.BountyEvent))
		{
			return false;
		}
		int bountyDailyChallengeTimes = model.GetBountyDailyChallengeTimes();
		int bountySuitChallengeTimes = model.GetBountySuitChallengeTimes();
		if (bountyDailyChallengeTimes <= 0)
		{
			return bountySuitChallengeTimes > 0;
		}
		return true;
	}

	public void InitRotationActivityRed()
	{
		Singleton<RotateActivityManager>.Get().InitRotateActivityData(() =>
		{
			UpdateRotationActivityRed();
			Singleton<SignalManager>.Get().Find<RedUpdate_RotationActivity_RewardCanGetRed>()?.Invoke();
		});
	}

	public void UpdateRotationActivityRed()
	{
		_rotationNormalRewardRed = false;
		_rotationHardRewardRed = false;
		List<GameData_Rotation> rotations = DataMisc.GetRotations(Singleton<RotateActivityManager>.Get().GetRotateActivityId());
		for (int i = 0; i < rotations.Count; i++)
		{
			List<GameData_RotationDungeon> rotationDungeons = DataMisc.GetRotationDungeons(rotations.get_Item(i).ID);
			for (int j = 0; j < rotationDungeons.Count; j++)
			{
				int iD = rotationDungeons.get_Item(j).ID;
				int score = Singleton<RotateActivityManager>.Get().GetScore(iD);
				if (score == 0)
				{
					continue;
				}
				List<GameData_RotationReward> rotationRewards = DataMisc.GetRotationRewards(iD);
				bool flag = false;
				for (int k = 0; k < rotationRewards.Count; k++)
				{
					if (!Singleton<RotateActivityManager>.Get().CheckRotationRewardGot(rotationRewards.get_Item(k).ID) && score >= rotationRewards.get_Item(k).Score)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					if (rotations.get_Item(i).Sort == 2)
					{
						_rotationHardRewardRed = true;
					}
					else
					{
						_rotationNormalRewardRed = true;
					}
					break;
				}
			}
		}
	}

	public bool CheckRotationActivityRed(int mode = -1)
	{
		switch (mode)
		{
		case 0:
			return _rotationNormalRewardRed;
		case 1:
			return _rotationHardRewardRed;
		default:
			if (!_rotationHardRewardRed)
			{
				return _rotationNormalRewardRed;
			}
			return true;
		}
	}

	public bool CheckActivityCharacterSupCoinRed()
	{
		bool result = false;
		List<CommonActivityData> allBossFightActivity = Singleton<ActivityCharacterManager>.Get().GetAllBossFightActivity();
		if (allBossFightActivity != null && allBossFightActivity.Count > 0)
		{
			for (int i = 0; i < allBossFightActivity.Count; i++)
			{
				CommonActivityData commonActivityData = allBossFightActivity.get_Item(i);
				if (commonActivityData != null && !commonActivityData.IsExpired)
				{
					CommonActivityData mainActivity = Singleton<ActivityCharacterManager>.Get().GetMainActivity(commonActivityData.csvData.ID);
					if (mainActivity != null && !mainActivity.IsExpired && mainActivity.csvData.subType == 1002 && Singleton<ActivityCharacterManager>.Get().GetActTicket(commonActivityData.csvData.ID).Item2 > 0)
					{
						result = true;
						break;
					}
				}
			}
		}
		return result;
	}

	public void UpdateActivityCharacterDailyTaskRed()
	{
		_activityCharacterDailyTaskRed = false;
		ActivityCharacterTaskSupModel model = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterTaskSupModel>();
		if (model == null || model.DailyActivity == null)
		{
			return;
		}
		if (model.DailyTaskList != null)
		{
			for (int i = 0; i < model.DailyTaskList.Count; i++)
			{
				if (model.DailyTaskList.get_Item(i).Status == 10)
				{
					_activityCharacterDailyTaskRed = true;
					break;
				}
			}
		}
		if (_activityCharacterDailyTaskRed)
		{
			return;
		}
		List<int> list = new List<int>();
		int score = model.Score;
		if (model.TaskScoreList != null)
		{
			for (int j = 0; j < model.TaskScoreList.Count; j++)
			{
				GameData_ActivityTaskScore gameData_ActivityTaskScore = model.TaskScoreList.get_Item(j);
				if (gameData_ActivityTaskScore.value <= score && (model.DailyGotList == null || !model.DailyGotList.Contains(gameData_ActivityTaskScore.ID)))
				{
					list.Add(gameData_ActivityTaskScore.ID);
				}
			}
		}
		if (list.Count > 0)
		{
			_activityCharacterDailyTaskRed = true;
		}
	}

	public void UpdateActivityCharacterAchievementRed()
	{
		_listActivityCharacterAchievementRed.Clear();
		ActivityCharacterTaskSupModel model = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterTaskSupModel>();
		if (model == null || model.DictAchievement == null)
		{
			return;
		}
		foreach (KeyValuePair<int, List<TaskData>> item in model.DictAchievement)
		{
			bool flag = false;
			int key = item.Key;
			GameData_TaskActivityEx gameData_TaskActivityEx = null;
			if (model.DictTaskActivity != null && model.Achievement != null && model.DictTaskActivity.ContainsKey(model.Achievement.csvData.ID))
			{
				List<GameData_TaskActivity> list = model.DictTaskActivity.get_Item(model.Achievement.csvData.ID);
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i) != null)
					{
						GameData_TaskActivityEx data = Singleton<DataHub>.Get().GetData<GameData_TaskActivityEx>(list.get_Item(i).ID);
						if (data != null && data.taskType == 1 && data.stage == key)
						{
							gameData_TaskActivityEx = data;
							break;
						}
					}
				}
			}
			if (gameData_TaskActivityEx == null || Misc.TimeStringDataTime(gameData_TaskActivityEx.startDate).Subtract(Misc.GetServerTime_dt()).TotalSeconds > 0.0)
			{
				continue;
			}
			if (item.Value != null)
			{
				List<TaskData> value = item.Value;
				for (int j = 0; j < value.Count; j++)
				{
					if (value.get_Item(j).Status == 10)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				GameData_TaskActivityEx gameData_TaskActivityEx2 = null;
				if (model.DictTaskActivity != null && model.Achievement != null && model.DictTaskActivity.ContainsKey(model.Achievement.csvData.ID))
				{
					List<GameData_TaskActivity> list2 = model.DictTaskActivity.get_Item(model.Achievement.csvData.ID);
					for (int k = 0; k < list2.Count; k++)
					{
						if (list2.get_Item(k) != null)
						{
							GameData_TaskActivityEx data2 = Singleton<DataHub>.Get().GetData<GameData_TaskActivityEx>(list2.get_Item(k).ID);
							if (data2 != null && data2.taskType == 1 && data2.stage == key)
							{
								gameData_TaskActivityEx2 = data2;
								break;
							}
						}
					}
				}
				if (gameData_TaskActivityEx2 != null && model.GetFinishState(gameData_TaskActivityEx2.ID) == 1)
				{
					flag = true;
				}
			}
			if (!flag && model.DictExtra != null && model.DictExtra.ContainsKey(key))
			{
				foreach (TaskData item2 in model.DictExtra.get_Item(key))
				{
					if (item2 != null && item2.Status == 10)
					{
						flag = true;
						break;
					}
				}
			}
			_listActivityCharacterAchievementRed.Add((key, flag));
		}
	}

	public bool CheckActivityCharacterDailyTaskRed()
	{
		return _activityCharacterDailyTaskRed;
	}

	public bool CheckActivityCharacterAchievementStageRed(int stage)
	{
		bool result = false;
		if (_listActivityCharacterAchievementRed != null)
		{
			for (int i = 0; i < _listActivityCharacterAchievementRed.Count; i++)
			{
				var (num, flag) = _listActivityCharacterAchievementRed.get_Item(i);
				if (num == stage)
				{
					result = flag;
					break;
				}
			}
		}
		return result;
	}

	public bool CheckActivityCharacterAchievementAllRed()
	{
		bool flag = false;
		if (_listActivityCharacterAchievementRed != null)
		{
			for (int i = 0; i < _listActivityCharacterAchievementRed.Count; i++)
			{
				flag = _listActivityCharacterAchievementRed.get_Item(i).Item2;
				if (flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	public bool CheckActivityDungeonSupRewardRed()
	{
		ActivityCharacterSupModel model = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterSupModel>();
		CommonActivityData dungeonActivity = Singleton<ActivityCharacterManager>.Get().GetDungeonActivity(model.ActivityId);
		if (dungeonActivity == null || !Singleton<ActivityCharacterManager>.Get().IsActivityProcessing(dungeonActivity.csvData.ID))
		{
			return false;
		}
		if (model.Chapter == null)
		{
			return false;
		}
		if (model.ChapterList == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < model.ChapterList.Count; i++)
		{
			if (model.Chapter.ID != model.ChapterList.get_Item(i).ID && model.Chapter.diff == model.ChapterList.get_Item(i).diff && CheckActivityChapterReward(model.ChapterList.get_Item(i).ID))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool CheckAllActivityDungeonSupRewardRed(int diff)
	{
		ActivityCharacterSupModel model = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterSupModel>();
		CommonActivityData dungeonActivity = Singleton<ActivityCharacterManager>.Get().GetDungeonActivity(model.ActivityId);
		if (dungeonActivity == null || !Singleton<ActivityCharacterManager>.Get().IsActivityProcessing(dungeonActivity.csvData.ID))
		{
			return false;
		}
		if (model.Chapter == null)
		{
			return false;
		}
		if (model.ChapterList == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < model.ChapterList.Count; i++)
		{
			if (model.ChapterList.get_Item(i).diff == diff && CheckActivityChapterReward(model.ChapterList.get_Item(i).ID))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private bool CheckActivityChapterReward(int chapterId)
	{
		bool result = false;
		Dictionary<int, List<int>> chapterReward = Singleton<DungeonDataManager>.Get().ChapterReward;
		GameData_DungeonChapterActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonChapterActivity>(chapterId);
		if (data != null)
		{
			List<int> list = new List<int>();
			string[] array = data.stageReward.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i].Split(";")[0], out var result2);
				if (result2 > 0)
				{
					list.Add(result2);
				}
			}
			int num = -1;
			int actChapterPassedCount = Singleton<DungeonDataManager>.Get().GetActChapterPassedCount(chapterId);
			for (int j = 0; j < list.Count; j++)
			{
				if (actChapterPassedCount >= list.get_Item(j))
				{
					num++;
				}
			}
			if (num > -1)
			{
				if (chapterReward.ContainsKey(chapterId) && chapterReward.get_Item(chapterId) != null)
				{
					for (int k = 0; k <= num; k++)
					{
						if (!chapterReward.get_Item(chapterId).Contains(k))
						{
							result = true;
							break;
						}
					}
				}
				else
				{
					result = true;
				}
			}
			if (!string.IsNullOrEmpty(data.finishRewardShow) && Singleton<DungeonDataManager>.Get().IsActChapterAllMainCompleted(chapterId))
			{
				if (chapterReward.ContainsKey(chapterId) && chapterReward.get_Item(chapterId) != null)
				{
					if (!chapterReward.get_Item(chapterId).Contains(-1))
					{
						result = true;
					}
				}
				else
				{
					result = true;
				}
			}
		}
		return result;
	}

	public bool CheckActivityCharacterCoinRed()
	{
		bool result = false;
		List<CommonActivityData> allBossFightActivity = Singleton<ActivityCharacterManager>.Get().GetAllBossFightActivity();
		if (allBossFightActivity != null && allBossFightActivity.Count > 0)
		{
			for (int i = 0; i < allBossFightActivity.Count; i++)
			{
				CommonActivityData commonActivityData = allBossFightActivity.get_Item(i);
				if (commonActivityData != null && !commonActivityData.IsExpired)
				{
					CommonActivityData mainActivity = Singleton<ActivityCharacterManager>.Get().GetMainActivity(commonActivityData.csvData.ID);
					if (mainActivity != null && !mainActivity.IsExpired && mainActivity.csvData.subType == 1001 && Singleton<ActivityCharacterManager>.Get().GetActTicket(commonActivityData.csvData.ID).Item2 > 0)
					{
						result = true;
						break;
					}
				}
			}
		}
		return result;
	}

	public void UpdateActivityCharacterTaskRed()
	{
		_activityCharacterTaskRed = false;
		ActivityCharacterTaskModel model = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterTaskModel>();
		if (model == null || model.TaskList == null)
		{
			return;
		}
		for (int i = 0; i < model.TaskList.Count; i++)
		{
			if (model.TaskList.get_Item(i).Status == 10)
			{
				_activityCharacterTaskRed = true;
				break;
			}
		}
	}

	public bool CheckActivityCharacterTaskRed()
	{
		return _activityCharacterTaskRed;
	}

	public bool CheckActivityDungeonRewardRed()
	{
		ActivityCharacterSupModel model = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterSupModel>();
		CommonActivityData dungeonActivity = Singleton<ActivityCharacterManager>.Get().GetDungeonActivity(model.ActivityId);
		if (dungeonActivity == null || !Singleton<ActivityCharacterManager>.Get().IsActivityProcessing(dungeonActivity.csvData.ID))
		{
			return false;
		}
		if (model.Chapter == null)
		{
			return false;
		}
		if (model.ChapterList == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < model.ChapterList.Count; i++)
		{
			if (model.Chapter.ID != model.ChapterList.get_Item(i).ID && model.Chapter.diff == model.ChapterList.get_Item(i).diff && CheckActivityChapterReward(model.ChapterList.get_Item(i).ID))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool CheckAllActivityDungeonRewardRed(int diff)
	{
		ActivityCharacterModel model = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterModel>();
		CommonActivityData dungeonActivity = Singleton<ActivityCharacterManager>.Get().GetDungeonActivity(model.ActivityId);
		if (dungeonActivity == null || !Singleton<ActivityCharacterManager>.Get().IsActivityProcessing(dungeonActivity.csvData.ID))
		{
			return false;
		}
		if (model.Chapter == null)
		{
			return false;
		}
		if (model.ChapterList == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < model.ChapterList.Count; i++)
		{
			if (model.ChapterList.get_Item(i).diff == diff && CheckActivityChapterReward(model.ChapterList.get_Item(i).ID))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void InitActivityCircuitData()
	{
		CommonActivityData activatedData = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetActivatedData(EnumActivitySubType.Circuit, refreshBeforeGet: true);
		if (activatedData != null && activatedData.csvData != null)
		{
			Singleton<ActivityManager>.Get().proto_ActivityCircuit_Info(activatedData.csvData.ID, () =>
			{
				UpdateCircuitActivityRewardRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_CircuitActivity_RewardCanGetRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Activity_RewardGet>()?.Invoke();
			});
		}
	}

	public void UpdateCircuitActivityRewardRed()
	{
		_hasCircuitActivityRewardRed = false;
		CommonActivityData activatedData = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetActivatedData(EnumActivitySubType.Circuit, refreshBeforeGet: true);
		if (activatedData == null || activatedData.csvData == null)
		{
			return;
		}
		int iD = activatedData.csvData.ID;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Circuit> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_Circuit gameData_Circuit = dataList.get_Item(i);
			int iD2 = gameData_Circuit.ID;
			if (gameData_Circuit.ActivityId != iD || Singleton<ActivityManager>.Get().CheckCircuitChapterRewardGot(iD2))
			{
				continue;
			}
			if (gameData_Circuit.Type == 0)
			{
				if (Singleton<ActivityManager>.Get().CheckCircuitChapterFinish(iD2))
				{
					_hasCircuitActivityRewardRed = true;
				}
			}
			else if (Singleton<ActivityManager>.Get().CheckCircuitChapterAllFinish(gameData_Circuit.ActivityId))
			{
				_hasCircuitActivityRewardRed = true;
			}
		}
	}

	public void UpdateCircuitActivityRed()
	{
		List<CommonActivityData> activatedDatas = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetActivatedDatas(EnumActivitySubType.Circuit);
		if (activatedDatas.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < activatedDatas.Count; i++)
		{
			int iD = activatedDatas.get_Item(i).csvData.ID;
			bool flag = CheckCircuitChapterRewardCanGet();
			if (!activatedDatas.get_Item(i).IsOpen)
			{
				flag = false;
			}
			if (!_dictActivityIdRed.ContainsKey(iD))
			{
				_dictActivityIdRed.Add(iD, flag);
			}
			else if (_dictActivityIdRed.get_Item(iD) != flag)
			{
				_dictActivityIdRed.set_Item(iD, flag);
				Singleton<SignalManager>.Get().Find<RedUpdate_Activity_RewardGet>()?.Invoke();
			}
		}
	}

	public bool CheckCircuitChapterRewardCanGet()
	{
		return _hasCircuitActivityRewardRed;
	}
}
