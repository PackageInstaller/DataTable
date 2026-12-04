#define LOG_PUBLISH
using CSnap.Core;

namespace CustomGamePlay;

public class PointDistributionDataBuilderSector : PointDistributionDataBuilder
{
	public PointDistributionDataSector DataSector;

	public override void TransferData(ref FPointDistributionDataBuildParam buildParam)
	{
		base.TransferData(ref buildParam);
		DataSector = (PointDistributionDataSector)Data;
	}

	public override void ProcessParamA(ref FPointDistributionDataBuildParam buildParam)
	{
		DataSector.Normal = PointGenerationHandler.GetNormalByPlaneType(buildParam, buildParam.Config.ParamA);
	}

	public override void ProcessParamB(ref FPointDistributionDataBuildParam buildParam)
	{
	}

	public override void ProcessParamC(ref FPointDistributionDataBuildParam buildParam)
	{
	}

	public override void ProcessParamD(ref FPointDistributionDataBuildParam buildParam)
	{
		if (PointGenerationHandler.GetDirectionVector(buildParam, buildParam.Config.ParamD, out var directionVector))
		{
			DataSector.Forward = PointGenerationHandler.GetProjectedVectorByPlaneType(buildParam, buildParam.Config.Coordinates, directionVector);
		}
		else
		{
			Log.Error("[GamePlay][Battle] PointDistribution 获取Sector前向失败");
		}
	}
}
