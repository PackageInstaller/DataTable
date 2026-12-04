#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using cfg.common;

namespace CustomGamePlay;

public abstract class PointDistributionDataBuilder
{
	protected PointDistributionGeometryData Data;

	public PointDistributionGeometryData Build(ref FPointDistributionDataBuildParam buildParam)
	{
		TransferData(ref buildParam);
		ProcessCenter(ref buildParam);
		ProcessParamA(ref buildParam);
		ProcessParamB(ref buildParam);
		ProcessParamC(ref buildParam);
		ProcessParamD(ref buildParam);
		PointDistributionGeometryData data = Data;
		Data = null;
		return data;
	}

	public virtual void TransferData(ref FPointDistributionDataBuildParam buildParam)
	{
		Data = buildParam.Data;
	}

	public virtual void ProcessCenter(ref FPointDistributionDataBuildParam buildParam)
	{
		Data.Center = PointGenerationHandler.GetCenter(buildParam, out Data.CenterForward, out var optionalCenterEntityId);
		Data.OptionalCenterEntityId = optionalCenterEntityId;
		ProcessCoordinates(ref buildParam);
		Vec3 centerOffset = buildParam.Config.CenterOffset;
		float3 float5 = math.mul(quaternion.LookRotation(Data.AxisForward, Data.AxisUp), new float3(centerOffset.X, centerOffset.Y, centerOffset.Z));
		Data.Center += float5;
	}

	protected virtual void ProcessCoordinates(ref FPointDistributionDataBuildParam buildParam)
	{
		float3 directionVector = float3.forward;
		switch (buildParam.Config.Coordinates)
		{
		case 0:
			directionVector = float3.forward;
			break;
		case 1:
			if (!PointGenerationHandler.GetDirectionVector(buildParam, 2, out directionVector, useCallEntityCenter: true))
			{
				directionVector = float3.forward;
				Log.Error("[GamePlay][Battle] PointDistribution 建立坐标系时，无法新造坐标系，以世界坐标前向为前向");
			}
			break;
		case 2:
			directionVector = Data.CenterForward;
			break;
		default:
			Log.Error($"[GamePlay][Battle]PointDistribution 建立坐标系时，坐标系Type:{buildParam.Config.Coordinates}没有编写对应Case");
			break;
		}
		ProcessCoordinates_Internal(directionVector, out buildParam.Data.AxisUp, out buildParam.Data.AxisRight);
		buildParam.Data.AxisForward = directionVector;
	}

	protected void ProcessCoordinates_Internal(float3 forward, out float3 up, out float3 right)
	{
		forward = math.normalize(forward);
		if (math.abs(math.dot(forward, float3.up)) > 0.999f)
		{
			up = float3.right;
		}
		else
		{
			up = float3.up;
		}
		right = math.normalize(math.cross(up, forward));
		up = math.normalize(math.cross(forward, right));
	}

	public abstract void ProcessParamA(ref FPointDistributionDataBuildParam buildParam);

	public abstract void ProcessParamB(ref FPointDistributionDataBuildParam buildParam);

	public abstract void ProcessParamC(ref FPointDistributionDataBuildParam buildParam);

	public abstract void ProcessParamD(ref FPointDistributionDataBuildParam buildParam);
}
