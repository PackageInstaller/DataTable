namespace CustomGamePlay;

public class PointDistributionDataBuilderCircle : PointDistributionDataBuilder
{
	public PointDistributionDataCircle DataCircle;

	public override void TransferData(ref FPointDistributionDataBuildParam buildParam)
	{
		base.TransferData(ref buildParam);
		DataCircle = (PointDistributionDataCircle)Data;
	}

	public override void ProcessParamA(ref FPointDistributionDataBuildParam buildParam)
	{
		DataCircle.Normal = PointGenerationHandler.GetNormalByPlaneType(buildParam, buildParam.Config.ParamA);
	}

	public override void ProcessParamB(ref FPointDistributionDataBuildParam buildParam)
	{
		DataCircle.Radius = buildParam.Config.ParamB;
	}

	public override void ProcessParamC(ref FPointDistributionDataBuildParam buildParam)
	{
	}

	public override void ProcessParamD(ref FPointDistributionDataBuildParam buildParam)
	{
	}
}
