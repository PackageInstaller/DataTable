using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.KiboArenaSystem;

public class PetDuelGroupInfo
{
	public int slot;

	public List<TrialPet> petGuids;

	public ulong hero;

	public List<UnitSkillInfo> heroSkills;

	public int levelId;

	public int lockSlot;
}
