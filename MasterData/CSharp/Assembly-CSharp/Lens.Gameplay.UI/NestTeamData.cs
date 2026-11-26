using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class NestTeamData : IClass
{
	public int PlayerId { get; private set; }

	public string PlayerName { get; private set; }

	public int Level { get; private set; }

	public bool IsReady { get; set; }

	public bool IsMatching { get; private set; }

	public bool IsLeader { get; set; }

	public int TeamPos { get; private set; }

	public int MainHeroPos { get; private set; }

	public int ClothingId { get; private set; }

	public int NetState { get; private set; }

	public EMultiTeamPlayerState PlayerState { get; private set; }

	public int Damage { get; private set; }

	public ulong StartMatchTime { get; private set; }

	public bool IsOnline { get; private set; }

	public Dictionary<int, TeamKiboData> Kibos { get; private set; } = new Dictionary<int, TeamKiboData>();

	public List<int> kiboDuelSkill { get; private set; } = new List<int>();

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
		ClothingId = 0;
		NetState = 0;
	}

	public NestTeamData()
	{
	}

	public NestTeamData(int playerId, int level, bool isReady, bool isLeader, int teamPos, int mainHeroPos, int netState, bool isMatching, string name, bool isonline, int clothingId)
	{
		PlayerId = playerId;
		Level = level;
		IsReady = isReady;
		IsLeader = isLeader;
		TeamPos = teamPos;
		MainHeroPos = mainHeroPos;
		ClothingId = clothingId;
		NetState = netState;
		IsMatching = isMatching;
		PlayerName = name;
		IsOnline = isonline;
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
		ClothingId = 0;
		NetState = 0;
		PlayerName = string.Empty;
	}

	public void ChangeLevel(int newLevel)
	{
		Level = newLevel;
	}

	public void SetOnline(bool isOnLine)
	{
		IsOnline = isOnLine;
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
	}

	public void ChangeTeamPos(int teamPos)
	{
		TeamPos = teamPos;
	}

	public void ChangeMainHeroId(int mainHeroPos)
	{
		MainHeroPos = mainHeroPos;
	}

	public void ChangeClothingId(int clothingId)
	{
		ClothingId = clothingId;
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

	public void InitKiboDuelSkills(List<int> skills)
	{
		kiboDuelSkill.Clear();
		for (int i = 0; i < skills.Count; i++)
		{
			kiboDuelSkill.Add(skills.get_Item(i));
		}
	}

	public void SetKiboDuelSkills(int Pos, int SkillId)
	{
		if (Pos < kiboDuelSkill.Count)
		{
			kiboDuelSkill.set_Item(Pos, SkillId);
		}
	}

	public void InitTestKiboData(int startId)
	{
		for (int i = 0; i < 8; i++)
		{
			if (Kibos.TryGetValue(i, out var value))
			{
				value.ChangeKiboId(startId + i);
				value.ChangeKiboLevel(1);
			}
			else
			{
				TeamKiboData value2 = new TeamKiboData(startId + i, 1);
				Kibos.Add(i, value2);
			}
		}
	}

	public void SetKiboList(List<TeamKiboData> kiboList)
	{
		if (kiboList == null)
		{
			return;
		}
		for (int i = 0; i < kiboList.Count; i++)
		{
			if (Kibos.TryGetValue(i, out var value))
			{
				value.ChangeKiboId(kiboList.get_Item(i).KiboId);
				value.ChangeKiboLevel(kiboList.get_Item(i).KiboLevel);
				value.ChangeKiboSpecial(kiboList.get_Item(i).IsSpecial);
			}
			else
			{
				TeamKiboData value2 = new TeamKiboData(kiboList.get_Item(i).KiboId, kiboList.get_Item(i).KiboLevel, kiboList.get_Item(i).IsSpecial);
				Kibos.Add(i, value2);
			}
		}
	}

	public bool TryGetKiboById(int kiboId, out TeamKiboData data)
	{
		bool result = false;
		data = null;
		foreach (KeyValuePair<int, TeamKiboData> kibo in Kibos)
		{
			if (kibo.Value.KiboId == kiboId)
			{
				result = true;
				data = kibo.Value;
				break;
			}
		}
		return result;
	}
}
