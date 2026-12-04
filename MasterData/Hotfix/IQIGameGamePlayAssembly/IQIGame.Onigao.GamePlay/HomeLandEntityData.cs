using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandEntityData : IReusableClass, IPODFactory
{
	public HomeLandEntityType type;

	public HomeLandWallShape wallShape;

	public int id;

	public int cid;

	public Vector2Int position;

	public Vector2Int size;

	public HomeLandEntityDirection direction;

	public int floor;

	public int occupancyLayer;

	public int wallSpanEntityId;

	public int wallSpanSurfaceIndex;

	public HomeLandWallSurfaceSide wallSurfaceSide;

	public uint MaxStore => 20u;

	public virtual void OnReset()
	{
		type = HomeLandEntityType.None;
		wallShape = HomeLandWallShape.Straight;
		position = Vector2Int.zero;
		size = Vector2Int.zero;
		id = 0;
		cid = 0;
		direction = HomeLandEntityDirection.Up;
		floor = 0;
		occupancyLayer = 0;
		wallSpanEntityId = 0;
		wallSpanSurfaceIndex = 0;
		wallSurfaceSide = HomeLandWallSurfaceSide.None;
	}

	public void CopyFrom(HomeLandEntityData source)
	{
		type = source.type;
		wallShape = source.wallShape;
		id = source.id;
		cid = source.cid;
		position = source.position;
		size = source.size;
		direction = source.direction;
		floor = source.floor;
		occupancyLayer = source.occupancyLayer;
		wallSpanEntityId = source.wallSpanEntityId;
		wallSpanSurfaceIndex = source.wallSpanSurfaceIndex;
		wallSurfaceSide = source.wallSurfaceSide;
	}

	public HomeLandEntityData CreateCopy(bool usePool)
	{
		HomeLandEntityData homeLandEntityData = (usePool ? ClassPool<HomeLandEntityData>.Get() : new HomeLandEntityData());
		homeLandEntityData.CopyFrom(this);
		return homeLandEntityData;
	}

	public IPOD GeneratePOD()
	{
		HomeEntityPOD homeEntityPOD = new HomeEntityPOD();
		homeEntityPOD.cid = (int)type;
		homeEntityPOD.id = id;
		homeEntityPOD.direction = (int)direction;
		homeEntityPOD.floor = floor;
		homeEntityPOD.x = position.x;
		homeEntityPOD.y = position.y;
		homeEntityPOD.customData.set_Item(HomeLandCustomParamType.VirtualWallSpanEntityId, wallSpanEntityId);
		homeEntityPOD.customData.set_Item(HomeLandCustomParamType.VirtualWallSpanSurfaceIndex, wallSpanSurfaceIndex);
		homeEntityPOD.customData.set_Item(HomeLandCustomParamType.VirtualWallSurfaceSide, (int)wallSurfaceSide);
		homeEntityPOD.customData.set_Item(HomeLandCustomParamType.WallShape, (int)wallShape);
		return homeEntityPOD;
	}
}
