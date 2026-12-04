using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public struct LevelEntityCtorData
{
	public bool isSaveData;

	public bool isNonpersistent;

	public int mcid;

	public bool isActive;

	public bool isObstacleActive;

	public bool isCheckPointActive;

	public Vector3Int initDirEuler;

	public byte interactType;

	public Vector3Int position;

	public IReadOnlyList<ushort> tags;

	public IReadOnlyList<int> services;

	public List<bool> elevatorFloorActive;

	public int bindEffectResId;

	public int effectBindPoint;

	public int loopAudioCid;

	public int routineActCid;

	public List<int> areaEffectCids;

	public List<LevelBuffPOD> savedBuffs;

	public int defaultAnimation;

	public int customEntityCid;

	public string behavScriptName;

	public Dictionary<long, bool> serviceUnitEnabled;

	public int execCount;

	public int customMapUIEntityCid;

	public bool isRemoved;

	public LevelEntityCtorData(LevelEntityConfig config)
	{
		isSaveData = false;
		isNonpersistent = config.isNonpersistent;
		mcid = config.id;
		isActive = config.isActive;
		defaultAnimation = config.defaultAnimation;
		isObstacleActive = config.isObstacleActive;
		initDirEuler = config.initDirEuler;
		interactType = config.interactType;
		position = config.position;
		tags = config.tags;
		services = config.services;
		customEntityCid = 0;
		behavScriptName = config.behavScriptName;
		serviceUnitEnabled = null;
		execCount = 0;
		customMapUIEntityCid = -1;
		isRemoved = false;
		IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> paramMap = config.paramMap;
		isCheckPointActive = false;
		if (paramMap.TryGetValue(EntityDynamicParamType.CheckPoint, out var value))
		{
			EntityParamCheckPoint entityParamCheckPoint = value as EntityParamCheckPoint;
			isCheckPointActive = entityParamCheckPoint.isActive;
		}
		elevatorFloorActive = null;
		if (paramMap.TryGetValue(EntityDynamicParamType.Elevator, out value))
		{
			EntityParamElevator entityParamElevator = value as EntityParamElevator;
			elevatorFloorActive = new List<bool>(entityParamElevator.floors.Count);
			for (int i = 0; i < entityParamElevator.floors.Count; i++)
			{
				elevatorFloorActive.Add(entityParamElevator.floors.get_Item(i).isActive);
			}
		}
		bindEffectResId = 0;
		effectBindPoint = 0;
		if (paramMap.TryGetValue(EntityDynamicParamType.BindEffect, out value))
		{
			EntityParamBindEffect entityParamBindEffect = value as EntityParamBindEffect;
			bindEffectResId = entityParamBindEffect.effectResId;
			effectBindPoint = entityParamBindEffect.bindCid;
		}
		loopAudioCid = 0;
		if (paramMap.TryGetValue(EntityDynamicParamType.Audio, out value))
		{
			EntityParamAudio entityParamAudio = value as EntityParamAudio;
			loopAudioCid = entityParamAudio.defaultAudioCid;
		}
		routineActCid = 0;
		areaEffectCids = null;
		savedBuffs = null;
	}

	public LevelEntityCtorData(LevelEntityPOD pod)
	{
		isSaveData = true;
		isNonpersistent = false;
		mcid = pod.normal.mcid;
		isActive = pod.isActive;
		isObstacleActive = pod.normal.isObstacleActive;
		isCheckPointActive = pod.normal.isCheckPointActive;
		initDirEuler = Vector3Int.FromIntEuler(pod.dirEuler);
		interactType = pod.normal.interactType;
		position = new Vector3Int(pod.x, pod.y, pod.z);
		tags = pod.normal.tags;
		services = pod.normal.services;
		elevatorFloorActive = pod.normal.elevatorFloorActive;
		bindEffectResId = pod.normal.bindEffectRes;
		effectBindPoint = pod.normal.effectBindPoint;
		loopAudioCid = pod.normal.loopAudio;
		routineActCid = pod.normal.routineActCid;
		areaEffectCids = pod.normal.areaEffectCids;
		savedBuffs = pod.normal.buffs;
		defaultAnimation = pod.normal.curAnimationCid;
		customEntityCid = pod.normal.customEntityCid;
		behavScriptName = pod.normal.behavScriptName;
		serviceUnitEnabled = pod.normal.serviceUnitEnabled;
		execCount = pod.normal.execCount;
		customMapUIEntityCid = pod.normal.customMapUIEntityCid;
		isRemoved = pod.IsRemoved;
	}
}
