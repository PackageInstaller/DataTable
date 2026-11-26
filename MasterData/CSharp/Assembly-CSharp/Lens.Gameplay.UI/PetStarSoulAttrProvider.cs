using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class PetStarSoulAttrProvider : IPetAttrProvider
{
	public PetAttrProviderType Type => PetAttrProviderType.StarSoul;

	public void Calculate(PetAttrCalcContext ctx, Dictionary<int, AttrInfo> currentAttrs, PetAttrContributions contributions)
	{
		PetData petData = ctx.petData;
		if (petData == null)
		{
			return;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(ctx.configId);
		if (data.rowOffset == 0)
		{
			return;
		}
		int starsoulId = data.starsoulId;
		if (starsoulId == 0)
		{
			return;
		}
		TDPetStarsoulTable.StarSoulRowData tplByStageNode = TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetTplByStageNode(starsoulId, petData.starSoulStage, petData.starSoulNode);
		if (tplByStageNode.attrSumParam == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in tplByStageNode.attrSumParam)
		{
			TDBattleInfoTable.ResolvedAttrGroup resolvedAttrGroup = TDBattleInfoTable.ResolveAttrGroup(item.Key);
			int attrId = ((resolvedAttrGroup.hasGroup && resolvedAttrGroup.extraId != 0) ? resolvedAttrGroup.extraId : item.Key);
			contributions.AddExtra(attrId, item.Value);
		}
	}
}
