using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LevelHeroEntity : BaseEntity
{
	public LevelEntity houseEntity;

	public Vector3Logic enterPhysicAreaPos;

	public HashSet<LevelEntity> inAoiRangeEntities = new HashSet<LevelEntity>();

	public HashSet<LevelEntity> aoiEntities = new HashSet<LevelEntity>();

	private Dictionary<int, float> _entityRangeLvMapPrev = new Dictionary<int, float>();

	private Dictionary<int, float> _entityRangeLvMapNow = new Dictionary<int, float>();

	private int _areaEntityId;

	public LevelPlayer player { get; set; }

	public Vector3Logic obbSize { get; } = new Vector3Logic(10f, 100f, 10f);

	public CfgPhysicalEntity cfgEntity { get; private set; }

	public bool isUndetectable
	{
		get
		{
			if (!player.isUndetectable)
			{
				return isOccupied;
			}
			return true;
		}
	}

	public override bool isNavAgent => ObstacleId != 0;

	public LevelEntity areaEntity => region.GetEntityById(_areaEntityId);

	public static LevelHeroEntity CreateFromPool(int id)
	{
		LevelHeroEntity levelHeroEntity = ClassPool.Get<LevelHeroEntity>();
		levelHeroEntity.id = id;
		return levelHeroEntity;
	}

	public static LevelHeroEntity CreateFromPool(LevelEntityPOD entityPOD)
	{
		LevelHeroEntity levelHeroEntity = CreateFromPool(entityPOD.id);
		levelHeroEntity.position = new Vector3Logic(entityPOD.x, entityPOD.y, entityPOD.z);
		return levelHeroEntity;
	}

	public void Init(LevelPlayer player, int skinCid)
	{
		this.player = player;
		UpdateSkin(skinCid);
		isActive = true;
	}

	public void UpdateSkin(int skinCid)
	{
		if (skinCid == 0)
		{
			LogicLog.LogError("更新英雄实体皮肤数据出错：skinCid == 0。");
			return;
		}
		CfgSkin cfgSkin = TableCenter.skin.Get(skinCid);
		CfgPhysicalEntity cfgPhysicalEntity = (cfgEntity = TableCenter.physicalEntity.Get(cfgSkin.Model));
		defaultMoveSpeed = cfgPhysicalEntity.DefaultSpeed;
	}

	public void SetRegion(LevelRegion region)
	{
		_region = region;
	}

	public override void LogicOnUpdate()
	{
	}

	public bool Teleport(Vector3Logic targetPosition)
	{
		return TeleportInNavMesh(targetPosition);
	}

	public bool ClientMove(Vector3Logic targetPosition)
	{
		if (navigator.isPhysical)
		{
			if (navigator.IsInPhysicalArea(targetPosition, out var rolePosY))
			{
				targetPosition.y = rolePosY;
				UpdateMove(targetPosition);
				return true;
			}
			return false;
		}
		if (MoveInNavMesh(targetPosition))
		{
			return true;
		}
		return false;
	}

	public bool MoveInNavMesh(Vector3Logic position)
	{
		return InnerMoveInNavMesh(position, EntityMoveDirType.KeepVertical);
	}

	public void EntityDisNowToPrev()
	{
		_entityRangeLvMapPrev.Clear();
		foreach (KeyValuePair<int, float> item in _entityRangeLvMapNow)
		{
			_entityRangeLvMapPrev.Add(item.Key, item.Value);
		}
		_entityRangeLvMapNow.Clear();
	}

	public void UpdateEntityDisForTrig(int entityId, float sqrDistance)
	{
		_entityRangeLvMapNow.Add(entityId, sqrDistance);
	}

	public float GetPrevEntityDisFromMe(int entityId)
	{
		if (_entityRangeLvMapPrev.TryGetValue(entityId, out var value))
		{
			return value;
		}
		return -1f;
	}

	public void SetAreaEntityId(int value)
	{
		_areaEntityId = value;
	}

	public void ClearAOIEntities()
	{
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		list.AddRange(inAoiRangeEntities);
		foreach (LevelEntity item in list)
		{
			RemoveFromAOIRange(item);
		}
		ListPool<LevelEntity>.Put(list);
	}

	public override void OccupiedBy(EntityOccupationStatus status, int param, object objParam, BaseEntity interactingEntity, bool pauseOtherActionIfCan)
	{
		long num = Occupations2Long();
		base.OccupiedBy(status, param, objParam, interactingEntity, pauseOtherActionIfCan);
		long num2 = Occupations2Long();
		if (num != num2)
		{
			region.UpdatePlayerOccupation(player, num2);
		}
	}

	public override void ReleaseOccupation(EntityOccupationStatus status)
	{
		long num = Occupations2Long();
		base.ReleaseOccupation(status);
		long num2 = Occupations2Long();
		if (num != num2)
		{
			region.UpdatePlayerOccupation(player, num2);
		}
	}

	public override void ClearOccupation(bool mutually)
	{
		long num = Occupations2Long();
		base.ClearOccupation(mutually);
		long num2 = Occupations2Long();
		if (num != num2)
		{
			region.UpdatePlayerOccupation(player, num2);
		}
	}

	public override IPOD GeneratePOD()
	{
		LevelEntityPOD levelEntityPOD = new LevelEntityPOD
		{
			id = id,
			x = (int)position.x,
			y = (int)position.y,
			z = (int)position.z
		};
		Vector3Logic vector3Logic = Vector3Logic.DirectionToEulerXy(dir);
		levelEntityPOD.dirEuler = Vector3Int.ToIntEuler(vector3Logic);
		levelEntityPOD.type = LevelEntityType.Hero;
		levelEntityPOD.hero = new LevelHeroEntityPOD
		{
			playerId = player.logicPlayer.id
		};
		return levelEntityPOD;
	}

	public bool IsInFreezeMoveOccupationStatus()
	{
		EntityOccupationStatus[] forbiddenMoveOcArr = ShareLevelConst.ForbiddenMoveOcArr;
		foreach (EntityOccupationStatus status in forbiddenMoveOcArr)
		{
			if (IsInOccupation(status))
			{
				return true;
			}
		}
		return false;
	}

	public void AddToAOIRange(LevelEntity entity)
	{
		if (entity != null && entity.isAvailable && !entity.HasDynamicParam(EntityDynamicParamType.Area) && inAoiRangeEntities.Add(entity))
		{
			entity.OnAOIRangeEnter(player.id);
		}
	}

	public void RemoveFromAOIRange(LevelEntity entity)
	{
		aoiEntities.Remove(entity);
		if (inAoiRangeEntities.Remove(entity))
		{
			entity.OnAOIRangeExit(player.id);
		}
	}

	public bool RefreshAOIEntity(LevelEntity entity, out bool isInAOI)
	{
		isInAOI = entity.isAvailable && !entity.isTemporarilyHidden && inAoiRangeEntities.Contains(entity);
		if (!isInAOI)
		{
			return aoiEntities.Remove(entity);
		}
		return aoiEntities.Add(entity);
	}

	public override void OnReset()
	{
		ClearAOIEntities();
		base.OnReset();
		player = null;
		cfgEntity = null;
		aoiEntities.Clear();
		inAoiRangeEntities.Clear();
		_entityRangeLvMapPrev.Clear();
		_entityRangeLvMapNow.Clear();
		_areaEntityId = 0;
		houseEntity = null;
		enterPhysicAreaPos = default;
	}
}
