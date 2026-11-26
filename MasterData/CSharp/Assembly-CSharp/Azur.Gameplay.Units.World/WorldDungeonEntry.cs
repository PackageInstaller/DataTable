using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class WorldDungeonEntry : WorldUnit
{
	public override string ClassName => "WorldDungeonEntry";

	protected override void OnCreate(VarList varlist)
	{
		base.OnCreate(varlist);
		GetComponent<MapObjSyncComponent>().onRefresh = OnGroupDataRefresh;
	}

	private void OnGroupDataRefresh(ObjectServerData serverData)
	{
		if (serverData.complete)
		{
			string value = TDWordsTable.GetValue("world_dungeon_csd");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
	}
}
