using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCharVoiceWordsSystemTable : TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>
{
	protected override string tableName => "char_voice_words_system";

	protected override string fingerprint => "1ecd53ba0c7a10174230c5c6d5717c95";

	protected override void ClearExtend()
	{
	}

	protected override TDCharVoiceWordsSystem OnGenData(TDCharVoiceWordsSystem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(53)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "EnterInterface_01", 2 },
			{ "EnterInterface_02", 3 },
			{ "EnterInterface_03", 4 },
			{ "Introduce", 5 },
			{ "AboutSelf_01", 6 },
			{ "AboutSelf_02", 7 },
			{ "AboutPlayer_01", 8 },
			{ "AboutPlayer_02", 9 },
			{ "AboutPet_01", 10 },
			{ "AboutPet_02", 11 },
			{ "AboutWorld_01", 12 },
			{ "AboutWorld_02", 13 },
			{ "Information", 14 },
			{ "Forming", 15 },
			{ "Obtain", 16 },
			{ "Shown", 17 },
			{ "MaterialChoose", 18 },
			{ "LevelBreak", 19 },
			{ "SameUnitBreak", 20 },
			{ "Talent", 21 },
			{ "ChangeKibo", 22 },
			{ "ChangeEquip", 23 },
			{ "ChangeClothing", 24 },
			{ "ChangeWeapon", 25 },
			{ "IdleGift", 26 },
			{ "PresentFavorite", 27 },
			{ "PresentNormal", 28 },
			{ "CheckIn", 29 },
			{ "Relationship_01", 30 },
			{ "Relationship_02", 31 },
			{ "Relationship_03", 32 },
			{ "Relationship_04", 33 },
			{ "Relationship_05", 34 },
			{ "WishFurniture", 35 },
			{ "Birthday", 36 },
			{ "BirthdayThoughts", 37 },
			{ "FishingThrow", 38 },
			{ "FishingHold_01", 39 },
			{ "FishingHold_02", 40 },
			{ "FishingHold_03", 41 },
			{ "FishingHold_04", 42 },
			{ "FishingWin", 43 },
			{ "FishingFail", 44 },
			{ "Idle1", 45 },
			{ "Idle2", 46 },
			{ "IdleFavorAbility_01", 47 },
			{ "IdleFavorAbility_02", 48 },
			{ "IdleFavorAbility_03", 49 },
			{ "IdleFavorAbility_04", 50 },
			{ "IdleFavorAbility_05", 51 },
			{ "Idle3", 52 }
		};
	}
}
