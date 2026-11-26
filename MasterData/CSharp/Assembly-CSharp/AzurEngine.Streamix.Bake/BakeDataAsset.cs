using System.Collections.Generic;
using UnityEngine;

namespace AzurEngine.Streamix.Bake;

[CreateAssetMenu(fileName = "ast_streamix_datas.asset", menuName = "大世界/渲染/Streamix/烘焙数据")]
public class BakeDataAsset : ScriptableObject
{
	public List<PrefabData> prefabDatas;

	public void AddOrUpdate(PrefabData data)
	{
		if (prefabDatas == null)
		{
			prefabDatas = new List<PrefabData>();
		}
		RemoveIfExists(data.prefabHash);
		prefabDatas.Add(data);
	}

	private void RemoveIfExists(string prefabHash)
	{
		if (prefabDatas == null)
		{
			return;
		}
		for (int num = prefabDatas.Count - 1; num >= 0; num--)
		{
			if (prefabDatas.get_Item(num).prefabHash == prefabHash)
			{
				prefabDatas.RemoveAt(num);
			}
		}
	}
}
