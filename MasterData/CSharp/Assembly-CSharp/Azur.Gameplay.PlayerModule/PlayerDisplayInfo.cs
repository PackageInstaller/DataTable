using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerDisplayInfo : IStoreData<SimpleShowInfo>
{
	public List<uint> achievements = new List<uint>();

	public List<PlayerSimpleHeroShowInfo> heroes = new List<PlayerSimpleHeroShowInfo>();

	public List<PlayerSimplePetShowInfo> pets = new List<PlayerSimplePetShowInfo>();

	public void Populate(SimpleShowInfo data)
	{
		if (data.achievements != null)
		{
			achievements.Clear();
			uint[] array = data.achievements;
			foreach (uint item in array)
			{
				achievements.Add(item);
			}
		}
		if (data.heroes != null)
		{
			heroes.Clear();
			foreach (SimpleHeroShowInfo hero in data.heroes)
			{
				PlayerSimpleHeroShowInfo playerSimpleHeroShowInfo = new PlayerSimpleHeroShowInfo();
				playerSimpleHeroShowInfo.Populate(hero);
				heroes.Add(playerSimpleHeroShowInfo);
			}
		}
		if (data.pets == null)
		{
			return;
		}
		pets.Clear();
		foreach (SimplePetShowInfo pet in data.pets)
		{
			PlayerSimplePetShowInfo playerSimplePetShowInfo = new PlayerSimplePetShowInfo();
			playerSimplePetShowInfo.Populate(pet);
			pets.Add(playerSimplePetShowInfo);
		}
	}

	public void Clear()
	{
		achievements.Clear();
		heroes.Clear();
		pets.Clear();
	}
}
