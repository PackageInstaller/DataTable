using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDSoulessenceTable : TDBaseTable<TDSoulessenceTable, TDSoulessence, int>
{
	protected override string tableName => "soulessence";

	protected override string fingerprint => "1a1f2f26bcce5f657ad791ceebecda97";

	public static Dictionary<int, int> GetProperty(int id, int level, int rank)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<TDSoulessenceRank> children = TDSoulessenceRankTable.GetChildren(id);
		if (children == null || children.Count == 0)
		{
			return dictionary;
		}
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(id);
		Dictionary<int, float> rankUpAttributeAll = TDSoulessenceRankTable.GetRankUpAttributeAll(id, rank);
		TDSoulessenceValue data2 = TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>.GetData(data.attribute * 1000 + level);
		Dictionary<int, float> dict = new Dictionary<int, float>();
		data2.baseAttribute.ToDict(ref dict);
		if (rankUpAttributeAll != null)
		{
			foreach (KeyValuePair<int, float> item in rankUpAttributeAll)
			{
				if (dict.ContainsKey(item.Key))
				{
					dict.get_Item(item.Key) += item.Value;
				}
				else
				{
					dict.set_Item(item.Key, item.Value);
				}
			}
		}
		foreach (KeyValuePair<int, float> item2 in dict)
		{
			dictionary.set_Item(item2.Key, Mathf.FloorToInt(item2.Value));
		}
		return dictionary;
	}

	public static List<int> GetStoryLock(int id)
	{
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(id);
		return Singleton<TableMgr>.Instance.GetListInt(data.storyLockVStr);
	}

	public static string GetAvatarTexture(ref TDSoulessence tpl, int index)
	{
		if (tpl.icon == null || tpl.icon.Length == 0 || index < 0 || index >= tpl.icon.Length)
		{
			return "UI/Atlas/Item/tex_icon_soulessences_default.png";
		}
		string text = tpl.icon[index];
		if (text == "")
		{
			return "UI/Atlas/Item/tex_icon_soulessences_default.png";
		}
		return text;
	}

	protected override TDSoulessence OnGenData(TDSoulessence data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(29)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "rarity", 2 },
			{ "validProfession", 3 },
			{ "gradeItem", 4 },
			{ "attribute", 5 },
			{ "reishiExp", 6 },
			{ "icon", 7 },
			{ "textureBg", 8 },
			{ "textureFace", 9 },
			{ "resourcePath", 10 },
			{ "cgPath", 11 },
			{ "uiPath", 12 },
			{ "desc", 13 },
			{ "video", 14 },
			{ "videoSound", 15 },
			{ "animationSound", 16 },
			{ "animationBgm", 17 },
			{ "task", 18 },
			{ "story", 19 },
			{ "storyLock", 20 },
			{ "isValid", 21 },
			{ "handbooksoulessence", 22 },
			{ "decomposed", 23 },
			{ "way", 24 },
			{ "wayDesc", 25 },
			{ "SoulessenceSelectPic", 26 },
			{ "offsetZoom", 27 },
			{ "libraryseries", 28 }
		};
	}
}
