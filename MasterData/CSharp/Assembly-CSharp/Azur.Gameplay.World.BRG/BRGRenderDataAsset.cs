using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.World.BRG;

[CreateAssetMenu(fileName = "ast_brg_datas.asset", menuName = "大世界/渲染/BRG/可破坏物渲染数据")]
public class BRGRenderDataAsset : ScriptableObject
{
	public List<BRGRenderData> baseBrgRenderDatas;

	public List<BreakableItemData> breakableDatas;

	public void AddBaseData(BRGRenderData data)
	{
		if (baseBrgRenderDatas == null)
		{
			baseBrgRenderDatas = new List<BRGRenderData>();
		}
		RemoveAlreadyExistsData(data.prefabHash);
		baseBrgRenderDatas.Add(data);
	}

	public void AddBreakableItemData(BreakableItemData data)
	{
		if (breakableDatas == null)
		{
			breakableDatas = new List<BreakableItemData>();
		}
		RemoveAlreadyExistsData(data.prefabHash);
		breakableDatas.Add(data);
	}

	private void RemoveAlreadyExistsData(int prefabHash)
	{
		if (breakableDatas != null)
		{
			for (int i = 0; i < breakableDatas.Count; i++)
			{
				if (breakableDatas.get_Item(i).prefabHash == prefabHash)
				{
					breakableDatas.RemoveAt(i);
				}
			}
		}
		if (baseBrgRenderDatas == null)
		{
			return;
		}
		for (int j = 0; j < baseBrgRenderDatas.Count; j++)
		{
			if (baseBrgRenderDatas.get_Item(j).prefabHash == prefabHash)
			{
				baseBrgRenderDatas.RemoveAt(j);
			}
		}
	}
}
