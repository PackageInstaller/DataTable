using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class PlayerPhasingLayerData
{
	public HashSet<PhasingLayerData> belongPhasingLayers = new HashSet<PhasingLayerData>();

	public void RefreshPhasingLayer()
	{
		belongPhasingLayers.Clear();
		belongPhasingLayers.Add(new PhasingLayerData(0, 0));
		Dictionary<int, int> dictionary = DictionaryPool<int, int>.Get();
		foreach (QuestData currentQuest in GameDataCenter.PlayerData.quest.currentQuests)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(currentQuest.cid);
			for (int i = 0; i < cfgQuest.PrivateEntityLayer.Count; i++)
			{
				int key = cfgQuest.PrivateEntityLayer.get_Item(i);
				int num = cfgQuest.EntityLayerPriority.get_Item(i);
				if (!dictionary.TryGetValue(key, out var value))
				{
					dictionary.Add(key, num);
				}
				else if (num < value)
				{
					dictionary.set_Item(key, num);
				}
			}
		}
		foreach (var (layer, priority) in dictionary)
		{
			belongPhasingLayers.Add(new PhasingLayerData(layer, priority));
		}
		DictionaryPool<int, int>.Put(dictionary);
	}
}
