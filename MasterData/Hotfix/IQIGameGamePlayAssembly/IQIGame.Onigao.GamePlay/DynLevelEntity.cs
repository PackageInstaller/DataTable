using System.Collections.Generic;
using CfgTable;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class DynLevelEntity : BaseDynLevelEntity
{
	private CfgPhysicalEntity _cfgCustomEntity;

	private CfgPhysicalEntity _cfgOriginalEntity;

	private int _customMapUIEntityCid = -1;

	private string _name;

	public LevelEntityConfig levelEntityConfig { get; protected set; }

	public bool isElevator { get; private set; }

	public override int mcid => levelEntityConfig.id;

	public override int mapSymbolCid
	{
		get
		{
			if (_customMapUIEntityCid == -1)
			{
				return levelEntityConfig.mapUIEntityCid;
			}
			return _customMapUIEntityCid;
		}
	}

	public override IReadOnlyList<int> offeredQuests
	{
		get
		{
			if (levelEntityConfig.paramMap.TryGetValue(EntityDynamicParamType.QuestList, out var value))
			{
				return (value as EntityParamQuest).offerQuests;
			}
			return null;
		}
	}

	public CfgPhysicalEntity cfgLevelEntity
	{
		get
		{
			if (_cfgCustomEntity == null)
			{
				return _cfgOriginalEntity;
			}
			return _cfgCustomEntity;
		}
	}

	public HashSet<ushort> tags { get; protected set; } = new HashSet<ushort>();

	public bool active { get; private set; }

	public float maxDisToCenter { get; protected set; }

	public byte interactType { get; protected set; }

	public int curAnimationCid { get; set; }

	public bool isObstacleActive { get; protected set; }

	public bool isCheckPointActive { get; protected set; }

	public int execCount { get; protected set; }

	public int bindEffectResId { get; protected set; }

	public int effectBindPoint { get; protected set; }

	public int loopAudio { get; set; }

	public HashSet<int> areaEffectCids { get; private set; }

	public bool activateWallActionPlay
	{
		get
		{
			if (cfgLevelEntity != null)
			{
				return cfgLevelEntity.ActivateWallActionPlay;
			}
			return false;
		}
	}

	public bool InteractiveIcon
	{
		get
		{
			if (cfgLevelEntity != null)
			{
				return !cfgLevelEntity.NoInteractiveIcon;
			}
			return false;
		}
	}

	public override bool isIgnoreGroundAdjust
	{
		get
		{
			if (!levelEntityConfig.IsIgnoreGroundAdjust())
			{
				return levelEntityConfig.ignoreNavAdjust;
			}
			return true;
		}
	}

	public LevelBuffHolder buffHolder { get; private set; }

	public string name
	{
		get
		{
			if (_name == null)
			{
				if (levelEntityConfig == null || levelEntityConfig.infoCid == 0)
				{
					_name = string.Empty;
				}
				else
				{
					CfgLevelEntityInfo cfgLevelEntityInfo = TableCenter.levelEntityInfo.Get(levelEntityConfig.infoCid);
					_name = cfgLevelEntityInfo.Name;
				}
			}
			return _name;
		}
	}

	private DynLevelEntity()
	{
	}

	public virtual void InitByPOD(LevelEntityPOD pod)
	{
		id = pod.id;
		int key = pod.normal.mcid;
		buffHolder = new LevelBuffHolder(LevelBuffHostType.Entity, id);
		if (LevelPlayUtil.GetRegionPackConfig().gamePlayConfig.entityMap.TryGetValue(key, out var value))
		{
			levelEntityConfig = value;
			isElevator = value.paramMap.ContainsKey(EntityDynamicParamType.Elevator);
		}
		if (value.entityCid > 0)
		{
			_cfgOriginalEntity = TableCenter.physicalEntity.Get(value.entityCid);
		}
		maxDisToCenter = ((value.obstacle != null) ? GameMathUtil.LogicValue2Float(value.obstacle.maxDisToCenter) : 0f);
		UpdateByPOD(pod);
	}

	public virtual void UpdateByPOD(LevelEntityPOD pod)
	{
		if (pod.normal != null)
		{
			interactType = pod.normal.interactType;
			curAnimationCid = pod.normal.curAnimationCid;
			isObstacleActive = pod.normal.isObstacleActive;
			tags.Clear();
			tags.AddRange(pod.normal.tags);
			UpdateCheckPointActive(pod.normal.isCheckPointActive);
		}
		UpdatePos(pod.x, pod.y, pod.z);
		active = pod.isActive;
		dirEuler = pod.dirEuler;
		execCount = pod.normal.execCount;
		bindEffectResId = pod.normal.bindEffectRes;
		effectBindPoint = pod.normal.effectBindPoint;
		loopAudio = pod.normal.loopAudio;
		_customMapUIEntityCid = pod.normal.customMapUIEntityCid;
		CfgPhysicalEntity cfgCustomEntity = null;
		if (pod.normal.customEntityCid != 0)
		{
			cfgCustomEntity = TableCenter.physicalEntity.Get(pod.normal.customEntityCid);
		}
		_cfgCustomEntity = cfgCustomEntity;
		if (pod.normal.areaEffectCids.Count > 0)
		{
			if (areaEffectCids == null)
			{
				HashSet<int> hashSet = (areaEffectCids = new HashSet<int>());
			}
			areaEffectCids.Clear();
			areaEffectCids.AddRange(pod.normal.areaEffectCids);
		}
	}

	public void ChangeAreaEffect(int effectId, bool isAdd)
	{
		if (isAdd)
		{
			if (areaEffectCids == null)
			{
				HashSet<int> hashSet = (areaEffectCids = new HashSet<int>());
			}
			areaEffectCids.Add(effectId);
		}
		else
		{
			areaEffectCids?.Remove(effectId);
		}
	}

	public void SetInteractType(byte type)
	{
		interactType = type;
	}

	public void UpdateObstacleActive(bool isActive)
	{
		isObstacleActive = isActive;
	}

	public void SetActive(bool active)
	{
		this.active = active;
	}

	public void UpdateCheckPointActive(bool isActive)
	{
		isCheckPointActive = isActive;
	}

	public static DynLevelEntity CreateByPOD(LevelEntityPOD pod)
	{
		DynLevelEntity dynLevelEntity = new DynLevelEntity();
		dynLevelEntity.InitByPOD(pod);
		return dynLevelEntity;
	}

	public void ClearEffect()
	{
		bindEffectResId = 0;
		effectBindPoint = 0;
	}

	public void ChangeCustomEntityCid(int entityCid)
	{
		_cfgCustomEntity = ((entityCid == 0) ? null : TableCenter.physicalEntity.Get(entityCid));
	}

	public int GetRoomId()
	{
		if (levelEntityConfig.paramMap.TryGetValue(EntityDynamicParamType.MapRoom, out var value))
		{
			return (value as EntityParamMapRoom).roomId;
		}
		return 0;
	}

	public void SetCustomMapUIEntityCid(int mapUIEntityCid)
	{
		_customMapUIEntityCid = mapUIEntityCid;
	}

	public override void Dispose()
	{
		buffHolder?.Dispose();
		buffHolder = null;
	}
}
