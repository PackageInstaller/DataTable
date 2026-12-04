using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class LevelPlayBaseEntity : TViewReusableEntity, IConditionEntityPropTypeFetcher, IQuadTreeObject, IBVHObject2D
{
	private Vector2 _qtPos;

	public override int id => GetDynEntityData().id;

	public override int mcid => GetDynEntityData().mcid;

	public override int mapUIEntityCid => GetDynEntityData().mapSymbolCid;

	public override IReadOnlyList<int> offeredQuests => GetDynEntityData()?.offeredQuests;

	public abstract bool active { get; }

	public abstract float x { get; }

	public abstract float y { get; }

	public abstract float z { get; }

	public abstract int dirEuler { get; }

	public override byte interactType { get; }

	public override CfgPhysicalEntity cfgEntity { get; }

	public virtual BVHBounds2D bvhBounds
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public uint bvhQueryId { get; set; }

	public Vector2 quadTreePos
	{
		get
		{
			return _qtPos;
		}
		set
		{
			_qtPos = value;
		}
	}

	public override Vector3 unityPosOfData => GameMathUtil.LogicPos2UnityPos(x, y, z);

	public override Quaternion unityRotationOfData => GameMathUtil.IntEuler2Quaternion(GetDynEntityData().dirEuler);

	public LevelPlayRegionController regionCtrl => Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl;

	public override TNavigationController navigationCtrl => regionCtrl.navigationCtrl;

	public override bool isPlayerAvatarEntity => false;

	public virtual bool isMannualTrackable => false;

	public int FetchConditionProp(ConditionBlackboard blackboard, ConditionEntityPropType type, IReadOnlyList<int> curValueParams)
	{
		DynLevelEntity dynLevelEntity = GetDynLevelEntity();
		switch (type)
		{
		case ConditionEntityPropType.IsHeroInSight:
			return 0;
		case ConditionEntityPropType.IsStoppedElevator:
			return 0;
		case ConditionEntityPropType.EntityCountWithinDistance:
			return 0;
		case ConditionEntityPropType.ExecCounts:
			return dynLevelEntity.execCount;
		case ConditionEntityPropType.IsObstacleActive:
			if (!dynLevelEntity.isObstacleActive)
			{
				return 0;
			}
			return 1;
		case ConditionEntityPropType.ElevatorCurFloor:
			return this.GetLevelElevatorComponent().floor;
		case ConditionEntityPropType.HaveBuff:
		{
			int buffCid = curValueParams.get_Item(1);
			if (!dynLevelEntity.buffHolder.ContainsBuff(buffCid))
			{
				return 0;
			}
			return 1;
		}
		case ConditionEntityPropType.DistanceToPosition:
		{
			int num = curValueParams.get_Item(1);
			int num2 = curValueParams.get_Item(2);
			int num3 = curValueParams.get_Item(3);
			Vector3 vector = GameMathUtil.LogicPos2UnityPos(num, num2, num3);
			Vector3 vector2 = new Vector3(dynLevelEntity.x, dynLevelEntity.y, dynLevelEntity.z);
			return (int)((vector - vector2).sqrMagnitude * 100f);
		}
		default:
			throw new Exception($"关卡视图层不支持的条件类型：3 - {type}");
		}
	}

	protected virtual void OnEntityCreate()
	{
		EntityAddComponents();
	}

	public abstract void OnEntityBirth();

	public abstract void EntityAddComponents();

	protected bool HasInteractServiceInConfig()
	{
		DynLevelEntity dynLevelEntity = GetDynLevelEntity();
		if (dynLevelEntity == null)
		{
			return false;
		}
		if (dynLevelEntity.levelEntityConfig?.services == null)
		{
			return false;
		}
		LevelGamePlayConfig gamePlayConfig = Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl.cfgRegionPack.gamePlayConfig;
		foreach (int service in dynLevelEntity.levelEntityConfig.services)
		{
			if (gamePlayConfig.services.TryGetValue(service, out var value) && (value.triggerType == ServiceTriggerType.Interact || value.triggerType == ServiceTriggerType.NoServiceTiggeredWhenInteract) && value.serviceUnits.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	public virtual DynLevelEntity GetDynLevelEntity()
	{
		return null;
	}

	public virtual BaseDynLevelEntity GetDynEntityData()
	{
		return GetDynLevelEntity();
	}

	public virtual LevelBuffHolder GetBuffHolder()
	{
		return null;
	}

	public virtual void SyncEntityPos(Vector3Logic curPos, Vector3Logic pathPoint1, Vector3Logic? pathPoint2, float speedRatio, EntityMoveDirType dirType, LevelMoveReason reason)
	{
		UpdatePosToDynEntity(curPos);
	}

	public override void UpdatePosToData(Vector3 position)
	{
		Vector3Logic logicPos = GameMathUtil.UnityPos2LogicPos(position);
		UpdatePosToDynEntity(logicPos);
	}

	protected virtual void UpdatePosToDynEntity(Vector3Logic logicPos)
	{
		GetDynEntityData().UpdatePos(logicPos.x, logicPos.y, logicPos.z);
		regionCtrl.entityCtrl.RefreshEntityLayerData(this);
	}

	public virtual void SetEntityActive(bool active)
	{
	}

	public virtual bool ContainTag(ushort tagId)
	{
		return false;
	}

	public virtual void RefreshQuestState()
	{
	}

	public virtual void ApplyAction(int actionCid)
	{
	}

	public virtual void SetCustomMapUIEntityCid(int mapUIEntityCid)
	{
	}

	public virtual Vector3 GetUnityVec3Pos()
	{
		return GameMathUtil.LogicPos2UnityPos(x, y, z);
	}

	public virtual Vector3 GetRecastVec3Pos()
	{
		return GetUnityVec3Pos();
	}

	public virtual Vector2 GetUnityVec2Pos()
	{
		return GameMathUtil.LogicPos2UnityPosV2(x, z);
	}

	public virtual int GetDefaultSpeed()
	{
		return 0;
	}

	public override void OnPoolReset()
	{
		_qtPos = default;
		bvhQueryId = 0u;
	}
}
