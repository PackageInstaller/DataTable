using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetTable : TDBaseTable<TDPetTable, TDPet, int>
{
	public enum EPetIconResourceType
	{
		PetIcon
	}

	private Dictionary<int, List<int>> m_IconographyDropToPetIds;

	protected override string tableName => "pet";

	protected override string fingerprint => "ffb1e04d9534e19b0f25f18d57c44ca3";

	public static int GetPetAudio(int petId)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petId);
		if (data.petAudio == 0)
		{
			return data.id;
		}
		return data.petAudio;
	}

	public static void CopyPetIdsByIconographyDrop(int itemId, List<int> result)
	{
		result.Clear();
		if (itemId <= 0)
		{
			return;
		}
		TDBaseTable<TDPetTable, TDPet, int>.GetInstance().EnsureIconographyDropIndex();
		if (TDBaseTable<TDPetTable, TDPet, int>.GetInstance().m_IconographyDropToPetIds.TryGetValue(itemId, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				result.Add(value.get_Item(i));
			}
		}
	}

	private void EnsureIconographyDropIndex()
	{
		if (m_IconographyDropToPetIds != null)
		{
			return;
		}
		EnsureDataParsed();
		m_IconographyDropToPetIds = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, TDPet> item in TDBaseTable<TDPetTable, TDPet, int>.GetInstance())
		{
			List<int> iconographyDrop = item.Value.iconographyDrop;
			if (iconographyDrop == null)
			{
				continue;
			}
			int id = item.Value.id;
			for (int i = 0; i < iconographyDrop.Count; i++)
			{
				int num = iconographyDrop.get_Item(i);
				if (num > 0)
				{
					if (!m_IconographyDropToPetIds.TryGetValue(num, out var value))
					{
						value = new List<int>();
						m_IconographyDropToPetIds.Add(num, value);
					}
					if (!value.Contains(id))
					{
						value.Add(id);
					}
				}
			}
		}
		foreach (KeyValuePair<int, List<int>> iconographyDropToPetId in m_IconographyDropToPetIds)
		{
			iconographyDropToPetId.Value.Sort();
		}
	}

	protected override void ClearExtend()
	{
		m_IconographyDropToPetIds = null;
	}

	protected override TDPet OnGenData(TDPet data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(117)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "unitId", 2 },
			{ "element", 3 },
			{ "egg", 4 },
			{ "petrare", 5 },
			{ "specialDna", 6 },
			{ "petTalentDna", 7 },
			{ "race", 8 },
			{ "petStage", 9 },
			{ "isRename", 10 },
			{ "isRelease", 11 },
			{ "isSpecial", 12 },
			{ "battleTag", 13 },
			{ "size", 14 },
			{ "desc", 15 },
			{ "unitRotationType", 16 },
			{ "houseType", 17 },
			{ "bodyType", 18 },
			{ "unitPositionGet", 19 },
			{ "unitRotationGet", 20 },
			{ "unitScale", 21 },
			{ "unitPosition", 22 },
			{ "unitCameraPosition", 23 },
			{ "starsoulId", 24 },
			{ "starsoulItem", 25 },
			{ "starsoulCamPosition", 26 },
			{ "starsoulCamRotation", 27 },
			{ "petIcon", 28 },
			{ "petPixelIcon", 29 },
			{ "petPixelPosition", 30 },
			{ "kiboBoxCardIcon", 31 },
			{ "kiboBoxCardIconSp", 32 },
			{ "kiboCardIcon", 33 },
			{ "kiboCardIconSp", 34 },
			{ "kiboMultiTeamHubCardIcon", 35 },
			{ "kiboMultiTeamHubCardFv", 36 },
			{ "kiboMultiTeamHubCardBg", 37 },
			{ "petTalkIcon", 38 },
			{ "nameSp", 39 },
			{ "petTalkIconSp", 40 },
			{ "petIconSp", 41 },
			{ "petPixelIconSp", 42 },
			{ "petPixelPositionSp", 43 },
			{ "gradeScoreSp", 44 },
			{ "petSpecial", 45 },
			{ "petSpecialWeight", 46 },
			{ "petColorParam", 47 },
			{ "petColorName", 48 },
			{ "attrRecommend", 49 },
			{ "gradeScore", 50 },
			{ "IsCatch", 51 },
			{ "catchHP", 52 },
			{ "catchModulus", 53 },
			{ "catchRadianModulus", 54 },
			{ "growthAttribute", 55 },
			{ "baseAttribute", 56 },
			{ "dna", 57 },
			{ "dnaRecommend", 58 },
			{ "isMutation", 59 },
			{ "isBattle", 60 },
			{ "petStayType", 61 },
			{ "stayTime", 62 },
			{ "behaviorType", 63 },
			{ "signatureSkillList", 64 },
			{ "blinkSkillList", 65 },
			{ "skillListCount", 66 },
			{ "skillList", 67 },
			{ "rPropertyskillCount", 68 },
			{ "rPropertyskillList", 69 },
			{ "fPropertyskillList", 70 },
			{ "breakSkillList", 71 },
			{ "fixedSkillList", 72 },
			{ "mountSkill", 73 },
			{ "skillBytesPath", 74 },
			{ "propertyId", 75 },
			{ "collisionType", 76 },
			{ "kiboDuelTag", 77 },
			{ "kiboSkillList", 78 },
			{ "bPropertyskillList", 79 },
			{ "kiboBPropertyskillList", 80 },
			{ "aimRange", 81 },
			{ "kiboArenaBaseTemplateID", 82 },
			{ "cf", 83 },
			{ "kiboSetTime", 84 },
			{ "kiboType", 85 },
			{ "kiboAutoCastSkill", 86 },
			{ "kiboBaseAttribute", 87 },
			{ "feature", 88 },
			{ "petlongIcon", 89 },
			{ "puzzleType", 90 },
			{ "petPuzzleIcon", 91 },
			{ "speciesId", 92 },
			{ "worldProperty", 93 },
			{ "moveType", 94 },
			{ "defaultMoveType", 95 },
			{ "iconographyNum", 96 },
			{ "iconographyNumSuffix", 97 },
			{ "iconographyshow", 98 },
			{ "iconographyTaskId", 99 },
			{ "iconographyUnitPosition", 100 },
			{ "iconographyDrop", 101 },
			{ "iconographyMapPos", 102 },
			{ "kiboDnaList", 103 },
			{ "noShadow", 104 },
			{ "petDailyRefreshProb", 105 },
			{ "petOnceRefreshProb", 106 },
			{ "petNestProb", 107 },
			{ "petFoundleEffect", 108 },
			{ "iconographyreportreward", 109 },
			{ "iconographyreporttimes", 110 },
			{ "iconographyreportnormalreward", 111 },
			{ "showPetSceneOffset", 112 },
			{ "showPetUIOffset", 113 },
			{ "petAudio", 114 },
			{ "petskin", 115 },
			{ "exploreNotice", 116 }
		};
	}
}
