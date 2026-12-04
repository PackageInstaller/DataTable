using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LogicPlayer
{
	public ISession session;

	public HashSet<int> givenUpQuests = new HashSet<int>();

	public List<int> trackQuestCids;

	public readonly LogicPlayData playData = new LogicPlayData();

	public LevelPlayer levelPlayer;

	public BattlePlayer battlePlayer;

	public long id { get; set; }

	public string gameServerId { get; set; }

	public int registerTime { get; set; }

	public bool isOnline { get; set; }

	public string token { get; set; }

	public string name { get; private set; }

	public int level { get; private set; }

	public int exp { get; private set; }

	public int avatar { get; private set; }

	public int avatarFrame { get; private set; }

	public Dictionary<int, int> playerParams { get; private set; }

	public Dictionary<long, LogicItemData> items { get; private set; }

	public Dictionary<int, int> basicItems { get; private set; }

	public Dictionary<int, long> itemCdInfo { get; private set; }

	public Dictionary<int, int> itemDebts { get; private set; }

	public long quickBarItemId { get; set; }

	public LogicItemData quickBarItem { get; set; }

	public HashSet<int> triggeringParts { get; } = new HashSet<int>(4);

	public Dictionary<int, LogicQuestData> currentQuests { get; private set; } = new Dictionary<int, LogicQuestData>();

	public Dictionary<int, int> committedQuests { get; private set; }

	public Dictionary<int, LogicHeroData> heroes { get; private set; }

	public LogicFormationData formation { get; private set; }

	public long leaderHeroId => formation.leaderHeroId;

	public int mainCityHour { get; private set; }

	public Dictionary<long, LogicPetData> pets { get; private set; }

	public List<int> functionTypeList { get; private set; }

	private LogicPlayer()
	{
	}

	public LogicPlayer(LogicPlayerPOD playerPOD)
	{
		id = playerPOD.pid;
		gameServerId = playerPOD.gameServerId;
		registerTime = playerPOD.registerTime;
		name = playerPOD.name;
		level = playerPOD.level;
		exp = playerPOD.exp;
		avatar = playerPOD.avatar;
		avatarFrame = playerPOD.avatarFrame;
		playerParams = playerPOD.playerParams;
		items = new Dictionary<long, LogicItemData>(playerPOD.items.Count);
		for (int i = 0; i < playerPOD.items.Count; i++)
		{
			LogicItemData logicItemData = new LogicItemData(playerPOD.items.get_Item(i));
			items.Add(logicItemData.id, logicItemData);
		}
		basicItems = playerPOD.basicItems;
		itemDebts = playerPOD.itemDebts;
		itemCdInfo = playerPOD.itemCdInfo;
		quickBarItemId = playerPOD.quickBarItemId;
		quickBarItem = items.GetValueOrDefault(quickBarItemId);
		if (quickBarItem != null)
		{
			triggeringParts.AddRange(quickBarItem.portableData.parts);
		}
		committedQuests = playerPOD.committedQuests;
		givenUpQuests.AddRange(playerPOD.givenUpQuests);
		foreach (QuestPOD currentQuest in playerPOD.currentQuests)
		{
			currentQuests.set_Item(currentQuest.cid, LogicQuestData.CreateFromPOD(currentQuest));
		}
		trackQuestCids = playerPOD.trackQuestCids;
		heroes = new Dictionary<int, LogicHeroData>();
		foreach (HeroPOD hero in playerPOD.heroes)
		{
			LogicHeroData logicHeroData = new LogicHeroData(hero);
			heroes.set_Item(logicHeroData.cid, logicHeroData);
		}
		formation = ((playerPOD.formation != null) ? new LogicFormationData(playerPOD.formation) : new LogicFormationData());
		UpdateFormationCache();
		pets = new Dictionary<long, LogicPetData>(playerPOD.pets.Count);
		foreach (PetPOD pet in playerPOD.pets)
		{
			pets.set_Item(pet.id, new LogicPetData(pet));
		}
		functionTypeList = playerPOD.functionTypeList;
		mainCityHour = playerPOD.mainCityHour;
	}

	public void UpdatePlayerData(UpdatePlayerInfoPOD playerUpdates)
	{
		switch (playerUpdates.key)
		{
		case PlayerInfoKey.Name:
			name = playerUpdates.stringValue;
			break;
		case PlayerInfoKey.Level:
			level = playerUpdates.intValue;
			break;
		case PlayerInfoKey.Exp:
			exp = playerUpdates.intValue;
			break;
		case PlayerInfoKey.Avatar:
			avatar = playerUpdates.intValue;
			break;
		case PlayerInfoKey.AvatarFrame:
			avatarFrame = playerUpdates.intValue;
			break;
		case PlayerInfoKey.PayPoint:
			break;
		}
	}

	public int GetPlayerParams(int id)
	{
		if (playerParams.TryGetValue(id, out var value))
		{
			return value;
		}
		if (TableCenter.playerParam.Get(id) != null)
		{
			return TableCenter.playerParam.Get(id).Value;
		}
		return 0;
	}

	public void UpdateFormationCache()
	{
		foreach (LevelFormationHeroData value in formation.heroes.Values)
		{
			if (value.cid > 0 && value.cid == formation.leaderHeroCid)
			{
				formation.leaderHeroId = value.id;
			}
			if (value.id > 0)
			{
				value.heroData = FindHeroDataById(value.id);
			}
			else
			{
				value.heroData = null;
			}
		}
	}

	public LogicHeroData FindHeroDataById(long id, bool onlyOwned = false)
	{
		if (id <= 0)
		{
			return null;
		}
		foreach (LogicHeroData value in heroes.Values)
		{
			if (value.id == id)
			{
				return value;
			}
		}
		return null;
	}

	public void GetProcessingQuestInChildren(List<(int, CfgQuest)> result)
	{
		QuestShareUtil.GetProcessingQuestInChildren(trackQuestCids, result, GetQuestStatus);
	}

	public QuestStatusAll GetQuestStatus(int cid)
	{
		if (currentQuests.TryGetValue(cid, out var value))
		{
			return (QuestStatusAll)value.status;
		}
		if (committedQuests.ContainsKey(cid))
		{
			return QuestStatusAll.Committed;
		}
		if (givenUpQuests.Contains(cid))
		{
			return QuestStatusAll.GivenUp;
		}
		return QuestStatusAll.NotYetAccepted;
	}
}
