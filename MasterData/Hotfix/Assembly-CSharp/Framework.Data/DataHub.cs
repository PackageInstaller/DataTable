using System;
using System.Collections.Generic;
using GameLogic.Data;
using UnityEngine;

namespace Framework.Data;

public class DataHub : IDisposable
{
	private Dictionary<Type, DataManager> _dataMgrDict = new Dictionary<Type, DataManager>();

	private DataHub()
	{
	}

	public void Dispose()
	{
		_dataMgrDict.Clear();
	}

	public void PreLoadAll()
	{
		_ = Time.realtimeSinceStartup;
		Load<GameData_CharacterPlayer>();
		Load<GameData_BtParameter>();
		Load<GameData_Buff>();
		Load<GameData_Bullet>();
		Load<GameData_Character>();
		Load<GameData_CharacterLevel>();
		Load<GameData_GlobalConfCommon>();
		Load<GameData_HitAction>();
		Load<GameData_Item>();
		Load<GameData_ItemExchange>();
		Load<GameData_Dungeon>();
		Load<GameData_Model>();
		Load<GameData_ModelAvatar>();
		Load<GameData_ModelImage>();
		Load<GameData_Skill>();
		Load<GameData_SkillLevel>();
		Load<GameData_SkillAction>();
		Load<GameData_SkillAux>();
		Load<GameData_Task>();
		Load<GameData_World>();
		Load<GameData_EquipSuit>();
		Load<GameData_EquipEntry>();
		Load<GameData_EquipSuitGroup>();
		Load<GameData_EquipSuitLevel>();
		Load<GameData_EquipSuitMain>();
		Load<GameData_Tutorial>();
		Load<GameData_ItemEffect>();
		Load<GameData_DungeonStar>();
		Load<GameData_GamePlayer>();
		Load<GameData_CharacterAwaken>();
		Load<GameData_Equip>();
		Load<GameData_EquipLevel>();
		Load<GameData_EquipAwake>();
		Load<GameData_EquipLevelBreak>();
		Load<GameData_TaskType>();
		Load<GameData_SkillTutorial>();
		Load<GameData_EasyBuy>();
		Load<GameData_CharacterInput>();
		Load<GameData_CharacterLevelBreak>();
		Load<GameData_ScenarioIntro>();
		Load<GameData_BuffGroup>();
		Load<GameData_ShowGirl>();
		Load<GameData_CombatRank>();
		Load<GameData_ScenarioGame>();
		Load<GameData_QuickDialog>();
		Load<GameData_DungeonDrama>();
		Load<GameData_DungeonGeneral>();
		Load<GameData_Portrait>();
		Load<GameData_Talent>();
		Load<GameData_BulletMech>();
		Load<GameData_LeisureGameKlotski>();
		Load<GameData_GachaDetail>();
		Load<GameData_GachaItem>();
		Load<GameData_GachaPool>();
		Load<GameData_GachaRule>();
		Load<GameData_BattleTarget>();
		Load<GameData_TutorialStep>();
		Load<GameData_CharacterVoice>();
		Load<GameData_CharacterArchive>();
		Load<GameData_CharacterArchiveLevel>();
		Load<GameData_CharacterEvaluate>();
		Load<GameData_CharacterGift>();
		Load<GameData_Tower>();
		Load<GameData_TowerFloor>();
		Load<GameData_TowerReward>();
		Load<GameData_PhoneMode>();
		Load<GameData_PhoneModeContent>();
		Load<GameData_SoftGuide>();
		Load<GameData_TaskDaysDetail>();
		Load<GameData_TaskDaysMain>();
		Load<GameData_DailySign>();
		Load<GameData_Book>();
		Load<GameData_AttributeDetails>();
		Load<GameData_AttributeDescription>();
		Load<GameData_Reaction>();
		Load<GameData_ItemCombine>();
		Load<GameData_GuideBook>();
		Load<GameData_Activity>();
		Load<GameData_SignNewPlayer>();
		Load<GameData_TaskNewPlayer>();
		Load<GameData_Guide>();
		Load<GameData_DungeonChapter>();
		Load<GameData_Rogue>();
		Load<GameData_RogueSupply>();
		Load<GameData_RoguePlugin>();
		Load<GameData_RogueTalent>();
		Load<GameData_RogueEventEnum>();
		Load<GameData_RogueTemplate>();
		Load<GameData_RogueEvent>();
		Load<GameData_RogueOptionalEvent>();
		Load<GameData_RogueFightEvent>();
		Load<GameData_RoguePluginSuit>();
		Load<GameData_DungeonEnemy>();
		Load<GameData_RogueEffect>();
		Load<GameData_RogueBonus>();
		Load<GameData_Dispatch>();
		Load<GameData_DispatchArea>();
		Load<GameData_DispatchCondition>();
		Load<GameData_DispatchMake>();
		Load<GameData_DispatchSeat>();
		Load<GameData_SkillUnlock>();
		Load<GameData_NameInfo>();
		Load<GameData_CharacterSMS>();
		Load<GameData_CharacterSMSSender>();
		Load<GameData_AbyssStage>();
		Load<GameData_AbyssSeason>();
		Load<GameData_AbyssRank>();
		Load<GameData_AbyssRankReward>();
		Load<GameData_AbyssReward>();
	}

	public DataManager GetDataManager<T>() where T : class, DataBase
	{
		return Load<T>();
	}

	public void Reload<T>() where T : class, DataBase
	{
		DataManager value = null;
		if (_dataMgrDict.TryGetValue(typeof(T), out value))
		{
			value.Reload();
		}
		else
		{
			Load<T>();
		}
	}

	public T GetData<T>(int id, bool checkLegal = true) where T : class, DataBase
	{
		T val = Load<T>()?.GetData(id) as T;
		_ = (val == null && id > 0) & checkLegal;
		return val;
	}

	public T FindData<T>(Predicate<T> match) where T : class, DataBase
	{
		GetDataList(out List<T> dataList);
		if (dataList == null || dataList.Count == 0)
		{
			return null;
		}
		return dataList.Find(match);
	}

	public WeakData<T> GetWeakData<T>(int id) where T : class, DataBase
	{
		return (WeakData<T>)GetData<T>(id);
	}

	public void GetDataList<T>(out List<T> dataList) where T : class, DataBase
	{
		dataList = null;
		DataManager dataManager = Load<T>();
		if (dataManager != null)
		{
			dataManager.GetDataList(out var dataList2);
			dataList = dataList2 as List<T>;
		}
	}

	public void GetKeyList<T>(out List<int> keyList) where T : class, DataBase
	{
		keyList = null;
		Load<T>()?.GetKeyList(out keyList);
	}

	public int GetDataCount<T>() where T : class, DataBase
	{
		return Load<T>()?.GetDataCount() ?? 0;
	}

	public void ReloadAll()
	{
		foreach (KeyValuePair<Type, DataManager> item in _dataMgrDict)
		{
			item.Value.Reload();
		}
	}

	private DataManager Load<T>() where T : class, DataBase
	{
		DataManager value = null;
		if (!_dataMgrDict.TryGetValue(typeof(T), out value))
		{
			value = new DataManagerGeneric<T>();
			Type typeFromHandle = typeof(T);
			value.Load("Bytes/" + typeFromHandle.Name);
			_dataMgrDict.Add(typeFromHandle, value);
		}
		return value;
	}
}
