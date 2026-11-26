using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDArtScreenOffsetTable : TDBaseTable<TDArtScreenOffsetTable, TDArtScreenOffset, int>
{
	private const string resourceAssetsPrefix = "Assets/ResourcesAssets/";

	protected override string tableName => "art_screen_offset";

	protected override string fingerprint => "f6c244a96b04d2e89375e43440802e10";

	protected override void ClearExtend()
	{
	}

	public static Vector2 GetScreenOffset(string resourcePath, string uiPage, int screentype)
	{
		foreach (KeyValuePair<int, TDArtScreenOffset> item in TDBaseTable<TDArtScreenOffsetTable, TDArtScreenOffset, int>.GetInstance())
		{
			TDArtScreenOffset value = item.Value;
			if (value.screentype != screentype || !value.uipages.Contains(uiPage))
			{
				continue;
			}
			if (value.type == 2)
			{
				if (resourcePath.Contains(value.path))
				{
					return new Vector2(value.offset_x, value.offset_y);
				}
				continue;
			}
			string value2 = resourcePath.Replace("Assets/ResourcesAssets/", string.Empty);
			if (value.path.Equals(value2))
			{
				return new Vector2(value.offset_x, value.offset_y);
			}
		}
		return Vector2.zero;
	}

	protected override TDArtScreenOffset OnGenData(TDArtScreenOffset data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "path", 1 },
			{ "type", 2 },
			{ "uipages", 3 },
			{ "screentype", 4 },
			{ "offset_y", 5 },
			{ "offset_x", 6 }
		};
	}
}
