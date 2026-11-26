using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class PetAttrService
{
	private readonly List<IPetAttrProvider> _providers = new List<IPetAttrProvider>();

	private static readonly Dictionary<int, AttrInfo> EmptyAttrs = new Dictionary<int, AttrInfo>();

	public void Init()
	{
		RegisterProviders();
	}

	private void RegisterProviders()
	{
		_providers.Clear();
		_providers.Add(new PetBaseAttrProvider());
		_providers.Add(new PetHeroInheritProvider());
		_providers.Add(new PetGeneAttrProvider());
		_providers.Add(new PetCatalogAttrProvider());
		_providers.Add(new PetStarSoulAttrProvider());
		_providers.Add(new PetDecayProvider());
	}

	public Dictionary<int, float> CalcAttrs(PetAttrCalcContext ctx)
	{
		if (ctx == null)
		{
			return new Dictionary<int, float>();
		}
		PetData petData = ctx.petData;
		if (petData == null)
		{
			return new Dictionary<int, float>();
		}
		if (!ctx.isPreview)
		{
			int petAbilityAllAttriDecay = petData.GetPetAbilityAllAttriDecay();
			if (petData.attrDirty || petData.localAttrDecay != petAbilityAllAttriDecay)
			{
				petData.localAttrDict = CalculateInternal(ctx);
				petData.localAttrDecay = petAbilityAllAttriDecay;
				petData.attrDirty = false;
			}
			return ComputeFinalValues(petData.localAttrDict ?? EmptyAttrs);
		}
		return ComputeFinalValues(CalculateInternal(ctx));
	}

	public void MarkDirty(PetData petData)
	{
		if (petData != null)
		{
			petData.attrDirty = true;
		}
	}

	public void OnServerAttrSync(PetData petData)
	{
		if (petData != null)
		{
			petData.hasServerAttr = true;
			petData.attrDirty = true;
		}
	}

	private Dictionary<int, AttrInfo> CalculateInternal(PetAttrCalcContext ctx)
	{
		PetAttrContributions petAttrContributions = new PetAttrContributions();
		Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
		HashSet<int> sixDimAttrIds = TDPetLearningenumTable.GetSixDimAttrIds();
		Dictionary<int, float> petConfigAtt = TDTemplateValueTable.GetPetConfigAtt(ctx.configId, ctx.lv, ctx.isKiboArena);
		if (petConfigAtt != null)
		{
			foreach (KeyValuePair<int, float> item in petConfigAtt)
			{
				if (sixDimAttrIds == null || !sixDimAttrIds.Contains(item.Key))
				{
					dictionary.set_Item(item.Key, new AttrInfo
					{
						id = item.Key,
						baseValue = item.Value
					});
				}
			}
		}
		for (int i = 0; i < _providers.Count; i++)
		{
			IPetAttrProvider petAttrProvider = _providers.get_Item(i);
			if (petAttrProvider == null)
			{
				continue;
			}
			petAttrProvider.Calculate(ctx, dictionary, petAttrContributions);
			foreach (KeyValuePair<int, AttrInfo> attr in petAttrContributions.Attrs)
			{
				AttrInfo value = attr.Value;
				if (dictionary.TryGetValue(attr.Key, out var value2))
				{
					value2.baseValue += value.baseValue;
					value2.extraValue += value.extraValue;
					value2.percent += value.percent;
					dictionary.set_Item(attr.Key, value2);
				}
				else
				{
					dictionary.set_Item(attr.Key, value);
				}
			}
			petAttrContributions.Clear();
		}
		return dictionary;
	}

	private static Dictionary<int, float> ComputeFinalValues(Dictionary<int, AttrInfo> attrDict)
	{
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		if (attrDict == null)
		{
			return dictionary;
		}
		foreach (KeyValuePair<int, AttrInfo> item in attrDict)
		{
			AttrInfo value = item.Value;
			float value2 = value.baseValue + value.extraValue + value.percent / 10000f * value.baseValue;
			dictionary.set_Item(item.Key, value2);
		}
		return dictionary;
	}
}
