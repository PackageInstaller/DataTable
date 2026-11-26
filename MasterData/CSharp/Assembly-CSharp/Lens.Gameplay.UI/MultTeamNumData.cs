using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class MultTeamNumData : IClass
{
	private List<PartInfo> m_listDecorate = new List<PartInfo>();

	public int PlayerId { get; private set; }

	public string PlayerName { get; private set; }

	public int Level { get; private set; }

	public bool IsReady { get; private set; }

	public bool IsMatching { get; private set; }

	public bool IsLeader { get; private set; }

	public int TeamPos { get; private set; }

	public int MainHeroPos { get; private set; }

	public int NetState { get; private set; }

	public EMultiTeamPlayerState PlayerState { get; private set; }

	public int Damage { get; private set; }

	public int BossDamage { get; private set; }

	public bool IsOnLine { get; private set; }

	public ulong StartMatchTime { get; private set; }

	public Dictionary<int, TeamFormationData> Heroes { get; private set; } = new Dictionary<int, TeamFormationData>();

	public IReadOnlyList<PartInfo> list_Clothes => m_listDecorate;

	public PlayerWardrobeData newWardrobe { get; private set; } = new PlayerWardrobeData();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		PlayerId = 0;
		Level = 0;
		PlayerName = string.Empty;
		IsReady = false;
		IsMatching = false;
		IsLeader = false;
		TeamPos = 0;
		MainHeroPos = 0;
		NetState = 0;
		Damage = 0;
		BossDamage = 0;
		newWardrobe.Clear();
	}

	public MultTeamNumData()
	{
	}

	public MultTeamNumData(int playerId, int level, bool isReady, bool isLeader, int teamPos, int mainHeroPos, int netState, bool isMatching, string name)
	{
		PlayerId = playerId;
		Level = level;
		IsReady = isReady;
		IsLeader = isLeader;
		TeamPos = teamPos;
		MainHeroPos = mainHeroPos;
		NetState = netState;
		IsMatching = isMatching;
		PlayerName = name;
	}

	public void Clear()
	{
		PlayerId = 0;
		Level = 0;
		IsReady = false;
		IsMatching = false;
		IsLeader = false;
		TeamPos = 0;
		MainHeroPos = 0;
		NetState = 0;
		PlayerName = string.Empty;
	}

	public void ChangeLevel(int newLevel)
	{
		Level = newLevel;
	}

	public void SetOnLine(bool isOnLine)
	{
		IsOnLine = isOnLine;
	}

	public void ChangeIsReady(bool isReady)
	{
		IsReady = isReady;
	}

	public void ChangeIsMatching(bool isMatching)
	{
		IsMatching = isMatching;
	}

	public void ChangeIsLeader(bool isLeader)
	{
		IsLeader = isLeader;
		if (isLeader)
		{
			IsReady = true;
		}
	}

	public void ChangeTeamPos(int teamPos)
	{
		TeamPos = teamPos;
	}

	public void ChangeMainHeroId(int mainHeroPos)
	{
		MainHeroPos = mainHeroPos;
	}

	public void ChangeNetState(int netState)
	{
		NetState = netState;
	}

	public void ChangeMatchTime(ulong startMatchTime)
	{
		StartMatchTime = startMatchTime;
	}

	public void ChangeDamage(int damage)
	{
		Damage = damage;
	}

	public void ChangeBossDamage(int bossDamage)
	{
		BossDamage = bossDamage;
	}

	public void ChangePlayerState(EMultiTeamPlayerState state)
	{
		PlayerState = state;
	}

	public void ChangePlayerName(string name)
	{
		PlayerName = name;
	}

	public void ChangePlayerId(int id)
	{
		PlayerId = id;
	}

	public void SetAvatarData(WardrobeInfo basicInfo, ClothesInfo clothesInfo)
	{
		newWardrobe.Populate(basicInfo);
		newWardrobe.PopulateDecorate(clothesInfo);
	}

	public void SetHeroList(List<MatchTeamHeroData> heroList, ClothesInfo clothesInfo, WardrobeInfo wardrobe)
	{
		if (heroList == null)
		{
			return;
		}
		for (int i = 0; i < heroList.Count; i++)
		{
			int num = 0;
			int num2 = 0;
			bool flag = false;
			PetSpecialType petSpecialType = (PetSpecialType)heroList.get_Item(i).petSpecialType;
			if (petSpecialType == PetSpecialType.PstColor || petSpecialType == PetSpecialType.PstFlashColor)
			{
				num = (int)heroList.get_Item(i).color;
			}
			if (petSpecialType == PetSpecialType.PstColorful || petSpecialType == PetSpecialType.PstFlashColorful)
			{
				num2 = (int)heroList.get_Item(i).colorful;
			}
			if (petSpecialType == PetSpecialType.PstFlash || petSpecialType == PetSpecialType.PstFlashColor || petSpecialType == PetSpecialType.PstFlashColorful)
			{
				flag = true;
			}
			bool flag2 = Heroes.TryGetValue(i, out var value);
			int heroSkinId = (int)heroList.get_Item(i).heroSkinId;
			if (flag2)
			{
				value.ChangeHeroId((int)heroList.get_Item(i).heroId);
				value.ChangeClothingId(heroSkinId);
				value.ChangeHeroLevel(0);
				value.ChangeClothesInfo(clothesInfo);
				value.ChangeWardrobe(wardrobe);
				value.ChangeKiboId((int)heroList.get_Item(i).petId);
				value.ChangeKiboLevel(0);
				value.SetKiboSpecial(num);
				value.SetKiboStarColorId(num2);
				value.SetKiboIsFlashed(flag);
			}
			else
			{
				TeamFormationData value2 = new TeamFormationData((int)heroList.get_Item(i).heroId, 0, (int)heroList.get_Item(i).petId, 0, num, num2, flag, heroSkinId, clothesInfo, wardrobe);
				Heroes.Add(i, value2);
			}
		}
	}

	public bool TryGetHeroById(int heroId, out TeamFormationData data)
	{
		bool result = false;
		data = null;
		foreach (KeyValuePair<int, TeamFormationData> hero in Heroes)
		{
			if (hero.Value.HeroId == heroId)
			{
				result = true;
				data = hero.Value;
				break;
			}
		}
		return result;
	}
}
