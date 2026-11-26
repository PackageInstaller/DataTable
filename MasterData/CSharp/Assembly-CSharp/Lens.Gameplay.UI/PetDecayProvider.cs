using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class PetDecayProvider : IPetAttrProvider
{
	public PetAttrProviderType Type => PetAttrProviderType.Decay;

	public void Calculate(PetAttrCalcContext ctx, Dictionary<int, AttrInfo> currentAttrs, PetAttrContributions contributions)
	{
		PetData petData = ctx.petData;
		if (petData == null || ctx.isKiboArena)
		{
			return;
		}
		int petAbilityAllAttriDecay = petData.GetPetAbilityAllAttriDecay();
		if (petAbilityAllAttriDecay <= 0)
		{
			return;
		}
		float num = 1f - (float)petAbilityAllAttriDecay / 10000f;
		foreach (int petWeakenAttrId in TDBattleInfoTable.GetPetWeakenAttrIds())
		{
			if (currentAttrs.TryGetValue(petWeakenAttrId, out var value))
			{
				value.baseValue *= num;
				value.extraValue *= num;
				currentAttrs.set_Item(petWeakenAttrId, value);
			}
		}
	}
}
