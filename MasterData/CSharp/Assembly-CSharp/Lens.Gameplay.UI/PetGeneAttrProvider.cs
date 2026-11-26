using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class PetGeneAttrProvider : IPetAttrProvider
{
	public PetAttrProviderType Type => PetAttrProviderType.Gene;

	public void Calculate(PetAttrCalcContext ctx, Dictionary<int, AttrInfo> currentAttrs, PetAttrContributions contributions)
	{
		PetData petData = ctx.petData;
		if (petData == null)
		{
			return;
		}
		List<CNewGeneInfo> geneInfos = petData.geneInfos;
		if (geneInfos == null || geneInfos.Count == 0)
		{
			return;
		}
		Dictionary<int, float> rawGeneAttrs = new Dictionary<int, float>();
		foreach (CNewGeneInfo item in geneInfos)
		{
			TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData((int)item.geneId);
			if (data.rowOffset == 0 || data.skillType != 2)
			{
				continue;
			}
			TDSkillsubAttrup data2 = TDBaseTable<TDSkillsubAttrupTable, TDSkillsubAttrup, int>.GetData((int)item.geneId);
			if (data2.rowOffset == 0)
			{
				continue;
			}
			Dictionary<int, int> intIntDict = Singleton<TableMgr>.Instance.GetIntIntDict(data2.attributeListVStr);
			if (intIntDict == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item2 in intIntDict)
			{
				if (rawGeneAttrs.TryGetValue(item2.Key, out var value))
				{
					rawGeneAttrs.set_Item(item2.Key, value + (float)item2.Value);
				}
				else
				{
					rawGeneAttrs.set_Item(item2.Key, (float)item2.Value);
				}
			}
		}
		if (rawGeneAttrs.Count == 0)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		foreach (KeyValuePair<int, float> item3 in rawGeneAttrs)
		{
			int key = item3.Key;
			TDBattleInfo data3 = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(key, showErrorTips: false);
			float value5;
			if (data3.rowOffset == 0)
			{
				if (dictionary.TryGetValue(key, out var value2))
				{
					dictionary.set_Item(key, value2 + item3.Value);
				}
				else
				{
					dictionary.set_Item(key, item3.Value);
				}
			}
			else if (TDBattleInfoTable.HasAttrGroup(key))
			{
				int attrGroupId = TDBattleInfoTable.GetAttrGroupId(data3);
				if (attrGroupId == 0 || hashSet.Contains(attrGroupId))
				{
					continue;
				}
				hashSet.Add(attrGroupId);
				Dictionary<int, TDBattleInfo> attrGroupMembers = TDBattleInfoTable.GetAttrGroupMembers(attrGroupId);
				if (attrGroupMembers == null || attrGroupMembers.Count == 0)
				{
					continue;
				}
				int num = 0;
				int num2 = 0;
				foreach (TDBattleInfo value7 in attrGroupMembers.Values)
				{
					switch (TDBattleInfoTable.GetAttrGroupType(value7))
					{
					case 1:
						num = value7.attrVal;
						break;
					case 3:
						num2 = value7.attrVal;
						break;
					}
					if (num != 0 && num2 != 0)
					{
						break;
					}
				}
				int num3 = ((num2 != 0) ? num2 : num);
				if (num3 != 0)
				{
					float baseValue = 0f;
					if (num != 0 && currentAttrs.TryGetValue(num, out var value3))
					{
						baseValue = value3.baseValue;
					}
					float num4 = TDBattleInfoTable.CalcGroupExtraDisplayValue(data3, baseValue, (TDBattleInfo member) => (!rawGeneAttrs.TryGetValue(member.attrVal, out var value6)) ? 0f : value6, skipBaseType: false);
					if (dictionary.TryGetValue(num3, out var value4))
					{
						dictionary.set_Item(num3, value4 + num4);
					}
					else
					{
						dictionary.set_Item(num3, num4);
					}
				}
			}
			else if (dictionary.TryGetValue(key, out value5))
			{
				dictionary.set_Item(key, value5 + item3.Value);
			}
			else
			{
				dictionary.set_Item(key, item3.Value);
			}
		}
		foreach (KeyValuePair<int, float> item4 in dictionary)
		{
			contributions.AddExtra(item4.Key, item4.Value);
		}
	}
}
