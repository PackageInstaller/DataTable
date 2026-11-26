using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class PetBaseAttrProvider : IPetAttrProvider
{
	public PetAttrProviderType Type => PetAttrProviderType.Base;

	public void Calculate(PetAttrCalcContext ctx, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> currentAttrs, PetAttrContributions contributions)
	{
		PetData petData = ctx.petData;
		if (petData == null)
		{
			return;
		}
		Dictionary<int, float> petConfigAtt = TDTemplateValueTable.GetPetConfigAtt(ctx.configId, ctx.lv, ctx.isKiboArena);
		if (petConfigAtt == null || petConfigAtt.Count == 0)
		{
			return;
		}
		Dictionary<int, double> hobbyFactors = TDPetHobbyTable.GetHobbyFactors((int)petData.feature);
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		List<Comprehension> list = petData.comprehension;
		if (ctx.isKiboArena)
		{
			list = petData.kibo_comprehension;
		}
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				Comprehension comprehension = list.get_Item(i);
				dictionary.set_Item((int)comprehension.attrId, (double)comprehension.value / 100.0);
			}
		}
		Dictionary<int, double> comprehensionFactorOverride = ctx.comprehensionFactorOverride;
		if (comprehensionFactorOverride != null)
		{
			foreach (KeyValuePair<int, double> item in comprehensionFactorOverride)
			{
				dictionary.set_Item(item.Key, item.Value);
			}
		}
		List<TDPetLearningenum> allEnum = TDPetLearningenumTable.GetAllEnum(needSort: true);
		if (allEnum == null)
		{
			return;
		}
		for (int j = 0; j < allEnum.Count; j++)
		{
			int enumNum = TDPetLearningenumTable.GetEnumNum(allEnum.get_Item(j));
			if (enumNum == 0 || !petConfigAtt.TryGetValue(enumNum, out var value))
			{
				continue;
			}
			TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(enumNum, showErrorTips: false);
			if (data.rowOffset == 0)
			{
				continue;
			}
			double num = 1.0;
			if (hobbyFactors != null && hobbyFactors.TryGetValue(enumNum, out var value2))
			{
				num = value2;
			}
			if (!dictionary.TryGetValue(enumNum, out var value3))
			{
				value3 = 1.0;
			}
			TDBattleInfoTable.ResolvedAttrGroup resolvedAttrGroup = TDBattleInfoTable.ResolveAttrGroup(enumNum);
			if (resolvedAttrGroup.hasGroup)
			{
				if (data.isRatio == 0)
				{
					contributions.AddBase(resolvedAttrGroup.basicId, (float)((double)value * num * value3));
				}
				else
				{
					contributions.AddBase(resolvedAttrGroup.basicId, (float)((double)value + num * 100.0 + value3 * 100.0));
				}
				if (resolvedAttrGroup.extraId != 0)
				{
					contributions.AddExtra(resolvedAttrGroup.extraId, 0f);
				}
			}
			else if (data.isRatio == 0)
			{
				contributions.AddBase(enumNum, (float)((double)value * num * value3));
			}
			else
			{
				contributions.AddBase(enumNum, (float)((double)value + num * 100.0 + value3 * 100.0));
			}
		}
	}
}
