using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class DynMainCityEntity : BaseDynMainCityEntity
{
	private List<PhasingLayerData> _phasingLayers;

	private PhasingLayerData? _layerData4YieldRule;

	private bool _isVisibleInLayer;

	public override int id => entityConfig.id;

	public override int mcid => entityConfig.id;

	public override int mapUIEntityCid => entityConfig.mapUIEntityCid;

	public override IReadOnlyList<int> offeredQuests
	{
		get
		{
			if (entityConfig.paramMap.TryGetValue(MainCityEntityDynParamType.QuestList, out var value))
			{
				return (value as MainCityDynParamQuest).offerQuests;
			}
			return null;
		}
	}

	public MainCityEntityConfig entityConfig { get; protected set; }

	public CfgMainCityNpc cfgMainCityNpc { get; private set; }

	public CfgPhysicalEntity cfgEntity { get; private set; }

	public bool isAvailable
	{
		get
		{
			if (isActive && meetShowCondition)
			{
				return _isVisibleInLayer;
			}
			return false;
		}
	}

	public bool isActive { get; protected set; }

	public byte interactType { get; protected set; }

	public bool isObstacleActive { get; protected set; }

	public bool isCheckPointActive { get; protected set; }

	public List<Vector3Int> patrolPath { get; protected set; }

	public string behavScriptName { get; private set; }

	public bool meetShowCondition { get; internal set; }

	public DynMainCityEntity(MainCityEntityConfig entityConfig, MainCityNpcData npcSaveData)
	{
		this.entityConfig = entityConfig;
		cfgMainCityNpc = TableCenter.mainCityNpc.Get(entityConfig.npcCid);
		cfgEntity = TableCenter.physicalEntity.Get(cfgMainCityNpc.EntityId);
		isActive = entityConfig.isActive;
		interactType = entityConfig.interactType;
		isObstacleActive = entityConfig.isObstacleActive;
		position = entityConfig.position;
		ClientSetDir(entityConfig.initDirEuler);
		behavScriptName = entityConfig.behavScriptName;
		if (entityConfig.paramMap.TryGetValue(MainCityEntityDynParamType.CheckPoint, out var value))
		{
			MainCityDynParamCheckPoint mainCityDynParamCheckPoint = value as MainCityDynParamCheckPoint;
			isCheckPointActive = mainCityDynParamCheckPoint.isActive;
		}
		else if (entityConfig.paramMap.TryGetValue(MainCityEntityDynParamType.PatrolPath, out value))
		{
			MainCityDynParamPatrolPath mainCityDynParamPatrolPath = value as MainCityDynParamPatrolPath;
			patrolPath = mainCityDynParamPatrolPath.patrolPath.Clone();
		}
		UpdateFromServerData(npcSaveData);
	}

	public void UpdateFromServerData(MainCityNpcData serverData)
	{
		UpdateBaseDataFromServer(serverData);
		if (serverData != null)
		{
			position = serverData.pos;
			if (serverData.dirEuler != null)
			{
				ClientSetDir(new Vector3Int((int)serverData.dirEuler.x, (int)serverData.dirEuler.y, (int)serverData.dirEuler.z));
			}
		}
	}

	public void UpdateBaseDataFromServer(MainCityNpcData serverData)
	{
		if (serverData != null)
		{
			isActive = serverData.active;
			isCheckPointActive = serverData.activeCheckPoint;
		}
	}

	public int GetRoomId()
	{
		if (entityConfig.paramMap.TryGetValue(MainCityEntityDynParamType.MapRoom, out var value))
		{
			return (value as MainCityDynParamMapRoom).roomId;
		}
		return 0;
	}

	public List<PhasingLayerData> GetPhasingLayerData()
	{
		if (_phasingLayers != null)
		{
			return _phasingLayers;
		}
		_phasingLayers = new List<PhasingLayerData>();
		entityConfig.GetPhasingLayerData(_phasingLayers);
		return _phasingLayers;
	}

	public PhasingLayerData GetLayerData4YieldRule()
	{
		if (_layerData4YieldRule.HasValue)
		{
			return _layerData4YieldRule.Value;
		}
		_layerData4YieldRule = entityConfig.GetLayerData4YieldRule();
		return _layerData4YieldRule.Value;
	}

	public void RefreshIsVisibleInLayer()
	{
		_isVisibleInLayer = GameScenePlayUtil.IsEntityVisibleInLayer(GetPhasingLayerData(), GetLayerData4YieldRule());
	}
}
