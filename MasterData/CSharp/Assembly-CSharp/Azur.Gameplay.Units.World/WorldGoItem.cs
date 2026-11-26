using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World.Utilities;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units.World;

public class WorldGoItem : WorldUnit
{
	private Dictionary<int, string> m_InteractDataDict = new Dictionary<int, string>();

	private WorldInteractCustomData m_InteractCustomData;

	private WorldInstance m_WorldGoItemInstance;

	public WorldInstance WorldGoItemInstance => m_WorldGoItemInstance;

	public override string ClassName => "WorldGoItem";

	protected override void OnWorldInstanceCreated(IWorldInstance entity)
	{
		base.OnWorldInstanceCreated(entity);
		WorldInstance worldInstance = entity as WorldInstance;
		if (!(worldInstance == null))
		{
			m_WorldGoItemInstance = worldInstance;
			AzurWorld.Instance.SetGameObjectAttachToNode(worldInstance.gameObject, "[Node-Item]");
			GetComponent<InteractionComponent>()?.RefreshInteract();
			CheckAddInteract(worldInstance);
		}
	}

	private void CheckAddInteract(WorldInstance worldInstance)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldInstance.spawnerId);
		if (data == null)
		{
			return;
		}
		List<int> ineractOps = data.GetIneractOps();
		if (ineractOps.Count == 0)
		{
			return;
		}
		List<List<string>> ineractParams = data.GetIneractParams();
		for (int i = 0; i < ineractOps.Count; i++)
		{
			int num = ineractOps.get_Item(i);
			if (!(TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(num) == null))
			{
				string param = string.Empty;
				if (ineractParams.Count > i && ineractParams.get_Item(i).Count > 0)
				{
					param = ineractParams.get_Item(i).get_Item(ineractParams.get_Item(i).Count - 1);
				}
				DynamicInteract dynamicInteract = new DynamicInteract
				{
					id = num,
					param = param
				};
				AddInteraction(num);
			}
		}
	}

	public void AddInteraction(int interactId, IClass host = null, string param = null, bool checkConflict = false)
	{
		if (!(WorldGoItemInstance?.gameObject == null))
		{
			AzurWorld.InteractMgr.AddMonoInteractByConfigId(WorldGoItemInstance.gameObject, interactId, (IClass)null, param, checkConflict);
		}
	}

	public void AddCustomInteraction(WorldInteractCustomData data)
	{
		if (!(WorldGoItemInstance?.gameObject == null))
		{
			AzurWorld.InteractMgr.AddMonoInteractByConfigId(WorldGoItemInstance.gameObject, data.interactId, (IClass)null, (string)null, false)?.InitCustomData(data);
		}
	}

	protected override void OnAOIItemGoOutOfRange(IAOIItem aoiItem)
	{
		base.OnAOIItemGoOutOfRange(aoiItem);
		GetComponent<InteractionComponent>()?.RemoveInteract();
		m_InteractDataDict.Clear();
		m_WorldGoItemInstance = null;
	}

	public override bool TryGetAOIObjectCreateData(out AOIBaseInfo aoiCreateData, out WorldInstanceCreationData creationData)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		aoiCreateData = default;
		aoiCreateData.pos = BornPos;
		aoiCreateData.isAlways = m_CreateDataCache.alwaysShow;
		aoiCreateData.itemRangeCallbacks = this;
		aoiCreateData.aoiRange = data.aoiRange;
		aoiCreateData.ignoreAoiHeightLimit = data.aoiHeight;
		switch (BasicType)
		{
		case EWorldBasicType.None:
			aoiCreateData.logicType = EAOILogicType.GameObject;
			break;
		case EWorldBasicType.Item:
			aoiCreateData.logicType = EAOILogicType.Item;
			break;
		case EWorldBasicType.NPC:
			aoiCreateData.logicType = EAOILogicType.Npc;
			break;
		}
		if (WorldObjectDefine.aoiLogicMap.TryGetValue(ObjectType, out var value))
		{
			aoiCreateData.logicType = value;
		}
		creationData = m_CreateDataCache.ParseEntityCreateData();
		WorldLoadPriorityUtility.TryGetLoadPriority(WorldMapId, SpawnerId, Dynamic, out var loadPriority);
		creationData.loadPriority = loadPriority;
		creationData.worldUnitId = id;
		creationData.objectType = ObjectType;
		creationData.basicType = BasicType;
		creationData.dynamic = Dynamic;
		creationData.callback = this;
		return true;
	}
}
