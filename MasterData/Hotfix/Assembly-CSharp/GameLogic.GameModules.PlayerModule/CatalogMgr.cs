using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class CatalogMgr : IDisposable
{
	private Buddy _curShowBuddy;

	private CompChapter _selectChapter;

	private CompActivityChapter _selectActChapter;

	private GameData_CatalogCG _selectCG;

	private GameData_Equip _selectEquip;

	private GameData_EquipSuitGroup _selectSuitGroup;

	private GameData_CatalogRoles _selectCatalogRole;

	public Buddy CurShowBuddy => _curShowBuddy;

	public CompChapter SelectChapter
	{
		get
		{
			return _selectChapter;
		}
		set
		{
			_selectChapter = value;
		}
	}

	public CompActivityChapter SelectActChapter
	{
		get
		{
			return _selectActChapter;
		}
		set
		{
			_selectActChapter = value;
		}
	}

	public GameData_CatalogCG SelectCG
	{
		get
		{
			return _selectCG;
		}
		set
		{
			_selectCG = value;
		}
	}

	public GameData_Equip SelectEquip
	{
		get
		{
			return _selectEquip;
		}
		set
		{
			_selectEquip = value;
		}
	}

	public GameData_EquipSuitGroup SelectSuitGroup
	{
		get
		{
			return _selectSuitGroup;
		}
		set
		{
			_selectSuitGroup = value;
		}
	}

	public GameData_CatalogRoles SelectCatalogRole
	{
		get
		{
			return _selectCatalogRole;
		}
		set
		{
			_selectCatalogRole = value;
		}
	}

	public void InitCatalogVirtureBuddy(int charId)
	{
		if (_curShowBuddy != null && _curShowBuddy.ID == charId)
		{
			SetCurShowBuddyLevelMin();
			return;
		}
		GameData_CharacterPlayer data = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(charId);
		if (data == null)
		{
			return;
		}
		_curShowBuddy = new Buddy(data, null);
		GameData_Character data2 = Singleton<DataHub>.Get().GetData<GameData_Character>(data.ID);
		ProtoData_characterInfo protoData_characterInfo = new ProtoData_characterInfo
		{
			id = data2.ID
		};
		ProtoData_characterInfoCharSkillData protoData_characterInfoCharSkillData = new ProtoData_characterInfoCharSkillData();
		protoData_characterInfo._skills = new ProtoData_characterInfoCharSkillData[1] { protoData_characterInfoCharSkillData };
		protoData_characterInfoCharSkillData.id = protoData_characterInfo.id;
		List<int> characterSkills = DataMisc.GetCharacterSkills(data2.ID);
		protoData_characterInfo.sel_skill = characterSkills.ToArray();
		protoData_characterInfo._skills = new ProtoData_characterInfoCharSkillData[protoData_characterInfo.sel_skill.Length];
		for (int i = 0; i < protoData_characterInfo.sel_skill.Length; i++)
		{
			protoData_characterInfo._skills[i] = new ProtoData_characterInfoCharSkillData
			{
				id = protoData_characterInfo.sel_skill[i]
			};
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ModelAvatar> dataList);
		for (int j = 0; j < dataList.Count; j++)
		{
			if (dataList.get_Item(j).charId == charId && dataList.get_Item(j).defaultModel == 1)
			{
				protoData_characterInfo.skin_id = dataList.get_Item(j).ID;
				break;
			}
		}
		if (protoData_characterInfo.skin_id == 0)
		{
			for (int k = 0; k < dataList.Count; k++)
			{
				if (dataList.get_Item(k).charId == data2.ID && dataList.get_Item(k).defaultModel == 1)
				{
					protoData_characterInfo.skin_id = dataList.get_Item(k).ID;
					break;
				}
			}
		}
		_curShowBuddy.Refresh(protoData_characterInfo);
		_curShowBuddy.IsVirtual = true;
		SetCurShowBuddyLevelMin();
	}

	public Buddy SetCurShowBuddyLevelMin()
	{
		CurShowBuddy.LevelBreak = 0;
		CurShowBuddy.Level = 1;
		CurShowBuddy.Archive.Refresh(0, 0, 0);
		Character bindChar = CurShowBuddy.BindChar;
		Dictionary<int, Skill> skillDict = bindChar.SkillSystem.SkillDict;
		List<GameData_Skill> buddySkillIDs = bindChar.SkillSystem.GetBuddySkillIDs();
		for (int i = 0; i < buddySkillIDs.Count; i++)
		{
			skillDict.TryGetValue(buddySkillIDs.get_Item(i).ID, out var value);
			value.SetRawLevel(1);
		}
		return CurShowBuddy;
	}

	public Buddy SetCurShowBuddyLevelMax()
	{
		CurShowBuddy.LevelBreak = DataMisc.GetBuddyLevelBreakMax(CurShowBuddy.ID);
		CurShowBuddy.Level = DataMisc.GetBuddyLvMax(CurShowBuddy.ID);
		CurShowBuddy.Archive.Refresh(0, 0, 0);
		return CurShowBuddy;
	}

	public List<CompChapter> GetChapterList()
	{
		List<CompChapter> list = new List<CompChapter>();
		List<GameData_DungeonChapter> mainChapterList = DataMisc.GetMainChapterList();
		if (mainChapterList == null)
		{
			return list;
		}
		for (int i = 0; i < mainChapterList.Count; i++)
		{
			if (mainChapterList.get_Item(i).diff == 0)
			{
				CompChapter item = new CompChapter(mainChapterList.get_Item(i));
				if (item.Valid())
				{
					list.Add(item);
				}
			}
		}
		list.Sort((CompChapter x, CompChapter y) => x.Chapter.chapterId - y.Chapter.chapterId);
		return list;
	}

	public List<CompActivityChapter> GetActChapterList()
	{
		List<CompActivityChapter> list = new List<CompActivityChapter>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonChapterActivity> dataList);
		if (dataList == null)
		{
			return list;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).diff == 0 && Singleton<ActivityCharacterManager>.Get().IsActivityExpired(dataList.get_Item(i).activityId))
			{
				CompActivityChapter item = new CompActivityChapter(dataList.get_Item(i));
				if (item.Valid())
				{
					list.Add(item);
				}
			}
		}
		list.Sort((CompActivityChapter x, CompActivityChapter y) => x.Chapter.chapterId - y.Chapter.chapterId);
		return list;
	}

	public List<GameData_DungeonDrama> RefreshDramaList(List<GameData_DungeonDrama> dramaList)
	{
		if (dramaList == null)
		{
			dramaList = new List<GameData_DungeonDrama>();
		}
		else
		{
			dramaList.Clear();
		}
		for (int i = 0; i < SelectChapter.DramaList.Count; i++)
		{
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(SelectChapter.DramaList.get_Item(i).ID);
			if (!string.IsNullOrEmpty(data.showStartDrama) || !string.IsNullOrEmpty(data.showEndDrama))
			{
				dramaList.Add(SelectChapter.DramaList.get_Item(i));
			}
		}
		return dramaList;
	}

	public List<GameData_DungeonDramaActivity> RefreshDramaList(List<GameData_DungeonDramaActivity> dramaList)
	{
		if (dramaList == null)
		{
			dramaList = new List<GameData_DungeonDramaActivity>();
		}
		else
		{
			dramaList.Clear();
		}
		for (int i = 0; i < SelectActChapter.DramaList.Count; i++)
		{
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(SelectActChapter.DramaList.get_Item(i).ID);
			if (!string.IsNullOrEmpty(data.showStartDrama) || !string.IsNullOrEmpty(data.showEndDrama))
			{
				dramaList.Add(SelectActChapter.DramaList.get_Item(i));
			}
		}
		return dramaList;
	}

	public List<GameData_DungeonDramaActivity> GetAllDungeonDramaActivityByActivityId(int in_activityId)
	{
		List<GameData_DungeonDramaActivity> list = new List<GameData_DungeonDramaActivity>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonDramaActivity> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) != null && dataList.get_Item(i).activityId == in_activityId)
			{
				GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dataList.get_Item(i).ID);
				if (!data.showStartDrama.IsNullOrEmpty() || !data.showEndDrama.IsNullOrEmpty())
				{
					list.Add(dataList.get_Item(i));
				}
			}
		}
		return list;
	}

	public List<GameData_CatalogCG> GetAllCGListByActivityId(int in_activityId)
	{
		List<GameData_CatalogCG> list = new List<GameData_CatalogCG>();
		List<GameData_DungeonDramaActivity> allDungeonDramaActivityByActivityId = GetAllDungeonDramaActivityByActivityId(in_activityId);
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CatalogCG> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_CatalogCG gameData_CatalogCG = dataList.get_Item(i);
			for (int j = 0; j < allDungeonDramaActivityByActivityId.Count; j++)
			{
				if (gameData_CatalogCG.dungeonId == allDungeonDramaActivityByActivityId.get_Item(j).ID)
				{
					list.Add(gameData_CatalogCG);
				}
			}
		}
		return list;
	}

	public List<GameData_CatalogCG> RefreshCGList(List<GameData_CatalogCG> catalogList)
	{
		if (catalogList == null)
		{
			catalogList = new List<GameData_CatalogCG>();
		}
		else
		{
			catalogList.Clear();
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CatalogCG> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_CatalogCG gameData_CatalogCG = dataList.get_Item(i);
			for (int j = 0; j < SelectChapter.DramaList.Count; j++)
			{
				if (gameData_CatalogCG.dungeonId == SelectChapter.DramaList.get_Item(j).ID)
				{
					catalogList.Add(gameData_CatalogCG);
					break;
				}
			}
		}
		return catalogList;
	}

	public List<GameData_CatalogCG> RefreshActCGList(List<GameData_CatalogCG> catalogList)
	{
		if (catalogList == null)
		{
			catalogList = new List<GameData_CatalogCG>();
		}
		else
		{
			catalogList.Clear();
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CatalogCG> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_CatalogCG gameData_CatalogCG = dataList.get_Item(i);
			for (int j = 0; j < SelectActChapter.DramaList.Count; j++)
			{
				if (gameData_CatalogCG.dungeonId == SelectActChapter.DramaList.get_Item(j).ID)
				{
					catalogList.Add(gameData_CatalogCG);
					break;
				}
			}
		}
		return catalogList;
	}

	public bool IsDungeonFinish(int dungeonId)
	{
		if (Singleton<DungeonDataManager>.Get().DungeonHistory.ContainsKey(dungeonId))
		{
			return true;
		}
		return false;
	}

	public void RequestEquipUnlockList(Action<int[]> callback)
	{
		string url = Proto_Equip__History.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Equip__History proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				callback?.Invoke(proto.DATA);
			}
			else
			{
				callback?.Invoke(new int[0]);
			}
		});
	}

	public List<GameData_CatalogRoles> GetCatalogRoles(int camp, int type, List<GameData_CatalogRoles> list)
	{
		if (list == null)
		{
			list = new List<GameData_CatalogRoles>();
		}
		else
		{
			list.Clear();
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CatalogRoles> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_CatalogRoles gameData_CatalogRoles = dataList.get_Item(i);
			if (gameData_CatalogRoles.camp == camp && gameData_CatalogRoles.type == type)
			{
				list.Add(gameData_CatalogRoles);
			}
		}
		list.Sort((GameData_CatalogRoles a, GameData_CatalogRoles b) =>
		{
			int num = ((!IsDungeonFinish(a.dungeon)) ? 1 : 0);
			int num2 = ((!IsDungeonFinish(b.dungeon)) ? 1 : 0);
			return (num != num2) ? num.CompareTo(num2) : a.ID.CompareTo(b.ID);
		});
		return list;
	}

	public void Dispose()
	{
	}
}
