using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Description("通过WorldMap配置扩展参数：autoBattleIndex，获取下一个未完成的MapId")]
[Name("下一个未完成MapID-(自动战斗)", 0)]
public class GetNextAutoBattleMapId : OneBaseActionTask
{
	public BBParameter<int> nextWorldMapId;

	public BBParameter<EWorldObjectType> nextWorldObjectType;

	private List<KeyValuePair<int, EWorldObjectType>> autoBattleMapIds;

	protected override bool OnPlay()
	{
		nextWorldMapId.value = 0;
		foreach (KeyValuePair<int, EWorldObjectType> autoBattleMapId in GetAutoBattleMapIds())
		{
			if (!AzurWorld.service.map.IsObjectComplete(autoBattleMapId.Key))
			{
				nextWorldMapId.value = autoBattleMapId.Key;
				nextWorldObjectType.value = autoBattleMapId.Value;
				break;
			}
		}
		return nextWorldMapId.value > 0;
	}

	private List<KeyValuePair<int, EWorldObjectType>> GetAutoBattleMapIds()
	{
		if (autoBattleMapIds != null)
		{
			return autoBattleMapIds;
		}
		autoBattleMapIds = new List<KeyValuePair<int, EWorldObjectType>>();
		int curWorldId = AzurWorld.Instance.CurWorldId;
		Dictionary<int, int> autoIndexes = new Dictionary<int, int>();
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(curWorldId);
		for (int i = 0; i < worldMapsByCityId.Count; i++)
		{
			int num = worldMapsByCityId.get_Item(i);
			TDWorldmap data = TDWorldmapTable.GetData(num, curWorldId);
			string expandParam = data.GetExpandParam("autoBattleIndex");
			if (string.IsNullOrEmpty(expandParam))
			{
				continue;
			}
			if (!int.TryParse(expandParam, out var result))
			{
				MJLog.LogError("自动战斗索引解析失败，worldMapId：{0} ", num, ELogModule.Dungeon);
				continue;
			}
			autoIndexes.Add(num, result);
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			EWorldObjectType value = EWorldObjectType.None;
			if (data2 != null)
			{
				value = data2.ObjectType;
			}
			autoBattleMapIds.Add(new KeyValuePair<int, EWorldObjectType>(num, value));
		}
		autoBattleMapIds.Sort((KeyValuePair<int, EWorldObjectType> a, KeyValuePair<int, EWorldObjectType> b) => autoIndexes.get_Item(a.Key).CompareTo(autoIndexes.get_Item(b.Key)));
		return autoBattleMapIds;
	}
}
