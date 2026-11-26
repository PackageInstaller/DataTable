using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.UI;

public class AbbysChallengeData : IStoreData<AbyssChallengeNode>
{
	public uint dungeonId;

	public ulong mainGuid;

	public List<TeamSlotData> teamSlots = new List<TeamSlotData>();

	private readonly Dictionary<uint, uint> m_slotHpMap = new Dictionary<uint, uint>();

	public uint buffId;

	public bool challengeSuccessed;

	public void Populate(AbyssChallengeNode data)
	{
		dungeonId = data.dungeonId;
		mainGuid = data.control;
		buffId = data.buffId;
		challengeSuccessed = data.win;
		teamSlots.Clear();
		m_slotHpMap.Clear();
		foreach (AbyssHeroUnit hero in data.heros)
		{
			TeamSlotData teamSlotData = new TeamSlotData();
			teamSlotData.Populate(hero.index, hero.hero.heroGuid, hero.hero.petGuid);
			teamSlots.Add(teamSlotData);
			if (hero.ShouldSerializeHp())
			{
				m_slotHpMap.set_Item(hero.index, hero.hp);
			}
		}
		teamSlots.Sort((TeamSlotData a, TeamSlotData b) => a.index.CompareTo(b.index));
	}

	public bool IsSlotHeroDead(int slotIndex)
	{
		if (slotIndex < 0 || !m_slotHpMap.TryGetValue((uint)slotIndex, out var value))
		{
			return false;
		}
		TeamSlotData teamSlotData = GetTeamSlotData(slotIndex);
		if (teamSlotData != null && teamSlotData.heroGuid != 0)
		{
			return value == 0;
		}
		return false;
	}

	public TeamSlotData GetTeamSlotData(int slotIndex)
	{
		if (teamSlots == null)
		{
			return null;
		}
		foreach (TeamSlotData teamSlot in teamSlots)
		{
			if (teamSlot != null && teamSlot.index == (uint)slotIndex)
			{
				return teamSlot;
			}
		}
		return null;
	}
}
