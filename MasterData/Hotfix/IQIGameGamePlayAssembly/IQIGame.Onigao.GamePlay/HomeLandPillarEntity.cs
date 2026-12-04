using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandPillarEntity : HomeLandFurnitureEntity
{
	public const int PillarHeight = 10;

	public static readonly Vector2Int PillarSize = new Vector2Int(1, 3);

	public static readonly Vector2Int JunctionSize = new Vector2Int(1, 1);

	public const string PillarPrefabPath = "Res/03_Prefabs/HomeLand/Furniture/Pillar.prefab";

	public const string CornerPrefabPath = "Res/03_Prefabs/HomeLand/Furniture/PillarCorner.prefab";

	public const string TJunctionPrefabPath = "Res/03_Prefabs/HomeLand/Furniture/PillarTJunction.prefab";

	public const string CrossPrefabPath = "Res/03_Prefabs/HomeLand/Furniture/PillarCross.prefab";

	private static readonly HomeLandWallPieceTopologyConfig StraightWallTopologyConfig = HomeLandWallTopologyConfigFactory.CreateStraight(0, PillarSize, 20, -1, activateWithoutConnections: true);

	private static readonly HomeLandWallPieceTopologyConfig CornerWallTopologyConfig = HomeLandWallTopologyConfigFactory.CreateCorner(1, JunctionSize, 20, -1, activateWithoutConnections: true);

	private static readonly HomeLandWallPieceTopologyConfig TJunctionWallTopologyConfig = HomeLandWallTopologyConfigFactory.CreateTJunction(2, JunctionSize, 20, -1, activateWithoutConnections: true);

	private static readonly HomeLandWallPieceTopologyConfig CrossWallTopologyConfig = HomeLandWallTopologyConfigFactory.CreateCross(3, JunctionSize, 20, connectedAtCenter: true, -1, activateWithoutConnections: true);

	public HomeLandWallShape WallShape => homeLandEntityData?.wallShape ?? HomeLandWallShape.Straight;

	public bool CanStretch => WallShape == HomeLandWallShape.Straight;

	protected virtual Vector2Int PillarEntitySize => GetSize(WallShape);

	protected virtual HomeLandWallPieceTopologyConfig WallTopologyConfig => WallShape switch
	{
		HomeLandWallShape.Corner => CornerWallTopologyConfig, 
		HomeLandWallShape.TJunction => TJunctionWallTopologyConfig, 
		HomeLandWallShape.Cross => CrossWallTopologyConfig, 
		_ => StraightWallTopologyConfig, 
	};

	public bool VirtualWallVisible { get; private set; } = true;

	public override int Height => 10;

	public Vector2Int CenterPosition2 => entityMeshPos * 2 + ((Direction == HomeLandEntityDirection.Up || Direction == HomeLandEntityDirection.Down) ? entitySize : new Vector2Int(entitySize.y, entitySize.x));

	public HomeLandWallPiecePlacement WallPlacement => new HomeLandWallPiecePlacement(id, Floor, entityMeshPos, (int)Direction, WallTopologyConfig);

	protected override void Init(HomeLandEntityData homeLandEntityData)
	{
		if (!Enum.IsDefined(typeof(HomeLandWallShape), homeLandEntityData.wallShape))
		{
			homeLandEntityData.wallShape = HomeLandWallShape.Straight;
		}
		homeLandEntityData.size = PillarEntitySizeFor(homeLandEntityData.wallShape);
		base.Init(homeLandEntityData);
		canInteract = false;
	}

	public static Vector2Int GetSize(HomeLandWallShape wallShape)
	{
		return PillarEntitySizeFor(wallShape);
	}

	private static Vector2Int PillarEntitySizeFor(HomeLandWallShape wallShape)
	{
		if (wallShape != HomeLandWallShape.Straight)
		{
			return JunctionSize;
		}
		return PillarSize;
	}

	public new static HomeLandPillarEntity CreateBuilding(HomeLandEntityData homeLandEntityData)
	{
		HomeLandPillarEntity homeLandPillarEntity = ClassPool<HomeLandPillarEntity>.Get();
		homeLandPillarEntity.Init(homeLandEntityData);
		homeLandPillarEntity.OnEntityCreate();
		return homeLandPillarEntity;
	}

	public override async UniTask LoadAndInstantiate()
	{
		await base.LoadAndInstantiate();
		PresentationEntity?.SetVisible(VirtualWallVisible);
		Singleton<HomeLandModule>.Instance.homeLandController?.entityCtrl?.RefreshVirtualWallVisibility(this);
	}

	public void SetVirtualWallVisible(bool visible)
	{
		bool flag = VirtualWallVisible != visible;
		VirtualWallVisible = visible;
		PresentationEntity?.SetVisible(visible);
		if (flag)
		{
			RefreshMountedPresentations();
		}
	}

	public void SetStretchPlacement(Vector2Int position, HomeLandEntityDirection direction)
	{
		entityDirection = direction;
		entityMeshPos = position;
		isDirty = true;
		CheckTempPosValid();
		PresentationEntity?.UpdatePosition();
		RefreshMountedPresentations();
		Singleton<HomeLandModule>.Instance.SetWallStateDirty();
	}

	public override void LogicMove(Vector2Int meshPos)
	{
		Vector2Int vector2Int = entityMeshPos;
		base.LogicMove(meshPos);
		if (entityMeshPos != vector2Int)
		{
			RefreshMountedPresentations();
			Singleton<HomeLandModule>.Instance.SetWallStateDirty();
		}
	}

	public override void Rotate(Vector2 pivotPoint)
	{
		Vector2Int vector2Int = entityMeshPos;
		HomeLandEntityDirection homeLandEntityDirection = entityDirection;
		base.Rotate(pivotPoint);
		if (entityMeshPos != vector2Int || entityDirection != homeLandEntityDirection)
		{
			RefreshMountedPresentations();
			Singleton<HomeLandModule>.Instance.SetWallStateDirty();
		}
	}

	public override bool EditEnd(bool save)
	{
		bool flag = base.EditEnd(save);
		if (flag && !save)
		{
			RefreshMountedPresentations();
		}
		if (flag)
		{
			Singleton<HomeLandModule>.Instance.SetWallStateDirty();
		}
		return flag;
	}

	public override string GetEntityLoadPath()
	{
		return WallShape switch
		{
			HomeLandWallShape.Corner => "Res/03_Prefabs/HomeLand/Furniture/PillarCorner.prefab", 
			HomeLandWallShape.TJunction => "Res/03_Prefabs/HomeLand/Furniture/PillarTJunction.prefab", 
			HomeLandWallShape.Cross => "Res/03_Prefabs/HomeLand/Furniture/PillarCross.prefab", 
			_ => "Res/03_Prefabs/HomeLand/Furniture/Pillar.prefab", 
		};
	}

	private void RefreshMountedPresentations()
	{
		Singleton<HomeLandModule>.Instance.homeLandController.entityCtrl.RefreshVirtualWallMountedPresentations(id);
	}

	public override void OnPoolReset()
	{
		VirtualWallVisible = true;
		base.OnPoolReset();
	}
}
