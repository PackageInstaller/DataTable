using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ClientLevelUnitBindSystem : MonoUpdateSystemBase<Game>
{
	public ClientLevelUnitBindSystem()
		: base((IMatcher)null)
	{
	}

	public override void MonoUpdate(float deltaTime)
	{
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		LevelUnitBindComponent singletonComponent = world.GetSingletonComponent<LevelUnitBindComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		IPbConfigService service = world.GetService<IPbConfigService>(EServiceType.PbConfig);
		if (service == null)
		{
			return;
		}
		TbLevelUnitBindInstance tbLevelUnitBindInstance = service.GetTables().TbLevelUnitBindInstance;
		foreach (KeyValuePair<int, Dictionary<int, List<ILevelUnitBindRendBranchData>>> item in singletonComponent.GetAllRendDic)
		{
			UpdateByInstanceId(world, tbLevelUnitBindInstance, item.Key, item.Value);
		}
	}

	private void UpdateByInstanceId(World _world, TbLevelUnitBindInstance _allXlsData, int _instanceId, Dictionary<int, List<ILevelUnitBindRendBranchData>> _allGroupOfInstancId)
	{
		LevelUnitBindInstance levelUnitBindInstance = _allXlsData.Get(_instanceId);
		if (levelUnitBindInstance == null)
		{
			return;
		}
		foreach (KeyValuePair<int, List<ILevelUnitBindRendBranchData>> item in _allGroupOfInstancId)
		{
			UpdateByGroupId(_world, levelUnitBindInstance, item.Key, item.Value);
		}
	}

	private void UpdateByGroupId(World _world, LevelUnitBindInstance _instanceXls, int _groupId, List<ILevelUnitBindRendBranchData> _allBranchData)
	{
		ELevelUnitBindRendType rendBindType = (ELevelUnitBindRendType)_instanceXls.RendBindType;
		foreach (ILevelUnitBindRendBranchData _allBranchDatum in _allBranchData)
		{
			if (rendBindType == ELevelUnitBindRendType.LineRenderUp)
			{
				UpdateBranchData_LineRenderUp(_world, _instanceXls, _allBranchDatum as LevelUnitBindBranchData);
			}
		}
	}

	private void UpdateBranchData_LineRenderUp(World _world, LevelUnitBindInstance _instanceXls, LevelUnitBindBranchData _branchData)
	{
		List<LevelUnitBranchNodeData> nodeList = _branchData.GetNodeList();
		if (nodeList.Count < 2)
		{
			_branchData.DeSpawnLineRenderer();
			return;
		}
		int num = 0;
		List<Vector3> list = CollectionPool<List<Vector3>, Vector3>.Get();
		for (int i = 0; i < nodeList.Count; i++)
		{
			Entity entity = _world.GetEntity(nodeList.get_Item(i).EntityId);
			if (entity == null)
			{
				continue;
			}
			CombatActor combatActor = PawnUtil.GetCombatActor(entity);
			if (combatActor != null)
			{
				IEntityActor entityActor = entity.GetEntityActor<IEntityActor>();
				if (entityActor != null && entityActor is IColliderDetail colliderDetail)
				{
					Vector3 item = combatActor.GetLogicPos().ToVector3() + new Vector3(0f, 0.5f * colliderDetail.GetHeight(), 0f);
					list.Add(item);
					num++;
				}
			}
		}
		if (num < 2)
		{
			_branchData.DeSpawnLineRenderer();
			CollectionPool<List<Vector3>, Vector3>.Release(list);
			return;
		}
		LineRenderer[] lineRendererArr = _branchData.GetLineRendererArr();
		if (lineRendererArr == null)
		{
			_branchData.SpawnLineRenderer(_instanceXls.RendBindResPath);
		}
		if (lineRendererArr == null)
		{
			return;
		}
		LineRenderer[] array = lineRendererArr;
		foreach (LineRenderer lineRenderer in array)
		{
			lineRenderer.positionCount = num;
			for (int k = 0; k < num; k++)
			{
				lineRenderer.SetPosition(k, list.get_Item(k));
			}
		}
		CollectionPool<List<Vector3>, Vector3>.Release(list);
	}
}
