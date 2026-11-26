using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.World.WorldInteract;

internal sealed class WorldInteractTrackerController
{
	private Dictionary<int, int> s_UnitIdToHeroId;

	public void TryTrackInteraction(WorldInteractObject interact)
	{
		if (interact?.Host == null)
		{
			return;
		}
		WorldEntity worldEntity = interact.Host.GetWorldEntity();
		if (worldEntity == null || !worldEntity.IsValid() || worldEntity.BasicType != EWorldBasicType.NPC)
		{
			return;
		}
		int spawnerId = worldEntity.worldData.spawnerId;
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			return;
		}
		string name = data.name?.value ?? string.Empty;
		int worldMapId = worldEntity.worldData.worldMapId;
		AnnivStatNpcDialogType annivStatNpcDialogType = AnnivStatNpcDialogType.AnnivStatNpcDialogTypeInvalid;
		if (worldMapId > 0)
		{
			annivStatNpcDialogType = AnnivStatNpcDialogType.AnnivStatNpcDialogTypeWorldMapNpc;
			ReportNpc(annivStatNpcDialogType, worldMapId, name);
		}
		else if (AzurWorld.TaskMgr.GetTaskObjectByEntityId(worldEntity.data.entityId) != null)
		{
			int resourceId = data.resourceId;
			CacheHeroLookup();
			if (s_UnitIdToHeroId.TryGetValue(resourceId, out var value))
			{
				annivStatNpcDialogType = AnnivStatNpcDialogType.AnnivStatNpcDialogTypeTaskNpc;
				ReportNpc(annivStatNpcDialogType, value, name);
			}
			else
			{
				annivStatNpcDialogType = AnnivStatNpcDialogType.AnnivStatNpcDialogTypeTaskPassBy;
				ReportNpc(annivStatNpcDialogType, spawnerId, name);
			}
		}
	}

	private void ReportNpc(AnnivStatNpcDialogType npcType, int id, string name)
	{
		AzurWorld.AnniversaryManager.Req_AnnivReportNpcDialog(id, npcType, name);
	}

	private void CacheHeroLookup()
	{
		if (s_UnitIdToHeroId != null)
		{
			return;
		}
		s_UnitIdToHeroId = new Dictionary<int, int>();
		foreach (KeyValuePair<int, TDHero> item in TDBaseTable<TDHeroTable, TDHero, int>.GetInstance())
		{
			TDHero value = item.Value;
			int unitId = value.unitId;
			if (unitId > 0 && !s_UnitIdToHeroId.ContainsKey(unitId))
			{
				s_UnitIdToHeroId.set_Item(unitId, value.id);
			}
		}
	}
}
