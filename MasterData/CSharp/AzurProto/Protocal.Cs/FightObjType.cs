using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FightObjType
{
	[ProtoEnum(Name = "FO_None")]
	FONone = 0,
	[ProtoEnum(Name = "FO_Hero")]
	FOHero = 1,
	[ProtoEnum(Name = "FO_Pet")]
	FOPet = 2,
	[ProtoEnum(Name = "FO_Monster")]
	FOMonster = 3,
	[ProtoEnum(Name = "FO_Task_Monster")]
	FOTaskMonster = 4,
	[ProtoEnum(Name = "FO_Trial_Hero")]
	FOTrialHero = 5,
	[ProtoEnum(Name = "FO_Puzzle_Obj")]
	FOPuzzleObj = 6,
	[ProtoEnum(Name = "FO_Puzzle_Monster")]
	FOPuzzleMonster = 7,
	[ProtoEnum(Name = "FO_Tranform")]
	FOTranform = 8,
	[ProtoEnum(Name = "FO_Trial_Pet")]
	FOTrialPet = 9,
	[ProtoEnum(Name = "FO_Transform_Pet")]
	FOTransformPet = 14,
	[ProtoEnum(Name = "FO_KiboDuel_Trial_Pet")]
	FOKiboDuelTrialPet = 15,
	[ProtoEnum(Name = "FO_Bullet")]
	FOBullet = 16,
	[ProtoEnum(Name = "FO_Summoner")]
	FOSummoner = 17,
	[ProtoEnum(Name = "FO_Rogue_Hero")]
	FORogueHero = 18,
	[ProtoEnum(Name = "FO_Rogue_Pet")]
	FORoguePet = 19,
	[ProtoEnum(Name = "FO_KiboDuel_Pet")]
	FOKiboDuelPet = 20,
	[ProtoEnum(Name = "FO_KiboDuel_Tower")]
	FOKiboDuelTower = 21,
	[ProtoEnum(Name = "FO_KiboDuel_ThisClam")]
	FOKiboDuelThisClam = 22,
	[ProtoEnum(Name = "FO_Bot_Hero")]
	FOBotHero = 23,
	[ProtoEnum(Name = "FO_Player")]
	FOPlayer = 24,
	[ProtoEnum(Name = "FO_MobMonster")]
	FOMobMonster = 25,
	[ProtoEnum(Name = "FO_MapItem")]
	FOMapItem = 26,
	[ProtoEnum(Name = "FO_Copy_Hero")]
	FOCopyHero = 27,
	[ProtoEnum(Name = "FO_Party_KiboCard")]
	FOPartyKiboCard = 28,
	[ProtoEnum(Name = "FO_Dungeon_Item")]
	FODungeonItem = 29,
	[ProtoEnum(Name = "FO_Abyss_Hero")]
	FOAbyssHero = 30,
	[ProtoEnum(Name = "FO_Abyss_Pet")]
	FOAbyssPet = 31,
	[ProtoEnum(Name = "FO_Vehicle")]
	FOVehicle = 32
}
