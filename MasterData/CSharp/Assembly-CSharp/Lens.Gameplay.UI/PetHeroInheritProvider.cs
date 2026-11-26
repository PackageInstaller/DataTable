using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class PetHeroInheritProvider : IPetAttrProvider
{
	private static readonly Dictionary<int, int> PrimaryToExtraAttr = new Dictionary<int, int>
	{
		{ 1, 2001 },
		{ 3, 2003 },
		{ 4, 2004 },
		{ 5, 2005 }
	};

	public PetAttrProviderType Type => PetAttrProviderType.HeroInherit;

	public void Calculate(PetAttrCalcContext ctx, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> currentAttrs, PetAttrContributions contributions)
	{
		PetData petData = ctx.petData;
		if (petData == null)
		{
			return;
		}
		ulong heroId = ctx.heroId;
		if (heroId == 0L)
		{
			return;
		}
		AttributeManager instance = Singleton<AttributeManager>.Instance;
		if (instance == null)
		{
			return;
		}
		TDPetFavorability data = TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetData((int)petData.favorLv);
		if (data.rowOffset == 0)
		{
			return;
		}
		double num = (double)data.levelEffect / 10000.0;
		HashSet<int> sixDimAttrIds = TDPetLearningenumTable.GetSixDimAttrIds();
		List<TDPetLearningenum> allEnum = TDPetLearningenumTable.GetAllEnum(needSort: true);
		if (allEnum == null)
		{
			return;
		}
		Dictionary<int, float> heroAttrsForPetInheritance = GetHeroAttrsForPetInheritance(instance, heroId);
		for (int i = 0; i < allEnum.Count; i++)
		{
			int enumNum = TDPetLearningenumTable.GetEnumNum(allEnum.get_Item(i));
			if (enumNum == 0)
			{
				continue;
			}
			TDPetAttributeinheritance dataByAttrVal = TDBaseTable<TDPetAttributeinheritanceTable, TDPetAttributeinheritance, int>.GetInstance().GetDataByAttrVal(enumNum);
			if (dataByAttrVal.rowOffset != 0)
			{
				int attrVal = dataByAttrVal.attrVal;
				double num3;
				if (PrimaryToExtraAttr.TryGetValue(attrVal, out var value))
				{
					TDPetAttributeinheritance dataByAttrVal2 = TDBaseTable<TDPetAttributeinheritanceTable, TDPetAttributeinheritance, int>.GetInstance().GetDataByAttrVal(value);
					int num2 = ((dataByAttrVal2.rowOffset != 0) ? dataByAttrVal2.adjustment : 0);
					AttributeManager.HeroAttSplitValueResult heroAttSplitValue = instance.GetHeroAttSplitValue(heroAttrsForPetInheritance, attrVal);
					num3 = Math.Floor((double)(heroAttSplitValue.baseValue + (float)dataByAttrVal.adjustment + heroAttSplitValue.addValue + (float)num2) * num);
				}
				else
				{
					num3 = Math.Floor(((double)instance.GetHeroAttValue(heroAttrsForPetInheritance, attrVal).value + (double)dataByAttrVal.adjustment) * num);
				}
				TDBattleInfoTable.ResolvedAttrGroup resolvedAttrGroup = TDBattleInfoTable.ResolveAttrGroup(enumNum);
				int attrId = ((resolvedAttrGroup.hasGroup && resolvedAttrGroup.extraId != 0) ? resolvedAttrGroup.extraId : enumNum);
				contributions.AddExtra(attrId, (float)num3);
			}
		}
		foreach (KeyValuePair<int, TDPetAttributeinheritance> item in TDBaseTable<TDPetAttributeinheritanceTable, TDPetAttributeinheritance, int>.GetInstance())
		{
			TDPetAttributeinheritance value2 = item.Value;
			if (value2.rowOffset != 0)
			{
				int attrVal2 = value2.attrVal;
				if (sixDimAttrIds == null || !sixDimAttrIds.Contains(attrVal2))
				{
					double num4 = instance.GetHeroAttValue(heroAttrsForPetInheritance, attrVal2).value;
					num4 = Math.Floor((num4 + (double)value2.adjustment) * num);
					contributions.AddExtra(attrVal2, (float)num4);
				}
			}
		}
	}

	private static Dictionary<int, float> GetHeroAttrsForPetInheritance(AttributeManager attrMgr, ulong heroId)
	{
		Dictionary<int, float> attDic = attrMgr.GetMergeHeroAtt(heroId).attDic;
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroId);
		if (hero?.attrModuleInfo == null || !hero.attrModuleInfo.moduels.TryGetValue(10, out var value))
		{
			return attDic;
		}
		foreach (KeyValuePair<int, HeroAttrSubModuleInfo> subModule in value.subModules)
		{
			List<FightAttrOne> list = subModule.Value.attrs?.attrs;
			if (list == null)
			{
				continue;
			}
			for (int i = 0; i < list.Count; i++)
			{
				FightAttrOne fightAttrOne = list.get_Item(i);
				int attrId = fightAttrOne.attrId;
				if (attrId != 0)
				{
					float num = fightAttrOne.attrVal;
					if (DataPropertyUtility.battlePropertyRatioFilterList.Contains(attrId))
					{
						num /= 10000f;
					}
					attDic.set_Item(attrId, attDic.TryGetValue(attrId, out var value2) ? (value2 + num) : num);
				}
			}
		}
		return attDic;
	}
}
