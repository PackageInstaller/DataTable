using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDPet
{
	private List<string> m_petIconSp;

	public int rowOffset;

	public int id => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pet", TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 1));

	public int unitId => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 2);

	public List<int> element => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 3));

	public int egg => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 4);

	public int petrare => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 5);

	public List<int> specialDna => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> petTalentDna => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 7));

	public List<int> race => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 8));

	public int petStage => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 9);

	public bool isRename => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetBool(rowOffset, 10);

	public bool isRelease => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetBool(rowOffset, 11);

	public int isSpecial => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 12);

	public List<int> battleTag => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 13));

	public int size => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 14);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("pet", TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 15));

	public int unitRotationType => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 16);

	public int houseType => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 17);

	public int bodyType => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 18);

	public List<float> unitPositionGet => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 19));

	public List<float> unitRotationGet => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 20));

	public int unitScale => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 21);

	public List<float> unitPosition => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 22));

	public List<float> unitCameraPosition => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 23));

	public int starsoulId => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 24);

	public int starsoulItem => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 25);

	public List<float> starsoulCamPosition => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 26));

	public List<float> starsoulCamRotation => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 27));

	public string[] petIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 28));

	public string[] petPixelIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 29));

	public List<float> petPixelPosition => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 30));

	public string[] kiboBoxCardIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 31));

	public List<List<string>> kiboBoxCardIconSp => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 32));

	public string[] kiboCardIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 33));

	public List<List<string>> kiboCardIconSp => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 34));

	public string[] kiboMultiTeamHubCardIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 35));

	public string kiboMultiTeamHubCardFv => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 36).value;

	public VString kiboMultiTeamHubCardFvVStr => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 36);

	public string[] kiboMultiTeamHubCardBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 37));

	public string[] petTalkIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 38));

	public List<LangString> nameSp => Singleton<TableMgr>.Instance.GetListLangStr("pet", TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 39));

	public List<List<string>> petTalkIconSp => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 40));

	public List<List<string>> petIconSp => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 41));

	public List<List<string>> petPixelIconSp => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 42));

	public string petPixelPositionSp => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 43).value;

	public VString petPixelPositionSpVStr => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 43);

	public List<int> gradeScoreSp => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 44));

	public List<int> petSpecial => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 45));

	public Dictionary<int, int> petSpecialWeight => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 46));

	public Dictionary<int, int> petColorParam => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 47));

	public LangString petColorName => Singleton<TableMgr>.Instance.GetLangStr("pet", TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 48));

	public List<int> attrRecommend => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 49));

	public int gradeScore => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 50);

	public bool isCatch => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetBool(rowOffset, 51);

	public int catchHP => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 52);

	public int catchModulus => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 53);

	public int catchRadianModulus => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 54);

	public string growthAttribute => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 55).value;

	public VString growthAttributeVStr => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 55);

	public string baseAttribute => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 56).value;

	public VString baseAttributeVStr => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 56);

	public List<List<int>> dna => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 57));

	public List<int> dnaRecommend => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 58));

	public bool isMutation => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetBool(rowOffset, 59);

	public bool isBattle => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetBool(rowOffset, 60);

	public int petStayType => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 61);

	public int stayTime => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 62);

	public int behaviorType => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 63);

	public List<List<int>> signatureSkillList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 64));

	public List<List<int>> blinkSkillList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 65));

	public int skillListCount => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 66);

	public List<List<int>> skillList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 67));

	public int rPropertyskillCount => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 68);

	public List<List<int>> rPropertyskillList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 69));

	public Dictionary<int, int> fPropertyskillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 70));

	public Dictionary<int, int> breakSkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 71));

	public Dictionary<int, int> fixedSkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 72));

	public Dictionary<int, int> mountSkill => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 73));

	public List<List<string>> skillBytesPath => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 74));

	public int propertyId => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 75);

	public int collisionType => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 76);

	public List<int> kiboDuelTag => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 77));

	public List<List<int>> kiboSkillList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 78));

	public Dictionary<int, int> bPropertyskillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 79));

	public Dictionary<int, int> kiboBPropertyskillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 80));

	public List<float> aimRange => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 81));

	public int kiboArenaBaseTemplateID => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 82);

	public string cf => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 83).value;

	public VString cfVStr => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 83);

	public int kiboSetTime => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 84);

	public int kiboType => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 85);

	public bool kiboAutoCastSkill => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetBool(rowOffset, 86);

	public string kiboBaseAttribute => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 87).value;

	public VString kiboBaseAttributeVStr => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 87);

	public List<int> feature => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 88));

	public string[] petlongIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 89));

	public List<int> puzzleType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 90));

	public string[] petPuzzleIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 91));

	public int speciesId => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 92);

	public Dictionary<string, float> worldProperty => Singleton<TableMgr>.Instance.GetStrFloatDict(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 93));

	public List<int> moveType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 94));

	public int defaultMoveType => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 95);

	public int iconographyNum => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 96);

	public string iconographyNumSuffix => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 97).value;

	public VString iconographyNumSuffixVStr => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 97);

	public int iconographyshow => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 98);

	public List<int> iconographyTaskId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 99));

	public List<float> iconographyUnitPosition => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 100));

	public List<int> iconographyDrop => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 101));

	public List<List<int>> iconographyMapPos => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 102));

	public List<int> kiboDnaList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 103));

	public List<string> noShadow => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 104));

	public Dictionary<int, int> petDailyRefreshProb => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 105));

	public Dictionary<int, int> petOnceRefreshProb => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 106));

	public Dictionary<int, int> petNestProb => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 107));

	public int petFoundleEffect => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 108);

	public List<List<int>> iconographyreportreward => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 109));

	public int iconographyreporttimes => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 110);

	public string iconographyreportnormalreward => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 111).value;

	public VString iconographyreportnormalrewardVStr => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 111);

	public List<float> showPetSceneOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 112));

	public List<float> showPetUIOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 113));

	public int petAudio => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 114);

	public int petskin => TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetInt(rowOffset, 115);

	public LangString exploreNotice => Singleton<TableMgr>.Instance.GetLangStr("pet", TDBaseTable<TDPetTable, TDPet, int>.GetInstance().GetVString(rowOffset, 116));

	public List<string> GetPetIconSp()
	{
		if (m_petIconSp != null)
		{
			return m_petIconSp;
		}
		m_petIconSp = new List<string>();
		foreach (List<string> item in petIconSp)
		{
			foreach (string item2 in item)
			{
				m_petIconSp.Add(item2);
			}
		}
		return m_petIconSp;
	}

	public Dictionary<int, float> GetKiboBaseAttribute()
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(kiboBaseAttributeVStr);
	}

	public LangString GetPetNameSp(int index)
	{
		if (nameSp == null)
		{
			return null;
		}
		if (index < nameSp.Count)
		{
			return nameSp.get_Item(index);
		}
		return null;
	}

	public LangString GetPetNameColorful()
	{
		return petColorName;
	}

	public IReadOnlyList<int> GetKiboDuelTagList()
	{
		return kiboDuelTag;
	}

	public Dictionary<int, int> GetFixedSkillList()
	{
		return fixedSkillList;
	}

	public Dictionary<int, int> GetBreakSkillList()
	{
		return breakSkillList;
	}

	public List<int> GetPuzzleType()
	{
		return puzzleType;
	}

	public List<List<int>> GetSignatureSkillList()
	{
		return signatureSkillList;
	}

	public List<List<int>> GetBlinkSkillList()
	{
		return blinkSkillList;
	}

	public List<List<int>> GetSkillList()
	{
		return skillList;
	}

	public List<int> GetElement()
	{
		return element;
	}

	public List<int> GetKiboDuelTag()
	{
		return kiboDuelTag;
	}

	public List<List<int>> GetKiBoSkillList()
	{
		return kiboSkillList;
	}

	public Dictionary<int, int> GetBPropertySkillList()
	{
		return bPropertyskillList;
	}

	public List<List<int>> GetRPropertySkillList()
	{
		return rPropertyskillList;
	}

	public Dictionary<int, int> GetFPropertySkillList()
	{
		return fPropertyskillList;
	}

	public Dictionary<int, int> GetKiBoBPropertySkillList()
	{
		return kiboBPropertyskillList;
	}

	public Dictionary<int, float> GetBaseAttribute()
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(baseAttributeVStr);
	}

	public List<int> GetKiboDnaList()
	{
		return kiboDnaList;
	}

	public Dictionary<int, float> GetGrowthAttribute()
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(growthAttributeVStr);
	}

	public Dictionary<string, float> GetWorldProperty()
	{
		return worldProperty;
	}

	public List<float> GetAimRange()
	{
		return aimRange;
	}

	public List<int> GetMoveType()
	{
		return moveType;
	}

	public string GetPetIcon(int isSpecial = 0)
	{
		string text;
		if (isSpecial == 0)
		{
			text = petIcon[0];
		}
		else
		{
			int num = isSpecial - 1;
			if (num >= 0 && num < petIconSp.Count)
			{
				text = petIconSp.get_Item(num).get_Item(0);
			}
			else
			{
				text = string.Empty;
				Debug.LogError($"奇波异色图标下标越界 id{id} color{isSpecial}");
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			return "UI/Atlas/Item/tex_icon_pet_default.png";
		}
		return text;
	}

	public string GetPetPixelIcon(int isSpecial = 0)
	{
		if (isSpecial == 0)
		{
			if (petPixelIcon != null && petPixelIcon.Length != 0)
			{
				return petPixelIcon[0];
			}
			return string.Empty;
		}
		int num = isSpecial - 1;
		if (num >= 0 && num < petPixelIconSp.Count && petPixelIconSp.get_Item(num).Count > 0)
		{
			return petPixelIconSp.get_Item(num).get_Item(0);
		}
		return string.Empty;
	}

	public string GetName(int isSpecial = 0)
	{
		if (isSpecial == 0)
		{
			return name.value;
		}
		int num = isSpecial - 1;
		if (num >= 0 && num < nameSp.Count)
		{
			return nameSp.get_Item(num).value;
		}
		Debug.LogError($"奇波名字下标越界 id{id} color{isSpecial}");
		return string.Empty;
	}

	public string GetKiboBoxCardIcon(int index, int specialId = 0)
	{
		string text = null;
		if (specialId == 0)
		{
			if (index >= 0 && index < kiboBoxCardIcon.Length)
			{
				text = kiboBoxCardIcon[index];
			}
		}
		else
		{
			int num = specialId - 1;
			if (num >= 0 && num < kiboBoxCardIconSp.Count && kiboBoxCardIconSp.get_Item(num) != null)
			{
				List<string> list = kiboBoxCardIconSp.get_Item(num);
				if (index >= 0 && index < list.Count && list.Count > 1)
				{
					text = list.get_Item(index);
				}
				else if (list.Count == 1 && !string.IsNullOrEmpty(list.get_Item(0)))
				{
					string[] array = list.get_Item(0).Split(',');
					if (index >= 0 && index < array.Length)
					{
						text = array[index];
					}
				}
			}
			if (string.IsNullOrEmpty(text) && index >= 0 && index < kiboBoxCardIcon.Length)
			{
				text = kiboBoxCardIcon[index];
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return string.Empty;
	}

	public string GetPetTalkIcon(int isSpecial = 0)
	{
		if (isSpecial == 0)
		{
			if (petTalkIcon.Length != 0)
			{
				return petTalkIcon[0];
			}
			return string.Empty;
		}
		int num = isSpecial - 1;
		if (num >= 0 && num < petTalkIconSp.Count)
		{
			return petTalkIconSp.get_Item(num).get_Item(0);
		}
		return string.Empty;
	}

	public static bool operator ==(TDPet left, TDPet right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPet left, TDPet right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPet? left, TDPet? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDPet? left, TDPet? right)
	{
		return !(left == right);
	}
}
