using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class FakeDataCenter : Singleton<FakeDataCenter>
{
	private static readonly string tempSavePath;

	public long battleId { get; set; } = 1L;

	public bool isLocalBattle { get; set; } = true;

	public long playerId
	{
		get
		{
			if (GameDataCenter.PlayerData == null)
			{
				return 1L;
			}
			return GameDataCenter.PlayerData.pid;
		}
	}

	public string gameServerId
	{
		get
		{
			if (GameDataCenter.PlayerData == null)
			{
				return "0";
			}
			return GameDataCenter.PlayerData.gameServerId;
		}
	}

	public int levelCid { get; set; } = 101;

	public bool isLocalLevel { get; set; } = true;

	public CreateLevelPOD levelPOD { get; set; }

	public LevelSavePOD levelSavePOD { get; set; }

	public CreateBattlePOD CreateBattlePOD()
	{
		int[] heros = new int[3] { 101701, 100201, 100501 };
		int[] rMonsterTeam = new int[1] { 70501 };
		int[] pets = new int[4];
		int[] lvs = new int[4] { 100, 100, 10, 10 };
		int[] stars = new int[4] { 8, 8, 8, 8 };
		CfgBattleScene cfgBattleScene = TableCenter.battleScene.Get(11);
		return new CreateBattlePOD
		{
			battleType = BattleType.Fake,
			id = battleId++,
			randomSeed = 1,
			battleScene = cfgBattleScene.Id,
			hostPlayerId = playerId,
			isLocal = isLocalBattle,
			strikeTeam = BattleTeamId.Null,
			unsafe_redTeams = FakePlayerTeam(heros, pets, lvs, stars),
			unsafe_blueTeams = FakeMonsterTeam(rMonsterTeam, cfgBattleScene),
			unsafe_allPlayers = new List<long> { playerId },
			successId = 10,
			initAttrbute = true
		};
	}

	public CreateBattlePOD CreateLocalBattlePOD(int fakeBattleID)
	{
		CfgLocalBattle cfgLocalBattle = TableCenter.localBattle.Get(fakeBattleID);
		int[] rMonsterTeam = cfgLocalBattle.MonsterTeams.ToArray();
		int[] heros = cfgLocalBattle.Hero.ToArray();
		int[] pets = cfgLocalBattle.Pet.ToArray();
		int[] lvs = cfgLocalBattle.Lv.ToArray();
		int[] stars = new int[4];
		CfgBattleScene cfgBattleScene = TableCenter.battleScene.Get(cfgLocalBattle.BattleScene);
		return new CreateBattlePOD
		{
			battleType = BattleType.Fake,
			id = battleId++,
			randomSeed = 1,
			battleScene = cfgBattleScene.Id,
			hostPlayerId = playerId,
			isLocal = isLocalBattle,
			strikeTeam = (BattleTeamId)cfgLocalBattle.StrikeTeam,
			unsafe_redTeams = FakePlayerTeam(heros, pets, lvs, stars),
			unsafe_blueTeams = FakeMonsterTeam(rMonsterTeam, cfgBattleScene),
			unsafe_allPlayers = new List<long> { playerId },
			successId = cfgLocalBattle.BattleSuccID,
			initAttrbute = true
		};
	}

	private List<BattleTeamPOD> FakePlayerTeam(int[] heros, int[] pets, int[] lvs, int[] stars)
	{
		List<BattleUnitPOD> list = new List<BattleUnitPOD>();
		BattleTeamPOD battleTeamPOD = new BattleTeamPOD
		{
			teamIndex = 0,
			unsafe_units = list
		};
		int num = 4;
		for (int i = 0; i < heros.Length; i++)
		{
			if (heros[i] <= 0)
			{
				continue;
			}
			CfgHero cfgHero = TableCenter.hero.Get(heros[i]);
			List<int> list2 = new List<int>(cfgHero.AttType);
			List<int> list3 = new List<int>(cfgHero.AttValue);
			List<int> list4 = new List<int>(cfgHero.DefaultSkill);
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int j = 0; j < list4.Count; j++)
			{
				dictionary.Add(list4.get_Item(j), 1);
			}
			int[] array = new int[46];
			for (int k = 0; k < list2.Count; k++)
			{
				array[list2.get_Item(k)] = list3.get_Item(k);
			}
			if (stars != null && stars.Length > i && stars[i] >= 0)
			{
				CfgHeroStar cfg = TableCenter.heroStar.GetCfg(heros[i], stars[i]);
				if (cfg != null)
				{
					IReadOnlyList<int> skillIdMap = cfg.SkillIdMap;
					for (int l = 0; l < skillIdMap.Count - 1; l += 2)
					{
						int key = skillIdMap.get_Item(l);
						int value = skillIdMap.get_Item(l + 1);
						dictionary.Add(key, value);
					}
					for (int m = 0; m < cfg.AttTypes.Count; m++)
					{
						int num2 = cfg.AttTypes.get_Item(m);
						int num3 = cfg.AttValues.get_Item(m);
						float num4 = cfg.DeltaAttrValues.get_Item(m);
						array[num2] += num3;
						array[num2] += (int)Math.Round(num4 * (float)lvs[i]);
					}
				}
			}
			ref int reference = ref array[19];
			reference = reference;
			ref int reference2 = ref array[20];
			reference2 = reference2;
			ref int reference3 = ref array[18];
			reference3 = reference3;
			ref int reference4 = ref array[21];
			reference4 = reference4;
			array[3] = (int)Math.Floor((float)array[3] * (1f + (float)array[19] / 10000f));
			array[4] = (int)Math.Floor((float)array[4] * (1f + (float)array[20] / 10000f));
			array[2] = (int)Math.Floor((float)array[2] * (1f + (float)array[18] / 10000f));
			array[5] = (int)Math.Floor((float)array[5] * (1f + (float)array[21] / 10000f));
			List<int> unsafe_accessory = new List<int>();
			BattleUnitPOD battleUnitPOD = new BattleUnitPOD
			{
				configID = heros[i],
				pid = playerId,
				skinID = 0,
				attrs = array,
				unsafe_initBuff = new List<int>(),
				unsafe_skills = dictionary,
				formationIndex = i,
				level = lvs[i],
				unitType = 0,
				radius = cfgHero.Radius,
				ai = cfgHero.AI,
				pet = pets.Get(i),
				unsafe_accessory = unsafe_accessory
			};
			if (i < num)
			{
				list.Add(battleUnitPOD);
			}
			else
			{
				battleTeamPOD.substitute = battleUnitPOD;
			}
		}
		return new List<BattleTeamPOD> { battleTeamPOD };
	}

	private List<BattleTeamPOD> FakeMonsterTeam(int[] rMonsterTeam, CfgBattleScene rSceneConfig)
	{
		List<BattleTeamPOD> list = new List<BattleTeamPOD>();
		for (int i = 0; i < rMonsterTeam.Length; i++)
		{
			BattleTeamPOD item = UnitFactory.CreateMonsterTeamPOD(rMonsterTeam[i]);
			list.Add(item);
		}
		return list;
	}

	static FakeDataCenter()
	{
		tempSavePath = Application.dataPath + "/ToolApp/Script/Editor/LevelMapEditor/Config/TempLvSave.json";
	}

	private FakeDataCenter()
	{
		levelPOD = CreateLevelPOD();
		if (File.Exists(tempSavePath))
		{
			string json = File.ReadAllText(tempSavePath);
			levelSavePOD = JsonHelper.DeserializeJson<LevelSavePOD>(json);
		}
		else
		{
			levelSavePOD = CreateLevelSavePOD();
		}
	}

	private CreateLevelPOD CreateLevelPOD()
	{
		return new CreateLevelPOD
		{
			id = 1L,
			cid = levelCid,
			randomSeed = DateTime.Now.Millisecond / 1000,
			isLocal = isLocalLevel,
			hostPlayerId = playerId
		};
	}

	public LogicPlayerPOD CreateLogicPlayerPOD()
	{
		LogicPlayerPOD logicPlayerPOD = new LogicPlayerPOD();
		logicPlayerPOD.pid = playerId;
		logicPlayerPOD.gameServerId = gameServerId;
		logicPlayerPOD.name = "Genius boy";
		logicPlayerPOD.level = 1;
		logicPlayerPOD.exp = 0;
		logicPlayerPOD.avatar = 1;
		logicPlayerPOD.avatarFrame = 1;
		logicPlayerPOD.unsafe_heroes = CreateHeros();
		logicPlayerPOD.formation = new FormationPOD();
		logicPlayerPOD.formation.formId = 1;
		logicPlayerPOD.formation.formName = "编队1";
		logicPlayerPOD.formation.captainHeroCid = 100201;
		logicPlayerPOD.formation.heroes.set_Item(1, new FormationHeroPOD
		{
			id = 1L,
			cid = 100201
		});
		logicPlayerPOD.formation.heroes.set_Item(2, new FormationHeroPOD
		{
			id = 2L,
			cid = 100301
		});
		logicPlayerPOD.unsafe_functionTypeList = new List<int>();
		logicPlayerPOD.unsafe_playerParams = new Dictionary<int, int>();
		logicPlayerPOD.enterLevelPOD = new GameEnterLevelPOD
		{
			levelCid = levelCid,
			levelId = 1L,
			regionCid = TableCenter.level.Get(levelCid).Regions.get_Item(0),
			portalId = 0,
			pos = new Vector3POD(0f, 0f, 0f)
		};
		return logicPlayerPOD;
	}

	private List<HeroPOD> CreateHeros()
	{
		return new List<HeroPOD>
		{
			CreateHero(1, 100201, 1, 0, 0),
			CreateHero(2, 100301, 1, 0, 0)
		};
	}

	private HeroPOD CreateHero(int id, int cid, int level, int x, int y)
	{
		CfgHero cfgHero = TableCenter.hero.Get(cid);
		List<int> list = new List<int>(cfgHero.AttType);
		List<int> list2 = new List<int>(cfgHero.AttValue);
		int[] array = new int[TableCenter.attribute.DataList.Count + 1];
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in cfgHero.DefaultSkill)
		{
			dictionary.set_Item(item, 1);
		}
		for (int i = 0; i < list.Count; i++)
		{
			array[list.get_Item(i)] = list2.get_Item(i);
		}
		return new HeroPOD
		{
			id = id,
			cid = cid,
			awakenLevel = 0,
			level = level,
			exp = 0,
			skinCid = cfgHero.DefaultSkin,
			star = 1,
			attrs = array,
			unsafe_skills = dictionary
		};
	}

	private LevelSavePOD CreateLevelSavePOD()
	{
		return new LevelSavePOD();
	}
}
