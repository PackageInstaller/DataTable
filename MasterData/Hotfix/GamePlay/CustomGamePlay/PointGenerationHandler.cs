#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public static class PointGenerationHandler
{
	public static void GenerateByRowColumn(PointDistributionGeometryData data, int row, int column, List<GeometryPoint> points)
	{
		if (points != null && data != null)
		{
			points.Clear();
			if (data is PointDistributionDataCircle pointDistributionDataCircle)
			{
				PointGenerationMathUtils.GenerateCirclePoints(points, pointDistributionDataCircle.Radius, pointDistributionDataCircle.Normal, row, column);
			}
			else if (data is PointDistributionDataRectangle pointDistributionDataRectangle)
			{
				PointGenerationMathUtils.GenerateRectanglePoints(points, pointDistributionDataRectangle.Normal, pointDistributionDataRectangle.Forward, pointDistributionDataRectangle.Width, pointDistributionDataRectangle.Height, row, column);
			}
			else if (data is PointDistributionDataSector pointDistributionDataSector)
			{
				PointGenerationMathUtils.GenerateSectorPoints(points, pointDistributionDataSector.Normal, pointDistributionDataSector.Forward, pointDistributionDataSector.Radius, pointDistributionDataSector.Degrees, row, column);
			}
			else if (data is PointDistributionDataCone)
			{
				Log.Error("[GamePlay][Battle] PointDistribution 圆锥体生成公式暂未完成");
			}
		}
	}

	public static void GenerateAverage(PointDistributionGeometryData data, int numPoints, List<GeometryPoint> points)
	{
		if (points != null && data != null)
		{
			points.Clear();
			if (data is PointDistributionDataCircle pointDistributionDataCircle)
			{
				PointGenerationMathUtils.GenerateCirclePoints(points, numPoints, pointDistributionDataCircle.Radius, pointDistributionDataCircle.Normal);
			}
			else if (data is PointDistributionDataRectangle pointDistributionDataRectangle)
			{
				PointGenerationMathUtils.GenerateRectanglePoints(points, numPoints, pointDistributionDataRectangle.Width, pointDistributionDataRectangle.Height, pointDistributionDataRectangle.Forward, pointDistributionDataRectangle.Normal);
			}
			else if (data is PointDistributionDataSector pointDistributionDataSector)
			{
				PointGenerationMathUtils.GenerateSectorPoints(points, numPoints, pointDistributionDataSector.Radius, pointDistributionDataSector.Degrees, pointDistributionDataSector.Forward, pointDistributionDataSector.Normal);
			}
			else if (data is PointDistributionDataCone pointDistributionDataCone)
			{
				PointGenerationMathUtils.GenerateConeSurfacePoints(points, numPoints, pointDistributionDataCone.Radius, pointDistributionDataCone.Height, pointDistributionDataCone.ConeAxis);
			}
		}
	}

	public static float3 GetCenter(FPointDistributionDataBuildParam buildParam, out float3 optionalForward, out uint optionalCenterEntityId, int optionalInCenterType = -1)
	{
		optionalForward = float3.forward;
		optionalCenterEntityId = 0u;
		if (PawnUtil.IsMonster(buildParam.CallEntity))
		{
			return GetCenter_Monster(buildParam, out optionalForward, out optionalCenterEntityId, optionalInCenterType);
		}
		if (PawnUtil.IsRolePawn(buildParam.CallEntity))
		{
			return GetCenter_Player(buildParam, out optionalForward, out optionalCenterEntityId, optionalInCenterType);
		}
		TransformPositionComponent component = buildParam.CallEntity.GetComponent<TransformPositionComponent>();
		if (component != null)
		{
			return component.LogicPosition;
		}
		Log.Error($"[GamePlay][Battle]PointDistribution callEntityId:{buildParam.CallEntity.ID}非法,请联系程序");
		return float3.zero;
	}

	private static float3 GetCenter_Self(FPointDistributionDataBuildParam buildParam, out float3 optionalForward)
	{
		float3 result = float3.zero;
		bool flag = false;
		ITransformView transformView = buildParam.CallEntity.GetEntityActor<IEntityActor>() as ITransformView;
		if (GetPastPosition(ref buildParam, buildParam.CallEntity.ID, out var pastPosition))
		{
			flag = true;
			result = pastPosition;
		}
		if (transformView != null)
		{
			optionalForward = math.mul(transformView.GetRotation(), float3.forward);
			if (!flag)
			{
				result = transformView.GetPosition();
			}
		}
		else
		{
			optionalForward = math.mul(quaternion.Euler(buildParam.CallEntity.GetComponent<TransformRotationComponent>().LogicRotation), float3.forward);
			if (!flag)
			{
				result = buildParam.CallEntity.GetComponent<TransformPositionComponent>().LogicPosition;
			}
		}
		return result;
	}

	private static bool GetPastPosition(ref FPointDistributionDataBuildParam buildParam, uint entityId, out float3 pastPosition)
	{
		Entity entity = buildParam.CallWorld.GetEntity(entityId);
		pastPosition = float3.zero;
		if (entity == null)
		{
			return false;
		}
		if (!(entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor is IPositionRecorder positionRecorder))
		{
			return false;
		}
		pastPosition = positionRecorder.GetPastPosition(buildParam.Config.TimeOffsetParam);
		return true;
	}

	private static float3 GetCenter_Monster(FPointDistributionDataBuildParam buildParam, out float3 optionalForward, out uint optionalCenterEntityId, int optionalInCenterType = -1)
	{
		optionalForward = float3.forward;
		int num = ((optionalInCenterType == -1) ? buildParam.Config.CenterType : optionalInCenterType);
		optionalCenterEntityId = 0u;
		switch (num)
		{
		case 1:
			return GetCenter_Self(buildParam, out optionalForward);
		case 2:
		{
			Entity aITargetTrans = GetAITargetTrans(buildParam.CallWorld, buildParam.CallEntity, out var targetEntityId);
			optionalCenterEntityId = targetEntityId;
			if (aITargetTrans != null)
			{
				ITransformView transformView = aITargetTrans.GetEntityActor<IEntityActor>() as ITransformView;
				float3 result = float3.zero;
				if (transformView != null)
				{
					optionalForward = math.mul(transformView.GetRotation(), float3.forward);
					result = ((!GetPastPosition(ref buildParam, targetEntityId, out var pastPosition)) ? transformView.GetPosition() : pastPosition);
				}
				else
				{
					Log.Error(string.Format("[GamePlay][Battle] PointDistribution EntityId:{0} 为Monster，选择目标作为生成中心但是目标没有实现{1}，无法获取旋转和位置,返回float3.zero", buildParam.CallEntity.ID, "ICharacterControllerProxy"));
				}
				return result;
			}
			Log.Error($"[GamePlay][Battle] PointDistribution EntityId:{buildParam.CallEntity.ID} 为Monster，选择目标作为生成中心但是没有目标，选择自身作为中心");
			return GetCenter_Self(buildParam, out optionalForward);
		}
		case 3:
		{
			optionalForward = float3.forward;
			Vec3 centerParam = buildParam.Config.CenterParam;
			return new float3(centerParam.X, centerParam.Y, centerParam.Z);
		}
		default:
			Log.Error($"[GamePlay][Battle]PointDistribution CenterType:{num}非法");
			return float3.zero;
		}
	}

	private static Entity GetAITargetTrans(World world, Entity callEntity, out uint targetEntityId)
	{
		targetEntityId = 0u;
		AIReplicationStateComponent component = callEntity.GetComponent<AIReplicationStateComponent>();
		if (component == null)
		{
			Log.Error($"[GamePlay][Battle][AI][Monster] callEntityId:{callEntity.ID} 没有:AIReplicationStateComponent 组件，无法获取目标");
			return null;
		}
		targetEntityId = component.CurrentTargetEntityId;
		return world.GetEntity(targetEntityId);
	}

	private static float3 GetCenter_Player(FPointDistributionDataBuildParam buildParam, out float3 optionalForward, out uint optionalCenterEntityId, int optionalInCenterType = -1)
	{
		optionalForward = float3.forward;
		int num = ((optionalInCenterType == -1) ? buildParam.Config.CenterType : optionalInCenterType);
		optionalCenterEntityId = 0u;
		switch (num)
		{
		case 1:
			return GetCenter_Self(buildParam, out optionalForward);
		case 2:
			Log.Warning($"[GamePlay][Battle]PointDistribution 玩家未实现CenterType为：{num}的方式， 返回自身中心");
			return GetCenter_Self(buildParam, out optionalForward);
		case 3:
		{
			optionalForward = float3.forward;
			Vec3 centerParam = buildParam.Config.CenterParam;
			return new float3(centerParam.X, centerParam.Y, centerParam.Z);
		}
		default:
			Log.Error($"[GamePlay][Battle]PointDistribution CenterType:{num}非法");
			return float3.zero;
		}
	}

	public static float3 GetNormalByPlaneType(FPointDistributionDataBuildParam buildParam, int planeType)
	{
		switch (planeType)
		{
		case 1:
			return buildParam.Data.AxisUp;
		case 2:
			return buildParam.Data.AxisRight;
		case 3:
			return buildParam.Data.AxisForward;
		default:
			Log.Error($"[GamePlay][Battle]PointDistribution PlaneType:{planeType}非法，返回坐标系上方向的*映射*作为法线");
			return buildParam.Data.AxisUp;
		}
	}

	public static float3 GetProjectedVectorByPlaneType(FPointDistributionDataBuildParam buildParam, int planeType, float3 projectVector)
	{
		switch (planeType)
		{
		case 1:
			return GetProjectedVectorOnPlane(buildParam.Data.AxisRight, buildParam.Data.AxisForward, projectVector);
		case 2:
			return GetProjectedVectorOnPlane(buildParam.Data.AxisForward, buildParam.Data.AxisUp, projectVector);
		case 3:
			return GetProjectedVectorOnPlane(buildParam.Data.AxisRight, buildParam.Data.AxisUp, projectVector);
		default:
			Log.Error($"[GamePlay][Battle]PointDistribution PlaneType:{planeType}非法，返回坐标系上方向的*映射*作为法线");
			return buildParam.Data.AxisUp;
		}
	}

	public static float3 GetProjectedVectorOnPlane(float3 planeVectorA, float3 planeVectorB, float3 projectVector)
	{
		projectVector = math.normalize(projectVector);
		float3 float5 = math.normalize(math.cross(planeVectorA, planeVectorB));
		float3 float6 = math.dot(projectVector, float5) * float5;
		return projectVector - float6;
	}

	public static bool GetDirectionVector(FPointDistributionDataBuildParam buildParam, int directionType, out float3 directionVector, bool useCallEntityCenter = false)
	{
		directionVector = float3.forward;
		switch (directionType)
		{
		case 1:
			directionVector = buildParam.Data.CenterForward;
			return false;
		case 2:
		{
			if (!PawnUtil.IsMonster(buildParam.CallEntity))
			{
				Log.Error($"[GamePlay][Battle][AI][Monster] PointDistribution DirectionType: {directionType} 只有AI/Monster可以使用，但调用方EntityId:{buildParam.CallEntity.ID}并不是AI/Monster");
				return false;
			}
			Entity aITargetTrans = GetAITargetTrans(buildParam.CallWorld, buildParam.CallEntity, out var _);
			float3 zero = float3.zero;
			float3 optionalForward = float3.forward;
			zero = ((!useCallEntityCenter) ? GetCenter(buildParam, out optionalForward, out var _) : GetCenter(buildParam, out optionalForward, out var _, 1));
			if (aITargetTrans != null)
			{
				if (aITargetTrans.GetEntityActor<IEntityActor>() is ITransformView transformView)
				{
					directionVector = transformView.GetPosition() - zero;
					if ((double)math.length(directionVector) < 0.01)
					{
						directionVector = optionalForward;
					}
				}
				else
				{
					Log.Error(string.Format("[GamePlay][Battle] PointDistribution EntityId:{0} 为Monster，选择目标作为*方向*心但是目标没有实现{1}，无法获取旋转和位置,返回float3.forward", buildParam.CallEntity.ID, "ICharacterControllerProxy"));
				}
			}
			else
			{
				Log.Warning($"[GamePlay][Battle][AI][Monster] PointDistribution DirectionType: {directionType} AI/Monster没有目标，以原点前向为方向");
				directionVector = optionalForward;
			}
			break;
		}
		case 3:
			directionVector = buildParam.Data.AxisForward;
			break;
		case 4:
			directionVector = buildParam.Data.AxisUp;
			break;
		case 5:
			directionVector = buildParam.Data.AxisRight;
			break;
		case 6:
			if (PawnUtil.IsMonster(buildParam.CallEntity))
			{
				IController controller = buildParam.CallEntity.GetEntityActor<IEntityActor>() as IController;
				directionVector = math.mul(controller.GetControlRotation(), float3.forward);
			}
			else if (PawnUtil.IsRolePawn(buildParam.CallEntity))
			{
				Log.Error($"[GamePlay][Battle]PointDistribution DirectionType: {directionType} Player暂时未实现");
				return false;
			}
			break;
		default:
			Log.Error($"[GamePlay][Battle]PointDistribution CenterType:{directionType}非法");
			return false;
		}
		return true;
	}
}
