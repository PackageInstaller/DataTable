#define LOG_PUBLISH
using CSnap.Core;

namespace CustomGamePlay;

public class PointDistributionDataBuilderRectangle : PointDistributionDataBuilder
{
	public PointDistributionDataRectangle DataRectangle;

	public override void TransferData(ref FPointDistributionDataBuildParam buildParam)
	{
		base.TransferData(ref buildParam);
		DataRectangle = (PointDistributionDataRectangle)Data;
	}

	public override void ProcessParamA(ref FPointDistributionDataBuildParam buildParam)
	{
		DataRectangle.Normal = PointGenerationHandler.GetNormalByPlaneType(buildParam, buildParam.Config.ParamA);
	}

	public override void ProcessParamB(ref FPointDistributionDataBuildParam buildParam)
	{
		DataRectangle.Height = buildParam.Config.ParamB;
	}

	public override void ProcessParamC(ref FPointDistributionDataBuildParam buildParam)
	{
		DataRectangle.Width = buildParam.Config.ParamC;
	}

	public override void ProcessParamD(ref FPointDistributionDataBuildParam buildParam)
	{
		if (PointGenerationHandler.GetDirectionVector(buildParam, buildParam.Config.ParamD, out var directionVector))
		{
			DataRectangle.Forward = PointGenerationHandler.GetProjectedVectorByPlaneType(buildParam, buildParam.Config.Coordinates, directionVector);
		}
		else
		{
			Log.Error("[GamePlay][Battle] PointDistribution 获取Rectangle前向失败");
		}
	}
}
