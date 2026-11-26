using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class NestCoopPetDuelData : IClass
{
	public int HeroId;

	public List<NestCoopPetData> PetList = new List<NestCoopPetData>();

	public List<int> SkillList = new List<int>();

	public ulong catchBuffGuid;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetCatchBuffData(ulong buffGuid)
	{
		catchBuffGuid = buffGuid;
	}

	public bool HaveCatchBuff()
	{
		return catchBuffGuid != 0;
	}

	public void OnReset()
	{
		HeroId = 0;
		foreach (NestCoopPetData pet in PetList)
		{
			pet.OnReset();
		}
		PetList.Clear();
	}
}
