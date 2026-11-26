using System.Collections.Generic;

namespace Azur.Gameplay.ActWait;

public static class ActWaitDefine
{
	public static readonly IReadOnlyList<string> ActNameList = new List<string> { "pageGetPetEgg", "pageGetPet", "pageReward", "pageRewardTitle", "pageShowFish", "pageFishing", "pageGetHero", "pageProduct", "pageProductAccessory", "pageProduct_Quick" };

	public static IWait GetActWaitObject(EActWaitObjectType type)
	{
		return type switch
		{
			EActWaitObjectType.UI => (IWait)new ActWaitPlayUI(), 
			EActWaitObjectType.PetCatch => new ActWaitPlayPetCatch(), 
			EActWaitObjectType.PetCatchStart => new ActWaitPlayPetCatchStart(), 
			EActWaitObjectType.PetCatchResume => new ActWaitPlayPetCatchResume(), 
			EActWaitObjectType.PlayStory => new ActFractalPlayStory(), 
			_ => null, 
		};
	}
}
